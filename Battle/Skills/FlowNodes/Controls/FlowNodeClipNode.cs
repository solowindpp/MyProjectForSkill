using System;
using FlowCanvas;
using ParadoxNotion.Design;
using QkFramework;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("FlowNode 片段逻辑")]
    [Category("QUnity/Skill/Event")]
    [Description("FlowNode 片段逻辑")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.EventColor)]
    public class FlowNodeClipNode : FlowNode
    {
        [Name("Key")][SerializeField] public string Key = string.Empty;

        private FlowOutput _startOut;
        private FlowOutput _updateOut;
        private FlowOutput _endOut;

        Flow _startFlow = Flow.New;
        Flow _updateFlow = Flow.New;
        Flow _endFlow = Flow.New;

        private float _duration = 0f;

        protected override void RegisterPorts()
        {
            AddValueOutput("Duration", () => _duration);
            _startOut = AddFlowOutput("Start");
            _updateOut = AddFlowOutput("Update");
            _endOut = AddFlowOutput("End");
        }


        public override void OnPostGraphStarted()
        {
            if (this.graphAgent is IFlowInfo flowInfo)
            {
                flowInfo.OnStartFlowNodeClip += this.OnStart;
                flowInfo.OnUpdateFlowNodeClip += this.OnUpdate;
                flowInfo.OnStopFlowNodeClip += this.OnEnd;
            }
        }

        public override void OnGraphStoped()
        {
            this.UnRegisterEvents();
            base.OnGraphStoped();
        }

        // public override void OnGraphDissable()
        // {
        //     this.UnRegisterEvents();
        // }

        private void UnRegisterEvents()
        {
            if (this.graphAgent is IFlowInfo flowInfo)
            {
                flowInfo.OnStartFlowNodeClip -= this.OnStart;
                flowInfo.OnUpdateFlowNodeClip -= this.OnUpdate;
                flowInfo.OnStopFlowNodeClip -= this.OnEnd;
            }
        }

        private void OnStart(string key, float duration)
        {
            if (String.CompareOrdinal(key, this.Key) != 0) return;
            this._duration = duration;
            this._startFlow.Call(_startOut);
        }

        private void OnUpdate(string key)
        {
            if (String.CompareOrdinal(key, this.Key) != 0) return;
            this._updateFlow.Call(_updateOut);
        }

        private void OnEnd(string key)
        {
            if (String.CompareOrdinal(key, this.Key) != 0) return;
            this._endFlow.Call(_endOut);
        }
    }
}
