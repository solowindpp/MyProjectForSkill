using NXII.Battle.FlowNodes.Actions;
using Scellecs.Morpeh;

namespace NXII.Battle.Flows
{
    /// <summary>
    /// 伤害前处理数据结构
    /// </summary>
    public struct BeforeHurtData
    {
        public Entity Fire;
        public AttackMethod AttackMethod;
        public Entity Target;
        public HurtType HurtType;
        public int AtkAddition;
        public float CritAddition;
        public float CritDamageAddition;
        public bool OnlyUseBaseAtk;
        public bool CanCrit;
        public int Hurt;
        public bool IsCrit;
        public bool IsNoHurt;
    }

    /// <summary>
    /// 伤害处理数据结构
    /// </summary>
    public struct HurtingData
    {
        public Entity Fire;
        public Entity Target;
        public int Hurt;
        public bool IsCrit;
        public bool IsDie;
    }

    /// <summary>
    /// 伤害后处理数据结构
    /// </summary>
    public struct AfterHurtData
    {
        public Entity Fire;
        public Entity Target;
        public HurtType HurtType;
        public int Hurt;
        public float DizzinessAddition;
        public bool IsCrit;
        public bool IsDie;
        public int SkillType;
    }

    /// <summary>
    /// 攻击数据结构
    /// </summary>
    public struct AttackData
    {
        public Entity Fire;
        public AttackMethod AttackMethod;
        public Entity Target;
        public HurtType HurtType;
        public int AtkAddition;
        public float CritAddition;
        public float CritDamageAddition;
        public float DizzinessAddition;
        public bool OnlyUseBaseAtk;
        public bool CanCrit;
        public bool IsCrit;
        public bool IsDie;
        public int SkillType;
    }
}