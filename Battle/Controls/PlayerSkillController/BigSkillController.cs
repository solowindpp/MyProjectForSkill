using QkFramework;

namespace NXII.Battle.Controls
{
    /// <summary>
    /// 大招控制器
    /// </summary>
    public class BigSkillController : BasePlayerSkillController
    {
        internal BigSkillController(IPlayerSkillController controller) : base(controller)
        {
        }

        /// <summary>
        /// 普通技能
        /// </summary>
        public SkillInfo[] WeaponSkills { get; private set; }

        /// <summary>
        /// 大招
        /// </summary>
        public SkillInfo BigSkill { get; private set; }


        /// <summary>
        /// 小技能
        /// </summary>
        public SkillInfo SmallSkill { get; private set; }

        /// <summary>
        /// 添加默认的瞬闪技能
        /// </summary>
        /// <param name="skill"></param>
        public void AddBig(SkillInfo skill)
        {
            if (this.BigSkill != null)
            {
                QUnity.Logger.LogError($"[AddBig] Faild, 已存在大招技能{skill.Id}!");
                return;
            }

            this.BigSkill = skill;
            //加载技能
            this.StartLoad(skill);
        }

        /// <summary>
        /// 添加小技能
        /// </summary>
        /// <param name="skill"></param>
        public void AddSmall(SkillInfo skill)
        {
            if (this.SmallSkill != null)
            {
                QUnity.Logger.LogError($"[AddSmaill] Faild, 已存在小技能{skill.Id}!");
                return;
            }

            this.SmallSkill = skill;
            //加载技能
            this.StartLoad(skill);
        }


        /// <summary>
        /// 添加新的普攻技能
        /// </summary>
        /// <param name="skill"></param>
        /// <param name="index"></param>
        public void AddWeapon(SkillInfo skill, int index)
        {
            if (this.WeaponSkills == null)
            {
                this.WeaponSkills = new SkillInfo[index + 1];
                this.WeaponSkills[index] = skill;
            }
            else if (index >= this.WeaponSkills.Length)
            {
                //扩展数组
                var newSkills = new SkillInfo[index + 1];
                for (int i = 0; i < this.WeaponSkills.Length; i++)
                {
                    newSkills[i] = this.WeaponSkills[i];
                }

                newSkills[index] = skill;
                this.WeaponSkills = newSkills;
            }
            else
            {
                var oldSkillInfo = this.WeaponSkills[index];
                this.Controller.ReleaseSkill(oldSkillInfo);
                this.WeaponSkills[index] = skill;
            }

            //加载技能
            this.StartLoad(skill);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (this.BigSkill != null)
                {
                    this.Controller.ReleaseSkill(this.BigSkill);
                    this.BigSkill = null;
                }

                if (this.SmallSkill != null)
                {
                    this.Controller.ReleaseSkill(this.SmallSkill);
                    this.SmallSkill = null;
                }

                if (this.WeaponSkills != null)
                {
                    foreach (var skill in this.WeaponSkills)
                    {
                        this.Controller.ReleaseSkill(skill);
                    }

                    this.WeaponSkills = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}
