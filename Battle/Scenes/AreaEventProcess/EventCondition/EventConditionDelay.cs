using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;
using UnityEngine;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionDelay : IEventCondition
    {
        private bool _isComplete = false;
        private DelayEventData _eventData;

        private float _endTime = -1f;

        public EventConditionDelay(IEventData eventData)
        {
            this._eventData = eventData as DelayEventData;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public void Reset()
        {
            this._isComplete = false;
            this._endTime = Time.time + this._eventData.DelayTime;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.Delay;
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

            if (this._endTime < 0)
            {
                this._endTime = Time.time + this._eventData.DelayTime;
            }
            else
            {
                this._isComplete = Time.time >= this._endTime;
            }

            return this._isComplete;
        }
    }
}
