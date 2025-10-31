using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct DistanceWithPlayerComponent : IComponent
    {
        public AutomaticArray<Entity> Player;
        public AutomaticArray<float> Distance;

        public float GetDistance(Entity player)
        {
            for (int i = 0; i < this.Player.Count; i++)
            {
                var p = this.Player[i];
                if (p.Id == player.Id)
                {
                    return Distance[i];
                }
            }

            return 99999f;
        }
    }
}
