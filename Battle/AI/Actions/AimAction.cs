using System.Collections.Generic;
using System.Linq;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using ParadoxNotion.Design;
using Scellecs.Morpeh.Helpers;
using UnityEngine;
using GameMain.Scripts.NXII.Battle.AI.Actions.ExitConditions;
using GameMain.Scripts.NXII.Helpers;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("进入瞄准状态")]
    [Category("QUnity")]
    public class AimAction : BaseActionTask
    {
        [Name("开始动画名称")] public BBParameter<string> StartAnimationName = "";
        [Name("开始动画淡入时间")] public BBParameter<float> StartAnimationFadeIn = 0;

        [Name("循环动画名称")] public BBParameter<string> LoopAnimationName = "";
        [Name("循环动画淡入时间")] public BBParameter<float> LoopAnimationFadeIn = 0;

        [Name("旋转速度"), Tooltip("-1 不转；0 使用配置表；>0 则使用填入值")] public BBParameter<float> RotationSpeed = 0;

        public List<BBParameter<ExitConditionTask>> ExitConditions = new List<BBParameter<ExitConditionTask>>();

        private ExitConditionDecorator _exitConditionDecorator = new ExitConditionDecorator();
        private HsmComponent HsmComp => ECSHelper.Instance.HsmStash.Get(this.agent);
        private StateComponent StateComp => ECSHelper.Instance.StateStash.Get(this.agent);

        protected override string info => "进入瞄准状态";

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!ValidateRuntimeConditions())
            {
                this.EndAction(false);
                return;
            }

            InitializeExitConditions();

            ref var aimAnimationComp = ref ECSHelper.Instance.AimAnimationStash.AddOrGet(self);
            aimAnimationComp.StartAnimationName = StartAnimationName.GetValue();
            aimAnimationComp.StartFadeInTime = StartAnimationFadeIn.GetValue();
            aimAnimationComp.LoopAnimationName = LoopAnimationName.GetValue();
            aimAnimationComp.LoopFadeInTime = LoopAnimationFadeIn.GetValue();
            HsmComp.hsm.ChangeState(EStates.AIM_START);
        }

        protected override void OnUpdate()
        {
            if (StateComp.state != EStates.AIM_START && StateComp.state != EStates.AIM_LOOP)
            {
                EndAction();
                return;
            }

            if (_exitConditionDecorator.ShouldExit())
            {
                EndAction(true);
            }

            var self = this.agent;
            RotateHelper.Instance.UpdateRotationToTarget(self);
        }

        protected override void OnStop()
        {
            base.OnStop();
            _exitConditionDecorator.Reset();
        }

        private bool ValidateRuntimeConditions()
        {
            var self = this.agent;

            return self.Id != 0 &&
                   ECSHelper.Instance.HsmStash.Has(self) &&
                   ECSHelper.Instance.StateStash.Has(self);
        }

        private void InitializeExitConditions()
        {
            _exitConditionDecorator.Initialize(ExitConditions.Select(x => x.value).ToList(), this);
        }
    }
}
