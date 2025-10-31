using System;
using HotFix.Battle.BTree;
using NodeCanvas.Framework;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using System.Linq;
using NXII;
using UnityEngine;


namespace HotFix.Battle.BTree
{
    [Name("检查目标距离")]
    [Category("QUnity")]
    public class CheckDistanceCondition : BaseConditionTask
    {
        [RequiredField]
        public BBParameter<float> Distance;

        public BBParameter<ECompareOperator> CompareOperator = ECompareOperator.LessThanOrEqual;

        protected override string info => $"检查目标距离 {GetCompareOperatorString(CompareOperator.value)} {Distance.value}";

        protected override bool OnCheck()
        {
            var self = this.agent;

            if (self.Id == 0) return false;
            if (!ECSHelper.Instance.TargetStash.Has(self)) return false;

            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var target = hasTargetComp.Target;
            if (!hasTargetComp.HasTarget()) return false;
            if (hasTargetComp.Target.Id == 0) return false;
            if (!ECSHelper.Instance.BodyRadiusStash.Has(self) || !ECSHelper.Instance.BodyRadiusStash.Has(target)) return false;
            if (!ECSHelper.Instance.PositionStash.Has(self) || !ECSHelper.Instance.PositionStash.Has(target)) return false;

            var dis = Distance.value;
            var targetPositionComp = ECSHelper.Instance.PositionStash.Get(target);
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);

            if (Distance.value == 0 && ECSHelper.Instance.BodyRadiusStash.Has(target) && ECSHelper.Instance.BodyRadiusStash.Has(self))
            {
                var targetBodyRadius = ECSHelper.Instance.BodyRadiusStash.Get(target);
                var selfBodyRadius = ECSHelper.Instance.BodyRadiusStash.Get(self);

                dis = targetBodyRadius.Radius + selfBodyRadius.Radius;
            }

            if (ECSHelper.Instance.DistanceWithPlayerStash.Has(self) && ECSHelper.Instance.PlayerTagStash.Has(target))
            {
                var distanceWithPlayerComp = ECSHelper.Instance.DistanceWithPlayerStash.Get(self);
                var tmpDis = distanceWithPlayerComp.GetDistance(target);

                return CompareValues(tmpDis, dis, CompareOperator.value);
            }

            return CompareValues(Vector3.Distance(targetPositionComp.position, selfPositionComp.position), dis, CompareOperator.value);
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

        private string GetCompareOperatorString(ECompareOperator compareOperator)
        {
            return compareOperator switch
            {
                ECompareOperator.GreaterThan => ">",
                ECompareOperator.GreaterThanOrEqual => ">=",
                ECompareOperator.LessThan => "<",
                ECompareOperator.LessThanOrEqual => "<=",
                ECompareOperator.Equal => "==",
                ECompareOperator.NotEqual => "!=",
                _ => ""
            };
        }
    }
}
