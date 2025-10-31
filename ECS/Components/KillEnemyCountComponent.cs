using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 章节信息组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct KillEnemyCountComponent : IComponent
    {
        public int AreaKillAnyCount; // 当前地块击杀任意敌人数量
    }
}
