using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取随机数（整型）")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取随机数（整型）")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetRandomIntNode : FlowControlNode
    {
        [ExposeField] [SerializeField][Name("起始(包含)")] private int _start = 0;
        [ExposeField] [SerializeField][Name("结束(不包含)")] private int _end = 0;
        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("小于等于")] private int _judgeInt = 0;
        
        private ValueOutput _value;
        private FlowOutput _out;

        private FlowOutput _trueOut;
        private FlowOutput _falseOut;

        private int _resultValue;
        
        protected override void RegisterPorts()
        {
            _value = AddValueOutput("Value", () => _resultValue);

            if (_judgeInt == 0)
            {
                _out = AddFlowOutput("Out");
                
            }
            else
            {
                _trueOut = AddFlowOutput("True");
                _falseOut = AddFlowOutput("False");
            }
            AddFlowInput("In",  (f) =>
            {
                _resultValue = UnityEngine.Random.Range(this._start, this._end);
                if (_judgeInt != 0)
                {
                    if (_resultValue <= this._judgeInt)
                    {
                        f.Call(_trueOut);
                    }
                    else
                    {
                        f.Call(_falseOut);
                    }
                }
                else
                {
                    f.Call(_out);
                }
            });
        }
    }
}