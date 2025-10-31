using GameMain.Scripts.NXII.Helpers;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.States;
using NXII.Configs;
using ParadoxNotion.Design;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using Scellecs.Morpeh;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    public class BaseMoveAction : BaseActionTask
    {
        [Name("移速倍率")] public BBParameter<float> VelocityPower = 1f;
        [Name("是否需要内置旋转")] public BBParameter<bool> NeedRotate = true;
        [Name("被打断时是否需要强制回到Idle")] public BBParameter<bool> ForceIdle = false;

        protected virtual bool ValidateComponents(Entity self)
        {
            return ECSHelper.Instance.PositionStash.Has(self) &&
                   ECSHelper.Instance.RotationStash.Has(self) &&
                   ECSHelper.Instance.NavMeshAgentStash.Has(self) &&
                   ECSHelper.Instance.HsmStash.Has(self) &&
                   ECSHelper.Instance.StateStash.Has(self);
        }

        /// <summary>
        /// 获取目标状态类型，由子类实现
        /// </summary>
        protected virtual int GetTargetStateType() => EStates.Move;

        protected override void OnExecute()
        {
            base.OnExecute();

            var self = this.agent;

            if (!ValidateComponents(self))
            {
                this.EndAction(false);
                return;
            }

            // 将通用参数写入黑板
            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                hsmComp.hsm.Blackboard.Set("velocityPower", VelocityPower.GetValue());
                hsmComp.hsm.Blackboard.Set("needRotate", NeedRotate.GetValue());
                hsmComp.hsm.Blackboard.Set("forceIdle", ForceIdle.GetValue());
            }
        }

        protected override void OnUpdate()
        {
            var self = this.agent;

            // 检查状态是否还是目标状态
            if (ECSHelper.Instance.StateStash.Has(self))
            {
                var stateComp = ECSHelper.Instance.StateStash.Get(self);
                int targetStateType = GetTargetStateType();

                if (stateComp.state != targetStateType)
                {
                    EndAction(stateComp.state == EStates.IDLE);
                    return;
                }
            }
            else
            {
                EndAction(false);
            }
        }

        protected override void OnStop(bool interrupted)
        {
            base.OnStop(interrupted);

            var self = this.agent;
            if(!self.IsAlive())return;
            if (interrupted && ForceIdle.value)
            {
                if (ECSHelper.Instance.HsmStash.Has(self))
                {
                    var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                    // 直接切换到IDLE状态，让BaseMoveState.Exit()处理停止移动
                    hsmComp.hsm.ChangeStateForce(EStates.IDLE);
                }
            }
        }
    }
}
