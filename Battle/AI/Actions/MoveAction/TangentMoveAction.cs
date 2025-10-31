using GameMain.Scripts.NXII.Helpers;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.AI;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("切线移动")]
    [Category("QUnity")]
    public class TangentMoveAction : BaseMoveAction
    {
        [Name("最终半径")]
        public BBParameter<float> targetRadius = 3f;

        [Name("初始半径")]
        public BBParameter<float> initialRadius = 6f;

        [Name("半径衰减")]
        public BBParameter<float> radiusDecay = 0.5f;

        [Name("最大移动距离")]
        public BBParameter<float> maxMoveDistance = 5f;

        [Name("最大移动次数")]
        public BBParameter<int> maxMoveCount = 10;

        [Name("移动后等待时间")]
        public BBParameter<float> waitTimeAfterMove = 0.5f;

        [Name("是否必定反向")]
        public BBParameter<bool> isAlwaysReverse = false;

        private bool _isMoving;
        private int _currentMoveCount;
        private bool _isClockwise;
        private bool _isFirstMove;
        private bool _isWaiting;
        private float _waitTimer;
        private float _currentRadius;

        protected override string info => "切线移动";

        protected override int GetTargetStateType()
        {
            return EStates.TangentMove;
        }

        protected override void OnExecute()
        {
            base.OnExecute(); // 写入通用参数到黑板

            var self = this.agent;

            if (!ValidateComponents(self))
            {
                this.EndAction(false);
                return;
            }

            // 将所有参数写入黑板
            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                hsmComp.hsm.Blackboard.Set("targetRadius", targetRadius.GetValue());
                hsmComp.hsm.Blackboard.Set("initialRadius", initialRadius.GetValue());
                hsmComp.hsm.Blackboard.Set("radiusDecay", radiusDecay.GetValue());
                hsmComp.hsm.Blackboard.Set("maxMoveDistance", maxMoveDistance.GetValue());
                hsmComp.hsm.Blackboard.Set("maxMoveCount", maxMoveCount.GetValue());
                hsmComp.hsm.Blackboard.Set("waitTimeAfterMove", waitTimeAfterMove.GetValue());
                hsmComp.hsm.Blackboard.Set("isAlwaysReverse", isAlwaysReverse.GetValue());
                hsmComp.hsm.Blackboard.Set("stopDistanceThreshold", 0.5f);
                
                // 切换到TangentMove状态
                hsmComp.hsm.ChangeState(EStates.TangentMove);
            }

            _isMoving = true;
        }

        protected override bool ValidateComponents(Entity self)
        {
            var result = base.ValidateComponents(self) && ECSHelper.Instance.TargetStash.Has(self);
            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);

            return result &&
                   hasTargetComp.HasTarget() &&
                   !ECSHelper.Instance.DieTagStash.Has(hasTargetComp.Target) &&
                   ECSHelper.Instance.PositionStash.Has(hasTargetComp.Target);
        }

    }
}
