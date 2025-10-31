using NodeCanvas.BehaviourTrees;
using System.Collections;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("超级冷却")]
    [Category("QUnity")]
    [ParadoxNotion.Design.Icon("Clock")]
    public class SuperCooldown : BTDecorator
    {
        [Name("冷却时间")] public BBParameter<float> CoolDownTime = 5f;
        [Name("是否需要子节点成功")] public BBParameter<bool> IsNeedChildSuccess = true;

        private float _currentCooldownTime;
        private bool _isCooling = false;
        private Coroutine _coroutine = null;
        private bool _childActive = false;

        public override void OnGraphStarted()
        {
            _currentCooldownTime = 0;
            _isCooling = false;
            _childActive = false;
        }

        public override void OnGraphStoped()
        {
            _currentCooldownTime = 0;
            _isCooling = false;
            _childActive = false;
        }

        protected override Status OnExecute(Component agent, IBlackboard blackboard)
        {
            if (decoratedConnection == null)
            {
                return Status.Optional;
            }

            if (_isCooling && _currentCooldownTime > 0)
            {
                return Status.Failure;
            }

            var childStatus = decoratedConnection.Execute(agent, blackboard);

            if (childStatus == Status.Failure || childStatus == Status.Error)
            {
                _childActive = false;
                return childStatus;
            }

            _childActive = true;
            if (childStatus == Status.Running)
            {
                return Status.Running;
            }

            if (IsNeedChildSuccess.value && childStatus == Status.Success)
            {
                StartCooldown();
            }
            else if (!IsNeedChildSuccess.value) StartCooldown();

            return childStatus;
        }

        protected override void OnReset()
        {
            if (_childActive && !_isCooling)
            {
                StartCooldown();
            }
            _childActive = false;
        }

        private void StartCooldown()
        {
            if (!_isCooling)
            {
                _isCooling = true;
                _coroutine = StartCoroutine(Internal_Cooldown());
            }
        }

        private IEnumerator Internal_Cooldown()
        {
            _currentCooldownTime = CoolDownTime.value;

            while (_currentCooldownTime > 0)
            {
                yield return null;
                _currentCooldownTime -= Time.deltaTime;
            }

            Reset();
        }

        public override void OnDestroy()
        {
            base.OnDestroy();

            if (_coroutine != null) StopCoroutine(_coroutine);
            Reset();
        }

        private void Reset()
        {
            _isCooling = false;
            _currentCooldownTime = 0;
            _coroutine = null;
            _childActive = false;
        }

        ///----------------------------------------------------------------------------------------------
        ///---------------------------------------UNITY EDITOR-------------------------------------------
#if UNITY_EDITOR

        protected override void OnNodeGUI()
        {
            // 固定空间，避免节点尺寸变化
            GUILayout.Space(25);
            var pRect = new Rect(5, GUILayoutUtility.GetLastRect().y, rect.width, 20);

            if (_isCooling && CoolDownTime.value > 0)
            {
                var progress = _currentCooldownTime / CoolDownTime.value;
                UnityEditor.EditorGUI.ProgressBar(pRect, progress,
                    string.Format("Cooling: {0:F1}s", _currentCooldownTime));
            }
            else
            {
                UnityEditor.EditorGUI.ProgressBar(pRect, 0, "Ready");
            }

            // 使用固定高度的区域来显示状态，防止节点尺寸变化
            var statusRect = new Rect(5, pRect.y + 25, rect.width - 10, 20);
            var statusText = _isCooling
                ? "<color=#ff4444>Cooling (Will Return Failure)</color>"
                : "<color=#44ff44>Ready</color>";
            UnityEngine.GUI.Label(statusRect, statusText, UnityEngine.GUI.skin.GetStyle("Label"));
        }

#endif
        ///---------------------------------------UNITY EDITOR-------------------------------------------
    }
}
