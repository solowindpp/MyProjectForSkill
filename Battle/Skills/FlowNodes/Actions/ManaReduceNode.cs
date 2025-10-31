using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;
using Scellecs.Morpeh;
using NXII.Battle.ECS;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("大招能量衰减")]
    [Category("QUnity/Skill/Actions")]
    [Description("衰减玩家大招能量")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class ManaReduceNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private FlowOutput _outputComplete;
        private FlowOutput _output;
        private Flow _flow;

        protected override void RegisterPorts()
        {
            this._entity = AddValueInput<Entity>("Entity");
            _output = AddFlowOutput("Out");
            _outputComplete = AddFlowOutput("Complete");

            AddFlowInput("In", (f) =>
            {
                this._flow = f;
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.PlayerTagStash.Has(entity))
                    {
                        if (!ECSHelper.Instance.ManaReduceStash.Has(entity))
                        {
                            ref var comp = ref ECSHelper.Instance.ManaReduceStash.Add(entity);
                            comp.OnComplete = this.OnManaReduceComplete;
                        }
                    }
                }
                f.Call(_output);
            });

            AddFlowInput("Break", (f) =>
            {
                this.Remove();
            });
        }

        private void Remove()
        {
            var entity = this._entity.value;
            if (entity.IsAlive())
            if (ECSHelper.Instance.ManaReduceStash.Has(entity))
            {
                ECSHelper.Instance.ManaReduceStash.Remove(entity);
            }
        }

        private void OnManaReduceComplete()
        {
            var entity = this._entity.value;
            if (entity.IsAlive())
            {
                this._flow.Call(_outputComplete);
            }
        }

        public override void OnGraphDissable()
        {
            this.Remove();
        }
    }
}