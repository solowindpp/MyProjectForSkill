using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionKillOrderTagAndCountOnEventStart : IEventCondition
    {
        private bool _isComplete = false;
        private int _count = 0;
        private KillOrderTagAndCountOnEventStartEventData _eventData;

        public EventConditionKillOrderTagAndCountOnEventStart(IEventData eventData)
        {
            this._eventData = eventData as KillOrderTagAndCountOnEventStartEventData;
            this.Reset();
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.KillOrderTagAndCountOnEventStart;
        }

        public void Reset()
        {
            this._isComplete = false;
            if (this._eventData != null)
            {
                this._count = ChapterController.Instance.GetMonsterDeadCount(this._eventData.Tag) +
                              this._eventData.Count;
            }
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

            // 获取击杀数量
            var killCount = ChapterController.Instance.GetMonsterDeadCount(this._eventData.Tag);
            this._isComplete = killCount >= this._count;
            return this._isComplete;
        }
    }
}
