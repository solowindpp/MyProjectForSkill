using NXII.Battle.Controls;
using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.InputActions;
using QkFramework;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 玩家输入请求
        /// </summary>
        [Command]
        public void PlayerInputRequest(PlayerInputData data)
        {
            if (!this.Entity.IsAlive()) return;

            //QUnity.Logger.LogError($"[PlayerInputData]:{data}");

            if (ECSHelper.Instance.InputStash.Has(this.Entity))
            {
                var inputComp = ECSHelper.Instance.InputStash.Get(this.Entity);
                inputComp.Controller.RefreshInputData(data);

                if (ECSHelper.Instance.EventStash.Has(this.Entity))
                {
                    var eventComp = ECSHelper.Instance.EventStash.Get(this.Entity);
                    eventComp.dispatcher.Publish(this, new EntityEventMessageDefine.PlayerInputEvent()
                    {
                        InputData = data
                    });
                }

                if (data.NormalAttack)
                {
                    new NormalAttackAction().Excute(this.Entity);
                }
                else if (data.SpecialAttack)
                {
                    new SpecialAttackAction().Excute(this.Entity);
                }
                else if (data.BigAttack)
                {
                    new BigAttackAction().Excute(this.Entity);
                }
                else if (data.InstantDodge)
                {
                    new InstantDodgeAction().Excute(this.Entity);
                }
                else if (data.Move)
                {
                    new MoveAction().Excute(this.Entity);
                }
                else if (data.HealthVial)
                {
                    new HealthVialAction().Excute(this.Entity);
                }

            }
        }
    }
}
