using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class PlayerSkillDisposeInitializer : IInitializer
    {
        public World World { get; set; }

        public void OnAwake()
        {
            ECSHelper.Instance.PlayerSkillStash.AsDisposable();
        }

        public void Dispose()
        {

        }
    }
}
