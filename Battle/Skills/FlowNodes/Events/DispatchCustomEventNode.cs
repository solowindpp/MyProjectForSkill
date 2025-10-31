using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("派发自定义事件(无参数)")]
    [Category("QUnity/Skill/Event")]
    [Description("派发自定义事件(无参数)")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class DispatchCustomEventNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;
        private ValueInput<string> _key;
        private FlowOutput _output;


        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _key = AddValueInput<string>("Key");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive() && ECSHelper.Instance.EventStash.Has(entity))
                {
                    if (!string.IsNullOrEmpty(this._key.value))
                    {
                        var eventComp = ECSHelper.Instance.EventStash.Get(entity);
                        eventComp.dispatcher.Publish(this._key.value.GetHashCode(), this);
                    }
                    else
                    {
                        QUnity.Logger.LogError($"派发自定义事件失败，事件Key值为空");
                    }
                }
                else
                {
                    QUnity.Logger.LogError($"派发自定义事件失败，实体不存在或不存在EventComponent组件");
                }
                f.Call(_output);
            });
        }
    }
}
