using System.Collections.Generic;
using System.Linq;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.States;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;
using GameMain.Scripts.NXII.Battle.AI.Actions.ExitConditions;
using NXII.Battle.ECS.Components;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("远离目标")]
    [Category("QUnity")]
    public class RunawayAction : BaseMoveAction
    {
        public List<BBParameter<ExitConditionTask>> ExitConditions = new List<BBParameter<ExitConditionTask>>();

        private ExitConditionDecorator _exitConditionDecorator = new ExitConditionDecorator();
        private bool _isExecuting = false;

        protected override string info => "远离目标";
        private HsmComponent HsmComp => ECSHelper.Instance.HsmStash.Get(this.agent);

        protected override int GetTargetStateType()
        {
            return EStates.Runaway;
        }

        protected override void OnExecute()
        {
            base.OnExecute(); // 写入通用参数到黑板

            var self = this.agent;

            // 初始化退出条件装饰器
            InitializeExitConditions();

            var hasTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            if (!hasTargetComp.HasTarget())
            {
                this.EndAction(false);
                return;
            }

            // 切换到Runaway状态
            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                HsmComp.hsm.ChangeState(EStates.Runaway);
            }

            _isExecuting = true;
        }

        protected override void OnUpdate()
        {
            if (!_isExecuting)
                return;

            base.OnUpdate();

            // 检查退出条件
            if (_exitConditionDecorator.ShouldExit())
            {
                HsmComp.hsm.ChangeState(EStates.IDLE);
                this.EndAction(true);
                return;
            }
        }

        protected override void OnStop()
        {
            base.OnStop();
            _exitConditionDecorator.Reset();
            _isExecuting = false;
        }

        private void InitializeExitConditions()
        {
            _exitConditionDecorator.Initialize(ExitConditions.Select(x => x.value).ToList(), this);
        }
    }
}
