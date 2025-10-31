using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("存储Entity")]
    [Category("QUnity/Skill/Setter")]
    [Description("存储Entity")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SetCacheEntityNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;
        private FlowOutput _output;

        private AutomaticArray<Entity> _cachedEntities = new AutomaticArray<Entity>(5);

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    this._cachedEntities.Add(entity);
                }

                f.Call(_output);
            });

            AddFlowInput("Break", (f) =>
            {
                this.Clear();
            });
        }

        private void Clear()
        {
            int count = this._cachedEntities.Count;
            if (count > 0)
            {
                for (int i = count-1; i >=0 ; i--)
                {
                    var entity = this._cachedEntities[i];
                    if (entity.IsAlive())
                    {
                        entity.Destroy();
                    }
                }
                // 清空缓存
                this._cachedEntities.Clear();
            }
        }

        public override void OnGraphDissable()
        {
            this.Clear();
        }

    }
}
