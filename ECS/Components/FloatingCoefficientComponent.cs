using Scellecs.Morpeh;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{
    /// <summary>
    ///  浮动系数组件
    /// </summary>
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    [System.Serializable]
    public struct FloatingCoefficientComponent : IComponent
    {
        public Queue<float> Coefficients; // 浮动系数队列

        public float GetCoefficient()
        {
            if (Coefficients.Count == 0)
            {
                var values = BattleFormula.Instance.FloatingCoefficient();
                foreach (var v in values)
                {
                    this.Coefficients.Enqueue(v);
                }
            }

            if (Coefficients.Count > 0)
            {
                return Coefficients.Dequeue(); // 获取并移除队列中的第一个系数
            }

            return 0f; // 如果队列为空，返回0
        }
    }
}