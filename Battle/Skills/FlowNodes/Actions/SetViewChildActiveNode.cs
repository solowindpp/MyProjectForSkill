using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("设置子物体激活状态")]
    [Category("QUnity/Skill/Setter")]
    [Description("设置子物体激活状态")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SetViewChildActiveNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private ValueInput<string> _path;
        private ValueInput<bool> _active;
        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _path = AddValueInput<string>("Child Path");
            _active = AddValueInput<bool>("Active");
            _output = AddFlowOutput("Out");

            AddFlowInput("In",  (f) =>
            {
                var entity = _entity.value;
                if (entity.IsAlive()&&ECSHelper.Instance.ViewStash.Has(entity))
                {
                    var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
                    var childTransform = viewComp.View.Transform.Find(_path.value);
                    if(childTransform!=null)
                    {
                        childTransform.gameObject.SetActive(_active.value);
                    }
                }
                f.Call(_output);
            });
        }
    }
}
