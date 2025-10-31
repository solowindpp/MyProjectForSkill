using NXII.Battle.FlowNodes.Actions;
using Scellecs.Morpeh;

namespace NXII.Battle.Flows
{
    /// <summary>
    /// 伤害前处理
    /// </summary>
    public interface IBeforeHurtFlow
    {
        bool OnBeforeHurt(ref BeforeHurtData data);
    }

    /// <summary>
    /// 伤害处理
    /// </summary>
    public interface IHurtingFlow
    {
        bool OnHurting(ref HurtingData data);
    }

    /// <summary>
    /// 伤害后处理
    /// </summary>
    public interface IAfterHurtFlow
    {
        bool OnAfterHurt(ref AfterHurtData data);
    }
}
