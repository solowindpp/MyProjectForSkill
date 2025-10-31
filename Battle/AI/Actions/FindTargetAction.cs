using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace HotFix.Battle.BTree
{
    [Name("寻找目标")]
    [Category("QUnity")]
    public class FindTargetAction : BaseActionTask
    {
        [SerializeField]
        public BBParameter<float> Distance = new();

        [LayerMask]
        public int Layer;

        [TagField]
        public string Tag;

        private Filter _filter;

        protected override string info
        {
            get { return "寻找目标"; }
        }

        protected override void OnExecute()
        {
            var self = this.agent;
            if (self.Id == 0)
            {
                this.EndAction(false);
                return;
            }

            ref var hasTargetComp = ref ECSHelper.Instance.TargetStash.AddOrGet(self);
            if (hasTargetComp.HasTarget())
            {
                this.EndAction(true);
                return;
            }

            var selfPosition = ECSHelper.Instance.PositionStash.Get(self).position;
            var minDistance = float.MaxValue;
            var target = default(Entity);

            if (ECSHelper.Instance.DistanceWithPlayerStash.Has(self))
            {
                var distanceWithPlayerComp = ECSHelper.Instance.DistanceWithPlayerStash.Get(self);

                for (var i = 0; i < distanceWithPlayerComp.Player.Count; i++)
                {
                    var player = distanceWithPlayerComp.Player[i];
                    var distance = distanceWithPlayerComp.Distance[i];

                    if (player.Id == 0) continue;
                    if (distance <= minDistance)
                    {
                        minDistance = distance;
                        target = player;
                    }
                }
            }
            else
            {
                _filter ??= World.Default?.Filter.With<PlayerTag>().With<IdComponent>().With<PositionComponent>().Build();

                foreach (var entity in _filter)
                {
                    var targetPosition = ECSHelper.Instance.PositionStash.Get(entity).position;
                    var distance = Vector3.Distance(selfPosition, targetPosition);

                    if (distance <= minDistance)
                    {
                        minDistance = distance;
                        target = entity;
                    }
                }
            }

            if (!target.IsAlive() || minDistance > Distance.GetValue() || ECSHelper.Instance.DieTagStash.Has(target))
            {
                this.EndAction(false);
                return;
            }

            hasTargetComp.Target = target;

            this.EndAction(true);
        }
    }
}
