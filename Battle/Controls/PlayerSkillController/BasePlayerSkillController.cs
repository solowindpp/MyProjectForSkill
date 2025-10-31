using System;
using System.Collections.Generic;
using NXII.Battle.ECS;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using QkFramework.Utils;
using UnityEngine;

namespace NXII.Battle.Controls
{
    public abstract class BasePlayerSkillController : DisposableObject
    {
        protected IPlayerSkillController Controller { get; private set; }
        private IReferencePoolSystem _poolSystem;

        internal BasePlayerSkillController(IPlayerSkillController controller)
        {
            this.Controller = controller;
            this._poolSystem = QUnity.That.Get<IReferencePoolSystem>();
            QUnity.That.Inject(this);
        }

        protected void StartLoad(SkillInfo skill)
        {
            var loader = new AssetLoader<SkillInfo>(this._poolSystem, skill);
            skill.AssetLoader = loader;
            loader.StartLoad(0, skill.Asset, this.OnLoadCompleted);
        }

        private void OnLoadCompleted(SkillInfo skill, int index, ISpawnGameObject spawn)
        {
            try
            {
                skill.Spawn = spawn;
                if (skill.State == SkillState.Destroy)
                {
                    //已经被销毁
                    this.Controller.ReleaseSkill(skill);
                    return;
                }

                var flowController = spawn.Go.GetComponent<SkillFlowController>();
                flowController.Init(this.Controller.Entity, skill);
                skill.FlowController = flowController;
                skill.State = SkillState.Loaded;
            }
            catch (Exception e)
            {
                QUnity.Logger.LogError($"[PlayerSkillController]{e}");
            }
            finally
            {
                skill.AssetLoader.Dispose();
                skill.AssetLoader = null;
            }
        }

        /// <summary>
        /// CD 时长
        /// </summary>
        public float Cd { get; protected set; } = 0;

        public virtual SkillInfo GetSkill() => null;
    }

    /// <summary>
    /// 基本技能控制器基类
    /// </summary>
    public abstract class BaseNormalSkillController : BasePlayerSkillController
    {
        public SkillInfo Skill { get; private set; }
        public SkillInfo SkillNew { get; private set; }

        public List<SkillInfo> Skills { get; private set; } = new();


        internal BaseNormalSkillController(IPlayerSkillController controller) : base(controller)
        {
        }

        /// <summary>
        /// 技能是否准备好
        /// </summary>
        public bool IsReady
        {
            get
            {
                var skill = this.SkillNew ?? this.Skill;
                return skill != null && Time.time - skill.EndTime >= this.Cd;
            }
        }

        /// <summary>
        /// 添加默认特殊技能
        /// </summary>
        /// <param name="skill"></param>
        public void AddDefault(SkillInfo skill)
        {
            if (this.Skill != null)
            {
                this.Controller.ReleaseSkill(this.Skill);
            }

            this.Skill = skill;
            //加载技能
            this.StartLoad(skill);
            this.RefreshCd();
        }

        /// <summary>
        /// 添加新的特殊技能
        /// </summary>
        /// <param name="skill"></param>
        public void AddNew(SkillInfo skill)
        {
            if (this.SkillNew != null)
            {
                this.Controller.ReleaseSkill(this.SkillNew);
            }

            this.SkillNew = skill;
            //加载技能
            this.StartLoad(skill);
            this.RefreshCd();
        }

        /// <summary>
        /// 获取特殊技能
        /// </summary>
        /// <returns></returns>
        public override SkillInfo GetSkill()
        {
            return this.SkillNew ?? this.Skill;
        }

        /// <summary>
        /// 卸载 特殊技能
        /// </summary>
        /// <param name="skillId"></param>
        public void Unload(int skillId)
        {
            if (this.SkillNew != null && this.SkillNew.Id == skillId)
            {
                //卸载
                this.Controller.ReleaseSkill(this.SkillNew);
                this.SkillNew = null;
                this.RefreshCd();
                return;
            }
            else
            {
                for (int i = this.Skills.Count - 1; i >= 0; i--)
                {
                    var skill = this.Skills[i];
                    if (skill.Id == skillId)
                    {
                        this.Controller.ReleaseSkill(skill);
                        skill = null;
                        this.Skills.RemoveAt(i);
                        this.RefreshCd();
                        return;
                    }
                }
            }

            QUnity.Logger.LogError($"要卸载的技能{skillId} 不存在!");
        }

        /// <summary>
        /// 添加技能
        /// </summary>
        /// <param name="skill"></param>
        public void Add(SkillInfo skill)
        {
            if (this.Skills.Contains(skill))
            {
                QUnity.Logger.LogError(
                    $" [PlayerBaseSkillController] Skills already contains skillInfo with id: {skill.Id}");
                return;
            }

            this.Skills.Add(skill);
            this.StartLoad(skill);
            this.RefreshCd();
        }

        /// <summary>
        /// 刷新cd 时长
        /// </summary>
        private void RefreshCd()
        {
            float cd = 0;
            var skill = this.GetSkill();
            cd = skill.Cd;

            foreach (var s in this.Skills)
            {
                if (s.Cd > cd) cd = s.Cd;
            }

            this.Cd = cd;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (this.SkillNew != null)
                {
                    this.Controller.ReleaseSkill(this.SkillNew);
                    this.SkillNew = null;
                }

                if (this.Skill != null)
                {
                    this.Controller.ReleaseSkill(this.Skill);
                    this.Skill = null;
                }

                foreach (var skill in Skills)
                {
                    this.Controller.ReleaseSkill(skill);
                }

                this.Skills.Clear();
                this.Cd = 0;
            }

            base.Dispose(disposing);
        }
    }
}
