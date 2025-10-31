using ParadoxNotion.Design;
using QkFramework;
using QkFramework.Tags;
using Scellecs.Morpeh;
using System;
using UnityEngine;

namespace NXII.Battle
{
    public class SkillFlowController : BaseGraphOwner<Skill>, ISkillInfo
    {
        [HideInInspector] public Action OnStop;

        #region Tags

        [Name("Tag")] [SerializeField] [HideInInspector]
        public QKTagContainer tags;

        [Name("当此Skill存在时，拥有此tag的Skill无法被添加")] [SerializeField] [HideInInspector]
        public QKTagContainer blockToAddTags;

        [Name("当添加此 tag Skill时，移除当前Skill")] [SerializeField] [HideInInspector]
        public QKTagContainer addToRemoveTags;

        #endregion

        public SkillInfo Info { get; private set; }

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

        public void Init(Entity entity, SkillInfo skillInfo)
        {
            this.MySelf = entity;
            this.Info = skillInfo;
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
                this.OnInitComplete?.Invoke();
#if SKILL_DEBUG
                QUnity.Logger.Log($"技能{this.name} 初始化完成");
#endif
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
#if SKILL_DEBUG
                QUnity.Logger.Log($"技能{this.name}开始运行");
#endif
                this.CanBreak = true;
                this.CallStart();
                return true;
            }
            else
            {
                QUnity.Logger.LogError($"当前状态不正确: {this.State}，无法Fire技能{this.name}");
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
                try
                {
#if SKILL_DEBUG
                    QUnity.Logger?.Log($"技能{this.name}被中断，停止运行");
#endif
                    this.CanBreak = true;
                    this.CallEnd();
                    if (!interrupt)
                        this.OnStop?.Invoke();
                }
                catch (Exception e)
                {
                    QUnity.Logger?.LogError(e);
                }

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
