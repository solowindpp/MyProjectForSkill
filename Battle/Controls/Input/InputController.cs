using System;
using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.InputActions;
using NXII.Settings;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Input;
using QkFramework.Systems.Input;
using QkFramework.Utils;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using NXII.Helpers;
using System.Collections;

namespace NXII.Battle.Controls
{
    /// <summary>
    /// 角色输入控制器
    /// </summary>
    public class InputController : DisposableObject
    {
        [Inject] public InputSetting @InputSetting { get; set; }
        [Inject] public IInputSystem InputSystem { get; set; }

        private Entity _player;

        /// <summary>
        /// 输入缓存
        /// </summary>
        private IInputAction _inputBuffer { get; set; }

        private PlayerInputData _inputData;

        public Vector2 Axis { get; private set; }
        public Vector2 MouseDir { get; private set; }

        public Vector3 CameraForward { get; private set; }

        private readonly float holdCheckInterval = 0.15f; // 按住时的检测间隔
        private readonly float minAttackInterval = 0.08f; // 最小攻击间隔，防止快速点击触发额外攻击
        private float lastAttackTime = 0f; // 上次攻击时间

        private bool _isHoldingAttack;
        private Coroutine _holdAttackCoroutine;

        // 延迟启动模式相关字段
        private Coroutine _clickDelayCoroutine;
        private readonly float CLICK_DELAY_TIME = 0.04f; // 40ms延迟窗口
        private bool _isClickPending = false; // 是否有待处理的点击

        private bool _isHoldingMove;
        private Coroutine _holdMoveCoroutine;

        // 瞬闪技能按住相关字段
        private bool _isHoldingDodge;
        private Coroutine _holdDodgeCoroutine;
        private readonly float dodgeHoldInterval = 0.1f; // 瞬闪按住时的触发间隔


        /// <summary>
        /// 普攻
        /// </summary>
        public bool AtkEnable { get; set; } = true;

        /// <summary>
        /// 特技
        /// </summary>
        public bool SpecialEnable { get; set; } = true;

        /// <summary>
        /// 大招
        /// </summary>
        public bool BigEnable { get; set; } = true;

        /// <summary>
        /// 移动
        /// </summary>
        public bool MoveEnable { get; set; } = true;

        /// <summary>
        /// 瞬闪
        /// </summary>
        public bool DodgeEnable { get; set; } = true;

        /// <summary>
        /// 喝血瓶
        /// </summary>
        public bool HealthVialEnable { get; set; } = true;


        /// <summary>
        /// 设置输入缓存
        /// </summary>
        /// <param name="action"></param>
        public void SetInputBuff(IInputAction action)
        {
            this._inputBuffer = action;
        }

        /// <summary>
        /// 是否有输入缓存
        /// </summary>
        /// <returns></returns>
        public bool HasInputBuff()
        {
            return this._inputBuffer != null;
        }

        /// <summary>
        /// 执行输入缓存
        /// </summary>
        public void ExcuteInputBuff()
        {
            var action = _inputBuffer;
            _inputBuffer = null;
            action?.Excute(this._player, true);
        }

        // /// <summary>
        // /// 输入数据
        // /// </summary>
        // public PlayerInputData InputData => this._inputData;

        public InputController(Entity player)
        {
            this._player = player;
            this._inputData = new PlayerInputData();
            QUnity.That.Inject(this);
            this.RegisterInputs();
        }


        /// <summary>
        /// 仅服务器调用，刷新输入数据
        /// </summary>
        /// <param name="data"></param>
        [Server]
        public void RefreshInputData(PlayerInputData data)
        {
            //this._inputData = data;
            this.Axis = data.Axis;
            this.MouseDir = data.MouseDir;
            this.CameraForward = data.CameraForward;
        }

        /// <summary>
        /// 取消输入
        /// </summary>
        public void CancelInput()
        {

            _isHoldingAttack = false;
            _isClickPending = false;
            _isHoldingDodge = false;

            // 停止延迟协程（如果存在）
            if (this._clickDelayCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._clickDelayCoroutine);
                this._clickDelayCoroutine = null;
            }

            // 停止长按攻击协程（如果存在）
            if (this._holdAttackCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._holdAttackCoroutine);
                this._holdAttackCoroutine = null;
            }
            if (this._holdDodgeCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._holdDodgeCoroutine);
                this._holdDodgeCoroutine = null;
            }

        }

        /// <summary>
        /// 注册输入监听
        /// </summary>
        /// <param name="player"></param>
        private void RegisterInputs()
        {
            InputSetting.InputActions.Player.NormalAttack.performed += this.OnNormalAttackPerformed;
            InputSetting.InputActions.Player.NormalAttack.canceled += this.OnNormalAttackCanceled;

            InputSetting.InputActions.Player.SpecialAttack.performed += this.OnSpecialAttackPerformed;
            InputSetting.InputActions.Player.SpecialAttack.canceled += this.OnSpecialAttackCanceled;

            InputSetting.InputActions.Player.InstantDodge.performed += this.OnInstantDodgePerformed;
            InputSetting.InputActions.Player.InstantDodge.canceled += this.OnInstantDodgeCanceled;

            InputSetting.InputActions.Player.BigAttack.performed += this.OnBigAttackPerformed;
            InputSetting.InputActions.Player.BigAttack.canceled += this.OnBigAttackCanceled;

            InputSetting.InputActions.Player.Move.performed += this.OnMovementPerformed;
            InputSetting.InputActions.Player.Move.canceled += this.OnMovementCanceled;

            InputSetting.InputActions.Player.HealthVial.performed += this.OnHealthVialPerformed;
            InputSetting.InputActions.Player.HealthVial.canceled += this.OnHealthVialCanceled;
        }

        private void UnregisterInputs()
        {
            InputSetting.InputActions.Player.NormalAttack.performed -= this.OnNormalAttackPerformed;
            InputSetting.InputActions.Player.NormalAttack.canceled -= this.OnNormalAttackCanceled;

            InputSetting.InputActions.Player.SpecialAttack.performed -= this.OnSpecialAttackPerformed;
            InputSetting.InputActions.Player.SpecialAttack.canceled -= this.OnSpecialAttackCanceled;

            InputSetting.InputActions.Player.InstantDodge.performed -= this.OnInstantDodgePerformed;
            InputSetting.InputActions.Player.InstantDodge.canceled -= this.OnInstantDodgeCanceled;

            InputSetting.InputActions.Player.BigAttack.performed -= this.OnBigAttackPerformed;
            InputSetting.InputActions.Player.BigAttack.canceled -= this.OnBigAttackCanceled;

            InputSetting.InputActions.Player.Move.performed -= this.OnMovementPerformed;
            InputSetting.InputActions.Player.Move.canceled -= this.OnMovementCanceled;

            InputSetting.InputActions.Player.HealthVial.performed -= this.OnHealthVialPerformed;
            InputSetting.InputActions.Player.HealthVial.canceled -= this.OnHealthVialCanceled;
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                UnregisterInputs();

                if (this._holdMoveCoroutine != null)
                {
                    QUnity.Mono.StopCoroutine(this._holdMoveCoroutine);
                    this._holdMoveCoroutine = null;
                }

                if (this._holdDodgeCoroutine != null)
                {
                    QUnity.Mono.StopCoroutine(this._holdDodgeCoroutine);
                    this._holdDodgeCoroutine = null;
                }

                _isHoldingMove = false;
                _isHoldingDodge = false;
            }

            base.Dispose(disposing);
        }

        #region Inputs

        private void UpdateCameraForward(ref PlayerInputData inputData)
        {
            //更新Camera Forward
            if (ECSHelper.Instance.CameraStash.Has(this._player))
            {
                var cameraComp = ECSHelper.Instance.CameraStash.Get(this._player);
                if (this.InputSystem.DeviceType == InputDeviceType.Keyboard && cameraComp.cc.MainCamera != null)
                {
                    var mousePos = Input.mousePosition;
                    var selfPos = ECSHelper.Instance.PositionStash.Get(this._player).position;
                    var screenSelfPos = cameraComp.cc.MainCamera.WorldToScreenPoint(selfPos);
                    inputData.MouseDir = (mousePos - screenSelfPos).normalized;
                }

                inputData.CameraForward = cameraComp.cc?.CameraTransform?.forward ?? Vector3.zero;
            }

            var axis = InputSetting.InputActions.Player.Move.ReadValue<Vector2>();
            inputData.Axis = axis;
        }

        private void SendPlayerInput(PlayerInputData data)
        {
            if (this._player.IsAlive())
            {
                if (ECSHelper.Instance.ViewStash.Has(this._player))
                {
                    var viewComp = ECSHelper.Instance.ViewStash.Get(this._player);
                    (viewComp.View as Player)!.PlayerInputRequest(data);
                }
                else
                {
                    QUnity.Logger.LogError($" InputController SendPlayerInput Error: Player ViewComponent is missing");
                }
            }
        }

        // private IEnumerator CheckUIAndPerformAttack(Action handler)
        // {
        //     // 等待当前帧结束，确保UI状态已更新
        //     yield return new WaitForEndOfFrame();
        //
        //     // 现在检查会得到正确的当前帧UI状态
        //     if (!EventSystem.current.IsPointerOverGameObject())
        //     {
        //         handler();
        //     }
        // }

        private void OnNormalAttackPerformed(InputAction.CallbackContext ctx)
        {
            if (!this.AtkEnable) return;
            // 检查攻击间隔，防止快速点击触发额外攻击 - 必须在所有操作之前检查
            float currentTime = Time.time;
            if (currentTime - lastAttackTime < minAttackInterval)
            {
                return; // 完全阻止无效点击，不执行任何后续操作
            }

            // 延迟启动模式：移除立即攻击，改为延迟启动机制
            _isHoldingAttack = true;
            _isClickPending = true;

            // 停止之前的延迟协程（如果存在）
            if (this._clickDelayCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._clickDelayCoroutine);
            }

            // 启动延迟协程，统一处理所有攻击
            this._clickDelayCoroutine = QUnity.Mono.StartCoroutine(this.ClickDelayRoutine());
        }

        private void OnNormalAttackCanceled(InputAction.CallbackContext ctx)
        {
            if (!this.AtkEnable) return;
            _isHoldingAttack = false;
            _isClickPending = false;

            // 停止延迟协程（如果存在）
            if (this._clickDelayCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._clickDelayCoroutine);
                this._clickDelayCoroutine = null;
            }

            // 停止长按攻击协程（如果存在）
            if (this._holdAttackCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._holdAttackCoroutine);
                this._holdAttackCoroutine = null;
            }

            // 停止瞬闪相关状态和协程
            _isHoldingDodge = false;
            if (this._holdDodgeCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._holdDodgeCoroutine);
                this._holdDodgeCoroutine = null;
            }

            var inputData = new PlayerInputData();
            this.SendPlayerInput(inputData);
        }

        /// <summary>
        /// 延迟启动协程：统一处理所有攻击逻辑
        /// </summary>
        private IEnumerator ClickDelayRoutine()
        {
            // 等待延迟窗口
            yield return new WaitForSeconds(CLICK_DELAY_TIME);

            // 检查是否仍然有待处理的点击且仍在按住
            if (_isClickPending && _isHoldingAttack)
            {
                // 执行首次攻击
                HandleClickAttack();

                // 启动长按攻击协程
                if (this._holdAttackCoroutine != null)
                {
                    QUnity.Mono.StopCoroutine(this._holdAttackCoroutine);
                }

                this._holdAttackCoroutine = QUnity.Mono.StartCoroutine(this.HoldAttackRoutine());
            }

            // 清理状态
            _isClickPending = false;
            this._clickDelayCoroutine = null;
        }

        /// <summary>
        /// 按住攻击的协程：优化版本，专门处理长按连续攻击
        /// </summary>
        private IEnumerator HoldAttackRoutine()
        {
            // 延迟启动模式：首次攻击已由ClickDelayRoutine处理，这里只处理后续连续攻击
            // 等待长按检测间隔后开始连续攻击
            yield return new WaitForSeconds(holdCheckInterval);

            while (_isHoldingAttack)
            {
                // 双重检查：确保协程仍然有效且用户仍在按住
                if (this._holdAttackCoroutine == null || !_isHoldingAttack) break;

                HandleAttackInput();
                yield return new WaitForSeconds(this.holdCheckInterval);
            }

            // 清理协程引用
            this._holdAttackCoroutine = null;
        }


        private void HandleAttackInput()
        {
            // 双重时间检查：防止协程触发过于频繁的攻击
            float currentTime = Time.time;
            if (currentTime - lastAttackTime < minAttackInterval)
            {
                return; // 阻止过于频繁的攻击输入
            }

            var inputData = new PlayerInputData();
            inputData.NormalAttack = true;
            this.UpdateCameraForward(ref inputData);
            this.SendPlayerInput(inputData);

            // 更新上次攻击时间
            lastAttackTime = currentTime;
        }

        /// <summary>
        /// 处理点击攻击的专用方法：用于延迟启动模式的首次攻击
        /// </summary>
        private void HandleClickAttack()
        {
            // 时间检查：确保攻击间隔合规
            float currentTime = Time.time;
            if (currentTime - lastAttackTime < minAttackInterval)
            {
                return; // 阻止过于频繁的攻击输入
            }

            var inputData = new PlayerInputData();
            inputData.NormalAttack = true;
            this.UpdateCameraForward(ref inputData);
            this.SendPlayerInput(inputData);

            // 更新上次攻击时间
            lastAttackTime = currentTime;
        }


        private void OnSpecialAttackPerformed(InputAction.CallbackContext ctx)
        {
            if (!this.SpecialEnable) return;
            var inputData = new PlayerInputData();
            inputData.SpecialAttack = true;
            this.UpdateCameraForward(ref inputData);
            this.SendPlayerInput(inputData);
        }

        private void OnSpecialAttackCanceled(InputAction.CallbackContext ctx)
        {
            if (!this.SpecialEnable) return;

            // var inputData = new PlayerInputData();
            // inputData.SpecialAttack = false;
            // this.SendPlayerInput(inputData);
        }

        private void OnInstantDodgePerformed(InputAction.CallbackContext ctx)
        {
            if (!this.DodgeEnable) return;

            // 设置按住状态
            _isHoldingDodge = true;

            // 立即执行第一次瞬闪
            HandleDodgeInput();

            // 停止之前的协程（如果存在）
            if (this._holdDodgeCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._holdDodgeCoroutine);
                this._holdDodgeCoroutine = null;
            }

            // 启动按住瞬闪协程
            this._holdDodgeCoroutine = QUnity.Mono.StartCoroutine(this.HoldDodgeRoutine());
        }


        private void OnInstantDodgeCanceled(InputAction.CallbackContext ctx)
        {
            if (!this.DodgeEnable) return;

            // 停止按住状态
            _isHoldingDodge = false;

            // 停止按住瞬闪协程（如果存在）
            if (this._holdDodgeCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._holdDodgeCoroutine);
                this._holdDodgeCoroutine = null;
            }
        }

        private void OnBigAttackPerformed(InputAction.CallbackContext ctx)
        {
            if (!this.BigEnable) return;
            var inputData = new PlayerInputData();
            inputData.BigAttack = true;
            this.SendPlayerInput(inputData);
        }

        private void OnBigAttackCanceled(InputAction.CallbackContext ctx)
        {
            if (!this.BigEnable) return;
        }

        private void OnMovementPerformed(InputAction.CallbackContext ctx)
        {
            if (!this.MoveEnable) return;
            this._isHoldingMove = true;
            this.HandMoveInput(true);
            if (this._holdMoveCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._holdMoveCoroutine);
                this._holdMoveCoroutine = null;
            }

            this._holdMoveCoroutine = QUnity.Mono.StartCoroutine(this.HoldMoveRoutine());
        }

        private void OnMovementCanceled(InputAction.CallbackContext ctx)
        {
            if (!this.MoveEnable) return;
            this._isHoldingMove = false;
            if (this._holdMoveCoroutine != null)
            {
                QUnity.Mono.StopCoroutine(this._holdMoveCoroutine);
                this._holdMoveCoroutine = null;
            }

            this.HandMoveInput(false);
        }

        /// <summary>
        /// 按住攻击的协程
        /// </summary>
        private IEnumerator HoldMoveRoutine()
        {
            // 等待第一次攻击开始
            yield return new WaitForSeconds(holdCheckInterval);

            while (_isHoldingMove && this.MoveEnable)
            {
                if (this._holdMoveCoroutine == null) break;
                HandMoveInput(true);
                yield return new WaitForSeconds(this.holdCheckInterval);
            }
        }

        /// <summary>
        /// 按住瞬闪的协程
        /// </summary>
        private IEnumerator HoldDodgeRoutine()
        {
            // 等待第一次瞬闪开始
            yield return new WaitForSeconds(dodgeHoldInterval);

            while (_isHoldingDodge)
            {
                if (this._holdDodgeCoroutine == null) break;
                HandleDodgeInput();
                yield return new WaitForSeconds(this.dodgeHoldInterval);
            }

            // 清理协程引用
            this._holdDodgeCoroutine = null;
        }

        /// <summary>
        /// 处理瞬闪输入
        /// </summary>
        private void HandleDodgeInput()
        {
            var inputData = new PlayerInputData();
            inputData.InstantDodge = true;
            this.UpdateCameraForward(ref inputData);
            this.SendPlayerInput(inputData);
        }

        private void HandMoveInput(bool isMove)
        {
            var inputData = new PlayerInputData();
            inputData.Move = isMove;
            this.UpdateCameraForward(ref inputData);
            this.SendPlayerInput(inputData);
        }

        private void OnHealthVialPerformed(InputAction.CallbackContext ctx)
        {
            if (!this.HealthVialEnable) return;
            if (BattleHelper.Instance.CanHealthVial(this._player))
            {
                var inputData = new PlayerInputData();
                inputData.HealthVial = true;
                this.SendPlayerInput(inputData);
            }
        }

        private void OnHealthVialCanceled(InputAction.CallbackContext ctx)
        {
            if (!this.HealthVialEnable) return;
        }


        #endregion
    }
}
