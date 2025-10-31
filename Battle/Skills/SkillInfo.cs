using System;
using NXII.Battle.ECS;
using NXII.Configs;
using QkFramework;
using QkFramework.Systems.Api.Pool;

namespace NXII.Battle
{
    public class SkillInfo : IEquatable<SkillInfo>
    {
        /// <summary>
        /// 技能id
        /// </summary>
        public int Id;

        public string Asset;

        /// <summary>
        /// 配置表
        /// </summary>
        public SkillConfig Config;

        /// <summary>
        /// Cd时间
        /// </summary>
        public float Cd;

        /// <summary>
        /// 间隔时间内 可触发连招
        /// </summary>
        public float ComboTime;

        /// <summary>
        /// 技能开始时间
        /// </summary>
        public float StartTime;

        /// <summary>
        /// 技能结束时间
        /// </summary>
        public float EndTime;

        /// <summary>
        /// 技能状态
        /// </summary>
        public SkillState State;

        public SkillFlowController FlowController;
        public ISpawnGameObject Spawn;

        /// <summary>
        /// 技能类型
        /// </summary>
        public SkillType @SkillType;

        /// <summary>
        /// 所属灵魂配件id
        /// </summary>
        public int SoulEquipId;

        /// <summary>
        /// 资源加载器
        /// </summary>
        public IAssetLoader AssetLoader;

        /// <summary>
        /// 卸载技能
        /// </summary>
        public void Unload()
        {
            if (this.FlowController != null)
            {
                this.FlowController.InterruptStop();
                this.FlowController.Release();
                this.Spawn.Restore();
            }
            else
            {
                QUnity.Logger.LogError($"SkillInfo Unload Error: FlowController is null for skill ID {Id}");
            }
        }

        public bool Equals(SkillInfo other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Id == other.Id;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((SkillInfo)obj);
        }

        public override int GetHashCode()
        {
            return Id;
        }
    }
}
