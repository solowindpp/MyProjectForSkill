using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("附加特殊效果")]
    [Category("QUnity/Skill/Setter")]
    [Description("附加特殊效果")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SkillEffectNode : FlowControlNode
    {
        public ValueInput<SkillEffectType> _type;
        public ValueInput<Entity> _target;
        private FlowOutput _successOutput;
        private FlowOutput _faildOutput;

        private bool _success = false;

        protected override void RegisterPorts()
        {
            _target = AddValueInput<Entity>("Target");
            _type = AddValueInput<SkillEffectType>("Effect Type");
            _successOutput = AddFlowOutput("Success");
            _faildOutput = AddFlowOutput("Faild");

            AddFlowInput("In", (f) =>
            {
                var entity = this._target.value;
                if (!entity.IsAlive())
                {
                    f.Call(_faildOutput);
                }
                else
                {
                    switch (_type.value)
                    {
                        case SkillEffectType.Freeze:
                            if (!ECSHelper.Instance.FreezeStash.Has(entity))
                            {
                                ECSHelper.Instance.FreezeStash.Add(entity);
                            }

                            ref var comp = ref ECSHelper.Instance.FreezeStash.Get(entity);
                            comp.Count++;
                            this._success = true;
                            break;
                    }

                    f.Call(_successOutput);
                }
            });
            AddFlowInput("Break", (f) =>
            {
                this.Break();
            });
        }

        private void Break()
        {
            if (this._success)
            {
                var entity = this._target.value;
                if (!entity.IsAlive()) return;
                switch (_type.value)
                {
                    case SkillEffectType.Freeze:
                        if (ECSHelper.Instance.FreezeStash.Has(entity))
                        {
                            ref var comp = ref ECSHelper.Instance.FreezeStash.Get(entity);
                            comp.Count--;
                            if (comp.Count <= 0)
                            {
                                ECSHelper.Instance.FreezeStash.Remove(entity);
                            }
                        }
                        break;
                }
            }
        }

        public override void OnGraphDissable()
        {
            this.Break();
        }
    }
}
