using Animancer;
using GameMain.Scripts.NXII.Helpers;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Configs;
using QkFramework;
using QkFramework.Fsm;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 移动状态基类，包含所有通用的移动逻辑
    /// </summary>
    public abstract class BaseMoveState : ElementBaseState
    {
        protected NavMeshHelper navMeshHelper;

        /// <summary>
        /// 验证实体是否具有移动所需的所有组件
        /// </summary>
        protected virtual bool ValidateComponents(Entity self)
        {
            var hasAllComponents = ECSHelper.Instance.PositionStash.Has(self) &&
                   ECSHelper.Instance.RotationStash.Has(self) &&
                   ECSHelper.Instance.NavMeshAgentStash.Has(self) &&
                   ECSHelper.Instance.HsmStash.Has(self) &&
                   ECSHelper.Instance.StateStash.Has(self);

            return hasAllComponents;
        }

        /// <summary>
        /// 获取移动速度
        /// </summary>
        protected virtual float GetVelocity(Entity self)
        {
            var velocityPower = Blackboard.Get<float>("velocityPower", 1f);
            var velocity = self.GetFloatProperty(AttributesType.MoveF) * velocityPower;
            return velocity;
        }

        /// <summary>
        /// 获取旋转速度
        /// </summary>
        protected virtual float GetRotateSpeed(Entity self)
        {
            var mul = GetVelocity(self) / self.GetFloatProperty(AttributesType.MoveF);
            var rotateSpeed = self.GetFloatProperty(AttributesType.AngularVelocityF) * mul * Time.deltaTime;
            return rotateSpeed;
        }

        /// <summary>
        /// 调用视图层的移动方法
        /// </summary>
        protected void Move(Entity self, Vector3 motion)
        {
            if (ECSHelper.Instance.ViewStash.Has(self))
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(self);
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                var monsterConfigIdComp = ECSHelper.Instance.MonsterConfigIDStash.Get(self);
                var mdbSystem = QUnity.That.Get<IMDBSystem>();
                var standard = (float)mdbSystem.GetRow<MonsterConfig>(monsterConfigIdComp.ID).MoveAnimationRateStandard / 10000;

                var power = GetVelocity(self) / standard;
                hsmComp.hsm.Blackboard.Set("power", power);
                (viewComp.View as IElementMover)?.Move(motion);
            }
        }

        /// <summary>
        /// 执行实际的移动逻辑
        /// </summary>
        protected virtual bool ExecuteMovement(Entity self, Vector3 targetPosition, bool useAvoiding = false)
        {
            var velocity = GetVelocity(self) * Time.deltaTime;

            if (navMeshHelper.MoveToTarget(self, ref targetPosition, velocity, 5, out var nextPosition, useAvoiding))
            {
                Rotate(self, targetPosition, nextPosition);
                Move(self, nextPosition);
                return true;
            }

            return false;
        }

        /// <summary>
        /// 旋转朝向目标
        /// </summary>
        protected virtual void Rotate(Entity self, Vector3 targetPosition, Vector3 dir2Target)
        {
            var needRotate = Blackboard.Get<bool>("needRotate", true);

            if (needRotate)
            {
                RotateHelper.Instance.UpdateRotationToTarget(self, targetPosition, dir2Target, GetRotateSpeed(self));
            }
        }

        protected void PlayMoveAnimation(Entity entity)
        {
            if (ECSHelper.Instance.AnimatorStash.Has(entity))
            {
                var power = Blackboard.Get<float>("power", 1f);
                var comp = ECSHelper.Instance.AnimatorStash.Get(entity);
                comp.controller.PlayAnimation("Monster_Move_A", 0, power);
            }
        }

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var entity = element.Entity;
            navMeshHelper ??= new NavMeshHelper(0.1f);

            PlayMoveAnimation(entity);
        }

        public override void Exit(IFsmElement element)
        {
            var entity = element.Entity;

            Move(entity, Vector3.zero);
            base.Exit(element);
        }
    }
}
