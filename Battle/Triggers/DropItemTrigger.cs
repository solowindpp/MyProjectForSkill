using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.MapEditor;
using NXII.UI.ActHud;
using NXII.UI.BattleLobby.WeaponInfoHud;
using NXII.UI.SoulEquipHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.UI;
using UnityEngine;

namespace NXII.Battle
{
    public class DropItemTrigger : MonoBehaviour
    {
        [Inject] public IUISystem UISystem { get; set; }

        private void Start()
        {
            QUnity.That.Inject(this);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.IsMy()) return;

            var item = this.GetComponent<Item>();
            switch (item.ItemType)
            {
                case ItemType.Money:
                    if (item.ItemID == (int)MoneyType.Gold)
                    {
                        this.DoGoldEnter(item);
                    }
                    else
                    {
                        this.DoOtherMoneyEnter(item);
                    }
                    break;
                case ItemType.SoulEquip:
                    this.DoSoulEquipEnter(item);
                    break;
                case ItemType.Weapon:
                    this.DoWeaponEnter(item);
                    break;
            }
        }

        private void OnTriggerExit(Collider other)
        {
            var item = this.GetComponent<Item>();
            switch (item.ItemType)
            {
                case ItemType.Money:
                    if (item.ItemID != (int)MoneyType.Gold)
                    {
                        this.UISystem.Close<ActHudView>();
                    }
                    break;
                case ItemType.SoulEquip:
                    this.UISystem.Close<SoulEquipHudView>();
                    break;
                case ItemType.Weapon:
                    this.UISystem.Close<WeaponHudView>();
                    break;
            }
        }

        private void DoSoulEquipEnter(Item item)
        {
            this.DoCloseAll();
            this.UISystem.Open<SoulEquipHudView>(new SoulEquipHudData() { ItemEntity = item.Entity });
        }

        private void DoWeaponEnter(Item item)
        {
            this.DoCloseAll();
            this.UISystem.Open<WeaponHudView>(new WeaponHudData() { ItemEntity = item.Entity });
        }

        private void DoGoldEnter(Item item)
        {
            var playerId = ECSHelper.Instance.IdStash.Get(BattleGlobal.Instance.MyPlayer).id;
            if (item.Owner != playerId)
            {
                return;
            }

            if (ECSHelper.Instance.PingPongMoveStash.Has(item.Entity)) return;

            ref var pingPongComp = ref ECSHelper.Instance.PingPongMoveStash.Add(item.Entity);
            pingPongComp.Step = PingPongSetp.Back;
            pingPongComp.Target = BattleGlobal.Instance.MyPlayer;
            pingPongComp.BackDistance = 1.5f;
            pingPongComp.BackDir = Vector3.back;
            pingPongComp.NowBackDistance = 0;
            pingPongComp.Speed = 5;
            pingPongComp.Acceleration = 1;
        }

        private void DoOtherMoneyEnter(Item item)
        {
            var myPlayer = BattleGlobal.Instance.MyPlayer;
            var playerId = ECSHelper.Instance.IdStash.Get(myPlayer).id;
            if (item.Owner != playerId)
            {
                return;
            }

            this.DoCloseAll();

            this.UISystem.Open<ActHudView>(new ActHudData()
            {
                Type = nameof(ActHudType.DropItem),
                Target = item.transform,
                Entity = item.Entity
            });
        }


        private void DoCloseAll()
        {
            this.UISystem.Close<SoulEquipHudView>();
            this.UISystem.Close<WeaponHudView>();
        }
    }
}
