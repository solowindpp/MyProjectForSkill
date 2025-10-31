using System.Collections.Generic;
using QkFramework;

namespace NXII.Battle.Controls
{
    /// <summary>
    /// 玩家基本技能控制器
    /// </summary>
    public class PlayerBaseSkillController : BasePlayerSkillController
    {
        public List<SkillInfo> Skills { get; private set; } = new();

        internal PlayerBaseSkillController(IPlayerSkillController controller) : base(controller)
        {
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
        }

        /// <summary>
        /// 卸载技能
        /// </summary>
        /// <param name="skillId"></param>
        public void Unload(int skillId)
        {
            SkillInfo willUnloadSkill = null;
            foreach (var skill in this.Skills)
            {
                if (skill.Id == skillId)
                {
                    willUnloadSkill = skill;
                    break;
                }
            }

            if (willUnloadSkill == null)
            {
                QUnity.Logger.LogError($"[PlayerBaseSkillController] No skill found with id: {skillId}");
                return;
            }

            this.Skills.Remove(willUnloadSkill);
            this.Controller.ReleaseSkill(willUnloadSkill);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (var skill in this.Skills)
                {
                    this.Controller.ReleaseSkill(skill);
                }

                this.Skills.Clear();
            }

            base.Dispose(disposing);
        }
    }
}
