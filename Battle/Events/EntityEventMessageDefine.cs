using Scellecs.Morpeh;
using System;
using NXII.Battle.Controls;

namespace NXII.Battle
{
    public static class EntityEventMessageDefine
    {
        /// <summary>
        /// 基础数值变化事件
        /// </summary>
        public class NumericChangeEvent : EventArgs
        {
            public AttributesType Type;
            public Entity @Entity;
            public int Value;
        }

        /// <summary>
        /// 格挡事件
        /// </summary>
        public class BlockEvent : EventArgs
        {
            /// <summary>
            /// 攻击者
            /// </summary>
            public Entity FireEntity;
        }

        /// <summary>
        /// 屏障添加事件
        /// </summary>
        public class BarrierAddEvent : EventArgs
        {
        }

        /// <summary>
        /// 屏障移除事件
        /// </summary>
        public class BarrierRemoveEvent : EventArgs
        {
        }

        /// <summary>
        /// 攻击造成伤害事件
        /// </summary>
        public class AttackHurtEvent : EventArgs
        {
            /// <summary>
            /// 攻击者
            /// </summary>
            public Entity FireEntity;

            /// <summary>
            /// 目标者
            /// </summary>
            public Entity TargetEntity;

            /// <summary>
            /// 伤害
            /// </summary>
            public int Damage;

            /// <summary>
            /// 是否暴击
            /// </summary>
            public bool IsCrit;

            /// <summary>
            /// 目标是否死亡
            /// </summary>
            public bool TargetIsDie;

            /// <summary>
            /// 是否斩杀
            /// </summary>
            public bool IsBehead;

            /// <summary>
            /// 技能类型
            /// </summary>
            public int SkillType;
        }

        /// <summary>
        /// 攻击事件
        /// </summary>
        public class FireEvent : EventArgs
        {
            /// <summary>
            /// 攻击类型 变身
            /// </summary>
            public AttackType @AttackType;
        }

        /// <summary>
        /// 更换武器事件
        /// </summary>
        public class ChangeWaaponEvent : EventArgs
        {
            public int OldWeaponId; // 旧武器ID
            public int NewWeaponId; // 新武器ID
        }

        /// <summary>
        /// 装载灵魂装备事件
        /// </summary>
        public class LoadSoulEquipEvent : EventArgs
        {
            /// <summary>
            /// 灵魂配件ID
            /// </summary>
            public int Id;

            /// <summary>
            /// 灵魂配件选择的主属性类型
            /// </summary>
            public SoulEquipMainAttrType SemAttrType;

            /// <summary>
            /// 品质
            /// </summary>
            public int Quality;
        }

        /// <summary>
        /// 卸载灵魂装备事件
        /// </summary>
        public class UnloadSoulEquipEvent : EventArgs
        {
            /// <summary>
            /// 灵魂配件ID
            /// </summary>
            public int Id;
        }

        /// <summary>
        /// 被击事件
        /// </summary>
        public class BeHitEvent : EventArgs
        {
            /// <summary>
            /// 攻击者
            /// </summary>
            public Entity FireEntity;

            /// <summary>
            /// 伤害值
            /// </summary>
            public int Damage;
        }

        /// <summary>
        /// 进入大招持续状态事件
        /// </summary>
        public class EnterBigSkillStateEvent : EventArgs
        {
        }

        /// <summary>
        /// 退出大招持续状态事件
        /// </summary>
        public class ExitBigSkillStateEvent : EventArgs
        {
        }

        /// <summary>
        /// 玩家输入事件
        /// </summary>
        public class PlayerInputEvent : EventArgs
        {
            public PlayerInputData InputData;
        }

        /// <summary>
        /// 武器分解
        /// </summary>
        public class DisassembleEvent : EventArgs
        {
            /// <summary>
            /// 0:是武器
            /// </summary>
            public int Type;
            /// <summary>
            /// 武器配置id
            /// </summary>
            public int Id;

            /// <summary>
            /// 武器品质
            /// </summary>
            public int Quality;
        }

        /// <summary>
        /// 技能进入冷却事件
        /// </summary>
        public class SkillInCdEvent:EventArgs
        {
            public int SkillId;
            public SkillType SkillType;
        }

        /// <summary>
        /// 技能退出冷却事件
        /// </summary>
        public class SkillExitCdEvent:EventArgs
        {
            public int SkillId;
            public SkillType SkillType;
        }

        /// <summary>
        /// 货币更改事件
        /// </summary>
        public class MoneyChangeEvent:EventArgs
        {
            /// <summary>
            /// 货币类型
            /// </summary>
            public int Type;
            /// <summary>
            /// old value
            /// </summary>
            public int OldValue;
            /// <summary>
            /// new value
            /// </summary>
            public int NewValue;
        }
    }
}
