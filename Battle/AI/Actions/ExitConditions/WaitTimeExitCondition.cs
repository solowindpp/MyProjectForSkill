using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions.ExitConditions
{
    [Name("等待时间")]
    [System.Serializable]
    public class WaitTimeExitCondition : ExitConditionTask
    {
        [Name("等待时间")]
        public BBParameter<float> _waitTime = 1.0f;

        private ActionTask _actionTask;
        private float _startTime;
        private bool _isInitialized;

        public override void Initialize(ActionTask actionTask)
        {
            _actionTask = actionTask;
            _startTime = _actionTask.ownerSystemElapsedTime;
            _isInitialized = true;
        }

        public override bool ShouldExit()
        {
            if (!_isInitialized || _actionTask == null)
                return false;

            return _actionTask.ownerSystemElapsedTime - _startTime >= _waitTime.GetValue();
        }

        public override void Reset()
        {
            _isInitialized = false;
            _startTime = 0f;
        }
    }
}
