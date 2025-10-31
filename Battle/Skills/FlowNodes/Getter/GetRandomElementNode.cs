using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取随机Element")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取随机Element")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetRandomElementNode : FlowControlNode
    {
        private ValueInput<AutomaticArray<Entity>> _entities;
        private ValueInput<int> _count;

        private FlowOutput _outTrue;
        private FlowOutput _outFalse;

        private AutomaticArray<Entity> _resultArrayValue;
        // private int _resultCount = 0;

        protected override void RegisterPorts()
        {
            _entities = AddValueInput<AutomaticArray<Entity>>("Filtered Entities");
            _count = AddValueInput<int>("Number");
            _outTrue = AddFlowOutput("Success");
            _outFalse = AddFlowOutput("Failure");
            AddValueOutput("Entities", () => _resultArrayValue);
            
            AddFlowInput("In", (f) =>
            {
                if (_entities.value.RandomSave(_count.value))
                {
                    _resultArrayValue = _entities.value;
                    f.Call(_outTrue);
                }
                else
                {
                    f.Call(_outFalse);
                }
            });
        }
    }
}