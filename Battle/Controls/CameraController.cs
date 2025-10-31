using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.HurtHud;
using QkFramework.Utils;
using Scellecs.Morpeh;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NXII.Battle
{
    /// <summary>
    /// 摄像机组件
    /// </summary>
    public class CameraController : DisposableObject
    {
        private Vector3 _offset;
        private float _length;
        private Camera _mainCamera;
        private Player _player;
        private CinemachineBrain _cbrain;
        private readonly float _lerp = 0.3f;
        private readonly float _radius = 0.01f;
        private readonly float _fadeAlpha = 50f; // 淡出时的alpha值（0-255）

        // 插值相关参数
        private readonly float _materialLerpDuration = 1f; // 材质插值持续时间

        // 优化相关字段
        private Dictionary<Collider, List<Material>> _hitMaterialDic;
        private Dictionary<Collider, List<Material>> _colliderMaterialCache; // 缓存材质信息
        private RaycastHit[] _colliderBuffer = new RaycastHit[10]; // 复用数组，增加容量
        private HashSet<Collider> _currentFrameColliders = new HashSet<Collider>(); // 当前帧碰撞体
        private HashSet<Collider> _previousFrameColliders = new HashSet<Collider>(); // 上一帧碰撞体
        private List<Collider> _toRemoveColliders = new List<Collider>(); // 待移除的碰撞体

        // 协程管理相关字段
        private Dictionary<Material, Coroutine> _materialCoroutines = new Dictionary<Material, Coroutine>(); // 材质协程追踪
        private Dictionary<Material, Color> _materialTargetValues = new Dictionary<Material, Color>(); // 材质目标颜色值

        private static readonly int OriginalColor = Shader.PropertyToID("_BaseColor");
        private const string TargetShaderName = "HDRP/Lit";

        private Entity _entity;

        public CameraController(Entity entity)
        {
            this._entity = entity;
        }

        public Transform CameraTransform => this.MainCamera?.transform;

        public Camera MainCamera
        {
            get
            {
                if (this._mainCamera == null)
                {
                    this._mainCamera = Camera.main;
                }

                return this._mainCamera;
            }
        }

        public CinemachineBrain CinemachineBrain
        {
            get
            {
                if (this._cbrain == null)
                {
                    this._cbrain = Camera.main.GetComponent<CinemachineBrain>();
                }

                return this._cbrain;
            }
        }

        public void Init(Player player)
        {
            this._player = player;
            Guard.RequireNotNull(Camera.main, "Main camera is null");
            this._length = Vector3.Distance(this.CameraTransform.position, this._player.Transform.position);
            this._offset = CameraTransform.forward * this._length;

            // 初始化优化相关字典和集合
            _hitMaterialDic = new Dictionary<Collider, List<Material>>();
            _colliderMaterialCache = new Dictionary<Collider, List<Material>>();
            _currentFrameColliders = new HashSet<Collider>();
            _previousFrameColliders = new HashSet<Collider>();
            _toRemoveColliders = new List<Collider>();
            _materialCoroutines = new Dictionary<Material, Coroutine>();
            _materialTargetValues = new Dictionary<Material, Color>();

            this.SetCamera();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            this.SetCamera();
            // 场景切换时清理缓存
            ClearCache();
        }

        private void SetCamera()
        {
            if (Camera.main != null)
            {
                this._mainCamera = Camera.main;
                QUnity.That.Get<IHurtHudSystem>().Init(this._mainCamera);
                var cbrain = Camera.main.GetComponent<CinemachineBrain>();

                if (cbrain != null && cbrain.ActiveVirtualCamera != null)
                {
                    (cbrain?.ActiveVirtualCamera as CinemachineCamera).Target =
                        new CameraTarget() { TrackingTarget = this._player.Transform, };
                }
            }
        }

        public Vector3 GetViewDirection(Vector2 axis)
        {
            if (this.CameraTransform == null) return Vector3.zero;
            float cameraY = CameraTransform.eulerAngles.y;
            var quat = Quaternion.Euler(0, cameraY, 0);
            var dir = quat * new Vector3(axis.x, 0, axis.y);
            return dir.normalized;
        }

        public void Update(float deltaTime)
        {
            if (!_player || !CameraTransform) return;

            var targetPos = _player.Transform.position;
            var selfPos = CameraTransform.position;
            var dir = (targetPos - selfPos).normalized;

            // 检测碰撞体
            var hitCount = Physics.SphereCastNonAlloc(selfPos, _radius, dir, _colliderBuffer, Vector3.Distance(targetPos, selfPos),1 << 11);

            // 交换当前帧和上一帧的集合
            var temp = _previousFrameColliders;
            _previousFrameColliders = _currentFrameColliders;
            _currentFrameColliders = temp;
            _currentFrameColliders.Clear();

            // 填充当前帧碰撞体
            for (int i = 0; i < hitCount; i++)
            {
                if (_colliderBuffer[i].collider != null) // 安全检查
                {
                    _currentFrameColliders.Add(_colliderBuffer[i].collider);
                }
            }

            // 处理新进入的碰撞体
            foreach (var collider in _currentFrameColliders)
            {
                if (!_previousFrameColliders.Contains(collider)) // 新进入的
                {
                    if (!_hitMaterialDic.ContainsKey(collider))
                    {
                        var materials = GetOrCacheMaterials(collider);
                        if (materials.Count > 0)
                        {
                            _hitMaterialDic[collider] = materials;
                            SetMaterialsFadeSmooth(materials, _fadeAlpha);
                        }
                    }
                }
            }

            // 处理离开的碰撞体
            foreach (var collider in _previousFrameColliders)
            {
                if (!_currentFrameColliders.Contains(collider)) // 离开的
                {
                    if (_hitMaterialDic.TryGetValue(collider, out var materials))
                    {
                        ResetMaterialsSmooth(materials);
                        _hitMaterialDic.Remove(collider);
                    }
                }
            }
        }

        #region Material

        /// <summary>
        /// 获取或缓存材质信息
        /// </summary>
        private List<Material> GetOrCacheMaterials(Collider collider)
        {
            if (collider == null) return new List<Material>();

            // 先检查缓存
            if (_colliderMaterialCache.TryGetValue(collider, out var cachedMaterials))
            {
                // 验证缓存的材质是否仍然有效
                if (ValidateCachedMaterials(cachedMaterials))
                {
                    return cachedMaterials;
                }
                else
                {
                    // 如果缓存无效，移除缓存
                    _colliderMaterialCache.Remove(collider);
                }
            }

            // 如果没有缓存或缓存无效，则重新创建
            var materials = new List<Material>();
            var renderers = collider.GetComponentsInChildren<Renderer>();

            foreach (var renderer in renderers)
            {
                if (renderer == null) continue;

                foreach (var mat in renderer.materials)
                {
                    if (mat != null && mat.shader != null && mat.shader.name == TargetShaderName)
                    {
                        materials.Add(mat);
                    }
                }
            }

            // 缓存结果
            _colliderMaterialCache[collider] = materials;
            return materials;
        }

        /// <summary>
        /// 验证缓存的材质是否仍然有效
        /// </summary>
        private bool ValidateCachedMaterials(List<Material> materials)
        {
            foreach (var mat in materials)
            {
                if (mat == null) return false;
            }

            return true;
        }

        /// <summary>
        /// 平滑设置材质淡出效果
        /// </summary>
        private void SetMaterialsFadeSmooth(List<Material> materials, float targetAlpha)
        {
            foreach (var mat in materials)
            {
                if (mat != null)
                {
                    // 获取当前颜色并设置目标alpha值
                    var currentColor = mat.GetColor(OriginalColor);
                    var targetColor = new Color(currentColor.r, currentColor.g, currentColor.b, targetAlpha / 255f);
                    StartMaterialLerp(mat, targetColor);
                }
            }
        }

        /// <summary>
        /// 平滑重置材质效果
        /// </summary>
        private void ResetMaterialsSmooth(List<Material> materials)
        {
            foreach (var mat in materials)
            {
                if (mat != null)
                {
                    // 获取当前颜色并设置alpha值为255（完全不透明）
                    var currentColor = mat.GetColor(OriginalColor);
                    var targetColor = new Color(currentColor.r, currentColor.g, currentColor.b, 1f);
                    StartMaterialLerp(mat, targetColor);
                }
            }
        }

        /// <summary>
        /// 开始材质插值协程
        /// </summary>
        private void StartMaterialLerp(Material material, Color targetColor)
        {
            if (material == null) return;

            // 检查是否已经是目标颜色，避免不必要的协程
            if (_materialTargetValues.TryGetValue(material, out var currentTarget) &&
                Mathf.Approximately(currentTarget.a, targetColor.a))
            {
                return;
            }

            // 记录目标颜色
            _materialTargetValues[material] = targetColor;

            // 如果已有协程在运行，先停止它
            if (_materialCoroutines.TryGetValue(material, out var existingCoroutine))
            {
                if (existingCoroutine != null)
                {
                    QUnity.Mono.StopCoroutine(existingCoroutine);
                }
            }

            // 启动新的插值协程
            var newCoroutine = QUnity.Mono.StartCoroutine(MaterialLerpCoroutine(material, targetColor));
            _materialCoroutines[material] = newCoroutine;
        }

        /// <summary>
        /// 材质插值协程
        /// </summary>
        private IEnumerator MaterialLerpCoroutine(Material material, Color targetColor)
        {
            if (material == null) yield break;

            Color startColor = material.GetColor(OriginalColor);
            float elapsedTime = 0f;

            // 如果起始alpha值和目标alpha值相同，直接退出
            if (Mathf.Approximately(startColor.a, targetColor.a))
            {
                _materialCoroutines.Remove(material);
                yield break;
            }

            while (elapsedTime < _materialLerpDuration)
            {
                if (material == null) yield break; // 材质被销毁时退出

                // 检查目标颜色是否被更改
                if (_materialTargetValues.TryGetValue(material, out var currentTarget) &&
                    !Mathf.Approximately(currentTarget.a, targetColor.a))
                {
                    // 目标颜色被更改，退出当前协程
                    yield break;
                }

                elapsedTime += Time.deltaTime;
                float normalizedTime = Mathf.Clamp01(elapsedTime / _materialLerpDuration);
                float easedTime = EaseInOutCubic(normalizedTime);

                // 只插值alpha值，保持RGB不变
                float currentAlpha = Mathf.Lerp(startColor.a, targetColor.a, easedTime);
                Color currentColor = new Color(startColor.r, startColor.g, startColor.b, currentAlpha);

                // 设置材质颜色属性
                material.SetColor(OriginalColor, currentColor);

                yield return null;
            }

            // 确保最终颜色准确设置
            if (material != null)
            {
                material.SetColor(OriginalColor, targetColor);
            }

            // 清理协程记录
            if (_materialCoroutines.ContainsKey(material))
            {
                _materialCoroutines.Remove(material);
            }
        }

        private float EaseInOutCubic(float t)
        {
            return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
        }

        /// <summary>
        /// 停止所有材质协程
        /// </summary>
        private void StopAllMaterialCoroutines()
        {
            foreach (var kvp in _materialCoroutines.ToList()) // 使用ToList避免修改集合异常
            {
                if (kvp.Value != null)
                {
                    QUnity.Mono.StopCoroutine(kvp.Value);
                }
            }

            _materialCoroutines.Clear();
        }

        /// <summary>
        /// 清理所有缓存
        /// </summary>
        private void ClearCache()
        {
            // 停止所有正在运行的协程
            StopAllMaterialCoroutines();

            // 重置所有正在使用的材质（直接设置，不使用协程）
            foreach (var kvp in _hitMaterialDic)
            {
                foreach (var mat in kvp.Value)
                {
                    if (mat != null)
                    {
                        // 获取当前颜色并重置alpha值为1（完全不透明）
                        var currentColor = mat.GetColor(OriginalColor);
                        var resetColor = new Color(currentColor.r, currentColor.g, currentColor.b, 1f);
                        mat.SetColor(OriginalColor, resetColor);
                    }
                }
            }

            _hitMaterialDic?.Clear();
            _colliderMaterialCache?.Clear();
            _currentFrameColliders?.Clear();
            _previousFrameColliders?.Clear();
            _toRemoveColliders?.Clear();
            _materialTargetValues?.Clear();
        }

        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 清理事件订阅
                SceneManager.sceneLoaded -= OnSceneLoaded;

                // 停止所有协程
                StopAllMaterialCoroutines();

                // 重置所有材质效果
                ClearCache();

                this._player = null;
                this._mainCamera = null;

                // 清理集合
                _hitMaterialDic = null;
                _colliderMaterialCache = null;
                _currentFrameColliders = null;
                _previousFrameColliders = null;
                _toRemoveColliders = null;
                _colliderBuffer = null;
                _materialCoroutines = null;
                _materialTargetValues = null;
            }

            base.Dispose(disposing);
        }
    }
}
