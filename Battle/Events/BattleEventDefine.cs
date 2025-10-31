using System;
using NXII.Battle.Controls;
using NXII.MapEditor;

namespace NXII.Battle
{
    public sealed class BattleEventDefine
    {
        // /// <summary>
        // /// 武器切换事件
        // /// </summary>
        // public sealed class WeaponChangedEvent : EventArgs
        // {
        //     /// <summary>
        //     /// 旧武器
        //     /// </summary>
        //     public int OldWeapon { get; set; }
        //
        //     /// <summary>
        //     /// 新武器
        //     /// </summary>
        //     public int NewWeapon { get; set; }
        // }

        /// <summary>
        /// 怪物创建
        /// </summary>
        public class AreaMonsterCreateEvent : EventArgs
        {
            /// <summary>
            /// 所属事件ID
            /// </summary>
            public string EventID { get; set; }

            /// <summary>
            /// 怪物ID
            /// </summary>
            public int MonsterID { get; set; }
        }

        /// <summary>
        /// 怪物死亡
        /// </summary>
        public class AreaMonsterDeathEvent : EventArgs
        {
            /// <summary>
            /// 所属事件ID
            /// </summary>
            public string EventID { get; set; }

            /// <summary>
            /// 怪物ID
            /// </summary>
            public int MonsterID { get; set; }

            /// <summary>
            /// 怪物类型
            /// </summary>
            public int MonsterType { get; set; }
        }

        /// <summary>
        /// 获取道具
        /// </summary>
        public class GetItemEvent : EventArgs
        {
            /// <summary>
            /// 物品ID
            /// </summary>
            public int ItemID { get; set; }

            /// <summary>
            /// 物品数量
            /// </summary>
            public int Count { get; set; }

            /// <summary>
            /// 物品类型
            /// </summary>
            public ItemType ItemType { get; set; }
        }

        /// <summary>
        /// 添加Buff
        /// </summary>
        public sealed class AddBufferEvent : EventArgs
        {
            public BuffController BuffController { get; set; }

            /// <summary>
            /// buffer信息
            /// </summary>
            public BuffInfo BuffInfo { get; set; }
        }

        /// <summary>
        /// 移除Buff
        /// </summary>
        public sealed class RemoveBufferEvent : EventArgs
        {
            /// <summary>
            /// bufferID
            /// </summary>
            public long BufferID { get; set; }
        }

        /// <summary>
        /// 触发器ID
        /// </summary>
        public class EnterAreaTriggerEvent : EventArgs
        {
            public string Tag { get; set; }
        }
    }
}
