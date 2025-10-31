using Cysharp.Threading.Tasks;
using NXII.Battle.ECS;
using NXII.Configs;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.Pool;
using QkFramework.Utils;
using Scellecs.Morpeh;

namespace NXII.Battle.Controls
{
    /// <summary>
    /// 灵魂配件控制器
    /// </summary>
    public class SoulEquipController : SingletonClass<SoulEquipController>
    {
        [Inject] public IMDBSystem MdbSystem { get; set; }
        [Inject] public IReferencePoolSystem PoolSystem { get; set; }

        public SoulEquipController()
        {
            QUnity.That.Inject(this);
        }

        #region 加载

        /// <summary>
        /// 加载灵魂配件
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="data"></param>
        public async UniTask<bool> LoadSoulEquip(Entity entity, SoulEquipData data)
        {
            if (entity.Id == 0) return false;

            var maiSkillConfing = this.MdbSystem.GetRow<SkillConfig>(data.MainSkill);
            if (maiSkillConfing == null)
            {
                QUnity.Logger.LogError($"LoadSkill: SkillConfig not found for ID {data.MainSkill}");
                return false;
            }

            //加载灵魂配件
            await this.LoadSkill(entity, maiSkillConfing, (SkillType)maiSkillConfing.Type, data.Config.ID);
            foreach (var skillId in data.RandSkills)
            {
                var config = this.MdbSystem.GetRow<SkillConfig>(skillId);
                if (config == null)
                {
                    QUnity.Logger.LogError($"LoadSkill: SkillConfig not found for ID {skillId}");
                    continue;
                }

                await this.LoadSkill(entity, config, (SkillType)maiSkillConfing.Type, data.Config.ID);
            }

            return true;
        }

        private async UniTask<bool> LoadSkill(Entity entity, SkillConfig config, SkillType skillType, int soulEquipId)
        {
            SkillInfo skill = new()
            {
                Id = config.ID,
                Asset = config.Asset,
                StartTime = 0,
                ComboTime = config.ComboTime,
                Cd = config.Cd,
                State = SkillState.None,
                SkillType = skillType,
                SoulEquipId = soulEquipId,
                Config = config
            };

            if ((SkillType)config.Type == SkillType.Special)
            {
                this.AddSpecialSkill(entity, skill);
            }
            else if ((SkillType)config.Type == SkillType.Dash)
            {
                this.AddDashSkill(entity, skill);
            }
            else
            {
                if (config.ChildType == 0)
                {
                    this.AddNoneSkill(entity, skill);
                }
                else
                {
                    switch ((SkillType)config.Type)
                    {
                        case SkillType.None:
                            this.AddNoneSkill(entity, skill);
                            break;
                        case SkillType.BigSkill:
                            // this.AddBigSkill(entity, skill, config);
                            break;
                        case SkillType.Weapon:
                            this.AddWeaponSkill(entity, skill, config);
                            break;
                    }
                }
            }
            await UniTask.CompletedTask;
            return true;
        }

        /// <summary>
        /// 添加Y技
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skill"></param>
        private void AddSpecialSkill(Entity entity, SkillInfo skill)
        {
            ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            if (skill.Config.ChildType == 0)
            {
                skillComp.Controller.Special.Add(skill);
            }
            else
            {
                skillComp.Controller.Special.AddNew(skill);
            }

        }

        /// <summary>
        /// 添加无类型技能
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skill"></param>
        private void AddNoneSkill(Entity entity, SkillInfo skill)
        {
            ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            skillComp.Controller.Base.Add(skill);
        }

        /// <summary>
        /// 添加新的瞬闪技能
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skill"></param>
        private void AddDashSkill(Entity entity, SkillInfo skill)
        {
            ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            if (skill.Config.ChildType == 0)
            {
                skillComp.Controller.Dodge.Add(skill);
            }
            else
            {
                skillComp.Controller.Dodge.AddNew(skill);
            }
        }


        /// <summary>
        /// 添加武器技能
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skill"></param>
        /// <param name="config"></param>
        private void AddWeaponSkill(Entity entity, SkillInfo skill, SkillConfig config)
        {
            ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            skillComp.Controller.Normal.AddNew(skill, config.Index);
        }

        #endregion

        #region 卸载

        /// <summary>
        /// 卸载灵魂配件
        /// </summary>
        /// <param name="data"></param>
        public void UnloadSoulEquip(Entity entity, SoulEquipData data)
        {
            if (entity.Id == 0) return;
            // 卸载灵魂配件
            // 这里可以添加具体的卸载逻辑
            this.UnloadSkill(entity, data.MainSkill);
            foreach (var skillId in data.RandSkills)
            {
                this.UnloadSkill(entity, skillId);
            }
        }

        /// <summary>
        /// 卸载技能
        /// </summary>
        /// <param name="skillId"></param>
        private void UnloadSkill(Entity entity, int skillId)
        {
            var skillConfig = this.MdbSystem.GetRow<SkillConfig>(skillId);
            if ((SkillType)skillConfig.Type == SkillType.Special)
            {
                this.UnloadSpecialSkill(entity, skillId);
            }
            else if ((SkillType)skillConfig.Type == SkillType.Dash)
            {
                this.UnloadDashSkill(entity, skillId);
            }
            else
            {
                if (skillConfig.ChildType == 0)
                {
                    this.UnloadNoneSkill(entity, skillId);
                }
                else
                {
                    switch ((SkillType)skillConfig.Type)
                    {
                        case SkillType.None:
                            this.UnloadNoneSkill(entity, skillId);
                            break;
                        case SkillType.BigSkill:
                            // this.UnloadPassiveSkill(entity, skillId);
                            break;
                        case SkillType.Weapon:
                            this.UnloadWeaponSkill(entity, skillId);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// 卸载无类型 技能
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skillId"></param>
        private void UnloadNoneSkill(Entity entity, int skillId)
        {
            ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            skillComp.Controller.Base.Unload(skillId);
        }

        /// <summary>
        /// 卸载武器技能
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skillId"></param>
        private void UnloadWeaponSkill(Entity entity, int skillId)
        {
            ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            skillComp.Controller.Normal.Unload(skillId);
        }

        /// <summary>
        /// 卸载特殊技能
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skillId"></param>
        private void UnloadSpecialSkill(Entity entity, int skillId)
        {
            ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            skillComp.Controller.Special.Unload(skillId);
        }

        /// <summary>
        /// 卸载瞬闪技能
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="skillId"></param>
        private void UnloadDashSkill(Entity entity, int skillId)
        {
            ref var skillComp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
            skillComp.Controller.Dodge.Unload(skillId);
        }

        #endregion

        /// <summary>
        /// 获取佩戴的魂装备类型数量
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>（有根之灵，无根之灵，无属性）</returns>
        public (int, int, int) GetSoulEquipTypeCount(Entity entity)
        {
            int x = 0; //有根之灵
            int y = 0; //无根之灵
            int z = 0; //无属性
            ref var comp = ref ECSHelper.Instance.SoulEquipStash.Get(entity);
            foreach (var data in comp.SoulEquipments)
            {
                switch ((FaithType)data.Config.MainTag)
                {
                    case FaithType.None:
                        z++;
                        break;
                    case FaithType.Roots:
                        x++;
                        break;
                    case FaithType.Rootless:
                        y++;
                        break;
                }
            }

            return (x, y, z);
        }

        /// <summary>
        /// 获取佩戴的魂装备类型数量
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="mainAttrType"></param>
        /// <returns>（有根之灵，无根之灵，无属性）</returns>
        public (int, int, int) GetSoulEquipTypeCount(Entity entity, SoulEquipMainAttrType mainAttrType)
        {
            int x = 0; //有根之灵
            int y = 0; //无根之灵
            int z = 0; //无属性
            ref var comp = ref ECSHelper.Instance.SoulEquipStash.Get(entity);
            foreach (var data in comp.SoulEquipments)
            {
                if (data == null || data.EquipType != mainAttrType) continue;
                switch ((FaithType)data.Config.MainTag)
                {
                    case FaithType.None:
                        z++;
                        break;
                    case FaithType.Roots:
                        x++;
                        break;
                    case FaithType.Rootless:
                        y++;
                        break;
                }
            }

            return (x, y, z);
        }
    }
}
