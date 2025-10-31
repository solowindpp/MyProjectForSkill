using System;
using NXII.Battle.Controls;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    /// 角色技能组件
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct PlayerSkillComponent : IComponent, IDisposable
    {
        public PlayerSkillController Controller;

        public void Dispose()
        {
            if (this.Controller != null)
            {
                this.Controller.Dispose();
            }
        }
    }
}
