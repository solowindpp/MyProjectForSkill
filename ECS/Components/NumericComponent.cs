using Scellecs.Morpeh;
using System.Collections.Generic;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct NumericComponent : IComponent
    {
        public Dictionary<int, int> numericDic;

        public int this[AttributesType numericType]
        {
            get
            {
                if (this.numericDic.TryGetValue((int)numericType, out int value))
                {
                    return value;
                }
                return -1;
            }
        }
    }
}