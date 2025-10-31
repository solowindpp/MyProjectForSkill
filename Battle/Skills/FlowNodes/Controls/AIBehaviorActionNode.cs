using System;
using FlowCanvas;
using ParadoxNotion;
using ParadoxNotion.Design;
using ParadoxNotion.Services;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("AIBehavior 片段逻辑")]
    [Category("QUnity/Skill/Event")]
    [Description("AIBehavior 片段逻辑")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.EventColor)]
    public class AIBehaviorActionNode : CustomEventNode
    {
        [Name("Key")] [SerializeField] public string Key = string.Empty;

        [SerializeField] public bool NeedSuccess = true;

        private FlowInput _startIn;
        private FlowOutput _startOut;

        Flow _startFlow = Flow.New;
        private Action _callback;

        protected override void RegisterPorts()
        {
            if (NeedSuccess)
            {
                _startIn = AddFlowInput("Success", (f) =>
                {
                    _callback?.Invoke();
                });
            }
            _startOut = AddFlowOutput("Start");
        }

        protected override void Subscribe(EventRouter router)
        {
            router.onCustomEvent += OnCustomEvent;
        }

        protected override void UnSubscribe(EventRouter router)
        {
            router.onCustomEvent -= OnCustomEvent;
        }

        void OnCustomEvent(string name, ParadoxNotion.IEventData data)
        {
            if (data.valueBoxed == null || data.valueBoxed is not (string key, Action callback) || !key.Equals(this.Key)) return;
            switch (name)
            {
                case SkillDefine.OnAIBehaviorAction:
                    _callback = callback;
                    this._startFlow.Call(_startOut);

                    if (!NeedSuccess) _callback?.Invoke();
                    break;
                default:
                    break;
            }
        }
    }
}
