using Mirror;
using NXII.Battle.ECS;
using System.Collections.Generic;
using NXII.Battle.Scenes;
using NXII.Cmds;
using QkFramework;
using NXII.MapEditor;

namespace NXII.Battle
{
    public partial class Player
    {
        [Client]
        public void OnChangeReadyToNextChapter()
        {
            // 变更自己的准备值
            ECSHelper.Instance.ChapterInfoStash.Get(BattleGlobal.Instance.MyPlayer).isReady = !this.IsReadyToBattle;

            // 通知服务器变更章节切换Ready状态
            ChangeReadyToNextChapterRequest(!this.IsReadyToBattle);
        }

        /// <summary>
        /// 玩家自己场景切换完成之后
        /// </summary>
        [Client]
        public void OnChapterChanged()
        {
            var chapterId = Scenes.ChapterController.Instance.GetCurChapterId();
            var areaId = Scenes.ChapterController.Instance.FirstAreaId;
            ref var chapterComp = ref ECSHelper.Instance.ChapterInfoStash.Get(BattleGlobal.Instance.MyPlayer);
            // 章节相同，不处理
            if (chapterComp.curChapterId == chapterId)
            {
                return;
            }

            // 设置玩家章节和地块ID
            chapterComp.curChapterId = chapterId;

            ref var areaComp = ref ECSHelper.Instance.AreaInfoStash.Get(BattleGlobal.Instance.MyPlayer);
            areaComp.curAreaId = areaId;
            areaComp.selectAreaId = 0;
            areaComp.isEnterCurArea = true;

            // 已经确认下一个地块处理
            ChapterController.Instance.OnChangeCurArea(areaId);

            // 通知服务器玩家场景切换完成
            OnEnterChapterRequest(chapterId, areaId);
        }

        /// <summary>
        /// 玩家开始战斗
        /// </summary>
        [Client]
        public void OnStartFight()
        {
            this._characterController.enabled = true;
            CmdSystem.Excute<EnablePlayerControlCommand>();
        }

        /// <summary>
        /// 玩家自己更换灵魂配件
        /// </summary>
        /// <param name="soulEquipData"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        [Client]
        public SoulEquipData OnLoadSoulEquipment(SoulEquipData soulEquipData, int index)
        {
            // 不是服务器，需要修改服务器
            if (!isServer)
            {
                this.LoadSoulEquipmentRequest(soulEquipData.Info.ConfigID, soulEquipData.Info.RandAttributes,
                    soulEquipData.Info.Owner, soulEquipData.Info.IsShared, soulEquipData.EquipType, index);
            }

            return this.DoLoadSoulEquipment(soulEquipData, index);
        }

        [Client]
        public List<SoulEquipData> GetSoulEquipment(SoulEquipMainAttrType attrType)
        {
            var comp = ECSHelper.Instance.SoulEquipStash.Get(this.Entity);

            var list = new List<SoulEquipData>();
            foreach (var equipData in comp.SoulEquipments)
            {
                if (attrType == SoulEquipMainAttrType.None)
                {
                    list.Add(equipData);
                    continue;
                }

                if (equipData == null || !equipData.IsValid())
                {
                    continue;
                }

                if (equipData.EquipType == attrType)
                {
                    list.Add(equipData);
                }
            }

            return list;
        }

        [Client]
        public void PlayerChangeMoney(MoneyType moneyType, int changeValue)
        {
            this.Entity.AddMoney(moneyType, changeValue);
            QUnity.Dispatcher.Publish(new BattleEventDefine.GetItemEvent
            {
                ItemID = (int)moneyType,
                Count = changeValue,
                ItemType = ItemType.Money,
            });
        }
    }
}
