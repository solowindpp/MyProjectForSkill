using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;

namespace NXII.Battle.FlowNodes.Actions
{
    struct DelayDoActionData<T>
    {
        internal int index;
        internal T data;
    }

    [Name("延迟执行(可传参)")]
    [Category("QUnity/Skill/Control")]
    [Description("延迟执行(可传参)")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ControlColor)]
    public class DelayDoActionNode<T> : FlowControlNode
    {
        private ValueInput<float> _interval;
        private ValueInput<int> _count;
        private ValueInput<T> _parma;

        private FlowOutput _out;
        private FlowOutput _done;

        private int _index = 0;
        private T _result;

        protected override void RegisterPorts()
        {
            _out = AddFlowOutput("Out");
            _count = AddValueInput<int>("Do Number");
            _interval = AddValueInput<float>("Interval");
            _parma = AddValueInput<T>("Parameter");

            AddValueOutput("Index", () => this._index);
            AddValueOutput("Parameter", () => this._result);

            AddFlowInput("In", (f) =>
            {
                for (int i = 0; i < this._count.value; i++)
                {
                    var data = new DelayDoActionData<T>
                    {
                        index = i,
                        data = this._parma.value
                    };
                    QUnity.Mono.Invoke((obj) =>
                    {
                        var parm = (DelayDoActionData<T>)obj;
                        this._index = parm.index;
                        this._result = parm.data;
                        f.Call(_out);
                    }, this._interval.value * i, data);
                }
            });
        }
    }
}