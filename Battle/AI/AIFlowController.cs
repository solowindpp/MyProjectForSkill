using Scellecs.Morpeh;
using System;
using QkFramework;
using UnityEngine;

namespace NXII.Battle
{
    public class AIFlowController : BaseGraphOwner<AI>
    {
        [HideInInspector] public Action<AIFlowController> OnAfterInit;
        [HideInInspector] public Action OnStop;

        /// <summary>
        /// 可否被打断
        /// </summary>
        public bool CanBreak { get; set; }

        private Func<bool> OnInitComplete;
        private bool _callInit = false;

        protected new void Awake()
        {
            DontDestroyOnLoad(this.gameObject);
            base.Awake();
        }

        public void Init(Entity entity)
        {
            this.MySelf = entity;
            this._callInit = true;
            if (this.initialized)
            {
                this.OnInitialized();
            }
        }

        protected override void OnInitialized()
        {
            this.StartBehaviour();
            if (_callInit)
            {
                this.CallInit();
                this.OnAfterInit?.Invoke(this);
                this.OnInitComplete?.Invoke();
            }
        }


        /// <summary>
        /// 释放
        /// </summary>
        public override bool Fire()
        {
            if (!this.initialized)
            {
                OnInitComplete = this.Fire;
                return false;
            }

            this.OnInitComplete = null;
            if (this.State == RuningState.InitEnded || this.State == RuningState.Stopped)
            {
                this.CanBreak = true;
                this.CallStart();
                return true;
            }
            else
            {
                QUnity.Logger.LogError($"当前状态不正确: {this.State}，无法Fire AI{this.name}");
            }

            return false;
        }

        /// <summary>
        /// 手动释放时调用
        /// </summary>
        public void ManualUpdate()
        {
            if (this.State != RuningState.Running) return;
            this.UpdateBehaviour();
            this.CallUpdate();
        }


        private bool ReallyStop(bool interrupt)
        {
            this._callInit = false;
            if (this.State == RuningState.Running || this.State == RuningState.Pause)
            {
                this.CanBreak = true;
                this.CallEnd();
                if (!interrupt) this.OnStop?.Invoke();
                return true;
            }

            return false;
        }


        /// <summary>
        /// 停止
        /// </summary>
        public override void Stop()
        {
            this.ReallyStop(false);
        }
        /// <summary>
        /// 主动中断停止，非技能自动运行后停止
        /// </summary>
        /// <returns>false：代表技能未开始或已经停止</returns>
        public bool InterruptStop()
        {
            return this.ReallyStop(true);
        }
    }
}
