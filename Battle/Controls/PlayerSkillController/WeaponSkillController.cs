using System.Collections.Generic;
using QkFramework;
using UnityEngine;

namespace NXII.Battle.Controls
{
    /// <summary>
    /// 普攻攻击控制器
    /// </summary>
    public class WeaponSkillController : BasePlayerSkillController
    {
        /// <summary>
        /// 攻击序号
        /// </summary>
        public int Index;

        /// <summary>
        /// 结束时间
        /// </summary>
        public float EndTime { get; private set; }

        public SkillInfo[] Skills { get; private set; }

        /// <summary>
        /// 灵魂配件替换后的新技能
        /// </summary>
        public SkillInfo[] SkillsNew { get; private set; }

        /// <summary>
        /// 非动作类 武器技能
        /// </summary>
        public List<SkillInfo> BaseSkill { get; private set; } = new();


        internal WeaponSkillController(IPlayerSkillController controller) : base(controller)
        {
        }

        /// <summary>
        /// 刷新普攻技能
        /// </summary>
        /// <param name="skills"></param>
        public void FreshDefault(SkillInfo[] skills)
        {
            if (skills.Length == 0) return;
            if (Skills != null)
            {
                //销毁旧的普攻技能
                for (int i = this.Skills.Length - 1; i >= 0; i--)
                {
                    var skillInfo = this.Skills[i];
                    this.Controller.ReleaseSkill(skillInfo);
                }
            }

            this.Skills = skills;
            foreach (var skill in skills)
            {
                if (skill == null)
                {
                    QUnity.Logger.LogError($" [PlayerSkillController] NormalAttackSkills contains null skillInfo.");
                    continue;
                }

                this.StartLoad(skill);
            }
        }

        /// <summary>
        /// 添加新的普攻技能
        /// </summary>
        /// <param name="skill"></param>
        /// <param name="index"></param>
        public void AddNew(SkillInfo skill, int index)
        {
            if (index == -1)
            {
                //非动作 武器技能
                if (this.BaseSkill.Contains(skill))
                {
                    QUnity.Logger.LogError($"添加技能错误，已包含此技能");
                    return;
                }
                this.BaseSkill.Add(skill);
            }
            else
            {
                if (this.SkillsNew == null)
                {
                    this.SkillsNew = new SkillInfo[index + 1];
                    this.SkillsNew[index] = skill;
                }
                else if (index >= this.SkillsNew.Length)
                {
                    //扩展数组
                    var newSkills = new SkillInfo[index + 1];
                    for (int i = 0; i < this.SkillsNew.Length; i++)
                    {
                        newSkills[i] = this.SkillsNew[i];
                    }

                    newSkills[index] = skill;
                    this.SkillsNew = newSkills;
                }
                else
                {
                    var oldSkillInfo = this.SkillsNew[index];
                    this.Controller.ReleaseSkill(oldSkillInfo);
                    this.SkillsNew[index] = skill;
                }
            }
            //加载技能
            this.StartLoad(skill);
        }

        /// <summary>
        /// 卸载 普攻技能
        /// </summary>
        /// <param name="skillId"></param>
        public void Unload(int skillId)
        {
            for (int i = this.SkillsNew.Length - 1; i >= 0; i--)
            {
                var skill = this.SkillsNew[i];
                if (skill == null) continue;
                if (skill.Id == skillId)
                {
                    //卸载技能
                    this.Controller.ReleaseSkill(skill);
                    this.SkillsNew[i] = null;
                    return;
                }
            }

            QUnity.Logger.LogError($"[UnloadNormalAttack]要卸载的技能不存在: {skillId}");
        }


        /// <summary>
        /// 普攻结束，需调用此方法
        /// </summary>
        public void AttackEnd()
        {
            this.EndTime = Time.time;
        }

        /// <summary>
        /// 获取当前的普攻技能
        /// </summary>
        /// <returns></returns>
        public override SkillInfo GetSkill()
        {
            return this.GetSkill(this.Index);
        }


        /// <summary>
        /// 获取指定 index的普攻技能
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public SkillInfo GetSkill(int index)
        {
            if (this.SkillsNew != null && index < this.SkillsNew.Length &&
                this.SkillsNew[index] != null)
            {
                return this.SkillsNew[index];
            }
            else if (this.Skills != null && index < this.Skills.Length)
            {
                return this.Skills[index];
            }
            else
            {
                QUnity.Logger.LogError($"[PlayerSkillController] GetNormalAttackSkill index out of range: {index}");
                return null;
            }
        }

        /// <summary>
        /// 普攻攻击连招数量
        /// </summary>
        public int Count
        {
            get
            {
                if (this.Skills != null && this.SkillsNew == null)
                {
                    return this.Skills.Length;
                }
                else if (this.SkillsNew != null && this.Skills != null)
                {
                    return this.SkillsNew.Length > this.Skills.Length
                        ? this.SkillsNew.Length
                        : this.Skills.Length;
                }
                else
                {
                    return 0;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (this.SkillsNew != null)
                {
                    foreach (var skill in this.SkillsNew)
                    {
                        if(skill==null)continue;
                        this.Controller.ReleaseSkill(skill);
                    }
                }
                if (this.Skills != null)
                {
                    foreach (var skill in this.Skills)
                    {
                        if(skill==null)continue;
                        this.Controller.ReleaseSkill(skill);
                    }

                }

                if (this.BaseSkill.Count > 0)
                {
                    foreach (var skill in this.BaseSkill)
                    {
                        if(skill==null)continue;
                        this.Controller.ReleaseSkill(skill);
                    }
                }
                this.SkillsNew = null;
                this.Skills = null;
            }
            base.Dispose(disposing);
        }
    }
}
