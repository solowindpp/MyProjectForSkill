using System;
using NodeCanvas.Framework;
using NXII;
using NXII.Battle;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions.ExitConditions
{
    [Name("检查目标距离")]
    public class DistanceExitCondition : ExitConditionTask
    {
        [Name("目标距离")]
        public BBParameter<float> _targetDistance = 5.0f;

        [Name("比较类型")]
        public BBParameter<ECompareOperator> _compareType = ECompareOperator.GreaterThan;

        private BaseActionTask _actionTask;
        private bool _isInitialized;

        public override void Initialize(ActionTask actionTask)
        {
            _actionTask = actionTask as BaseActionTask;
            _isInitialized = true;

            if (_actionTask != null)
            {
                ref var startRunawayPositionComp = ref ECSHelper.Instance.StartRunawayPositionStash.AddOrGet(_actionTask.agent);
                startRunawayPositionComp.StartRunawayPosition = ECSHelper.Instance.PositionStash.Get(_actionTask.agent).position;
            }
        }

        public override bool ShouldExit()
        {
            if (!_isInitialized
                || _actionTask == null
                || _actionTask == null
                || !ECSHelper.Instance.StartRunawayPositionStash.Has(_actionTask.agent))
                return false;

            var self = _actionTask.agent;
            if (self.Id == 0 || !self.IsAlive() || ECSHelper.Instance.DieTagStash.Has(self))
                return false;

            if (!ECSHelper.Instance.TargetStash.Has(self) || !ECSHelper.Instance.PositionStash.Has(self))
                return false;

            var selfPos = ECSHelper.Instance.PositionStash.Get(self).position;
            var targetPos = ECSHelper.Instance.StartRunawayPositionStash.Get(self).StartRunawayPosition;
            var currentDistance = Vector3.Distance(selfPos, targetPos);
            var targetDistance = _targetDistance.GetValue();

            return CompareValues(currentDistance, targetDistance, _compareType.value);
        }

        public override void Reset()
        {
            _isInitialized = false;

            if (_actionTask != null) ECSHelper.Instance.StartRunawayPositionStash.Remove(_actionTask.agent);
        }

        private bool CompareValues(float currentValue, float compareValue, ECompareOperator compareOperator)
        {
            const float epsilon = 1e-6f; // 浮点数比较的误差范围

            return compareOperator switch
            {
                ECompareOperator.GreaterThan => currentValue > compareValue,
                ECompareOperator.GreaterThanOrEqual => currentValue >= compareValue - epsilon,
                ECompareOperator.LessThan => currentValue < compareValue,
                ECompareOperator.LessThanOrEqual => currentValue <= compareValue + epsilon,
                ECompareOperator.Equal => Math.Abs(currentValue - compareValue) < epsilon,
                ECompareOperator.NotEqual => Math.Abs(currentValue - compareValue) >= epsilon,
                _ => false
            };
        }
    }
}
