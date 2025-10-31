using NXII.Configs;
using NXII.DB;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using System.Collections.Generic;

namespace NXII.Battle
{
    public class SoulEquipData
    {
        public SoulEquipInfo Info { get; set; }
        public SoulEquip Config { get; set; }
        public int MainSkill { get; private set; }
        public List<int> RandSkills { get; set; }

        public SoulEquipMainAttrType EquipType
        {
            get
            {
                if (!IsValid())
                {
                    return SoulEquipMainAttrType.None;
                }

                return (SoulEquipMainAttrType)this.Info.EquipTypeID;
            }
        }

        // public SoulEquipData()
        // {
        //     this.Info = new SoulEquipInfo();
        //     this.RandSkills = new List<int>();
        //     this.Config = null;
        //     this.MainSkill = 0;
        // }

        public SoulEquipData(int id, List<int> subAttrs, string owner, bool isShared = false,
            SoulEquipMainAttrType mainAttrType = SoulEquipMainAttrType.None)
        {
            var info = new SoulEquipInfo
            {
                ConfigID = id,
                EquipTypeID = (int)mainAttrType,
                RandAttributes = subAttrs,
                Owner = owner,
                IsShared = isShared
            };

            this.InitData(info);
        }


        public SoulEquipData(SoulEquipInfo soulEquipInfo)
        {
            InitData(soulEquipInfo);
        }

        public void InitData(SoulEquipInfo soulEquipInfo)
        {
            this.Info = soulEquipInfo;
            this.RandSkills = new List<int>();

            this.Config = QUnity.That.Get<IMDBSystem>().GetTable<SoulEquip>().Rows
                .Find(c => c.ID == this.Info.ConfigID);
            if (Config == null)
            {
                return;
            }

            // 设置主技能
            if (this.Info.EquipTypeID != (int)SoulEquipMainAttrType.None)
            {
                this.MainSkill = this.Config.MainProperties[Info.EquipTypeID];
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
                    QUnity.Logger.LogError($"SoulEquipData, RandAttributes config not found for ID: {attrId}");
                }
            }
        }

        public bool IsValid()
        {
            return this.Info != null && this.Config != null;
        }

        public int ChangeEquipType(SoulEquipMainAttrType newEquipType)
        {
            this.Info.EquipTypeID = (int)newEquipType;
            this.MainSkill = newEquipType == SoulEquipMainAttrType.None
                ? 0
                : this.Config.MainProperties[this.Info.EquipTypeID];
            return this.MainSkill;
        }
    }
}
