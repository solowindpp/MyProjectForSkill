using NXII.Battle.Controls;
using ParadoxNotion.Design;
using QkFramework.Tags;
using Scellecs.Morpeh;
using System;
using QkFramework;
using UnityEngine;

namespace NXII.Battle
{
    public class BuffFlowController : BaseGraphOwner<Buff>, IBuffInfo
    {
        [HideInInspector] public Action OnStop;

        #region Tags

        [Name("Tag")] [SerializeField] [HideInInspector]
        public QKTagContainer tags;

        [Name("当此buff存在时，拥有此tag的buff 无法被添加")] [SerializeField] [HideInInspector]
        public QKTagContainer blockToAddTags;

        [Name("当添加此 tag buff时，移除当前buff")] [SerializeField] [HideInInspector]
        public QKTagContainer addToRemoveTags;

        [Name("图标")] public string Icon;

        #endregion

        private BuffInfo _buffInfo;
        public BuffInfo Info => _buffInfo;

        private Func<bool> _onAfterInitComplete;

        private bool _callInit = false;

        protected new void Awake()
        {
            DontDestroyOnLoad(this.gameObject);
            base.Awake();
        }

        public void Init(Entity entity, BuffInfo buffInfo)
        {
            this.MySelf = entity;
            this._buffInfo = buffInfo;
            this._callInit = true;
            if (this.initialized)
            {
                this.OnInitialized();
            }
        }

        protected override void OnInitialized()
        {
            this.StartBehaviour();
            if (this._callInit)
            {
                this.CallInit();
                this._onAfterInitComplete?.Invoke();
            }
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

        /// <summary>
        /// 释放
        /// </summary>
        public override bool Fire()
        {
            if (!this.initialized)
            {
                _onAfterInitComplete = this.Fire;
                return false;
            }

            this._onAfterInitComplete = null;
            if (this.State == RuningState.InitEnded || this.State == RuningState.Stopped)
            {
                this.CallStart();
                return true;
            }
            else
            {
                QUnity.Logger.LogError($"当前状态不正确: {this.State}，无法Fire Buff{this.name}");
            }

            return false;
        }

        private bool ReallyStop(bool interrupt)
        {
            this._callInit = false;
            //主动停止
            if (this.State == RuningState.Running || this.State == RuningState.Pause)
            {
                this.CallEnd();
                if (!interrupt) this.OnStop?.Invoke();
                return true;
            }

            return false;
        }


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
