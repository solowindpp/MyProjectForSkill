using NXII.Cmds;
using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Cmd;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventEffectTriggerStoryByID : IEventEffect
    {
        private TriggerStoryByIDEventData _eventData;

        public EventEffectTriggerStoryByID(IEventData eventData)
        {
            this._eventData = eventData as TriggerStoryByIDEventData;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public int GetEffectType()
        {
            return (int)EventCompleteEffectType.TriggerStoryByID;
        }

        public void OnComplete()
        {
            if (this._eventData == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(this._eventData.StoreKey))
            {
                return;
            }

            // TODO
            var cmdData = new OneCommandData<string>(this._eventData.StoreKey);
            // 播放剧情
            QUnity.That.Get<ICmdSystem>().Excute<PlayStoreCommand, OneCommandData<string>>(cmdData);
        }
    }
}
