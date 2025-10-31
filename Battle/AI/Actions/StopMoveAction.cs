using NodeCanvas.Framework;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.BTree
{
    [Name("待机")]
    [Category("QUnity")]
    public class StopMoveAction : BaseActionTask
    {
        public BBParameter<bool> ReturnToIdle = true;

        protected override string info => ReturnToIdle.value ? "待机" : "停止移动";

        protected override void OnExecute()
        {
            var self = this.agent;

            if (ECSHelper.Instance.StateStash.Has(self))
            {
                var stateComp = ECSHelper.Instance.StateStash.Get(self);
                if (stateComp.state == EStates.IDLE)
                {
                    EndAction();
                    return;
                }
            }

            if (ECSHelper.Instance.HsmStash.Has(self) && ReturnToIdle.value)
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);

                hsmComp.hsm.ChangeState(EStates.IDLE);
            }

            Move(self, Vector3.zero);
            EndAction();
        }

        private void Move(Entity self, Vector3 targetPosition)
        {
            //移动
            if (ECSHelper.Instance.ViewStash.Has(self))
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(self);
                (viewComp.View as Monster).Move(targetPosition);
            }
        }
    }
}
