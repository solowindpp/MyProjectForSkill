using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class PlayerComboSystem : UpdateSystem
    {
        private Filter _filter;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<PlayerComboComponent>().Build();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in this._filter)
            {
                ref var comboComp = ref this.World.GetStash<PlayerComboComponent>().Get(entity);
                if (comboComp.ComboCount > 0 && (Time.time - comboComp.LastAttackTime) > comboComp.ComboResetTime)
                {
                    comboComp.ComboCount = 0;
                    comboComp.LastAttackTime = 0;
                }
            }
        }
    }
}
