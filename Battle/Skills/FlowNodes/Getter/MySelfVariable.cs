using FlowCanvas;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("MySelf", 100)]
    [Category("QUnity/Skill/Getter")]
    [Description("Returns the Owner Element")]
    [Color(FlowNodeColors.DefaultColor)]
    [FlowNode.ContextDefinedOutputs(typeof(IElement))]
    public class MySelfVariable : FlowNode
    {
        public override string name => "<size=20>MySelf</size>";

        protected override void RegisterPorts()
        {
            AddValueOutput<Entity>("Value", () => ((IFireInfo)this.graphAgent).MySelf);
        }
    }
}
