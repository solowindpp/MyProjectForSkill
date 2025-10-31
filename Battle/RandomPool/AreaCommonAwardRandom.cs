using System.Collections.Generic;
using NXII.MapEditor;
using UnityEngine;

namespace NXII.Battle.RandomPool
{
    public class AreaCommonAwardRandom
    {
        private ProbabilityRandomPool _pool = new ProbabilityRandomPool("AreaCommonAwardRandom");

        private int _equipProb = 0;
        /// <summary>
        /// 武器概率
        /// </summary>
        private int _weaponProb = 0;
        /// <summary>
        /// 章节固定系数
        /// </summary>
        private int _coefficient = 0;

        private int _equipCount = 0;
        private int _weaponCount = 0;
        private int _areaCompleteCount = 0;


        public void Init()
        {
            _pool.Clear();
            _pool.AddItem((int)ItemType.SoulEquip, 0);
            _pool.AddItem((int)ItemType.Weapon, 0);
        }

        public void SetRandomParam(int equipProb, int weaponProb, int coefficient)
        {
            _equipProb = equipProb;
            _weaponProb = weaponProb;
            _coefficient = coefficient;
            this.UpdateProb();
        }

        public void UpdateCount(int equipCount, int weaponCount, int areaCompleteCount)
        {
            _equipCount = equipCount;
            _weaponCount = weaponCount;
            _areaCompleteCount = areaCompleteCount;
            this.UpdateProb();
        }

        public ItemType RandAwardType()
        {
            var awardType = this._pool.DrawOne();
            if (awardType == (int)ItemType.SoulEquip)
            {
                return ItemType.SoulEquip;
            }
            else if (awardType == (int)ItemType.Weapon)
            {
                return ItemType.Weapon;
            }
            return ItemType.None;
        }

        private void UpdateProb()
        {
            var equipProb = this.CalculateProb(_equipProb, _equipCount);
            var weaponProb = this.CalculateProb(_weaponProb, _weaponCount);
            _pool.UpdateWeight((int)ItemType.SoulEquip, equipProb);
            _pool.UpdateWeight((int)ItemType.Weapon, weaponProb);
        }

        /// <summary>
        /// 根据公式计算概率
        /// </summary>
        /// <returns></returns>
        private int CalculateProb(int prob, int count)
        {
            return 0;
            var tmp = this._areaCompleteCount;
            if (tmp == 0)
            {
                tmp = 1;
            }
            return prob + this._coefficient * (prob - count / tmp);
        }
    }
}