using System.Collections.Generic;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.Scenes;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;
using GameMain.Scripts.NXII.Helpers;
using UnityEngine.AI;
using NXII.ECS.Enums;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    /// <summary>
    /// Boss专用：简单的移动至目标点Action（无状态切换）
    /// 仅保留核心移动功能，避免过多参数和职责
    /// </summary>
    [Name("Boss移动至目标点")]
    [Category("QUnity/Boss")]
    public class BossMoveToVectorAction : BaseMoveAction
    {
        [Name("目标位置")]
        public BBParameter<List<Vector3>> TargetVector = new();

        [Name("停止距离阈值")]
        public BBParameter<float> stopDistanceThreshold = 0.1f;

        [Name("超时(秒)")]
        public BBParameter<float> timeThreshold = 10f;

        private Vector3 _targetPosition;
        private float _startTime;
        private NavMeshHelper _navMeshHelper;

        protected override string info => "Boss移动至目标点";

        protected override int GetTargetStateType() => -1; // 不切换状态

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!ValidateComponents(self))
            {
                EndAction(false);
                return;
            }

            // 初始化 NavMeshHelper
            _navMeshHelper ??= new NavMeshHelper(0.1f);

            // 计算目标位置
            if (!TryGetTargetPosition(self, out _targetPosition))
            {
                EndAction(false);
                return;
            }

            _startTime = Time.time;
            PlayMoveAnimation(self);
        }

        protected override void OnUpdate()
        {
            var self = this.agent;

            // 检查超时
            if (timeThreshold.value > 0f && Time.time - _startTime > timeThreshold.value)
            {
                EndAction(false);
                return;
            }

            // 检查是否到达
            if (_navMeshHelper.IsReached(self, _targetPosition, stopDistanceThreshold.value))
            {
                EndAction(true);
                return;
            }

            TryMove(self);
        }

        protected override void OnStop()
        {
            base.OnStop();
            _navMeshHelper.Reset();
        }

        /// <summary>
        /// 尝试获取目标位置
        /// </summary>
        private bool TryGetTargetPosition(Entity self, out Vector3 targetPosition)
        {
            targetPosition = Vector3.zero;

            if (TargetVector.value == null || TargetVector.value.Count == 0)
            {
                return false;
            }

            // 获取目标索引
            int targetIndex = 0;
            if (ECSHelper.Instance.GroupStash.Has(self))
            {
                var groupComp = ECSHelper.Instance.GroupStash.Get(self);
                if (groupComp.index < 0 || groupComp.index >= TargetVector.value.Count)
                {
                    return false;
                }
                targetIndex = groupComp.index;
            }

            // 转换坐标
            var worldPos = ChapterController.Instance.TransformAreaPoint(TargetVector.value[targetIndex]);

            // NavMesh 采样
            if (NavMesh.SamplePosition(worldPos, out var hit, 10, NavMesh.AllAreas))
            {
                targetPosition = hit.position;
                return true;
            }

            return false;
        }

        /// <summary>
        /// 尝试移动
        /// </summary>
        private bool TryMove(Entity self)
        {
            if (!ECSHelper.Instance.PositionStash.Has(self))
            {
                return false;
            }

            var velocity = GetMoveVelocity(self) * Time.deltaTime;

            if (_navMeshHelper.MoveToTarget(self, ref _targetPosition, velocity, 5, out var nextMotion, false))
            {
                if (NeedRotate.value)
                {
                    UpdateRotation(self, _targetPosition, nextMotion);
                }

                UpdatePosition(self, nextMotion);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 获取移动速度（使用基类的倍率）
        /// </summary>
        private float GetMoveVelocity(Entity self)
        {
            return self.GetFloatProperty(AttributesType.MoveF) * VelocityPower.value;
        }

        /// <summary>
        /// 更新旋转
        /// </summary>
        private void UpdateRotation(Entity self, Vector3 targetPosition, Vector3 direction)
        {
            var mul = GetMoveVelocity(self) / self.GetFloatProperty(AttributesType.MoveF);
            var rotateSpeed = self.GetFloatProperty(AttributesType.AngularVelocityF) * mul * Time.deltaTime;
            RotateHelper.Instance.UpdateRotationToTarget(self, targetPosition, direction, rotateSpeed);
        }

        /// <summary>
        /// 更新位置
        /// </summary>
        private void UpdatePosition(Entity self, Vector3 motion)
        {
            var viewComp = ECSHelper.Instance.ViewStash.Get(self);
            (viewComp.View as IElementMover)?.Move(motion);
        }

        protected void PlayMoveAnimation(Entity entity)
        {
            if (ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                var comp = ECSHelper.Instance.AnimatorStash.Get(entity);
                comp.controller.PlayAnimation("Monster_Move_A");
            }
        }
    }
}
