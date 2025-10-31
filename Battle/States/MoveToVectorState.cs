using GameMain.Scripts.NXII.Helpers;
using NXII.Battle.ECS;
using NXII.Battle.Scenes;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 移动至目标点状态
    /// </summary>
    public class MoveToVectorState : BaseMoveState
    {
        public override int StateType => EStates.MoveToVector;

        private Vector3 _targetPosition;
        private float _startTime;
        private bool _isFinishedMove;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var self = element.Entity;

            // 从黑板读取参数
            _targetPosition = Blackboard.Get<Vector3>("targetPosition", Vector3.zero);
            _startTime = Time.time;
            _isFinishedMove = false;

            // 验证组件
            if (!ValidateComponents(self))
            {
                ExitState(element);
                return;
            }
        }

        public override void Update(IFsmElement element)
        {
            var self = element.Entity;

            // 检查超时
            var timeThreshold = Blackboard.Get<float>("timeThreshold", 10f);
            if (timeThreshold > 0f && Time.time - _startTime > timeThreshold)
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            // 验证组件
            if (!ECSHelper.Instance.PositionStash.Has(self))
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            // 检查是否完成移动
            if (!_isFinishedMove)
            {
                var stopDistanceThreshold = Blackboard.Get<float>("stopDistanceThreshold", 0.1f);
                _isFinishedMove = navMeshHelper.IsReached(self, _targetPosition, stopDistanceThreshold);
            }

            // 如果完成移动，处理角度对齐
            if (_isFinishedMove)
            {
                var faceOnSuccess = Blackboard.Get<bool>("faceOnSuccess", false);

                if (faceOnSuccess && ECSHelper.Instance.RotationStash.Has(self))
                {
                    ref var rotComp = ref ECSHelper.Instance.RotationStash.Get(self);
                    var successFacingDirection = Blackboard.Get<Vector3>("successFacingDirection", Vector3.zero);
                    var angleFinishThreshold = Blackboard.Get<float>("angleFinishThreshold", 0.1f);
                    var angularVelocity = self.GetFloatProperty(AttributesType.AngularVelocityF);
                    angularVelocity *= Time.deltaTime;
                    successFacingDirection = ChapterController.Instance.CurrentAreaController.TransformDirection(successFacingDirection);

                    var angelOffset = Vector3.Angle(successFacingDirection, rotComp.rotation * Vector3.forward);
                    if (angelOffset <= angleFinishThreshold)
                    {
                        element.Hsm.ChangeState(EStates.IDLE);
                        return;
                    }

                    RotateHelper.Instance.UpdateRotationToTarget(self, _targetPosition, successFacingDirection, angularVelocity, angleFinishThreshold);
                }
                else if (!faceOnSuccess)
                {
                    element.Hsm.ChangeState(EStates.IDLE);
                    return;
                }
            }
            else
            {
                // 执行移动
                var rotateToTarget = Blackboard.Get<bool>("rotateToTarget", true);
                if (rotateToTarget)
                {
                    ExecuteMovement(self, _targetPosition, false);
                }
                else
                {
                    // 不旋转的移动
                    ExecuteMovementWithoutRotate(self, _targetPosition);
                }
            }
        }

        protected override float GetVelocity(Entity self)
        {
            var customSpeed = Blackboard.Get<float>("customSpeed", 0f);
            if (customSpeed > 0)
            {
                return customSpeed;
            }
            return base.GetVelocity(self);
        }

        private bool ExecuteMovementWithoutRotate(Entity self, Vector3 targetPosition)
        {
            var velocity = GetVelocity(self) * Time.deltaTime;
            var currentTargetPosition = targetPosition;

            if (navMeshHelper.MoveToTarget(self, ref currentTargetPosition, velocity, 5, out var nextPosition, false))
            {
                Move(self, nextPosition);
                return true;
            }

            return false;
        }
    }
}
