using NXII.Battle.ECS.Components;
using NXII.Battle.States;
using QkFramework;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public class DizzinessSystem : UpdateSystem
    {
        private Filter _filter;

        public override void OnAwake()
        {
            _filter = this.World.Filter.With<DizzinessComponent>().With<NumericComponent>().With<ViewComponent>().Without<DieTag>()
                .Build();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in _filter)
            {
                ref var dizzinessComp = ref ECSHelper.Instance.DizzinessStash.Get(entity);
                ref var viewComp = ref ECSHelper.Instance.ViewStash.Get(entity);
                float currentTime = Time.time;

                // 眩晕值衰减逻辑
                if (!dizzinessComp.InDizziness)
                {
                    var dizzinessValue = entity.GetIntProperty(AttributesType.VertigoBlock);
                    var dizzinessMaxValue = entity.GetIntProperty(AttributesType.VertigoBlockMax);

                    float dTime = currentTime - dizzinessComp.LastHurtTime;
                    if (dTime >= dizzinessComp.DizzinessIndexClearTime)
                    {
                        dizzinessComp.Index = 0;
                    }

                    if (dizzinessValue >= dizzinessMaxValue)
                    {
                        if (entity.IsAlive())
                        {
                            // 眩晕值达到最大值，进入眩晕状态
                            viewComp.View.Hsm.ChangeStateForce(EStates.Dizziness);
                            continue;
                        }
                    }

                    if (dTime >= dizzinessComp.DizzinessStartReduceTime &&
                        dizzinessValue > 0)
                    {
                        // 开始衰减眩晕值
                        this.Reduce(entity, ref dizzinessComp);
                    }
                    else
                    {
                        dizzinessComp.ReduceTotal = 0;
                    }
                }
                else
                {
                    // 眩晕中, 开始衰减眩晕值
                   var r= this.Reduce(entity, ref dizzinessComp);
                   if (r == 0)
                   {
                       dizzinessComp.ReduceTotal = 0;
                       //退出眩晕状态
                       viewComp.View.Hsm.ChangeStateForce(EStates.IDLE);
                   }
                }
            }
        }

        /// <summary>
        /// 衰减眩晕值
        /// </summary>
        /// <param name="entity"></param>
        private int Reduce(Entity entity, ref DizzinessComponent comp)
        {
            int r = 0;
            var reduce = entity.GetIntProperty(AttributesType.VertigoReduce); //眩晕衰退值
            var reduceF = entity.GetFloatProperty(AttributesType.VertigoReduceF); //衰退系数
            var result = BattleFormula.Instance.GetDizzinessRecession(reduce, reduceF);
            if (result <= 0)
            {
                QUnity.Logger.LogError($"数值错误，眩晕衰退值小于等于0");
                return 0;
            }

            comp.ReduceTotal += result;
            if (comp.ReduceTotal >= 1)
            {
                int count = (int)comp.ReduceTotal;
                comp.ReduceTotal -= count;
                r = entity.AddVizziness(-count);
            }

            return r;
        }

    }
}
