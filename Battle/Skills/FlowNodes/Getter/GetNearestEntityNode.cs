using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("筛选离传入目标最近的Entity")]
    [Category("QUnity/Skill/Getter")]
    [Description("筛选最近的目标")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetNearestEntityNode : FlowControlNode
    {
        [SerializeField, ExposeField] [Name("反转")]
        private bool _reverse = false;

        [RequiredField] private ValueInput<AutomaticArray<Entity>> _entities;
        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueOutput<Entity> _value;

        private FlowOutput _output;
        private Entity _resultValue;

        protected override void RegisterPorts()
        {
            _entities = AddValueInput<AutomaticArray<Entity>>("Entities");
            _entity = AddValueInput<Entity>("Compare Target");
            _value = AddValueOutput("Nearest", () => _resultValue);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    var posComp = ECSHelper.Instance.PositionStash.Get(entity);
                    var targetPos = posComp.position;
                    float judgeDis = _reverse ? float.MinValue : float.MaxValue;

                    //优化处理,若大于10个 只取前10 比较
                    int count = _entities.value.Count;
                    if (count > 10) count = 10;

                    for (int i = 0; i < count; i++)
                    {
                        var e = _entities.value[i];
                        if (e.Id == 0) continue;

                        var pos = ECSHelper.Instance.PositionStash.Get(e).position;
                        float distance = 0;

                        if (ECSHelper.Instance.MonsterTagStash.Has(e) &&
                            ECSHelper.Instance.PlayerTagStash.Has(entity) &&
                            ECSHelper.Instance.DistanceWithPlayerStash.Has(e))
                        {
                            distance = ECSHelper.Instance.DistanceWithPlayerStash.Get(e).GetDistance(entity);
                        }
                        else
                        {
                            distance = Vector3.SqrMagnitude(targetPos - pos);
                        }

                        if (_reverse && distance > judgeDis)
                        {
                            judgeDis = distance;
                            _resultValue = e;
                        }
                        else if (!_reverse && distance < judgeDis)
                        {
                            judgeDis = distance;
                            _resultValue = e;
                        }
                    }
                }

                f.Call(_output);
            });
        }
    }
}
