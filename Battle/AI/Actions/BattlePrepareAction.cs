using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("战斗准备")]
    [Category("QUnity")]
    public class BattlePrepareAction : BaseActionTask
    {
        [Name("持续时间(秒)")]
        public BBParameter<float> Duration = 1f;
        [Name("动画名(可空)")]
        public BBParameter<string> AnimationName = string.Empty;
        [Name("混入时间(秒)")]
        public BBParameter<float> BlendInTime = 0.23f;

        protected override string info => $"战斗准备: {AnimationName.value} ({Duration.value}s)";

        protected override void OnExecute()
        {
            var self = this.agent;
            if (!ValidateComponents())
            {
                EndAction(false);
                return;
            }

            ref var comp = ref ECSHelper.Instance.ReadyToBattleStash.AddOrGet(self);
            comp.Duration = Duration.value;
            comp.AnimationName = AnimationName.value;
            comp.BlendInTime = BlendInTime.value;

            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                hsmComp.hsm.ChangeStateForce(EStates.READYTOBATTLE);
            }
            else
            {
                EndAction(false);
            }
        }

        protected override void OnUpdate()
        {
            var self = this.agent;
            if (!ValidateComponents())
            {
                EndAction(false);
                return;
            }

            var stateComp = ECSHelper.Instance.StateStash.Get(self);
            if (stateComp.state != EStates.READYTOBATTLE)
            {
                EndAction(true);
                return;
            }
        }

        private bool ValidateComponents()
        {
            return ECSHelper.Instance.PositionStash.Has(this.agent) &&
                   ECSHelper.Instance.RotationStash.Has(this.agent) &&
                   ECSHelper.Instance.NavMeshAgentStash.Has(this.agent) &&
                   ECSHelper.Instance.HsmStash.Has(this.agent) &&
                   ECSHelper.Instance.StateStash.Has(this.agent) &&
                   this.agent.IsAlive() &&
                   ECSHelper.Instance.TargetStash.Has(this.agent) &&
                   ECSHelper.Instance.TargetStash.Get(this.agent).HasTarget();
        }
    }
}
