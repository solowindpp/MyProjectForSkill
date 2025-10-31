using System;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取分组实体")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取分组实体")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetGroupEntityNode : FlowControlNode
    {
        private ValueInput<string> _groupKey;

        [SerializeField]
        [Name("实体类型")]
        public ElementType @ElementType;

        private AutomaticArray<Entity> _entities = new(5);
        private int _num;
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            _out = AddFlowOutput("Out");

            this._groupKey = AddValueInput<string>("Group Key");

            AddValueOutput("数量", () => this._num);
            AddValueOutput("实体", () => this._entities);

            AddFlowInput("In", (f) =>
            {
                this._entities.Clear();
                this._num = 0;
                Filter filter = null;
                switch (this.ElementType)
                {
                    case ElementType.Monster:
                        filter = ECSHelper.Instance.MonsterGroupFilter;
                        break;
                    default:
                        break;
                }
                if (filter != null)
                {
                    foreach (var entity in filter)
                    {
                        if (ECSHelper.Instance.GroupStash.Has(entity))
                        {
                            var groupComp = ECSHelper.Instance.GroupStash.Get(entity);
                            if (String.CompareOrdinal(groupComp.key, this._groupKey.value) == 0)
                            {
                                this._entities.Add(entity);
                            }
                        }
                    }
                    this._num = this._entities.Count;
                }
                _out.Call(f);
            });
        }
    }
}
