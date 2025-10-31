using System;
using GameMain.Scripts.NXII.Helpers;
using NodeCanvas.Framework;
using NXII;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("面向目标")]
    [Category("QUnity")]
    public class LookAtTargetAction : BaseActionTask
    {
        [Name("角度阈值")] public BBParameter<float> DifferenceAngle = 1f;
        [Name("比较类型")] public BBParameter<ECompareOperator> CompareOperator = ECompareOperator.LessThanOrEqual;
        [Name("旋转速度")] public BBParameter<float> RotateSpeed = 0f;

        private ref RotationComponent RotComp => ref ECSHelper.Instance.RotationStash.Get(this.agent);
        private TargetComponent _targetComp;

        protected override string info => $"面向目标 {GetCompareOperatorString(CompareOperator.value)} {DifferenceAngle.value}°";

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!ECSHelper.Instance.TargetStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            _targetComp = ECSHelper.Instance.TargetStash.Get(self);
        }

        protected override void OnUpdate()
        {
            if (!ValidateRuntimeConditions())
            {
                this.EndAction(false);
                return;
            }

            var self = this.agent;
            var selfPosComp = ECSHelper.Instance.PositionStash.Get(this.agent);
            var targetPosComp = ECSHelper.Instance.PositionStash.Get(_targetComp.Target);
            var dir = targetPosComp.position - selfPosComp.position;

            dir.y = selfPosComp.position.y;
            var currentForward = RotComp.rotation * Vector3.forward;
            var targetDir = dir.normalized;
            currentForward.y = targetDir.y = 0;
            var angleDifference = Vector3.Angle(currentForward, targetDir);

            if (CompareValues(angleDifference, DifferenceAngle.value, CompareOperator.value))
            {
                this.EndAction();
                return;
            }

            RotateHelper.Instance.UpdateRotationToTarget(self, targetPosComp.position, GetRotateSpeed() * Time.deltaTime);
        }

        private bool ValidateRuntimeConditions()
        {
            return _targetComp.HasTarget();
        }

        private bool CompareValues(float currentValue, float compareValue, ECompareOperator compareOperator)
        {
            return compareOperator switch
            {
                ECompareOperator.GreaterThan => currentValue > compareValue,
                ECompareOperator.GreaterThanOrEqual => currentValue >= compareValue - DifferenceAngle.value,
                ECompareOperator.LessThan => currentValue < compareValue,
                ECompareOperator.LessThanOrEqual => currentValue <= compareValue + DifferenceAngle.value,
                ECompareOperator.Equal => Math.Abs(currentValue - compareValue) < DifferenceAngle.value,
                ECompareOperator.NotEqual => Math.Abs(currentValue - compareValue) >= DifferenceAngle.value,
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

        private float GetRotateSpeed()
        {
            return RotateSpeed.value == 0f ? this.agent.GetFloatProperty(AttributesType.AngularVelocityF) : RotateSpeed.value;
        }
    }
}
