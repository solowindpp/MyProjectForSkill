using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;

namespace NXII.Battle
{
    /// <summary>
    /// 统一多功能触发器（仅3D Collider 触发），按 Tag 进行动作映射。
    /// 模块包含：
    /// - 相机切换（CinemachineCamera 优先级切换，支持可选过渡时长与离开后恢复）
    /// - 动画参数（多个 Animator，支持 Trigger/Float/Bool，支持离开后恢复）
    /// - 音频播放（Addressable 路径，IAudioSystem，支持淡入淡出、离开后停止，音乐可配置离开后回退到指定曲目）
    /// - GameObject 激活（SetActive，支持离开后恢复）
    /// </summary>
    public class SceneTrigger : MonoBehaviour
    {
        // ------------------ 相机模块配置 ------------------
        [Serializable]
        public struct CameraConfig
        {
            [Tooltip("对应要切换到的 CinemachineCamera（3.x 类型名）")]
            public CinemachineCamera camera;

            [Tooltip("切换后赋予的优先级（越大越会被选中）")]
            public int priority;

            [Tooltip("离开触发器是否自动恢复到进入前的机位")]
            public bool revertOnExit;

            [Tooltip("（可选）为该映射单独指定“过渡时长(秒)”")]
            public bool overrideBlendDuration;

            [Min(0f)] public float mappingBlendDuration; // 仅改时长，不改样式
        }

        // ------------------ 动画模块配置 ------------------
        public enum AnimParamType { Trigger, Float, Bool }

        [Serializable]
        public struct AnimParam
        {
            [Tooltip("要操作的 Animator")]
            public Animator animator;
            [Tooltip("参数名（支持 Trigger / Float / Bool）")]
            public string paramName;
            public AnimParamType type;
            [Tooltip("当类型为 Float 时的赋值")]
            public float floatValue;
            [Tooltip("当类型为 Bool 时的赋值")]
            public bool boolValue;
            [Tooltip("离开触发器是否恢复该参数的进入前取值（Trigger 将在离开时执行 ResetTrigger）")]
            public bool revertOnExit;
        }

        // ------------------ 音频模块配置 ------------------
        [Serializable]
        public struct AudioConfig
        {
            [Tooltip("Addressables 路径（资源地址）")]
            public string address;

            [Tooltip("音频类型（SFX / Music）")]
            public AudioType type;

            [Range(0f, 1f)]
            [Tooltip("播放音量（0-1）")]
            public float volume;

            [Tooltip("是否循环（仅 Music 有效，其它类型强制 false）")]
            public bool loopForMusic;

            [Min(0f)] [Tooltip("淡入时长(秒)")] public float fadeIn;
            [Min(0f)] [Tooltip("淡出时长(秒)")] public float fadeOut;

            [Tooltip("离开后是否停止本次播放（SFX/Music 都可）")]
            public bool stopOnExit;

            [Tooltip("是否在离开时回退到指定的上一曲（仅当类型为 Music 且 address 非空时生效）")]
            public bool revertMusicToAddressOnExit;
            [Tooltip("上一曲目 Addressables 路径（如果启用回退，则在离开时用此地址播放 Music）")]
            public string previousMusicAddress;
        }

        // ------------------ 激活模块配置 ------------------
        [Serializable]
        public struct ActivationRule
        {
            public GameObject target;
            public bool setActiveOnEnter;
            [Tooltip("离开后是否恢复为进入前的激活状态")]
            public bool revertOnExit;
        }

        // ------------------ Tag 动作映射 ------------------
        [Serializable]
        public struct TagActionMapping
        {
            [Tooltip("进入触发器的对象的 Tag，例如 Player / NPC / Boss 等")]
            public string tag;

            [Header("Camera Module")]
            public bool enableCamera;
            public CameraConfig camera;

            [Header("Animation Module")]
            public bool enableAnimation;
            public List<AnimParam> animations;

            [Header("Audio Module")]
            public bool enableAudio;
            public AudioConfig audio;

            [Header("Activation Module")]
            public bool enableActivation;
            public List<ActivationRule> activations;
        }

        // ------------------ Inspector 全局设置 ------------------
        [Header("Tag -> Action 对应表（可配多条）")]
        public List<TagActionMapping> mappings = new List<TagActionMapping>();

        [Header("全局默认“相机过渡时长”(秒)（除非映射里 override）")]
        [Min(0f)] public float defaultBlendDuration = 0.5f;

        [Header("切换相机时是否把其它机位的优先级清零（建议开启）")]
        public bool zeroOutOtherCameras = true;

        [Header("是否对同一个进入者只触发一次（按Tag计）")]
        public bool triggerOncePerTag = false;

        // ------------------ 运行时缓存 ------------------
        private struct PrevCameraState { public CinemachineCamera cam; public int priority; public bool valid; }
        private struct PrevAnimState { public Animator animator; public string name; public AnimParamType type; public float fVal; public bool bVal; public bool valid; }
        private struct PrevActivationState { public GameObject go; public bool active; public bool valid; }

        private readonly Dictionary<int, List<PrevCameraState>> _prevCameraByInstance = new();
        private readonly Dictionary<int, List<PrevAnimState>> _prevAnimByInstance = new();
        private readonly Dictionary<int, List<PrevActivationState>> _prevActivationByInstance = new();
        private readonly Dictionary<int, ulong> _audioGuidByInstance = new();
        private readonly HashSet<string> _triggeredTags = new();

        // ------------------ 3D 触发 ------------------
        private void OnTriggerEnter(Collider other) => HandleEnter(other.gameObject, other.GetInstanceID());
        private void OnTriggerExit(Collider other)  => HandleExit(other.gameObject, other.GetInstanceID());

        // ------------------ 核心流程：进入 ------------------
        private void HandleEnter(GameObject go, int instanceId)
        {
            if (go == null) return;
            if (!TryGetMapping(go.tag, out var map)) return;
            if (triggerOncePerTag && _triggeredTags.Contains(map.tag)) return;

            // Camera
            if (map.enableCamera)
            {
                // 记录当前“激活机位”（优先级最高者）
                var prev = new PrevCameraState
                {
                    cam = GetCurrentActiveCamera(out var prevPri),
                    priority = prevPri,
                    valid = true
                };
                _prevCameraByInstance.TryAdd(instanceId, new List<PrevCameraState>());
                _prevCameraByInstance[instanceId].Add(prev);

                if (map.camera.camera == null)
                {
                    Debug.LogWarning($"[SceneTrigger] Tag '{map.tag}' 未指定 Camera。");
                }
                else
                {
                    try
                    {
                        // 为目标相机绑定玩家
                        var viewComp = ECS.ECSHelper.Instance.ViewStash.Get(BattleGlobal.Instance.MyPlayer);
                        map.camera.camera.Follow = viewComp.View.GameObject?.transform;
                        map.camera.camera.LookAt = viewComp.View.GameObject?.transform;
                    }
                    catch (Exception)
                    {
                        // 忽略：ECS 未就绪时也允许只切镜位
                    }

                    var durSec = map.camera.overrideBlendDuration ? map.camera.mappingBlendDuration : defaultBlendDuration;
                    var targetCamPrev = new PrevCameraState
                    {
                        cam = map.camera.camera,
                        priority = map.camera.camera.Priority,
                        valid = true
                    };
                    _prevCameraByInstance[instanceId].Add(targetCamPrev);
                    StartCoroutine(SwitchWithDuration(map.camera.camera, map.camera.priority, durSec));
                }
            }

            // Animation
            if (map.enableAnimation && map.animations != null && map.animations.Count > 0)
            {
                var list = new List<PrevAnimState>(map.animations.Count);
                foreach (var ap in map.animations)
                {
                    if (ap.animator == null || string.IsNullOrEmpty(ap.paramName)) continue;
                    var st = new PrevAnimState { animator = ap.animator, name = ap.paramName, type = ap.type, valid = true };
                    switch (ap.type)
                    {
                        case AnimParamType.Float:
                            st.fVal = ap.animator.GetFloat(ap.paramName);
                            ap.animator.SetFloat(ap.paramName, ap.floatValue);
                            break;
                        case AnimParamType.Bool:
                            st.bVal = ap.animator.GetBool(ap.paramName);
                            ap.animator.SetBool(ap.paramName, ap.boolValue);
                            break;
                        case AnimParamType.Trigger:
                            // Trigger 无法读取历史“激活态”，进入时直接触发
                            ap.animator.SetTrigger(ap.paramName);
                            break;
                    }
                    list.Add(st);
                }
                _prevAnimByInstance[instanceId] = list;
            }

            // Audio
            if (map.enableAudio)
            {
                try
                {
                    var audio = map.audio;
                    if (!string.IsNullOrEmpty(audio.address))
                    {
                        var sys = QUnity.That.Get<IAudioSystem>();
                        bool loop = (audio.type == AudioType.Music) && audio.loopForMusic;
                        ulong guid = sys.Play(audio.address, audio.type, Mathf.Clamp01(audio.volume <= 0 ? 1f : audio.volume), loop, Mathf.Max(0, audio.fadeIn), Mathf.Max(0, audio.fadeOut));
                        _audioGuidByInstance[instanceId] = guid;
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[SceneTrigger] Audio 播放失败: {e.Message}");
                }
            }

            // Activation
            if (map.enableActivation && map.activations != null && map.activations.Count > 0)
            {
                var prevList = new List<PrevActivationState>(map.activations.Count);
                foreach (var rule in map.activations)
                {
                    if (rule.target == null) continue;
                    prevList.Add(new PrevActivationState { go = rule.target, active = rule.target.activeSelf, valid = true });
                    rule.target.SetActive(rule.setActiveOnEnter);
                }
                _prevActivationByInstance[instanceId] = prevList;
            }

            if (triggerOncePerTag)
                _triggeredTags.Add(map.tag);
        }

        // ------------------ 核心流程：离开 ------------------
        private void HandleExit(GameObject go, int instanceId)
        {
            if (go == null) return;
            if (!TryGetMapping(go.tag, out var map)) return;

            // Camera 恢复
            if (map.enableCamera && map.camera.revertOnExit)
            {
                if (_prevCameraByInstance.TryGetValue(instanceId, out var prevCamList))
                {
                    if (zeroOutOtherCameras)
                    {
                        foreach (var cam in FindObjectsOfType<CinemachineCamera>())
                            cam.Priority = 0;
                    }

                    foreach (var prev in prevCamList)
                    {
                        if (prev.valid && prev.cam != null)
                        {
                            prev.cam.Priority = prev.priority;
                        }
                    }
                    prevCamList.Clear();
                }

                _prevCameraByInstance.Remove(instanceId);
            }

            // Animation 恢复
            if (map.enableAnimation && _prevAnimByInstance.TryGetValue(instanceId, out var animList))
            {
                for (int i = 0; i < animList.Count; i++)
                {
                    var st = animList[i];
                    // 找回映射项的 revertOnExit
                    bool revert = false;
                    if (map.animations != null)
                    {
                        foreach (var ap in map.animations)
                        {
                            if (ap.animator == st.animator && ap.paramName == st.name)
                            {
                                revert = ap.revertOnExit;
                                break;
                            }
                        }
                    }

                    if (!revert || st.animator == null || string.IsNullOrEmpty(st.name)) continue;

                    switch (st.type)
                    {
                        case AnimParamType.Float:
                            st.animator.SetFloat(st.name, st.fVal);
                            break;
                        case AnimParamType.Bool:
                            st.animator.SetBool(st.name, st.bVal);
                            break;
                        case AnimParamType.Trigger:
                            st.animator.ResetTrigger(st.name);
                            break;
                    }
                }
                _prevAnimByInstance.Remove(instanceId);
            }

            // Audio 停止/回退
            if (map.enableAudio)
            {
                try
                {
                    if (_audioGuidByInstance.TryGetValue(instanceId, out var guid))
                    {
                        var sys = QUnity.That.Get<IAudioSystem>();
                        if (map.audio.stopOnExit)
                        {
                            sys.Stop(guid);
                        }

                        if (map.audio.type == AudioType.Music && map.audio.revertMusicToAddressOnExit && !string.IsNullOrEmpty(map.audio.previousMusicAddress))
                        {
                            // 按配置回退到上一曲目（注意：无法自动探知“之前在播什么”，需手工配置）
                            sys.Play(map.audio.previousMusicAddress, AudioType.Music, 1f, true, Mathf.Max(0, map.audio.fadeIn), Mathf.Max(0, map.audio.fadeOut));
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"[SceneTrigger] Audio 停止/回退失败: {e.Message}");
                }
                finally
                {
                    _audioGuidByInstance.Remove(instanceId);
                }
            }

            // Activation 恢复
            if (map.enableActivation && _prevActivationByInstance.TryGetValue(instanceId, out var prevList))
            {
                if (map.activations != null)
                {
                    foreach (var st in prevList)
                    {
                        bool revert = false;
                        foreach (var rule in map.activations)
                        {
                            if (rule.target == st.go)
                            {
                                revert = rule.revertOnExit;
                                break;
                            }
                        }
                        if (revert && st.valid && st.go != null)
                        {
                            st.go.SetActive(st.active);
                        }
                    }
                }
                _prevActivationByInstance.Remove(instanceId);
            }
        }

        // ------------------ 相机切换（带过渡时长）的协程 ------------------
        private IEnumerator SwitchWithDuration(CinemachineCamera targetCam, int targetPriority, float duration)
        {
            var brain = GetBrain();
            if (brain == null)
            {
                Debug.LogWarning("[SceneTrigger] 场景中未找到 CinemachineBrain（请挂到 Main Camera 上）");
                yield break;
            }

            // 备份 Brain 的默认过渡设置
            var original = brain.DefaultBlend;     // struct（含样式与时间）
            var modified = original;               // 复制一份
            if (duration >= 0f)
            {
                // 只改时长，不改样式
                modified.Time = duration;
                brain.DefaultBlend = modified;
            }

            // 切换优先级（触发过渡）
            if (zeroOutOtherCameras)
            {
                foreach (var cam in FindObjectsOfType<CinemachineCamera>())
                    cam.Priority = 0;
            }

            targetCam.Priority = targetPriority;

            // 等待过渡完成后再还原（给一点冗余时间）
            float wait = (duration > 0f) ? duration + 0.05f : 0f;
            if (wait > 0f) yield return new WaitForSeconds(wait);

            // 还原 Brain 设置
            brain.DefaultBlend = original;
        }

        private CinemachineBrain GetBrain()
        {
            var cam = Camera.main;
            if (cam != null && cam.TryGetComponent(out CinemachineBrain brainOnMain))
                return brainOnMain;

            return FindFirstObjectByType<CinemachineBrain>();
        }

        // ------------------ 工具方法 ------------------
        private bool TryGetMapping(string tag, out TagActionMapping mapping)
        {
            for (int i = 0; i < mappings.Count; i++)
            {
                if (!string.IsNullOrEmpty(mappings[i].tag) && tag == mappings[i].tag)
                {
                    mapping = mappings[i];
                    return true;
                }
            }
            mapping = default;
            return false;
        }

        private CinemachineCamera GetCurrentActiveCamera(out int priority)
        {
            CinemachineCamera winner = null;
            int max = int.MinValue;
            foreach (var cam in FindObjectsOfType<CinemachineCamera>())
            {
                if (cam.Priority > max)
                {
                    max = cam.Priority;
                    winner = cam;
                }
            }
            priority = (winner != null) ? max : 0;
            return winner;
        }
    }
}
