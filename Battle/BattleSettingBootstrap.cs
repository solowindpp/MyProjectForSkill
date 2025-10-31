using System;
using Cysharp.Threading.Tasks;
using NXII.Battle.Flows;
using QkFramework;
using QkFramework.Events;

namespace NXII.Battle
{
    public class BattleSettingBootstrap : IBootstrap
    {

        public async UniTask Bootstrap(IApplication app)
        {
            app.Dispatcher.Subscribe(ApplicationEvents.OnBeforeTerminate, this.OnBeforeTerminate);
            //Before Hurt
            EntityBattleFlow.AddBeforeHurtFlow(new BeforeHurtDieJudge());
            EntityBattleFlow.AddBeforeHurtFlow(new BeforeHurtFullAttackJudge());
            EntityBattleFlow.AddBeforeHurtFlow(new BeforeMeleeAttackJudge());
            EntityBattleFlow.AddBeforeHurtFlow(new BeforeRangedAttackJudge());
            EntityBattleFlow.AddBeforeHurtFlow(new BeforeHurtBlockAngleJudge());
            EntityBattleFlow.AddBeforeHurtFlow(new BeforeHurtInvincibleJudge());
            EntityBattleFlow.AddBeforeHurtFlow(new BeforeHurtBarrierJudge());
            EntityBattleFlow.AddBeforeHurtFlow(new BeforeHurtCalculate());
            //Hurting
            EntityBattleFlow.AddHurtingFlow(new HurtingZeroJudge());
            EntityBattleFlow.AddHurtingFlow(new HurtingHudun());
            EntityBattleFlow.AddHurtingFlow(new Hurting());
            //AfterHurting
            EntityBattleFlow.AddAfterHurtFlow(new AfterHurtShowHud());
            EntityBattleFlow.AddAfterHurtFlow(new AfterHurtDispatchAttackHurtEvent());
            EntityBattleFlow.AddAfterHurtFlow(new AfterHurtDizziness());
            EntityBattleFlow.AddAfterHurtFlow(new PlayerComboCount());
            EntityBattleFlow.AddAfterHurtFlow(new AfterHurtBehitEvent());
            EntityBattleFlow.AddAfterHurtFlow(new AfterHurtDispatchBeHitEvent());
            EntityBattleFlow.AddAfterHurtFlow(new AfterHurtDie());
            await UniTask.CompletedTask;
        }

        private void OnBeforeTerminate(object sender, EventArgs e)
        {
            try
            {
                EntityBattleFlow.Clear();
            }
            finally
            {

            }
        }
    }
}
