using System;
using System.Linq;
using NodeCanvas.Framework;
using Scellecs.Morpeh;

namespace NXII.Battle
{
    public static class SkillDefine
    {
        public const string OnTimelineCatchEvent = "OnTimelineCatchEvent";
        public const string OnAIBehaviorAction = "OnAIBehaviorAction";
    }

    /// <summary>
    /// 运行状态
    /// </summary>
    public enum RuningState
    {
        /// <summary>
        /// None
        /// </summary>
        None,

        /// <summary>
        /// 初始化结束
        /// </summary>
        InitEnded,

        /// <summary>
        /// 运行中
        /// </summary>
        Running,

        /// <summary>
        /// 暂停
        /// </summary>
        Pause,

        /// <summary>
        /// 停止
        /// </summary>
        Stopped
    }

    public abstract class BaseGraphOwner<T> : GraphOwner<T>, IFireInfo, IFlowInfo where T : Graph
    {
        #region Main Events

        public Action OnInit { get; set; }
        public Action OnStart { get; set; }
        public Action OnEnd { get; set; }
        public Action OnUpdate { get; set; }
        public Action OnPause { get; set; }
        public Action OnResume { get; set; }
        public Action OnBeforeDestroy { get; set; }

        #region Timeline Events

        public Action<string, float> OnStartFlowNodeClip { get; set; }
        public Action<string> OnUpdateFlowNodeClip { get; set; }
        public Action<string> OnStopFlowNodeClip { get; set; }

        #endregion

        #endregion

        public Entity MySelf { get; protected set; }

        /// <summary>
        /// 停止,是否手动停止,手动停止不再触发OnStop事件
        /// </summary>
        public abstract void Stop();

        public abstract bool Fire();

        public RuningState State { get; protected set; } = RuningState.None;

        protected void CallInit()
        {
            this.State = RuningState.InitEnded;
            this.OnInit?.Invoke();
        }

        protected void CallStart()
        {
            this.State = RuningState.Running;
            this.graph.StartGraph(this, this.blackboard, false /*updateMode == Graph.UpdateMode.Manual*/);
            this.OnStart?.Invoke();
        }

        protected void CallEnd()
        {
            this.State = RuningState.Stopped;
            this.OnEnd?.Invoke();
            this.graph.Stop();
        }

        protected void CallUpdate()
        {
            this.OnUpdate?.Invoke();
        }

        protected void CallPause()
        {
            this.OnPause?.Invoke();
        }

        protected void CallResume()
        {
            this.OnResume?.Invoke();
        }

        private void CallDestroy()
        {
            this.OnBeforeDestroy?.Invoke();
        }


        public void Release()
        {
            if (this.State >= RuningState.InitEnded)
            {
                this.CallDestroy();
                if (this.graph != null && this.graph.blackboard != null)
                {
                    foreach (var assignable in this.graph.allNodes.OfType<IGraphAssignable>())
                    {
                        assignable.subGraph.blackboard?.ResetVariable();
                    }

                    this.graph.blackboard?.ResetVariable();
                    this.blackboard?.ResetVariable();

                    this.OnStartFlowNodeClip = null;
                    this.OnUpdateFlowNodeClip = null;
                    this.OnStopFlowNodeClip = null;
                }
            }
        }
    }
}
