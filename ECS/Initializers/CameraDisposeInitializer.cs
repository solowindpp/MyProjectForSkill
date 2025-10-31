using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class CameraDisposeInitializer : IInitializer
    {
        public World World { get; set; }

        public void OnAwake()
        {
            ECSHelper.Instance.CameraStash.AsDisposable();
        }

        public void Dispose()
        {

        }
    }
}
