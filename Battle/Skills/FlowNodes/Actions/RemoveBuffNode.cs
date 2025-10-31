using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{

    public enum DeleteBuffMethod
    {
        Name,
        Id,
        Self
    }

    [Name("删除 Buffer")]
    [Category("QUnity/Skill/Actions")]
    [Description("删除 Buffer")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class RemoveBuffNode : FlowControlNode
    {
        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("使用ID")]
        private DeleteBuffMethod _method = DeleteBuffMethod.Self;

        private ValueInput<string> _buffName;
        private ValueInput<long> _id;

        private ValueInput<Entity> _entity;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            this._entity = AddValueInput<Entity>("Entity");

            switch (_method)
            {
                case DeleteBuffMethod.Id:
                    this._id = AddValueInput<long>("Id");
                    break;
                case DeleteBuffMethod.Name:
                    this._buffName = AddValueInput<string>("BuffName");
                    break;
                case DeleteBuffMethod.Self:
                    break;
            }

            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;

                if (!entity.IsAlive())
                {
                    QUnity.Logger.Log($"[RemoveBuffNode] Entity {entity.Id} is not alive, cannot remove buff.");
                    f.Call(_output);
                    return;
                }

                if (!ECSHelper.Instance.BuffStash.Has(entity))
                {
                    f.Call(_output);
                    return;
                }

                ref var buffComp = ref ECSHelper.Instance.BuffStash.Get(entity);

                switch (_method)
                {
                    case DeleteBuffMethod.Id:
                        buffComp.Controller.RemoveBuff(this._id.value);
                        break;
                    case DeleteBuffMethod.Name:
                        string buffName = this._buffName.value.Trim();

                        if (string.IsNullOrEmpty(buffName))
                        {
                            QUnity.Logger.LogError($"[RemoveBuffNode] 错误，Buff名称为空");
                            f.Call(_output);
                            return;
                        }
                        buffComp.Controller.RemoveBuff(buffName);
                        break;
                    case DeleteBuffMethod.Self:
                        if (this.graphAgent is IBuffInfo buffInfo)
                        {
                            buffComp.Controller.RemoveBuff(buffInfo.Info.ID);
                        }
                        break;
                }
                f.Call(_output);
            });
        }
    }
}
