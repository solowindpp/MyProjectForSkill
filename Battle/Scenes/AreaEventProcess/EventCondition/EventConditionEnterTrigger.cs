using System;
using NXII.Battle.ECS;
using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;
using QkFramework;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventConditionEnterTrigger : IEventCondition
    {
        private bool _isComplete = false;
        private EnterTriggerEventData _eventData;

        private string _tag;
        private bool _isCreated;

        public EventConditionEnterTrigger(IEventData eventData, string tag)
        {
            this._eventData = eventData as EnterTriggerEventData;
            this._tag = tag;
            this._isCreated = false;
        }

        public void OnDestroy()
        {
            QUnity.Dispatcher.Unsubscribe<BattleEventDefine.EnterAreaTriggerEvent>(this.OnEnter);
            this._eventData = null;
        }

        public void Reset()
        {
            this._isComplete = false;
        }

        public int GetTaskType()
        {
            return (int)EventTriggerConditionType.EnterTrigger;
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

            if (!this._isCreated)
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(BattleGlobal.Instance.MyPlayer);
                (viewComp.View as Player).CreateAreaTriggerRequest(this._tag, this._eventData.Transform);

                this._isCreated = true;
                QUnity.Dispatcher.Subscribe<BattleEventDefine.EnterAreaTriggerEvent>(this.OnEnter);
            }

            return this._isComplete;
        }

        private void OnEnter(object sender, EventArgs args)
        {
            if (!this._isCreated || this._isComplete)
            {
                return;
            }

            this._isComplete = this._tag == (args as BattleEventDefine.EnterAreaTriggerEvent).Tag;
        }
    }
}
