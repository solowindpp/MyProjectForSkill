using System;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("监听自定义事件(无参数)")]
    [Category("QUnity/Skill/Event")]
    [Description("监听自定义事件(无参数)")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class ListenCustomEventNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;
        private ValueInput<string> _key;
        private FlowOutput _output;
        private FlowOutput _dispatchOutput;
        private Flow _flow;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _key = AddValueInput<string>("Key");
            _key.SetDefaultAndSerializedValue(Guid.NewGuid().ToString());
            _output = AddFlowOutput("Out");
            _dispatchOutput = AddFlowOutput("Dispatch");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive() && ECSHelper.Instance.EventStash.Has(entity))
                {
                    if (!string.IsNullOrEmpty(this._key.value))
                    {
                        this._flow = f;
                        var eventComp = ECSHelper.Instance.EventStash.Get(entity);
                        eventComp.dispatcher.Subscribe(this._key.value.GetHashCode(), this.OnDispatch);
                    }
                    else
                    {
                        QUnity.Logger?.LogError($"监听自定义事件失败，事件Key值为空");
                    }
                }
                else
                {
                    QUnity.Logger?.LogError($"监听自定义事件失败，实体不存在或不存在EventComponent组件");
                }
                f.Call(_output);
            });

            AddFlowInput("Break", (f) =>
            {
                this.RemoveListener();
            });

        }

        private void OnDispatch(object sender, EventArgs e)
        {
            this._flow.Call(this._dispatchOutput);
        }

        private void RemoveListener()
        {
            var entity = this._entity.value;
            if (entity.IsAlive() && ECSHelper.Instance.EventStash.Has(entity))
            {
                if (!string.IsNullOrEmpty(this._key.value))
                {
                    var eventComp = ECSHelper.Instance.EventStash.Get(entity);
                    eventComp.dispatcher.Unsubscribe(this._key.value.GetHashCode(), this.OnDispatch);
                }
                else
                {
                    QUnity.Logger?.LogError($"取消监听自定义事件失败，事件Key值为空");
                }
            }
            else
            {
                QUnity.Logger?.LogError($"取消监听自定义事件失败，实体不存在或不存在EventComponent组件");
            }
        }


        public override void OnGraphDissable()
        {
            this.RemoveListener();
        }
    }
}
