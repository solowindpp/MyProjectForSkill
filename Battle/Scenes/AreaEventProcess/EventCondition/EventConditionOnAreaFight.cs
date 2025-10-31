using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionOnAreaFight : IEventCondition
    {
        private bool _isComplete = false;
        private OnAreaFightEventData _eventData;

        public EventConditionOnAreaFight(IEventData eventData)
        {
            this._eventData = eventData as OnAreaFightEventData;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.OnAreaFight;
        }

        public void Reset()
        {
            this._isComplete = false;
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

            // 这里需要去获取角色当前状态，是否已经enter了
            this._isComplete = ChapterController.Instance.GetCurAreaState() == AreaState.InFight;
            return this._isComplete;
        }
    }
}
