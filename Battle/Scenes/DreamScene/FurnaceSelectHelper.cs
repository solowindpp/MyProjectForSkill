using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NXII.Battle.ECS;
using NXII.Cmds;
using NXII.Helpers;
using NXII.Settings;
using NXII.UI.MessageBox;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Api.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NXII.Battle
{
    public class FurnaceSelectHelper
    {
        public bool IsAlreadyClick =  false;
        public int CurSelectIndex = -1;
        public Dictionary<int, FurnaceSelectComponent> Furnaces { get; private set; } = new();

        private InputAction _leftAction;
        private InputAction _rightAction;
        private InputAction _confirmAction;
        private InputAction _leftJoyStick;
        private bool _isAction;
        private int _actionValue;
        private Coroutine _enumerator;

        private const float PERSIST_ACTION_WAIT_TIME = 0.3f;

        public bool PreviewFurnace { get; set; }

        public void Init()
        {
            var inputSetting = QUnity.That.Get<InputSetting>();
            inputSetting.InputActions.SelectFurnace.Enable();
            this._leftAction = inputSetting.InputActions.SelectFurnace.Left;
            this._rightAction = inputSetting.InputActions.SelectFurnace.Right;
            this._confirmAction = inputSetting.InputActions.SelectFurnace.Confirm;
            this._leftJoyStick = inputSetting.InputActions.SelectFurnace.JoyStick;

            BindInputAction();
        }

        private void BindInputAction()
        {
            if (_leftAction != null)
            {
                _leftAction.started += OnLeftStarted;
                _leftAction.canceled += StopAction;
            }
            if (_rightAction != null)
            {
                _rightAction.started += OnRightStarted;
                _rightAction.canceled += StopAction;
            }
            if (_leftJoyStick != null)
            {
                _leftJoyStick.performed += LeftJoyStick;
                _leftJoyStick.canceled += StopAction;
            }
            if (_confirmAction != null) _confirmAction.performed += OnConfirm;
        }

        public void UnBindInputAction()
        {
            if (_leftAction != null)
            {
                _leftAction.started -= OnLeftStarted;
                _leftAction.canceled -= StopAction;
            }
            if (_rightAction != null)
            {
                _rightAction.started -= OnRightStarted;
                _rightAction.canceled -= StopAction;
            }
            if (_leftJoyStick != null)
            {
                _leftJoyStick.performed -= LeftJoyStick;
                _leftJoyStick.canceled -= StopAction;
            }
            if (_confirmAction != null) _confirmAction.performed -= OnConfirm;
        }

        private void OnLeftStarted(InputAction.CallbackContext ctx)
        {
            StopAction(ctx);

            if (!IsAlreadyClick)
            {
                _actionValue = -1;
                _enumerator = QUnity.Mono.StartCoroutine(StartAction());
                _isAction = true;
            }
        }

        private void OnRightStarted(InputAction.CallbackContext ctx)
        {
            StopAction(ctx);

            if (!IsAlreadyClick)
            {
                _actionValue = 1;
                _enumerator = QUnity.Mono.StartCoroutine(StartAction());
                _isAction = true;
            }
        }

        private void OnConfirm(InputAction.CallbackContext ctx)
        {
            if (CurSelectIndex < 0 || CurSelectIndex >= Furnaces.Count || IsAlreadyClick) return;
            var item = Furnaces.ElementAtOrDefault(CurSelectIndex);
            item.Value?.Click();
        }

        private void LeftJoyStick(InputAction.CallbackContext context)
        {
            var stick = context.ReadValue<Vector2>();
            var moveDirection = JoystickHelper.Instance.GetMoveDirection(stick);
            switch (moveDirection)
            {
                case MoveDirection.Left:
                    this.OnLeftStarted(context);
                    break;
                case MoveDirection.Right:
                    this.OnRightStarted(context);
                    break;
            }
        }

        public void SelectIndex(int index)
        {
            if (index < 0 || index >= Furnaces.Count || Furnaces.Count == 0) return;

            for (int i = 0; i < Furnaces.Count; i++)
            {
                var kvp = Furnaces.ElementAtOrDefault(i);
                if (i == index) kvp.Value.Enter();
                else kvp.Value.Exit();
            }

            CurSelectIndex = index;
            _isAction = true;

            // var go = startupButtonItems[index].Btn != null ? startupButtonItems[index].Btn.gameObject : null;
            // if (go != null)
            // {
            //     EventSystem.current?.SetSelectedGameObject(go);
            // }
        }

        public int SelectIndex(int delta, bool wrap)
        {
            if (Furnaces.Count == 0) return -1;
            var count = Furnaces.Count;
            var next = CurSelectIndex < 0 ? 0 : CurSelectIndex + delta;
            if (wrap)
            {
                if (next >= count) next = 0;
                else if (next < 0) next = count - 1;
            }
            else
            {
                if (next < 0 || next > count - 1) return -1;
                next = Mathf.Clamp(next, 0, count - 1);
            }

            SelectIndex(next);

            if (ECSHelper.Instance.CurSelectFurnaceStash.Has(BattleGlobal.Instance.MyRoomPlayer))
            {
                ref var cur = ref ECSHelper.Instance.CurSelectFurnaceStash.Get(BattleGlobal.Instance.MyRoomPlayer);
                cur.CurFurnaceSelectComponent = Furnaces.ElementAtOrDefault(next).Value;
            }

            return next;
        }

        public bool IsFurnaceOccupied(int index)
        {
            if (index < 0 || index >= Furnaces.Count) return false;
            var item = Furnaces.ElementAtOrDefault(index).Value;
            return item != null && !string.IsNullOrEmpty(item.Nickname);
        }

        public void SetSelectStatus(bool enable)
        {
            var inputSetting = QUnity.That.Get<InputSetting>();

            IsAlreadyClick = enable;
            if (enable)
            {
                inputSetting.InputActions.SelectFurnace.Enable();
            }
            else
            {
                inputSetting.InputActions.SelectFurnace.Disable();
            }
        }

        private IEnumerator StartAction()
        {
            int next = CurSelectIndex + _actionValue;
            if (next >= Furnaces.Count) next = 0;
            else if (next < 0) next = Furnaces.Count - 1;
            SelectIndex(next);

            yield return new WaitForSeconds(PERSIST_ACTION_WAIT_TIME);

            if (_isAction)
            {
                _enumerator = QUnity.Mono.StartCoroutine(StartAction());
            }
        }

        private void StopAction(InputAction.CallbackContext ctx)
        {
            if (_enumerator != null) QUnity.Mono.StopCoroutine(_enumerator);
            _isAction = false;
            _actionValue = 0;
            _enumerator = null;
        }

        public FurnaceSelectComponent GetFurnaceSelectComponent(int key)
        {
            if (Furnaces == null || Furnaces.Count <= 0) return null;
            Furnaces.TryGetValue(key, out var component);
            return component;
        }

        public FurnaceSelectComponent GetCurrentFurnaceSelectComponent()
        {
            if (Furnaces == null || Furnaces.Count <= 0) return null;
            return Furnaces.ElementAtOrDefault(CurSelectIndex).Value;
        }
    }
}
