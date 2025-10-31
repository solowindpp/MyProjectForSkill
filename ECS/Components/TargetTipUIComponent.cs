using GameMain.Scripts.NXII.UI.TargetTipUI;
using QkFramework.Systems.UI;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct TargetTipUIComponent : IComponent
    {
        public BaseView View;

        public bool IsShow;
    }
}
