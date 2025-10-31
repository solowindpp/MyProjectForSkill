using System.Collections.Generic;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("检查Entity Buff")]
    [Category("QUnity/Skill/Checks")]
    [Description("检查对象是否拥有特定Buff")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class CheckBufflNode : FlowControlNode
    {
        [Name("Buff名")] public List<string> _buffs = new();
        private ValueInput<Entity> _entity;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Target");
            var trueOut = AddFlowOutput("True");
            var falseOut = AddFlowOutput("False");
            AddFlowInput("input", (f) =>
            {
                var entity = _entity.value;
                if (!entity.IsAlive() || !ECSHelper.Instance.BuffStash.Has(entity))
                {
                    f.Call(falseOut);
                    return;
                }
                var buffComp = ECSHelper.Instance.BuffStash.Get(entity);

                for (int i = 0; i < this._buffs.Count; i++)
                {
                    var buff = this._buffs[i];
                    if (buffComp.Controller.ContainsBuff(buff))
                    {
                        f.Call(trueOut);
                        return;
                    }
                }

                f.Call(falseOut);
            });
        }
    }
}
