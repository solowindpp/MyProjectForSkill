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
    [Name("Z字移动")]
    [Category("QUnity")]
    public class ZigzagMoveAction : BaseActionTask
    {
        [Name("Z字角度")]
        public BBParameter<float> zigzagAngle = 45f;
        [Name("折返间隔")]
        public BBParameter<float> turnInterval = 0.5f;
        [Name("停止距离")]
        public BBParameter<float> distance = 0f;

        private float _turnTimer;
        private bool _isMovingLeft = true; // 当前是否向左偏移
        private Vector3 _baseDirection; // 基础移动方向
        private Vector3 _currentMoveDirection; // 当前移动方向

        protected override string info => "Z字移动";

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!ECSHelper.Instance.TargetStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            if (!hasTargetComp.HasTarget())
            {
                this.EndAction(false);
                return;
            }

            // 初始化Z字移动状态
            _turnTimer = 0f;
            _isMovingLeft = true;

            // 设置移动状态
            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                if (hsmComp.hsm.CurrentState().StateType != EStates.Move)
                {
                    hsmComp.hsm.ChangeState(EStates.Move);
                }
            }

            UpdateBaseDirection();
            UpdateZigzagDirection();
        }

        protected override void OnUpdate()
        {
            var self = this.agent;

            if (!ValidateComponents(self))
            {
                this.EndAction(false);
                return;
            }

            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var target = hasTargetComp.Target;

            if (target.Id == 0)
            {
                this.EndAction(false);
                return;
            }

            // 检查是否到达目标
            if (CheckReachedTarget(self, target))
            {
                this.EndAction(true);
                return;
            }

            // 更新Z字移动逻辑
            UpdateZigzagMovement(self);

            // 执行移动
            ExecuteMovement(self);
        }

        protected override void OnStop()
        {
            var self = this.agent;

            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                Move(self, Vector3.zero);
                hsmComp.hsm.ChangeState(EStates.IDLE);
            }
        }

        private bool ValidateComponents(Entity self)
        {
            return ECSHelper.Instance.TargetStash.Has(self) &&
                   ECSHelper.Instance.PositionStash.Has(self) &&
                   ECSHelper.Instance.NavMeshAgentStash.Has(self);
        }

        private bool CheckReachedTarget(Entity self, Entity target)
        {
            if (!ECSHelper.Instance.PositionStash.Has(target))
                return false;

            var targetPositionComp = ECSHelper.Instance.PositionStash.Get(target);
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);

            var dis = distance.value;

            // 如果距离为0，使用身体半径
            if (distance.value == 0 && ECSHelper.Instance.BodyRadiusStash.Has(target) && ECSHelper.Instance.BodyRadiusStash.Has(self))
            {
                var targetBodyRadius = ECSHelper.Instance.BodyRadiusStash.Get(target);
                var selfBodyRadius = ECSHelper.Instance.BodyRadiusStash.Get(self);
                dis = targetBodyRadius.Radius + selfBodyRadius.Radius;
            }

            // 检查与玩家的距离
            if (ECSHelper.Instance.DistanceWithPlayerStash.Has(self) && ECSHelper.Instance.PlayerTagStash.Has(target))
            {
                var distanceWithPlayerComp = ECSHelper.Instance.DistanceWithPlayerStash.Get(self);
                var tmpDis = distanceWithPlayerComp.GetDistance(target);
                return tmpDis < dis;
            }

            return Vector3.Distance(targetPositionComp.position, selfPositionComp.position) <= dis;
        }

        private void UpdateZigzagMovement(Entity self)
        {
            // 更新折返计时器
            _turnTimer += Time.deltaTime;

            // 检查是否需要折返
            if (_turnTimer >= turnInterval.value)
            {
                _turnTimer = 0f;
                _isMovingLeft = !_isMovingLeft;
                UpdateZigzagDirection();
            }

            // 更新基础方向（朝向目标）
            UpdateBaseDirection();
            UpdateZigzagDirection();
        }

        private void UpdateBaseDirection()
        {
            var self = this.agent;
            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var target = hasTargetComp.Target;

            if (!ECSHelper.Instance.PositionStash.Has(target))
                return;

            var targetPositionComp = ECSHelper.Instance.PositionStash.Get(target);
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);

            _baseDirection = (targetPositionComp.position - selfPositionComp.position).normalized;
            _baseDirection.y = 0;
        }

        private void UpdateZigzagDirection()
        {
            // 计算Z字偏移角度
            float angleOffset = _isMovingLeft ? -zigzagAngle.value : zigzagAngle.value;

            // 基于基础方向计算Z字方向
            Quaternion rotation = Quaternion.Euler(0, angleOffset, 0);
            _currentMoveDirection = rotation * _baseDirection;
        }

        private void ExecuteMovement(Entity self)
        {
            var selfPositionComp = ECSHelper.Instance.PositionStash.Get(self);
            var navMeshAgentComp = ECSHelper.Instance.NavMeshAgentStash.Get(self);
            var velocity = self.GetFloatProperty(AttributesType.MoveF);
            var length = velocity * turnInterval.value;

            Vector3 targetPosition = selfPositionComp.position + _currentMoveDirection * length;
            if (NavMesh.SamplePosition(targetPosition, out var hit, 5f, NavMesh.AllAreas))
            {
                targetPosition = hit.position;
                var navPath = new NavMeshPath();
                NavMesh.CalculatePath(selfPositionComp.position, targetPosition, NavMesh.AllAreas, navPath);

                if (navPath.status == NavMeshPathStatus.PathComplete)
                {
                    navMeshAgentComp.Agent.ResetPath();
                    navMeshAgentComp.Agent.SetPath(navPath);

                    if (!navMeshAgentComp.Agent.SamplePathPosition(NavMesh.AllAreas, velocity * Time.deltaTime, out var hit2))
                    {
                        targetPosition = hit2.position;
                        Vector3 moveDirection = (targetPosition - selfPositionComp.position);
                        Move(self, moveDirection);
                    }
                }
            }

            // 更新旋转朝向
            UpdateRotation(self);
        }

        private void UpdateRotation(Entity self)
        {
            if (!ECSHelper.Instance.RotationStash.Has(self))
                return;

            ref var selfRotationComp = ref ECSHelper.Instance.RotationStash.Get(self);
            var selfAngularVelocity = self.GetFloatProperty(AttributesType.AngularVelocityF) * Time.deltaTime;

            // 朝向当前移动方向
            if (_currentMoveDirection.sqrMagnitude > 0.1f * 0.1f)
            {
                var targetRotation = Quaternion.LookRotation(_currentMoveDirection);
                var rotTime = Vector3.Angle(selfRotationComp.rotation * Vector3.forward, _currentMoveDirection) / selfAngularVelocity;
                selfRotationComp.rotation = Quaternion.Slerp(selfRotationComp.rotation, targetRotation, rotTime);
            }
        }

        private void Move(Entity self, Vector3 motion)
        {
            if (ECSHelper.Instance.ViewStash.Has(self))
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(self);
                (viewComp.View as Monster).Move(motion);
            }
        }
    }
}
