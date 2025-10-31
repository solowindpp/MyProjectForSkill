using Morpeh.Mirror;
using Scellecs.Morpeh;
using UnityEngine;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 位置组件
    /// </summary>
    [NetworkComponent]
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct PositionComponent : IComponent
    {
        [NetworkField] public Vector3 position; // 位置
        public ECSGameObjectSyncType SyncType; // 同步类型
    }
}
