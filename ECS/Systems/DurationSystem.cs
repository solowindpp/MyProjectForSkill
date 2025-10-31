using NXII.Battle.ECS.Components;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class DurationSystem : UpdateSystem
    {
        private Filter _filter;
        private AutomaticArray<Entity> _willDels = new(5);

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<DurationComponent>().Build();
        }

        public override void OnUpdate(float deltaTime)
        {
            this._willDels.Clear();
            foreach (var entity in this._filter)
            {
                ref var durationComponent = ref ECSHelper.Instance.DurationStash.Get(entity);
                if (durationComponent.Value == 0) continue;
                if (durationComponent.StartTime == 0)
                {
                    durationComponent.StartTime = Time.time;
                    continue;
                }

                if (Time.time - durationComponent.StartTime >= durationComponent.Value)
                {
                    this._willDels.Add(entity);
                }
            }

            for (int i = this._willDels.Count - 1; i >= 0; i--)
            {
                var entity = this._willDels[i];
                World.Default.RemoveEntity(entity);
            }
        }
    }
}
