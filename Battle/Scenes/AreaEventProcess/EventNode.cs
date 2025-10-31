using NXII.MapEditor;
using System.Collections.Generic;
using QkFramework;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventNode
    {
        private IEventInfo _eventInfo;

        private List<IEventCondition> _condition;
        private List<IEventEffect> _effects;

        private bool _isCompleted = false;
        private bool _isLooping = false;

        public EventNode(IEventInfo eventInfo, bool isTriggerEvent)
        {
            this._eventInfo = eventInfo;
            // 触发事件
            if (isTriggerEvent)
            {
                this.InitConditions(eventInfo.TriggerConditionData);
                this.InitEffects(eventInfo.TriggerEffectData);
            }
            else
            {
                this.InitConditions(eventInfo.CompletionConditionData);
                this.InitEffects(eventInfo.CompletionEffectData);
            }

            if (this._condition.Count == 0 && this._effects.Count == 0)
            {
                this._isCompleted = true;
            }
        }

        public bool IsLooping()
        {
            return _isLooping;
        }

        public bool IsCompleted()
        {
            return _isCompleted;
        }

        public bool CheckComplete()
        {
            if (_isCompleted)
                return true;

            if (this._condition.Count == 0)
            {
                this.OnEventCompleted();
                return this._isCompleted;
            }

            if (this._eventInfo.TriggerImplementType == EventTriggerImplementType.All)
            {
                // 判断条件完成
                foreach (var condition in _condition)
                {
                    // 条件完成
                    if (!condition.CheckComplete())
                    {
                        return this._isCompleted;
                    }
                }

                this.OnEventCompleted();
            }
            // 完成一个就算完成
            else
            {
                // 判断条件完成
                foreach (var condition in _condition)
                {
                    // 条件完成
                    if (condition.CheckComplete())
                    {
                        this.OnEventCompleted();
                        break;
                    }
                }
            }

            return this._isCompleted;
        }

        public void OnDestroy()
        {
            foreach (var condition in this._condition)
            {
                condition.OnDestroy();
            }

            foreach (var effect in this._effects)
            {
                effect.OnDestroy();
            }

            this._condition.Clear();
            this._effects.Clear();
            this._eventInfo = null;
        }

        public bool IsInitialized()
        {
            return _eventInfo != null;
        }


        public void Reset()
        {
            foreach (var condition in this._condition)
            {
                condition.Reset();
            }

            this._isCompleted = false;
        }

        private void OnEventCompleted()
        {
            this._isCompleted = true;

            // 执行所有完成效果
            foreach (var effect in this._effects)
            {
                effect.OnComplete();
            }
        }

        private void InitConditions(List<IEventData> conditions)
        {
            this._condition = new List<IEventCondition>();
            foreach (var iEventData in conditions)
            {
                IEventCondition triggerCondition = null;
                switch (iEventData.Type)
                {
                    case (int)EventTriggerConditionType.EnterTrigger:
                        triggerCondition = new EventConditionEnterTrigger(iEventData, this._eventInfo.Id.ToString());
                        break;
                    case (int)EventTriggerConditionType.Delay:
                        triggerCondition = new EventConditionDelay(iEventData);
                        break;
                    case (int)EventTriggerConditionType.SelfLoopByCount:
                        triggerCondition = new EventConditionSelfLoopByCount(iEventData);
                        this._isLooping = true;
                        break;
                    case (int)EventTriggerConditionType.KillAllEnemyInEvent:
                        triggerCondition =
                            new EventConditionOnKillAllEnemyInEvent(iEventData, this._eventInfo.Id.ToString());
                        break;
                    case (int)EventTriggerConditionType.KillAllEnemyInArea:
                        triggerCondition = new EventConditionOnKillAllEnemyInArea(iEventData);
                        break;
                    case (int)EventTriggerConditionType.OnAreaFight:
                        triggerCondition = new EventConditionOnAreaFight(iEventData);
                        break;
                    case (int)EventTriggerConditionType.KillOrderTagAndCountEnemy:
                        triggerCondition =
                            new EventConditionKillOrderTagAndCountEnemy(iEventData);
                        break;
                    case (int)EventTriggerConditionType.AliveOrderTagAndCountEnemy:
                        triggerCondition =
                            new EventConditionAliveOrderTagAndCountEnemy(iEventData);
                        break;
                    case (int)EventTriggerConditionType.KillOrderTagAndCountOnEventStart:
                        triggerCondition =
                            new EventConditionKillOrderTagAndCountOnEventStart(iEventData);
                        break;
                    default:
                        QUnity.Logger.LogError(
                            $"EventID:{this._eventInfo.Id}, EventName:{this._eventInfo.Name}, EventCondition:{iEventData.Type}, 未知的条件类型, 请检查事件配置。");
                        continue;
                }

                this._condition.Add(triggerCondition);
            }
        }

        private void InitEffects(List<IEventData> effects)
        {
            this._effects = new List<IEventEffect>();
            foreach (var iEventData in effects)
            {
                IEventEffect triggerEffect = null;
                switch (iEventData.Type)
                {
                    case (int)EventTriggerEffectType.ElementCreate:
                        triggerEffect = new EventEffectElementCreate(iEventData, this._eventInfo.Id.ToString());
                        break;
                    case (int)EventTriggerEffectType.PlotCompleted:
                        triggerEffect = new EventEffectPlotCompleted(iEventData);
                        break;
                    case (int)EventTriggerEffectType.TriggerStoryByID:
                        triggerEffect = new EventEffectTriggerStoryByID(iEventData);
                        break;
                    default:
                        QUnity.Logger.LogError(
                            $"EventID:{this._eventInfo.Id}, EventName:{this._eventInfo.Name}, TriggerEffect:{iEventData.Type}, 未知的结果类型, 请检查事件配置。");
                        continue;
                }

                this._effects.Add(triggerEffect);
            }
        }
    }
}
