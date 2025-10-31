using System;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle;
using NXII.MapEditor;
using ParadoxNotion.Design;
using QkFramework;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.Skills.FlowNodes.Events
{
    [Name("监听全局事件")]
    [Category("QUnity/Skill/Event")]
    [Description("监听全局事件")]
    public class ListenGlobalEventNode : FlowControlNode
    {
        [SerializeField, ExposeField]
        [GatherPortsCallback]
        [DelayedField]
        [Name("事件类型")]
        private GlobalEventType _eventType = GlobalEventType.GetItem;

        #region GetItem

        private int _itemId;
        private int _itemCount;
        private ItemType _itemType;

        #endregion

        #region AnyMonsterDead

        private string _eventID;
        private int _monsterID;
        private int _monsterType;

        #endregion

        private FlowOutput _successOutput;
        private FlowOutput _dispatchOutput;
        private Flow _flow;

        protected override void RegisterPorts()
        {
            _successOutput = AddFlowOutput("Success");
            _dispatchOutput = AddFlowOutput("Dispatch");

            switch (_eventType)
            {
                case GlobalEventType.GetItem:
                    AddValueOutput("物品ID", () => _itemId);
                    AddValueOutput("物品数量", () => _itemCount);
                    AddValueOutput("物品类型", () => _itemType);
                    break;
                case GlobalEventType.ListenAnyMonsterDead:
                    AddValueOutput("事件ID", () => _eventID);
                    AddValueOutput("怪物ID", () => _monsterID);
                    AddValueOutput("怪物类型", () => _monsterType);
                    break;
            }

            AddFlowInput("In", (f) =>
            {
                switch (_eventType)
                {
                    case GlobalEventType.GetItem:
                        QUnity.Dispatcher.Subscribe<BattleEventDefine.GetItemEvent>(OnGetItemHandler);
                        break;
                    case GlobalEventType.ListenAnyMonsterDead:
                        QUnity.Dispatcher.Subscribe<BattleEventDefine.AreaMonsterDeathEvent>(OnMonsterDeadHandler);
                        break;
                }

                this._flow = f;
                f.Call(this._successOutput);
            });

            AddFlowInput("Break", (f) => { this.RemoveListener(); });
        }

        public override void OnGraphDissable()
        {
            this.RemoveListener();
        }

        private void RemoveListener()
        {
            switch (_eventType)
            {
                case GlobalEventType.GetItem:
                    QUnity.Dispatcher?.Unsubscribe<BattleEventDefine.GetItemEvent>(OnGetItemHandler);
                    break;
                case GlobalEventType.ListenAnyMonsterDead:
                    QUnity.Dispatcher?.Unsubscribe<BattleEventDefine.AreaMonsterDeathEvent>(OnMonsterDeadHandler);
                    break;
            }
        }

        #region Handers

        private void OnGetItemHandler(object sender, EventArgs e)
        {
            var getItemEvent = e as BattleEventDefine.GetItemEvent;
            if (getItemEvent == null) return;

            _itemId = getItemEvent.ItemID;
            _itemCount = getItemEvent.Count;
            _itemType = getItemEvent.ItemType;
            this._flow.Call(this._dispatchOutput);
        }

        private void OnMonsterDeadHandler(object sender, EventArgs e)
        {
            var monsterDeadEvent = e as BattleEventDefine.AreaMonsterDeathEvent;
            if (monsterDeadEvent == null) return;

            _eventID = monsterDeadEvent.EventID;
            _monsterID = monsterDeadEvent.MonsterID;
            _monsterType = monsterDeadEvent.MonsterType;
            this._flow.Call(this._dispatchOutput);
        }

        #endregion
    }
}
