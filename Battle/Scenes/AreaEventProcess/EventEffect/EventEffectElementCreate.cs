using NXII.Battle.ECS;
using NXII.MapEditor;
using NXII.MapEditor.Data.MapEvents;
using IEventData = NXII.MapEditor.IEventData;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventEffectElementCreate : IEventEffect
    {
        private CreateElementEventData _eventData;
        private string _tag;

        public EventEffectElementCreate(IEventData eventData, string tag)
        {
            this._eventData = eventData as CreateElementEventData;
            this._tag = tag;
        }

        public void OnDestroy()
        {
            this._eventData = null;
        }

        public int GetEffectType()
        {
            return (int)EventCompleteEffectType.ElementCreate;
        }

        public void OnComplete()
        {
            var viewComp = ECSHelper.Instance.ViewStash.Get(BattleGlobal.Instance.MyPlayer);
            var player = viewComp.View as Player;
            for (var index = 0; index < this._eventData.ElementIds.Count; index++)
            {
                if (index >= this._eventData.TransformInfos.Count)
                {
                    break;
                }

                var id = this._eventData.ElementIds[index];
                var transform = this._eventData.TransformInfos[index];
                var outerRadius = 0f;
                var innerRadius = 0f;
                if (this._eventData.OuterRadius != null && this._eventData.OuterRadius.Count > index)
                {
                    outerRadius = this._eventData.OuterRadius[index];
                }
                if (this._eventData.InnerRadius != null && this._eventData.InnerRadius.Count > index)
                {
                    innerRadius = this._eventData.InnerRadius[index];
                }

                if (innerRadius > outerRadius)
                {
                    innerRadius = 0f;
                    outerRadius = 0f;
                }

                if (index >= this._eventData.Tags.Count)
                {
                    player.CreateMonsterRequest(id, this._tag, transform, outerRadius, innerRadius);
                }
                else
                {
                    player.CreateMonsterRequest(id, this._eventData.Tags[index], transform, outerRadius, innerRadius);
                }
            }
        }
    }
}
