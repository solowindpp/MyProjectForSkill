using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("播放动画")]
    [Category("QUnity/Skill/Actions")]
    [Description("播放动画")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ControlColor)]
    public class PlayAnimationNode : FlowControlNode
    {
        [SerializeField, ExposeField]
        [GatherPortsCallback]
        [DelayedField]
        [Name("监听结束回调")]
        private bool _checkOver = false;

        [Name("State Name")][SerializeField] public string ClipName;
        [Name("FadeIn Time")][SerializeField] public float FadeInTime = 0.1f;

        private ValueInput<Entity> _entity;
        private FlowOutput _out;
        private FlowOutput _over;

        private Animator _animator;
        private Flow _flow;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Enity");
            this._out = AddFlowOutput("Out");

            if (this._checkOver)
            {
                this._over = AddFlowOutput("Over");
            }

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (!entity.IsAlive() || string.IsNullOrEmpty(this.ClipName))
                {
                    f.Call(this._over);
                    return;
                }

                if (ECSHelper.Instance.AnimatorStash.Has(entity))
                {
                    this._flow = f;
                    var animatorComp = ECSHelper.Instance.AnimatorStash.Get(entity);
                    if (animatorComp.controller.HasAnimation(this.ClipName))
                    {
                        var state = animatorComp.controller.PlayAnimation(this.ClipName);
                        if (state != null && this._checkOver)
                        {
                            //启动监听
                            state.Events(QUnity.SharedOwner).OnEnd = () =>
                            {
                                this._flow.Call(this._over);
                                state.Events(QUnity.SharedOwner).OnEnd = null;
                            };
                        }

                        f.Call(this._out);
                    }
                    else
                    {
                        QUnity.Logger.LogError($"[PlayAnimationNode] 动画不存在: {this.ClipName}");
                        f.Call(_over);
                    }
                }
                else
                {
                    QUnity.Logger.LogWarning($"[PlayAnimationNode] 错误，AnimatorStash 不存在: {entity.Id}");
                    f.Call(_over);
                }
            });
        }
    }
}
