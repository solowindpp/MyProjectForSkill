using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    public struct Talent
    {
        // 天赋节点ID
        public int NodeID;

        // 是否解锁
        public bool IsUnlocked;

        // 选择索引
        public int Index;
        
        // 技能ID
        public int[] Skills;
    }
    
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct FurnaceTalentListComponent : IComponent
    {
        public Talent[] Talents;
    }
}