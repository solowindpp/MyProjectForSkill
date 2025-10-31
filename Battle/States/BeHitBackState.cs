using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    /// 击退状态
    /// </summary>
    public class BeHitBackState : BaseStrongControlState
    {
        public override int StateType => EStates.KNOCKBACK;

        private float _lastUpdateTime;

        public override void Enter(IFsmElement element)
        {
            var entity = element.Entity;

            if (ECSHelper.Instance.BeHitBackStash.Has(entity))
            {
                ref var beHitBackComp = ref ECSHelper.Instance.BeHitBackStash.Get(entity);
                beHitBackComp.StartTime = Time.time;
            }

            _lastUpdateTime = Time.time;
        }

        public override void Update(IFsmElement element)
        {
            base.Update(element);
            var entity = element.Entity;

            if (!ECSHelper.Instance.BeHitBackStash.Has(entity))
            {
                this.ChangeToIdle(element);
                return;
            }

            if (!ECSHelper.Instance.NavMeshAgentStash.Has(entity))
            {
                return;
            }

            var deltaTime = Time.time - _lastUpdateTime;
            _lastUpdateTime = Time.time;

            ref var beHitBackComp = ref ECSHelper.Instance.BeHitBackStash.Get(entity);

            if (beHitBackComp.CurrentDistance >= beHitBackComp.Distance)
            {
                if ((beHitBackComp.Duration == 0) ||
                    (beHitBackComp.Duration != 0 && Time.time - beHitBackComp.StartTime >= beHitBackComp.Duration))
                {
                    if (beHitBackComp.OnHitBackEnd != null)
                    {
                        try
                        {
                            beHitBackComp.OnHitBackEnd(entity);
                        }
                        finally
                        {
                            ECSHelper.Instance.BeHitBackStash.Remove(entity);
                            this.ChangeToIdle(element);
                        }
                    }
                    else
                    {
                        ECSHelper.Instance.BeHitBackStash.Remove(entity);
                        this.ChangeToIdle(element);
                    }
                }
                return;
            }

            // 计算击退方向
            Vector3 dir = beHitBackComp.Direction;
            if (dir == Vector3.zero && ECSHelper.Instance.RotationStash.Has(entity))
            {
                var rotationComp = ECSHelper.Instance.RotationStash.Get(entity);
                dir = rotationComp.rotation * Vector3.back;
            }

            // 计算击退进度（基于时间）
            float knockbackTime = beHitBackComp.KnockbackTime > 0 ? beHitBackComp.KnockbackTime : 1.0f;
            float progress = (Time.time - beHitBackComp.StartTime) / knockbackTime;
            progress = Mathf.Clamp01(progress);

            // 从动画曲线获取当前速度倍数
            float speedMultiplier = beHitBackComp.SpeedCurve?.Evaluate(progress) ?? 1f;

            // 计算基础速度（距离/时间）
            float baseSpeed = beHitBackComp.Distance / knockbackTime;

            // 计算当前速度
            float currentSpeed = baseSpeed * speedMultiplier;

            // 计算移动距离
            var moveDistance = currentSpeed * deltaTime;
            var newPos = dir.normalized * moveDistance;

            // 更新当前击退距离
            beHitBackComp.CurrentDistance += newPos.magnitude;
            Move(entity, newPos);
        }

        private void ChangeToIdle(IFsmElement element)
        {
            // 停止当前第二层的状态，让它回到默认状态
            element.Hsm.StopLayerState(typeof(QkFramework.Fsm.SecondStateLayer).GetHashCode(), false);
        }

        public override void Exit(IFsmElement element)
        {
            var entity = element.Entity;
            if (ECSHelper.Instance.BeHitBackStash.Has(entity)) ECSHelper.Instance.BeHitBackStash.Remove(entity);
        }

        public override bool CanBreak(IFsmElement element,int willChangeStateType)
        {
            return willChangeStateType == EStates.Die || willChangeStateType == EStates.PlayerDie;
        }

        private void Move(Entity self, Vector3 motion)
        {
            if (ECSHelper.Instance.ViewStash.Has(self))
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(self);
                (viewComp.View as IElementMover)?.Move(motion);
            }
        }
    }
}
