using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using System.Collections.Generic;
using System;
using NXII;
using UnityEngine;

namespace HotFix.Battle.BTree
{
    [System.Serializable]
    public enum ECheckType
    {
        Absolute,
        Percentage,
        PercentageDecay
    }

    [System.Serializable]
    public struct AttributesCheck
    {
        public AttributesType Attribute;
        public float Value;
        public ECheckType CheckType;
        public ECompareOperator CompareOperator;
    }

    [Name("检查属性")]
    [Category("QUnity/QJ")]
    public class CheckPropertiesCondition : BaseConditionTask
    {
        public List<BBParameter<AttributesCheck>> Checks = new();

        [Name("是否需要完成所有条件")] public BBParameter<bool> RequireAllConditions = true;

        protected override string info => $"{Checks.Count} 条属性检查 ({(RequireAllConditions.value ? "全部" : "任一")})";

        private static readonly Dictionary<AttributesType, AttributesType> AttributeMaxMapping = new()
        {
            { AttributesType.Hp, AttributesType.MaxHp },
            { AttributesType.Mana, AttributesType.ManaMax },
            { AttributesType.VertigoBlock, AttributesType.VertigoBlockMax }
        };

        private struct DecayState
        {
            public float InitialValue;
            public float NextThreshold;
            public bool Initialized;
        }

        private readonly Dictionary<string, DecayState> _decayStates = new();
        private readonly HashSet<string> _unsupportedOpWarned = new();
        private readonly HashSet<string> _invalidStepWarned = new();

        protected override bool OnCheck()
        {
            var self = this.agent;

            if (self.Id == 0)
            {
                return false;
            }

            int passedChecks = 0;

            foreach (var checkParam in Checks)
            {
                var check = checkParam.value;

                if (PerformAttributeCheck(self, check))
                {
                    passedChecks++;

                    if (!RequireAllConditions.value)
                    {
                        return true;
                    }
                }
                else if (RequireAllConditions.value)
                {
                    return false;
                }
            }

            if (RequireAllConditions.value)
            {
                return passedChecks == Checks.Count;
            }

            return passedChecks > 0;
        }

        private bool PerformAttributeCheck(Entity self, AttributesCheck check)
        {
            float currentValue = GetAttributeValue(self, check.Attribute);

            if (check.CheckType == ECheckType.PercentageDecay)
            {
                return EvaluatePercentageDecay(self, check, currentValue);
            }

            float compareValue = check.Value;

            if (check.CheckType == ECheckType.Percentage)
            {
                if (AttributeMaxMapping.TryGetValue(check.Attribute, out AttributesType maxAttributeType))
                {
                    float maxValue = GetAttributeValue(self, maxAttributeType);
                    compareValue = maxValue * (check.Value / 100f);
                }
                else
                {
                    UnityEngine.Debug.LogWarning($"属性 {check.Attribute} 不支持百分比检查，因为没有对应的最大值属性");
                    return false;
                }
            }

            return CompareValues(currentValue, compareValue, check.CompareOperator);
        }

        private float GetAttributeValue(Entity self, AttributesType attributeType)
        {
            switch (attributeType)
            {
                case AttributesType.Hp:
                case AttributesType.MaxHp:
                case AttributesType.Mana:
                case AttributesType.ManaMax:
                case AttributesType.VertigoBlock:
                case AttributesType.VertigoBlockMax:
                    return (float)self.GetAttributeAsInt(attributeType);

                default:
                    return self.GetAttributeAsFloat(attributeType);
            }
        }

        private bool CompareValues(float currentValue, float compareValue, ECompareOperator compareOperator)
        {
            const float epsilon = 1e-6f;

            return compareOperator switch
            {
                ECompareOperator.GreaterThan => currentValue > compareValue,
                ECompareOperator.GreaterThanOrEqual => currentValue >= compareValue - epsilon,
                ECompareOperator.LessThan => currentValue < compareValue,
                ECompareOperator.LessThanOrEqual => currentValue <= compareValue + epsilon,
                ECompareOperator.Equal => Math.Abs(currentValue - compareValue) < epsilon,
                ECompareOperator.NotEqual => Math.Abs(currentValue - compareValue) >= epsilon,
                _ => false
            };
        }

        private string BuildDecayKey(Entity self, AttributesCheck check)
        {
            return $"{self.Id}:{check.Attribute}:{check.Value}:{check.CompareOperator}";
        }

        private bool EvaluatePercentageDecay(Entity self, AttributesCheck check, float currentValue)
        {
            var key = BuildDecayKey(self, check);
            var operatorSupported = check.CompareOperator == ECompareOperator.LessThan ||
                                     check.CompareOperator == ECompareOperator.LessThanOrEqual;
            if (!operatorSupported)
            {
                if (!_unsupportedOpWarned.Contains(key))
                {
                    _unsupportedOpWarned.Add(key);
                    UnityEngine.Debug.LogWarning(
                        $"PercentageDecay 仅支持 LessThan/LessThanOrEqual，当前为 {check.CompareOperator}");
                }

                return false;
            }

            if (!_decayStates.TryGetValue(key, out var state) || !state.Initialized)
            {
                state = new DecayState
                {
                    InitialValue = currentValue,
                    NextThreshold = currentValue,
                    Initialized = true
                };
                _decayStates[key] = state;
                return false;
            }

            if (currentValue > state.NextThreshold)
            {
                if (currentValue > state.InitialValue)
                {
                    state.InitialValue = currentValue;
                    state.NextThreshold = currentValue;
                }
                else
                {
                    state.NextThreshold = currentValue;
                }

                _decayStates[key] = state;
                return false;
            }

            float stepSize = state.InitialValue * (check.Value / 100f);
            if (stepSize <= 0f)
            {
                if (!_invalidStepWarned.Contains(key))
                {
                    _invalidStepWarned.Add(key);
                    UnityEngine.Debug.LogWarning(
                        $"PercentageDecay 无效步长：InitialValue={state.InitialValue}, Percent={check.Value}%");
                }

                return false;
            }

            var triggerPoint = state.NextThreshold - stepSize;
            var shouldTrigger = check.CompareOperator == ECompareOperator.LessThanOrEqual
                ? currentValue <= triggerPoint
                : currentValue < triggerPoint;

            if (shouldTrigger)
            {
                // 更新下一个阈值
                // 如果一次下降了多个步长，需要正确计算新的阈值
                int stepsDropped = Mathf.FloorToInt((state.NextThreshold - currentValue) / stepSize);
                state.NextThreshold = state.NextThreshold - (stepSize * stepsDropped);
                _decayStates[key] = state;

                return true;
            }

            return false;
        }

        protected override void OnTaskInspectorGUI()
        {
            base.OnTaskInspectorGUI();
        }
    }
}
