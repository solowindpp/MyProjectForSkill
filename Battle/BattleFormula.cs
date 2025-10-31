using System;
using QkFramework;
using QkFramework.Utils;
using QkFramework.Utils.Helper;
using UnityEngine;
using Random = UnityEngine.Random;

namespace NXII.Battle
{
    #region 角色的伤害公式

    /// <summary>
    /// 战斗公式 帮助类
    /// </summary>
    public class BattleFormula : SingletonClass<BattleFormula>
    {
        #region 临时的简易公式

        /// <summary>
        /// 武器伤害公式
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="cv"></param>
        /// <param name="qa"></param>
        /// <param name="bf"></param>
        /// <param name="crit"></param>
        /// <param name="critDamage"></param>
        /// <param name="targetDef"></param>
        /// <param name="isCrit"></param>
        /// <returns></returns>
        public int WeaponHurtSimple(int atk, float cv, float qa, float bf, float crit, float critDamage,
            float targetDef,
            out bool isCrit)
        {
            int r = 0;
            isCrit = Random.Range(1, 101) <= crit;
            float critV = isCrit ? critDamage : 1;
            r = (int)(atk * cv * qa * bf * (1 - targetDef) * critV);
            return r;
        }

        /// <summary>
        /// 特殊技能伤害公式(Y 技能)
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="cv"></param>
        /// <param name="ya">Y特技增伤</param>
        /// <param name="bf"></param>
        /// <param name="crit"></param>
        /// <param name="critDamage"></param>
        /// <param name="targetDef"></param>
        /// <param name="isCrit"></param>
        /// <returns></returns>
        public int SpecialSkillHurt(int atk, float cv, float ya, float bf, float crit, float critDamage, int targetDef,
            out bool isCrit)
        {
            int r = 0;
            isCrit = Random.Range(1, 101) <= crit;
            float critV = isCrit ? critDamage : 1;
            r = (int)(atk * cv * ya * bf * (1 - targetDef) * critV);
            return r;
        }

        /// <summary>
        /// 大招伤害公式
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="cv"></param>
        /// <param name="sa">大招增伤</param>
        /// <param name="bf"></param>
        /// <param name="crit"></param>
        /// <param name="critDamage"></param>
        /// <param name="targetDef"></param>
        /// <param name="isCrit"></param>
        /// <returns></returns>
        public int BigSkillHurt(int atk, float cv, float sa, float bf, float crit, float critDamage, int targetDef,
            out bool isCrit)
        {
            int r = 0;
            isCrit = Random.Range(1, 101) <= crit;
            float critV = isCrit ? critDamage : 1;
            r = (int)(atk * cv * sa * bf * (1 - targetDef) * critV);
            return r;
        }

        /// <summary>
        /// 瞬身技能伤害
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="cv"></param>
        /// <param name="da">瞬身增伤</param>
        /// <param name="bf"></param>
        /// <param name="crit"></param>
        /// <param name="critDamage"></param>
        /// <param name="targetDef"></param>
        /// <param name="isCrit"></param>
        /// <returns></returns>
        public int InstantDodgeHurt(int atk, float cv, float da, float bf, float crit, float critDamage, int targetDef,
            out bool isCrit)
        {
            int r = 0;
            isCrit = Random.Range(1, 101) <= crit;
            float critV = isCrit ? critDamage : 1;
            r = (int)(atk * cv * da * bf * (1 - targetDef) * critV);
            return r;
        }

        /// <summary>
        /// 飞行弹道伤害公式
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="cv"></param>
        /// <param name="fa"></param>
        /// <param name="bf"></param>
        /// <param name="crit"></param>
        /// <param name="critDamage"></param>
        /// <param name="targetDef"></param>
        /// <param name="isCrit"></param>
        /// <returns></returns>
        public int BulletHurt(int atk, float cv, float fa, float bf, float crit, float critDamage, int targetDef,
            out bool isCrit)
        {
            int r = 0;
            isCrit = Random.Range(1, 101) <= crit;
            float critV = isCrit ? critDamage : 1;
            r = (int)(atk * cv * fa * bf * (1 - targetDef) * critV);
            return r;
        }

        /// <summary>
        /// 衍生伤害公式
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="cv"></param>
        /// <param name="za"></param>
        /// <param name="bf"></param>
        /// <param name="crit"></param>
        /// <param name="critDamage"></param>
        /// <param name="targetDef"></param>
        /// <param name="isCrit"></param>
        /// <returns></returns>
        public int DerivativeHurt(int atk, float cv, float za, float bf, float crit, float critDamage, int targetDef,
            out bool isCrit)
        {
            int r = 0;
            isCrit = Random.Range(1, 101) <= crit;
            float critV = isCrit ? critDamage : 1;
            r = (int)(atk * cv * za * bf * (1 - targetDef) * critV);
            return r;
        }

        /// <summary>
        /// 持续伤害公式
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="bf"></param>
        /// <param name="targetDef"></param>
        /// <returns></returns>
        public int ContinueHurt(int atk, float bf, int targetDef)
        {
            int r = 0;
            r = (int)(atk * bf * (1 - targetDef));
            return r;
        }

        /// <summary>
        /// 衍生持续伤害公式
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="bf"></param>
        /// <param name="targetDef"></param>
        /// <returns></returns>
        public int DerivativeContinueHurt(int atk, float bf, int targetDef)
        {
            int r = 0;
            r = (int)(atk * bf * (1 - targetDef));
            return r;
        }

        /// <summary>
        /// 怪物直伤公式
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="cv"></param>
        /// <param name="lv"></param>
        /// <param name="bf"></param>
        /// <param name="crit"></param>
        /// <param name="critDamage"></param>
        /// <param name="targetDef"></param>
        /// <param name="isCrit"></param>
        /// <returns></returns>
        public int MonsterHurt(int atk, float cv, int lv, float bf, float crit, float critDamage, float targetDef,
            out bool isCrit)
        {
            int r = 0;
            isCrit = Random.Range(1, 101) <= crit;
            float critV = isCrit ? critDamage : 1;
            r = (int)(atk * cv * lv * bf * (1 - targetDef) * critV);
            return r;
        }

        /// <summary>
        /// 怪物Dot伤害公式
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="cv"></param>
        /// <param name="lv"></param>
        /// <param name="bf"></param>
        /// <param name="targetDef"></param>
        /// <returns></returns>
        public int MonsterDotHurt(int atk, float cv, int lv, float bf, float targetDef)
        {
            int r = 0;
            r = (int)(atk * cv * lv * bf * (1 - targetDef));
            return r;
        }

        #endregion

        #region Dizziness 眩晕相关公式

        /// <summary>
        /// 获取当前伤害产生的眩晕值
        /// </summary>
        /// <param name="atk"></param>
        /// <param name="dizzinessAddition"></param>
        /// <param name="vertigoDef"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public int GetDizzinessValue(int atk, float dizzinessAddition, float vertigoDef, int index)
        {
            if (atk == 0) return 0;
            if (dizzinessAddition == 0) return 0; //特殊约定，如果加成是0，表示不增加眩晕值
            float def = (1 - vertigoDef * index);
            def = Mathf.Clamp(def, 0, def);
            int r = (int)(atk * (1 + dizzinessAddition) * def);
            r = Mathf.Clamp(r, 0, r);
            QUnity.Logger.Log($"Dizziness:{r} Atk:{atk} Dizziness:{dizzinessAddition} Index:{index} Def:{def}");
            return r;
        }

        /// <summary>
        /// 获取眩晕值衰减值/秒
        /// </summary>
        /// <param name="vertigoReduce">衰减值</param>
        /// <param name="recessionCoefficient">衰减系数</param>
        /// <returns></returns>
        public float GetDizzinessRecession(int vertigoReduce, float recessionCoefficient)
        {
            float r = (vertigoReduce * Time.deltaTime * recessionCoefficient);
            return r;
        }

        #endregion


        /// <summary>
        /// 基础信仰加成 bf
        /// </summary>
        /// <param name="x">有根之灵基础加成</param>
        /// <param name="y">无根之灵基础加成</param>
        /// <param name="n">有根之灵灵魂配件数量</param>
        /// <param name="m">无根之灵灵魂配件数量</param>
        /// <returns></returns>
        public float FaithAddition(float x, float y, int n, int m)
        {
            float r = 0;
            r = (1 + x) * n * 0.2f + (1 + y) * m * 0.2f;
            return r;
        }

        /// <summary>
        /// 怪物的基础信仰加成 bf
        /// </summary>
        /// <param name="x">有根之灵基础加成</param>
        /// <param name="y">无根之灵基础加成</param>
        /// <returns></returns>
        public float MonsterFaithAddition(FaithType faithType, float x, float y)
        {
            switch (faithType)
            {
                case FaithType.None:
                    return 1;
                case FaithType.Roots:
                    return 1 + x;
                case FaithType.Rootless:
                    return 1 + y;
            }

            return 1;
        }

        /// <summary>
        /// 全局信仰通用加成 gf
        /// </summary>
        /// <param name="x">全局有根之灵加成</param>
        /// <param name="y">全局无根之灵加成</param>
        /// <param name="n">有根之灵灵魂配件数量</param>
        /// <param name="m">无根之灵灵魂配件数量</param>
        /// <returns></returns>
        public float FaithGlobalNormalAddition(float x, float y, int n, int m)
        {
            float r = 0;
            r = Mathf.Pow(1 + x, n) * 0.2f + Mathf.Pow(1 + y, m) * 0.2f;
            return r;
        }

        /// <summary>
        /// 全局信仰技能加成 gfs
        /// </summary>
        /// <param name="x">全局有根之灵加成</param>
        /// <param name="y">全局无根之灵加成</param>
        /// <param name="n">有根之灵灵魂配件数量</param>
        /// <param name="m">无根之灵灵魂配件数量</param>
        /// <returns></returns>
        public float FaithGlobalSKillAddition(float x, float y, int n, int m)
        {
            float r = 0;
            r = (1 + x) * n * 0.2f + (1 + y) * m * 0.2f;
            return r;
        }


        /// <summary>
        /// 全局信仰技能dot加成 gfsd
        /// </summary>
        /// <param name="x">全局有根之灵加成</param>
        /// <param name="y">全局无根之灵加成</param>
        /// <param name="n">有根之灵灵魂配件数量</param>
        /// <param name="m">无根之灵灵魂配件数量</param>
        /// <returns></returns>
        public float FaithGlobalDotAddition(float x, float y, int n, int m)
        {
            float r = 0;
            r = Mathf.Pow(Mathf.Pow(1 + x, 2), n) * 0.2f + (1 + y) * m * 0.2f;
            return r;
        }

        /// <summary>
        /// 获取浮动系数值
        /// </summary>
        /// <returns></returns>
        public float[] FloatingCoefficient()
        {
            var v = FormulaHelper.GenerateFixedSumArray(0.9f, 1.1f, 10, 10);
            return v;
        }

        // /// <summary>
        // /// 武器直伤公式
        // /// </summary>
        // /// <param name="atk">技能基础伤害</param>
        // /// <param name="cv">浮动系数</param>
        // /// <param name="qa">武器品质加成</param>
        // /// <param name="bf">基础信仰加成</param>
        // /// <param name="ntk">通用增伤加成</param>
        // /// <param name="gtk">通用直伤加成</param>
        // /// <param name="gf">全局信仰通用加成</param>
        // /// <param name="crit">暴击率</param>
        // /// <param name="critDamage">暴击伤害</param>
        // /// <param name="targetDef">目标的减伤系数</param>
        // /// <param name="isCrit">返回值 是否暴击</param>
        // /// <returns></returns>
        // public float WeaponNormalHurt(int atk, float cv, float qa, float bf, float ntk, float gtk, float gf, float crit,
        //     float critDamage, float targetDef, out bool isCrit)
        // {
        //     int r = 0;
        //     isCrit = Random.Range(1, 101) <= crit;
        //     float critV = isCrit ? critDamage : 1;
        //     float v = atk * cv * qa * bf * (1 + ntk + gtk) * gf * critV * (1 - targetDef);
        //     r = (int)v;
        //     return r;
        // }


        // /// <summary>
        // /// 武器dot 伤害公式
        // /// </summary>
        // /// <param name="atk">技能基础伤害</param>
        // /// <param name="cv">浮动系数</param>
        // /// <param name="qa">武器品质加成</param>
        // /// <param name="bf">基础信仰加成</param>
        // /// <param name="ntk">通用增伤加成</param>
        // /// <param name="gtk">通用直伤加成</param>
        // /// <param name="gf">全局信仰通用加成</param>
        // /// <param name="targetDef">目标的减伤系数</param>
        // /// <returns></returns>
        // public float WeaponDotHurt(int atk, float cv, float qa, float bf, float ntk, float gtk, float gf,
        //     float targetDef)
        // {
        //     int r = 0;
        //     float v = atk * cv * qa * bf * (1 + ntk + gtk) * gf * (1 - targetDef);
        //     r = (int)v;
        //     return r;
        // }
        //
        // /// <summary>
        // /// 技能直伤公式
        // /// </summary>
        // /// <param name="atk">技能基础伤害</param>
        // /// <param name="cv">浮动系数</param>
        // /// <param name="qa">武器品质加成</param>
        // /// <param name="bf">基础信仰加成</param>
        // /// <param name="ntk">通用增伤加成</param>
        // /// <param name="gtk">通用直伤加成</param>
        // /// <param name="gfs">全局信仰技能加成</param>
        // /// <param name="crit">暴击率</param>
        // /// <param name="critDamage">暴击伤害</param>
        // /// <param name="targetDef">目标的减伤系数</param>
        // /// <param name="isCrit">返回值 是否暴击</param>
        // /// <returns></returns>
        // public float SkillNormalHurt(int atk, float cv, float qa, float bf, float ntk, float gtk, float gfs, float crit,
        //     float critDamage, float targetDef, out bool isCrit)
        // {
        //     int r = 0;
        //     isCrit = Random.Range(1, 101) <= crit;
        //     float critV = isCrit ? critDamage : 1;
        //     float v = atk * cv * qa * bf * (ntk + gtk + gfs) * critV * (1 - targetDef);
        //     r = (int)v;
        //     return r;
        // }
        //
        // /// <summary>
        // /// 技能 dot 伤害公式
        // /// </summary>
        // /// <param name="atk">技能基础伤害</param>
        // /// <param name="cv">浮动系数</param>
        // /// <param name="qa">武器品质加成</param>
        // /// <param name="bf">基础信仰加成</param>
        // /// <param name="ntk">通用增伤加成</param>
        // /// <param name="gtk">通用直伤加成</param>
        // /// <param name="gfsd">全局信仰技能dot加成</param>
        // /// <param name="targetDef">目标的减伤系数</param>
        // /// <returns></returns>
        // public float SkillDotHurt(int atk, float cv, float qa, float bf, float ntk, float gtk, float gfsd,
        //     float targetDef)
        // {
        //     int r = 0;
        //     float v = atk * cv * qa * bf * (1 + ntk + gtk) * gfsd * (1 - targetDef);
        //     r = (int)v;
        //     return r;
        // }

        #endregion
    }
}
