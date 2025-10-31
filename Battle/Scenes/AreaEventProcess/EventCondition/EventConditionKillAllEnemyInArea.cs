using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;
using IEventData = NXII.MapEditor.IEventData;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionOnKillAllEnemyInArea : IEventCondition
    {
        private bool _isComplete = false;
        private KillAllEnemyInAreaEventData _eventData;


        public EventConditionOnKillAllEnemyInArea(IEventData eventData)
        {
            this._eventData = eventData as KillAllEnemyInAreaEventData;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public void Reset()
        {
            this._isComplete = false;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.KillAllEnemyInArea;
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

            // 获取当前区域内的怪物存活数量
            var count = Scenes.ChapterController.Instance.GetMonsterAliveCount(string.Empty);
            this._isComplete = count <= 0;
            return this._isComplete;
        }
    }
}
