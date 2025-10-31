using QkFramework.Utils;
using Scellecs.Morpeh;

namespace NXII.Battle.Controls
{
    public interface IPlayerSkillController
    {
        /// <summary>
        /// 销毁技能
        /// </summary>
        /// <param name="skillInfo"></param>
        void ReleaseSkill(SkillInfo skillInfo);

        Entity @Entity { get; }
    }


    public class PlayerSkillController : DisposableObject, IPlayerSkillController
    {
        public Entity @Entity { get; private set; }

        /// <summary>
        /// 瞬闪
        /// </summary>
        public DodgePlayerSkillController Dodge { get; private set; }

        /// <summary>
        /// 普通攻击
        /// </summary>
        public WeaponSkillController Normal { get; private set; }

        /// <summary>
        /// 基本技能
        /// </summary>
        public PlayerBaseSkillController Base { get; private set; }

        /// <summary>
        /// 大招技能
        /// </summary>
        public BigSkillController Big { get; private set; }

        /// <summary>
        /// 特殊技能，Y技
        /// </summary>
        public SpecialSkillController Special { get; private set; }

        /// <summary>
        /// 血瓶技能控制器
        /// </summary>
        public HealthVialSkillController HealthVial { get; private set; }

        public PlayerSkillController(Entity entity)
        {
            this.Entity = entity;
            this.Dodge = new DodgePlayerSkillController(this);
            this.Normal = new WeaponSkillController(this);
            this.Base = new PlayerBaseSkillController(this);
            this.Big = new BigSkillController(this);
            this.Special = new SpecialSkillController(this);
            this.HealthVial = new HealthVialSkillController(this);
        }

        /// <summary>
        /// 销毁技能
        /// </summary>
        /// <param name="skillInfo"></param>
        public void ReleaseSkill(SkillInfo skillInfo)
        {
            if (skillInfo == null) return;
            if (skillInfo.State == SkillState.Loading)
            {
                //将状态改为销毁
                skillInfo.State = SkillState.Destroy;
            }
            else
            {
                skillInfo.FlowController?.InterruptStop();
                skillInfo.FlowController?.Release();
                skillInfo.Spawn.Restore();
                skillInfo = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Base.Dispose();
                this.Dodge.Dispose();
                this.Normal.Dispose();
                this.Big.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
