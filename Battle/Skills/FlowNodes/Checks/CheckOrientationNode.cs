using System.Collections.Generic;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [System.Serializable]
    public enum OrientationType
    {
        Front,  // 前方
        Back    // 后方
    }

    [Name("检查Entity方位")]
    [Category("QUnity/Skill/Checks")]
    [Description("检查Self是否在Target的指定角度范围内的前方或后方")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class CheckOrientationNode : FlowControlNode
    {
        [Name("检查类型")]
        public OrientationType orientationType = OrientationType.Front;

        [Name("总角度范围")]
        public float angleRange = 90;

        [Name("距离范围")]
        public float distance = 1f;

        private ValueInput<Entity> _self;
        private ValueInput<Entity> _target;

        protected override void RegisterPorts()
        {
            _self = AddValueInput<Entity>("自己");
            _target = AddValueInput<Entity>("目标");
            angleRange = Mathf.Clamp(angleRange / 2, 0, 180);

            var trueOut = AddFlowOutput("True");
            var falseOut = AddFlowOutput("False");

            AddFlowInput("input", (f) =>
            {
                var self = _self.value;
                var target = _target.value;
                var maxAngle = angleRange;

                if (!self.IsAlive()  || !target.IsAlive())
                {
                    f.Call(falseOut);
                    return;
                }

                var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);
                var targetPositionComp = ECSHelper.Instance.PositionStash.Get(target);
                var targetRotationComp = ECSHelper.Instance.RotationStash.Get(target);
                var dirToSelf = (selfPositionComp.position - targetPositionComp.position).normalized;
                var referenceDirection = orientationType == OrientationType.Front
                    ? targetRotationComp.rotation * Vector3.forward
                    : targetRotationComp.rotation * Vector3.back;
                var dot = Vector3.Dot(dirToSelf, referenceDirection);
                var angle = Mathf.Acos(Mathf.Clamp(dot, -1f, 1f)) * Mathf.Rad2Deg;
                var isInRange = angle <= maxAngle;
                var isInDistance = (selfPositionComp.position - targetPositionComp.position).sqrMagnitude <= distance * distance;

#if SKILL_DEBUG

                DrawDebugLines(selfPositionComp.position, targetPositionComp.position, referenceDirection, isInRange, maxAngle);

#endif

                f.Call(isInRange && isInDistance ? trueOut : falseOut);
            });
        }

#if SKILL_DEBUG

        /// <summary>
        /// 绘制调试线条
        /// </summary>
        void DrawDebugLines(Vector3 selfPosition, Vector3 targetPosition, Vector3 targetForward, bool isInRange, float maxAngle)
        {
            // 绘制target的朝向
            Debug.DrawRay(targetPosition, targetForward * 3f, Color.blue, 0.1f);

            // 绘制指向self的方向
            Vector3 dirToSelf = (selfPosition - targetPosition).normalized;
            Color lineColor = isInRange ? Color.green : Color.red;
            Debug.DrawRay(targetPosition, dirToSelf * 3f, lineColor, 0.1f);

            // 绘制角度范围边界
            Vector3 leftBoundary = Quaternion.AngleAxis(-maxAngle, Vector3.up) * targetForward;
            Vector3 rightBoundary = Quaternion.AngleAxis(maxAngle, Vector3.up) * targetForward;
            Debug.DrawRay(targetPosition, leftBoundary * 2f, Color.yellow, 0.1f);
            Debug.DrawRay(targetPosition, rightBoundary * 2f, Color.yellow, 0.1f);
        }

#endif

    }
}
