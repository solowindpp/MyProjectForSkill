using FlowCanvas;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{

    [Name("添加屏障")]
    [Category("QUnity/Skill/Actions")]
    [Description("添加屏障")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class AddBarrierNode : FlowNode
    {
        private ValueInput<Entity> _entity;
        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");

            this._output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive() && !ECSHelper.Instance.BarrierStash.Has(entity))
                {
                    ECSHelper.Instance.BarrierStash.Add(entity);
                }
                f.Call(this._output);
            });


            AddFlowInput("Break", (f) =>
            {
                this.RemoveBarrier(this._entity.value);
            });
        }

        public override void OnGraphDissable()
        {
            this.RemoveBarrier(this._entity.value);
        }
        private void RemoveBarrier(Entity entity)
        {
            if (entity.IsAlive() && ECSHelper.Instance.BarrierStash.Has(entity))
            {
                ECSHelper.Instance.BarrierStash.Remove(entity);
            }
        }
    }
}
