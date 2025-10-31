using FlowCanvas;
using ParadoxNotion.Design;

namespace NXII.Battle
{
    [Name("开始")]
    [Category("QUnity/Skill/Event")]
    [Description("开始")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.EventColor)]
    public class BeginActionNode : FlowNode
    {
        private FlowOutput _initOut;
        private FlowOutput _startOut;
        private FlowOutput _endOut;
        private FlowOutput _updateOut;
        private FlowOutput _pauseOut;
        private FlowOutput _resumeOut;
        private FlowOutput _destroyOut;


        Flow _initFlow = Flow.New;
        Flow _startFlow = Flow.New;
        Flow _endFlow = Flow.New;
        Flow _updateFlow = Flow.New;
        Flow _pauseFlow = Flow.New;
        Flow _resumeFlow = Flow.New;
        Flow _destroyFlow = Flow.New;


        protected override void RegisterPorts()
        {
            _initOut = AddFlowOutput("Init");
            _startOut = AddFlowOutput("Start");
            _endOut = AddFlowOutput("End");
            _updateOut = AddFlowOutput("Update");
            _pauseOut = AddFlowOutput("Pause");
            _resumeOut = AddFlowOutput("Resume");
            _destroyOut = AddFlowOutput("Destroy");
        }

        public override void OnPostGraphStarted()
        {
            if (this.graphAgent is IFlowInfo flowInfo)
            {
                flowInfo.OnInit = this.OnInit;
                flowInfo.OnStart = this.OnStart;
                flowInfo.OnEnd = this.OnEnd;
                flowInfo.OnUpdate = this.OnUpdate;
                flowInfo.OnPause = this.OnPause;
                flowInfo.OnResume = this.OnResume;
                flowInfo.OnBeforeDestroy = this.OnBeforeDestroy;
            }
        }

        // public override void OnGraphDissable()
        // {
        //     if (this.graphAgent is IFlowInfo flowInfo)
        //     {
        //         flowInfo.OnInit = null;
        //         flowInfo.OnStart = null;
        //         flowInfo.OnEnd = null;
        //         flowInfo.OnUpdate = null;
        //         flowInfo.OnPause = null;
        //         flowInfo.OnResume = null;
        //         flowInfo.OnBeforeDestroy = null;
        //     }
        // }

        private void OnInit()
        {
            this._initFlow.Call(_initOut);
        }


        private void OnStart()
        {
            this._startFlow.Call(_startOut);
        }

        private void OnEnd()
        {
            this._endFlow.Call(_endOut);
        }

        private void OnUpdate()
        {
            this._updateFlow.Call(_updateOut);

        }

        private void OnPause()
        {
            this._pauseFlow.Call(_pauseOut);
        }

        private void OnResume()
        {
            this._resumeFlow.Call(_resumeOut);
        }

        private void OnBeforeDestroy()
        {
            bool wasRunning = this.graph.isRunning;
            if (!wasRunning)
            {
                //临时打开 running 状态（暂时这么处理,公开了 isRunning set 方法会破坏底层安全）
                this.graph.isRunning = true;
            }
            this._destroyFlow.Call(_destroyOut);
            this.graph.isRunning = wasRunning;
        }

    }
}
