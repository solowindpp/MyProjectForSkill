using System.Collections.Generic;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    struct EntityDistanceData
    {
        public float Distance;
        public Entity @Entity;
    }


    [Name("筛选离传入目标最近的Entities")]
    [Category("QUnity/Skill/Getter")]
    [Description("筛选最近的多目标")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetNearestEntitiesNode : FlowControlNode
    {
        [SerializeField, ExposeField] [Name("反转")]
        private bool _reverse = false;

        private ValueInput<AutomaticArray<Entity>> _entities;
        private ValueInput<Entity> _entity;
        private ValueInput<int> _num;
        private FlowOutput _output;
        private AutomaticArray<Entity> _resultValue = new(10);

        protected override void RegisterPorts()
        {
            _entities = AddValueInput<AutomaticArray<Entity>>("需要筛选的Entities");
            _entity = AddValueInput<Entity>("比较对象");
            _num = AddValueInput<int>("筛选数量");
            AddValueOutput("最近目标", () => _resultValue);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                _resultValue.Clear();
                if (this._entity.value.IsAlive())
                {
                    var posComp = this._entity.value.GetComponent<PositionComponent>();
                    var targetPos = posComp.position;

                    int count = _entities.value.Count;
                    //优化处理,若大于10个 只取前10 比较
                    // if (count > 10) count = 10;

                    if (this._num.value >= count)
                    {
                        _resultValue.AddRange(_entities.value);
                    }
                    else
                    {
                        List<EntityDistanceData> entityDatas = new();

                        for (int i = 0; i < count; i++)
                        {
                            var entity = _entities.value[i];
                            if (entity == null) continue;
                            var pos = entity.GetComponent<PositionComponent>().position;
                            float distance = Vector3.SqrMagnitude(targetPos - pos);
                            if (entityDatas.Count < this._num.value)
                            {
                                //数量不足，直接添加
                                entityDatas.Add(new EntityDistanceData() { Distance = distance, Entity = entity });
                            }
                            else
                            {
                                //判断
                                for (int j = entityDatas.Count - 1; j >= 0; j--)
                                {
                                    var data = entityDatas[j];
                                    if (_reverse && distance > data.Distance || (!_reverse && distance < data.Distance))
                                    {
                                        //替换掉
                                        entityDatas[j] = new EntityDistanceData()
                                            { Distance = distance, Entity = entity };
                                    }
                                }
                            }

                            if (entityDatas.Count > 0)
                            {
                                foreach (var v in entityDatas)
                                {
                                    this._resultValue.Add(v.Entity);
                                }
                            }
                        }
                    }
                }

                f.Call(_output);
            });
        }
    }
}
