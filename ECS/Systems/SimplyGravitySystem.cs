using Unity.IL2CPP.CompilerServices;
using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public class SimplyGravitySystem : FixedUpdateSystem
    {
        private Filter _filter;
        private Stash<SimplyGravityComponent> _simplyGravityStash;
        private Stash<ViewComponent> _viewStash;

        private const float Gravity = -9.8f;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<SimplyGravityComponent>().With<ViewComponent>().Build();
            this._simplyGravityStash = this.World.GetStash<SimplyGravityComponent>();
            this._viewStash = this.World.GetStash<ViewComponent>();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in _filter)
            {
                ref var simplyGravityComp = ref _simplyGravityStash.Get(entity);
                var viewComp = _viewStash.Get(entity);

                if (viewComp.View is Player player)
                {
                    if (!player.CController.enabled)
                    {
                        continue;
                    }

                    simplyGravityComp.IsOnGround = player.CController.isGrounded;
                    if (simplyGravityComp.IsOnGround && simplyGravityComp.YVelocity.y < 0)
                    {
                        simplyGravityComp.YVelocity.y = -2f;
                    }

                    simplyGravityComp.YVelocity.y += Gravity * deltaTime;

                    player.CController.Move(simplyGravityComp.YVelocity * deltaTime);
                    // Debug.Log($"player pos:{player.transform.position}, velocity:{player.CController.velocity}");
                }
            }
        }
    }
}