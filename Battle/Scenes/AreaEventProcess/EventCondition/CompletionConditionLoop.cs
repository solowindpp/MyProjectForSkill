using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;
using IEventData = NXII.MapEditor.IEventData;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionSelfLoopByCount : IEventCondition
    {
        private bool _isComplete = false;
        private SelfLoopByCountEventData _eventData;
        private int _loopCount = 0;

        public EventConditionSelfLoopByCount(IEventData eventData)
        {
            this._eventData = eventData as SelfLoopByCountEventData;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public void Reset()
        {
            this._isComplete = false;
            this._loopCount = 0;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.SelfLoopByCount;
        }

        public bool IsComplete()
        {
            return _isComplete;
        }

        public bool CheckComplete()
        {
            if (_isComplete)
            {
                return true;
            }

            this._loopCount++;
            this._isComplete = this._loopCount >= this._eventData.Count;
            return this._isComplete;
        }
    }
}
