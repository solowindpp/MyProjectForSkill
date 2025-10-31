using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取随机数（整型）Input")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取随机数（整型）Input")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetRandomIntInputNode : FlowControlNode
    {
        [RequiredField] private ValueInput<int> _start;
        [RequiredField] private ValueInput<int> _end;
        [RequiredField] private ValueInput<int> _judgeInt;


        private FlowOutput _lessOut;
        private FlowOutput _equalOut;
        private FlowOutput _overOut;

        private int _resultValue;

        protected override void RegisterPorts()
        {
            _start = AddValueInput<int>("[Start Value]");
            _end = AddValueInput<int>("[End Value]");
            _judgeInt = AddValueInput<int>("<=");

            AddValueOutput("值", () => _resultValue);

            _lessOut = AddFlowOutput("<");
            _equalOut = AddFlowOutput("=");
            _overOut = AddFlowOutput(">");

            AddFlowInput("In", (f) =>
            {
                _resultValue = UnityEngine.Random.Range(this._start.value, this._end.value);

                if (_resultValue < this._judgeInt.value)
                {
                    f.Call(_lessOut);
                }
                else if (_resultValue == this._judgeInt.value)
                {
                    f.Call(_equalOut);
                }
                else
                {
                    f.Call(_overOut);
                }
            });
        }
    }
}