using NXII.Configs;
using NXII.DB;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using System.Collections.Generic;

namespace NXII.Battle
{
    public class WeaponData
    {
        public WeaponInfo Info { get; set; }
        public Weapon Config { get; set; }
        public int MainSkill => Config.MainAttrID;
        public List<int> RandSkills { get; set; }

        public WeaponData(int id, List<int> subAttrs, string owner, bool isShared = false)
        {
            var info = new DB.WeaponInfo
            {
                ConfigID = id,
                RandAttributes = subAttrs,
                Owner = owner,
                IsShared = isShared
            };

            this.InitData(info);
        }


        public WeaponData(DB.WeaponInfo WeaponInfo)
        {
            InitData(WeaponInfo);
        }

        public void InitData(DB.WeaponInfo WeaponInfo)
        {
            this.Info = WeaponInfo;
            this.RandSkills = new List<int>();

            this.Config = QUnity.That.Get<IMDBSystem>().GetTable<Weapon>().Rows
                .Find(c => c.ID == this.Info.ConfigID);
            if (Config == null)
            {
                return;
            }

            // 设置随机词条技能
            foreach (var attrId in this.Info.RandAttributes)
            {
                var attrConfig = QUnity.That.Get<IMDBSystem>().GetTable<EquipAttr>().Rows
                    .Find(c => c.ID == attrId);
                if (attrConfig != null)
                {
                    this.RandSkills.Add(attrConfig.Skillid);
                }
                else
                {
                    QUnity.Logger.LogError($"WeaponData, RandAttributes config not found for ID: {attrId}");
                }
            }
        }

        public bool IsValid()
        {
            return this.Info != null && this.Config != null;
        }
    }
}
