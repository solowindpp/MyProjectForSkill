using Mirror;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.Scenes;
using NXII.Battle.States;
using NXII.UI.BattleLobby;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle
{
    public partial class Player
    {
        /// <summary>
        /// 是否已经准备进入战斗
        /// </summary>
        [SyncVar(hook = nameof(IsReadyToBattleChanged))]
        public bool IsReadyToBattle = false;

        /// <summary>
        /// 当选择下一个地块时，选择的地块ID
        /// </summary>
        [SyncVar(hook = nameof(OnSelectAreaChanged))]
        public int SelectAreaId = 0;


        private void IsReadyToBattleChanged(bool oldReadyToBattle, bool newReadyToBattle)
        {
            var playerEntity = BattleGlobal.Instance.GetRoomPlayer(this.PlayerId);
            ECSHelper.Instance.ChapterInfoStash.Get(BattleGlobal.Instance.MyPlayer).isReady = this.IsReadyToBattle;

            // 判断是自己的Ready状态改变还是其他人的状态改变了
            if (isLocalPlayer)
            {
                // 还没有进入章节时
                if (Scenes.ChapterController.Instance.GetCurChapterId() <= 0)
                {
                    if (newReadyToBattle)
                    {
                        QUnity.Dispatcher.Publish<BattleLobbyEventDefine.PlayerReadyEvent>(this,
                            new BattleLobbyEventDefine.PlayerReadyEvent() { PlayerID = PlayerId });
                    }
                    else
                    {
                        QUnity.Dispatcher.Publish<BattleLobbyEventDefine.PlayerCancelReadyEvent>(this,
                            new BattleLobbyEventDefine.PlayerCancelReadyEvent() { PlayerID = PlayerId });
                    }
                }
            }
            else
            {
            }
        }

        private void OnSelectAreaChanged(int oldSelectId, int newSelectId)
        {
            // UI展示
            // todo


            QUnity.Logger.Log($"Player {this.PlayerId} selected area {newSelectId}");
        }

        protected override void Update()
        {
            // 服务器才执行地块事件
            if (isServer)
            {
                var comp = ECSHelper.Instance.ChapterInfoStash.Get(BattleGlobal.Instance.MyPlayer);
                if (comp.curChapterId > 0)
                {
                    ChapterController.Instance.ExecuteAreaEvent();
                }
            }

            // if (Input.GetKeyDown(KeyCode.Alpha1))
            // {
            //     ChangeWeaponRPC(1);
            // }

            // if (Input.GetKeyDown(KeyCode.Alpha2))
            // {
            //     ChangeWeaponRPC(2);
            // }

            // if (Input.GetKeyDown(KeyCode.Alpha3))
            // {
            //     ChangeWeaponRPC(3);
            // }

            // if (Input.GetKeyDown(KeyCode.Alpha4))
            // {
            //     ChangeWeaponRPC(4);
            // }

            // if (Input.GetKeyDown(KeyCode.Alpha5))
            // {
            //     ChangeWeaponRPC(5);
            // }

            // if (Input.GetKeyDown(KeyCode.Alpha6))
            // {
            //     ChangeWeaponRPC(6);
            // }

            base.Update();
        }
    }
}
