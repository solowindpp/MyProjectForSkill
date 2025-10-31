using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("每隔多少秒执行")]
    [Category("QUnity/Control")]
    [Description("每隔多少秒执行")]
    [Color(FlowNodeColors.ControlColor)]
    [HasRefreshButton]
    public class InvokeNode : FlowControlNode
    {
        [ReferenceField] [Name("间隔时间")] private ValueInput<float> _interval;
        private FlowOutput _output;
        private FlowOutput _onInvoke;
        private long _key = 0;

        protected override void RegisterPorts()
        {
            this._interval = AddValueInput<float>("间隔时间");
            _output = AddFlowOutput("Out");
            _onInvoke = AddFlowOutput("OnInvoke");

            AddFlowInput("In", (f) =>
            {
                if (this._key != 0)
                {
                    QUnity.Logger.LogError($"[InvokeNode] 已经在执行中，请先停止");
                    return;
                }
                this._key = QUnity.Mono.InvokeRepeat(this.OnUpdate, this._interval.value, f);
                f.Call(_output);
            });
            AddFlowInput("Break", (f) => { this.StopInvoke(); });
        }

        private void OnUpdate(object v)
        {
            ((Flow)v).Call(_onInvoke);
        }

        public override void OnGraphDissable()
        {
            this.StopInvoke();
        }

        private void StopInvoke()
        {
            if (this._key != 0)
            {
                QUnity.Mono?.CancelInvoke(this._key);
                this._key = 0;
            }
        }
    }
}
