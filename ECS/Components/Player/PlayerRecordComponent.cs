using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 战斗记录组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct PlayerRecordComponent : IComponent
    {
        public int[] DropEquipCount; // 掉落装备数量,0:所有品质,>0:指定品质
        public int[] DropWeaponCount; // 掉落武器数量,0:所有品质,>0:指定品质
    }
}
