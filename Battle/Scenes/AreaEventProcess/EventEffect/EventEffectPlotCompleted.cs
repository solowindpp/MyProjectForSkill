using NXII.Cmds;
using NXII.MapEditor;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using IEventData = NXII.MapEditor.IEventData;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventEffectPlotCompleted : IEventEffect
    {
        public EventEffectPlotCompleted(IEventData eventData)
        {
        }

        public void OnDestroy()
        {
        }

        public int GetEffectType()
        {
            return (int)EventCompleteEffectType.PlotCompleted;
        }

        public void OnComplete()
        {
            QUnity.That.Get<ICmdSystem>().Excute<AreaSettlementCommand>();
        }
    }
}
