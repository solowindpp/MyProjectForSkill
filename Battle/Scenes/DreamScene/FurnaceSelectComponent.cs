using Mirror;
using NXII.Battle.ECS.Components;
using NXII.UI.SelectFurnace;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;
using QkFramework.Systems.UI;
using Scellecs.Morpeh;
using System;
using NXII.Battle.ECS;
using QkFramework.Systems.Api.Input;
using QkFramework.Systems.Input;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using QkFramework.Systems.Api.Audio;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;
// ... (其他 using 语句)
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using System.Collections; // 确保这个也在

namespace NXII.Battle
{
    /// <summary>
    /// 控制 熔炉选择功能的组件
    /// </summary>
    public class FurnaceSelectComponent : NetworkBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerClickHandler
    {
        public GameObject Point;
        public TMP_Text TxtNicname;
        public GameObject Cinemachine;
        public Vector3 Extent;

        [Header("音效设置")] // 这个 [Header] 属性会让变量在Inspector里有个标题，更整洁
        [SerializeField]
        public string clickSfx;

        [SerializeField] public float clickVolume = 1f;

        // ... (你已有的变量)

        [Header("景深动画设置")]
        //[SerializeField]
        private Volume postProcessVolume; // 拖入你场景中包含DoF的Volume组件

        [SerializeField] private float focusDuration = 0.5f; // 景深变化的时长

        [Header("目标景深值 (选中时)")]
        [SerializeField]
        private float targetNearStart = 0f;

        [SerializeField] private float targetNearEnd = 3f;
        [SerializeField] private float targetFarStart = 5f;
        [SerializeField] private float targetFarEnd = 6f;

        // 用于存储默认值
        private DepthOfField dofComponent;
        private float defaultNearStart;
        private float defaultNearEnd;
        private float defaultFarStart;
        private float defaultFarEnd;

        private Coroutine dofAnimationCoroutine; // 用于管理动画协程

        // ... (你已有的其他变量，比如 _helper, _inputSystem)

        /// <summary>
        /// 安全地启动景深动画协程
        /// </summary>
        private void StartDofAnimation(float nearStart, float nearEnd, float farStart, float farEnd)
        {
            // 如果上一个动画还在跑，先停掉
            if (dofAnimationCoroutine != null)
            {
                StopCoroutine(dofAnimationCoroutine);
            }

            if (dofComponent != null)
            {
                dofAnimationCoroutine = StartCoroutine(AnimateDof(nearStart, nearEnd, farStart, farEnd));
            }
        }

        /// <summary>
        /// 线性插值景深参数的协程
        /// </summary>
        private IEnumerator AnimateDof(float targetNearStart, float targetNearEnd, float targetFarStart,
            float targetFarEnd)
        {
            float elapsedTime = 0f;

            // 获取当前的参数值作为动画起始点
            float startNearStart = dofComponent.nearFocusStart.value;
            float startNearEnd = dofComponent.nearFocusEnd.value;
            float startFarStart = dofComponent.farFocusStart.value;
            float startFarEnd = dofComponent.farFocusEnd.value;

            while (elapsedTime < focusDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = Mathf.Clamp01(elapsedTime / focusDuration); // 计算插值比例 (0 到 1)

                // 线性插值每个参数
                dofComponent.nearFocusStart.value = Mathf.Lerp(startNearStart, targetNearStart, t);
                dofComponent.nearFocusEnd.value = Mathf.Lerp(startNearEnd, targetNearEnd, t);
                dofComponent.farFocusStart.value = Mathf.Lerp(startFarStart, targetFarStart, t);
                dofComponent.farFocusEnd.value = Mathf.Lerp(startFarEnd, targetFarEnd, t);

                yield return null; // 等待下一帧
            }

            // 循环结束后，确保设置的是最终目标值
            dofComponent.nearFocusStart.value = targetNearStart;
            dofComponent.nearFocusEnd.value = targetNearEnd;
            dofComponent.farFocusStart.value = targetFarStart;
            dofComponent.farFocusEnd.value = targetFarEnd;

            dofAnimationCoroutine = null; // 动画完成
        }

        /// <summary>
        /// 熔炉配置表 Id
        /// </summary>
        [SyncVar] public int Cid;

        /// <summary>
        /// 选择的玩家昵称
        /// </summary>
        [SyncVar(hook = nameof(OnNicknameChanged))]
        public string Nickname;

        private bool _isShowDetails;
        private bool _startBlend;
        private bool _isFirstClick;
        private bool _isReset;
        private bool _banClick;
        private int _index;
        private FurnaceSelectHelper _helper;
        private IInputSystem _inputSystem;

        public FurnaceSelectHelper Helper => _helper;

        public void Init(int cid, int index, FurnaceSelectHelper helper)
        {
            Cid = cid;
            _index = index;
            _helper = helper;
            Extent = GetComponent<BoxCollider>().size;
            _inputSystem = QUnity.That.Get<IInputSystem>();
        }

        public override void OnStartClient()
        {
            base.OnStartClient();

            var cameraRoot = GameObject.Find("Cinemachine");
            var id = Cid - 1;
            if (cameraRoot && cameraRoot.transform.childCount > id && id >= 0)
            {
                Cinemachine = cameraRoot.transform.GetChild(id).gameObject;
            }

            // 1. 在运行时通过名字查找场景中的 Volume
            //    我们使用你截图中提供的名字 "Sky and Fog Global Volume"
            GameObject volumeObject = GameObject.Find("Sky and Fog Global Volume");

            if (volumeObject != null)
            {
                // 2. 获取它身上的 Volume 组件
                postProcessVolume = volumeObject.GetComponent<Volume>();
            }

            // 3. 检查是否成功，并获取景深设置
            if (postProcessVolume != null && postProcessVolume.profile.TryGet(out dofComponent))
            {
                // 保存默认值
                defaultNearStart = dofComponent.nearFocusStart.value;
                defaultNearEnd = dofComponent.nearFocusEnd.value;
                defaultFarStart = dofComponent.farFocusStart.value;
                defaultFarEnd = dofComponent.farFocusEnd.value;
            }
            else
            {
                // 如果找不到，在控制台给个清晰的提示
                Debug.LogWarning($"[FurnaceSelectComponent] 在场景中找不到名为 'Sky and Fog Global Volume' 的物体, " +
                                 $"或者它身上没有 Volume 组件, 或者 VolumeProfile 中缺少 DepthOfField！");
            }
            // --- 修改结束 ---
        }

        private void OnDisable()
        {
            QUnity.Dispatcher.Unsubscribe<SelectFurnaceEventDefine.ExitSelectEvent>(this.ExitFurnaceSelect);
            _helper.IsAlreadyClick = false;
        }

        private void Update()
        {
            if (_startBlend)
            {
                CheckBlend();
            }
        }

        private void OnNicknameChanged(string oldNickname, string newNickname)
        {
            this.TxtNicname.text = newNickname;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_helper.IsAlreadyClick || _banClick || _inputSystem.DeviceType != InputDeviceType.Keyboard) return;

            var roomPlayer = BattleGlobal.Instance.MyRoomPlayer;
            if (roomPlayer == default) return;

            if ((!roomPlayer.IsAlive() ||
                 !ECSHelper.Instance.FurnaceStash.Has(roomPlayer)) && CheckSinglePlayer()) return;

            _helper.PreviewFurnace = true;

            var furnaceComponent = ECSHelper.Instance.FurnaceStash.Get(roomPlayer);
            if (furnaceComponent.furnaceID > 0) return;

            _helper.SelectIndex(_index);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _helper.PreviewFurnace = false;

            if (_helper.IsAlreadyClick || _banClick || _inputSystem.DeviceType != InputDeviceType.Keyboard) return;
            if ((!BattleGlobal.Instance.MyRoomPlayer.IsAlive() ||
                 !BattleGlobal.Instance.MyRoomPlayer.Has<FurnaceComponent>()) && CheckSinglePlayer()) return;

            var furnaceComponent = BattleGlobal.Instance.MyRoomPlayer.GetComponent<FurnaceComponent>();
            if (furnaceComponent.furnaceID > 0) return;
            if (_helper.CurSelectIndex == _index)
                QUnity.Dispatcher.Publish(this,
                    new SelectFurnaceEventDefine.ReceiveSelectFurnaceIDEvent() { FurnaceID = -1 });

            Exit();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_helper.IsAlreadyClick || _banClick || _inputSystem.DeviceType != InputDeviceType.Keyboard) return;
            if ((!BattleGlobal.Instance.MyRoomPlayer.IsAlive() ||
                 !BattleGlobal.Instance.MyRoomPlayer.Has<FurnaceComponent>()) && CheckSinglePlayer()) return;
            if (eventData.button != PointerEventData.InputButton.Left || !_helper.PreviewFurnace) return;

            var furnaceComponent = BattleGlobal.Instance.MyRoomPlayer.GetComponent<FurnaceComponent>();
            if (furnaceComponent.furnaceID > 0) return;

            Click();
        }

        public void Enter()
        {
            QUnity.Dispatcher.Subscribe<SelectFurnaceEventDefine.ExitSelectEvent>(this.ExitFurnaceSelect);
            QUnity.Dispatcher.Publish(this, new SelectFurnaceEventDefine.ReceiveSelectFurnaceIDEvent()
            {
                FurnaceID = Cid,
                Center = transform.position + Vector3.up * (Extent.y + 0.5f),
            });
            Point.SetActive(true);
        }

        public void Exit()
        {
            QUnity.Dispatcher.Unsubscribe<SelectFurnaceEventDefine.ExitSelectEvent>(this.ExitFurnaceSelect);
            Point.SetActive(false);
            Cinemachine.SetActive(false);
        }

        public void Click()
        {
            // 在这里加入播放音效的代码！
            if (!string.IsNullOrEmpty(clickSfx)) // 加个判断，防止没设置音效时报错
            {
                QUnity.That.Get<IAudioSystem>().Play(clickSfx, AudioType.SFX, clickVolume, false);
            }

            if (!ECSHelper.Instance.CurSelectFurnaceStash.Has(BattleGlobal.Instance.MyRoomPlayer)) return;

            // --- 新增代码：启动“聚焦”动画 ---
            StartDofAnimation(targetNearStart, targetNearEnd, targetFarStart, targetFarEnd);
            // --- 新增代码结束 ---

            ref var curSelectFurnaceComponent =
                ref ECSHelper.Instance.CurSelectFurnaceStash.Get(BattleGlobal.Instance.MyRoomPlayer);
            QUnity.That.Get<IUISystem>().Close<SelectFurnaceHudView>();
            curSelectFurnaceComponent.CurFurnaceSelectComponent = this;
            Cinemachine.SetActive(true);
            _isFirstClick = true;
            _startBlend = true;
            _isShowDetails = true;
            _helper.SetSelectStatus(true);
        }

        public void Cancel()
        {
        }

        /// <summary>
        /// 处理退出熔炉选择的操作
        /// </summary>
        /// <param name="sender">事件发送者</param>
        /// <param name="e">事件参数</param>
        private void ExitFurnaceSelect(object sender, EventArgs e)
        {
            // --- 新增代码：启动“还原”动画 ---
            StartDofAnimation(defaultNearStart, defaultNearEnd, defaultFarStart, defaultFarEnd);
            // --- 新增代码结束 ---

            Cinemachine.SetActive(false);
            Point.SetActive(false);
            _isFirstClick = true;
            _startBlend = true;
            _isShowDetails = false;
            _helper.SetSelectStatus(false);
        }

        private void CheckBlend()
        {
            var brain = Camera.main.GetComponent<CinemachineBrain>();

            if (_isFirstClick)
            {
                _isFirstClick = false;
                return;
            }

            if (!brain.IsBlending)
            {
                var player = BattleGlobal.Instance.MyRoomPlayer;
                var furnaceComponent = player.GetComponent<FurnaceComponent>();
                _startBlend = false;

                if (_isShowDetails)
                {
                    /*// ElongTest
                    QUnity.That.Get<IUISystem>().Open<SoulEquipHudView>(
                        new SoulEquipHudData() {
                            Info = new SoulEquipInfo()
                            {
                                ConfigID = 4,
                                EquipTypeID = (int)SoulEquipMainAttrType.None,
                                RandAttributes = new List<int>()
                                {
                                    100008,
                                    100009,
                                    100010,
                                    100011,
                                    100012
                                }
                            }
                        }
                        );
                    return;*/

                    QUnity.That.Get<IUISystem>().Open<FurnaceDetailUIView>(null, new UICallbackHandler()
                    {
                        OnAfterShow = (v, d) =>
                        {
                            QUnity.Dispatcher.Publish(this, new SelectFurnaceEventDefine.EnterFurnaceDetailUIEvent()
                            {
                                BeSelected = !string.IsNullOrEmpty(Nickname) || furnaceComponent.furnaceID > 0,
                                SelectedFurnaceID = furnaceComponent.furnaceID,
                                CurFurnaceID = Cid
                            });
                        }
                    });
                }
                else if (_isReset)
                {
                    _isReset = false;
                }
                else
                {
                    if (furnaceComponent.furnaceID <= 0)
                    {
                        QUnity.That.Get<IUISystem>().Open<SelectFurnaceHudView>(null, new UICallbackHandler()
                        {
                            OnAfterShow = (v, d) =>
                            {
                                var curSelectFurnaceComponent = _helper.GetCurrentFurnaceSelectComponent();
                                QUnity.Dispatcher.Publish(this,
                                    new SelectFurnaceEventDefine.ReceiveSelectFurnaceIDEvent()
                                    {
                                        FurnaceID = _helper.PreviewFurnace ? curSelectFurnaceComponent.Cid : -1,
                                        Center = curSelectFurnaceComponent.transform.position +
                                                 Vector3.up * curSelectFurnaceComponent.Extent.y * 1.2f,
                                    });
                                curSelectFurnaceComponent.Point.SetActive(_helper.PreviewFurnace);
                            }
                        });

                        return;
                    }

                    QUnity.Dispatcher.Publish(this, new SelectFurnaceEventDefine.PlayerReadyEvent());
                }
            }
        }

        private bool CheckSinglePlayer()
        {
            return QUnity.GlobalSetting.GetValue<GameNetMode>(GlobalValueDefine.GameNetMode) == GameNetMode.Local;
        }

        public void PlayMovie()
        {
            _banClick = true;
            _isReset = true;
            _isFirstClick = true;
            Point.SetActive(false);
            Cinemachine.SetActive(false);
            QUnity.That.Get<IUISystem>().Close<FurnaceDetailUIView>();
        }
    }
}
