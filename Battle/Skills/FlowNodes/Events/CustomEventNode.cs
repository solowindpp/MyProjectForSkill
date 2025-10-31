using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion;
using ParadoxNotion.Services;

namespace NXII.Battle
{
    [FlowNode.ContextDefinedOutputs(typeof(Wild))]
    public abstract class CustomEventNode : EventNode
    {
        private EventRouter _eventRouter;

        public override void OnPostGraphStarted()
        {
            this._eventRouter = this.graphAgent.gameObject.GetAddComponent<ParadoxNotion.Services.EventRouter>();
            Subscribe(this._eventRouter);
        }

        //...
        public override void OnGraphStoped()
        {
            if (_eventRouter != null) { UnSubscribe(_eventRouter); }
        }

        abstract protected void Subscribe(ParadoxNotion.Services.EventRouter router);
        abstract protected void UnSubscribe(ParadoxNotion.Services.EventRouter router);
    }
}