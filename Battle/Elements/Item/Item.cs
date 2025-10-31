using System.Collections.Generic;
using Mirror;
using NXII.Battle.ECS;
using NXII.Configs;
using NXII.MapEditor;
using NXII.UI.SoulEquipHud;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.Pool;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.Serialization;

namespace NXII.Battle
{
    /// <summary>
    /// 掉落奖励
    /// </summary>
    public class Item : NetworkElement
    {
        public override ElementType EType => ElementType.Item;
        public ItemType @ItemType { get; private set; }

        [FormerlySerializedAs("IsShare")] [SyncVar(hook = nameof(OnIsShareChanged))]
        public bool IsShared;

        public string Owner { get; private set; }

        // 模型
        private string _model;

        // 如果是灵魂配件，则存储其数据
        private SoulEquipData _originalSoulEquipData;

        private int _configID;

        // 随机词条
        private List<int> _randAttributes;

        public int ItemID { get; private set; }
        public int ItemCount { get; private set; }

        // 注入对象池系统
        [Inject] public IReferencePoolSystem PoolSystem { get; set; }

        [Inject] public IMDBSystem MdbSystem { get; set; }

        protected override void InitComponents()
        {
            ref var dropComp = ref ECSHelper.Instance.DropItemTagStash.Add(this.Entity);
            dropComp.ItemType = this.ItemType;
            ref var posComp = ref ECSHelper.Instance.PositionStash.Add(this.Entity);
            posComp.position = this.transform.position;
            ref var rotComp = ref ECSHelper.Instance.RotationStash.Add(this.Entity);
            rotComp.rotation = this.transform.rotation;
            ref var scaleComp = ref ECSHelper.Instance.ScaleStash.Add(this.Entity);
            scaleComp.scale = this.transform.localScale;
            ref var viewComp = ref ECSHelper.Instance.ViewStash.Add(this.Entity);
            viewComp.View = this;
            ref var assetComp = ref ECSHelper.Instance.AssetStash.Add(this.Entity);
            ref var itemTypeComp = ref ECSHelper.Instance.ItemTypeStash.Add(this.Entity);
            itemTypeComp.type = this.ItemType;

            switch (this.ItemType)
            {
                case ItemType.Money:
                    assetComp.asset = this._model;
                    this.Entity.AddMoney(MoneyType.Gold, this.ItemCount);
                    break;
                case ItemType.SoulEquip:
                    assetComp.asset = this._model;
                    ref var soulEquipComp = ref ECSHelper.Instance.SoulEquipDataStash.Add(
                        this.Entity
                    );
                    soulEquipComp.Data = this._originalSoulEquipData;
                    break;
                case ItemType.Weapon:
                    assetComp.asset = this._model;
                    var weaponData = new WeaponData(this._configID, this._randAttributes, this.Owner, this.IsShared);
                    ref var weaponComp = ref ECSHelper.Instance.WeaponStash.Add(
                        this.Entity
                    );
                    weaponComp.id = weaponData.Config.ID;
                    weaponComp.WeaponData = weaponData;
                    break;
                default:
                    assetComp.asset = "";
                    break;
            }

            this.ShowItem();
        }

        private void OnIsShareChanged(bool oldValue, bool newValue)
        {
            this.IsShared = newValue;

            // 修改ECS中的数据
            switch (this.ItemType)
            {
                case ItemType.SoulEquip:
                    ref var soulEquipComp = ref ECSHelper.Instance.SoulEquipDataStash.Get(
                        this.Entity
                    );
                    soulEquipComp.Data.Info.IsShared = this.IsShared;
                    QUnity.Dispatcher.Publish(this, new SoulEquipHudEventDefine.OnSharedChange());
                    break;
            }

            this.ShowItem();
        }

        private void ShowItem()
        {
            var playerId = ECSHelper.Instance.IdStash.Get(BattleGlobal.Instance.MyPlayer).id;
            if (playerId == this.Owner || this.IsShared)
            {
                this.gameObject.SetActive(true);
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }

        public void SetSoulEquip(SoulEquipData soulEquipData, Vector3 position)
        {
            this.ItemType = ItemType.SoulEquip;

            var config = MdbSystem.GetTable<Model>().Rows.Find(c => c.ID == 500002);
            if (config != null)
            {
                this._model = config.Asset;
            }

            this.transform.position = position;
            this._originalSoulEquipData = soulEquipData;
            this.Owner = soulEquipData.Info.Owner;
            this.IsShared = soulEquipData.Info.IsShared;
        }

        public void SetWeapon(WeaponData weaponData, Vector3 position)
        {
            this.ItemType = ItemType.Weapon;
            this._configID = weaponData.Config.ID;
            var modelConfig = MdbSystem.GetTable<Model>().Rows.Find(c => c.ID == weaponData.Config.ShowAsset);
            if (modelConfig != null)
            {
                this._model = modelConfig.Asset;
            }

            this.transform.position = position;

            this._randAttributes = weaponData.Info.RandAttributes;
            this.Owner = weaponData.Info.Owner;
            this.IsShared = weaponData.Info.IsShared;
        }


        public void SetMoney(MoneyType moneyType, int num, Vector3 position)
        {
            int modelId;
            if (moneyType == MoneyType.Gold)
            {
                if (num <= 0)
                {
                    return;
                }
                else if (num >= 500)
                {
                    modelId = 2003;
                }
                else if (num >= 100)
                {
                    modelId = 2002;
                }
                else
                {
                    modelId = 2001;
                }
            }
            else if (moneyType == MoneyType.TalentPoint)
            {
                modelId = 2003;
            }
            else
            {
                return;
            }

            var config = MdbSystem.GetTable<Model>().Rows.Find(c => c.ID == modelId);
            if (config != null)
            {
                this._model = config.Asset;
            }

            this.ItemType = ItemType.Money;
            this.ItemID = (int)moneyType;
            this.ItemCount = num;

            this.transform.position = position;
            this.Owner = ECSHelper.Instance.IdStash.Get(BattleGlobal.Instance.MyPlayer).id;
            this.IsShared = false;
        }

    }
}
