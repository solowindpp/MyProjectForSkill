using QkFramework.Systems.Api.Pool;
using Scellecs.Morpeh;
using System;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    ///  Avatar 组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct AvatarComponent : IComponent,IDisposable
    {
        public ISpawnGameObject Spawn;

        public void Dispose()
        {
            if (Spawn != null)
            {
                Spawn.Restore();
                Spawn = null;
            }
        }
    }
}
