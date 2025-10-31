using NXII.Battle.BattleTask;
using NXII.Configs;
using System;
using System.Collections.Generic;
using NXII.MapEditor;

namespace NXII.Battle.RandomPool
{
    // 灵魂配件随机元素
    public class SoulEquipRandomElement : IRandomElement
    {
        private SoulEquip _config;

        private bool _isUnlock = false;
        private List<IBattleTask> _tasks = new List<IBattleTask>();

        // 被其他装备,技能,buff等互斥锁死的列表
        private List<string> _lockIds = new List<string>();

        // 被其他系统增加或减少的权重
        private int _changeWeight = 0;
        private List<string> _changeWeightIds = new List<string>();
        private List<int> _changeWeights = new List<int>();

        private Action _onUnlock;
        private SoulEquipRandomManager _manager;
        public SoulEquipRandomElement(SoulEquip config, SoulEquipRandomManager manager)
        {
            _config = config;
            _manager = manager;
            // 不需要完成任务解锁
            if (_config.TaskCompleteCount == 0)
            {
                _isUnlock = true;
                return;
            }

            foreach (var taskConfig in _config.UnlockTaskInfo)
            {
                // 根据配置表创建任务
                var task = BattleTaskFactory.CreateBattleTask((TaskType)taskConfig.TaskType, taskConfig.TaskParams);
                if (task == null)
                {
                    // error
                    // todo
                    continue;
                }

                // 任务没有完成
                if (!task.IsComplete())
                {
                    // 添加回调,任务完成的时候,检查element是否解锁
                    task.OnTaskComplete(CheckTaskUnlock);
                }
                
                _tasks.Add(task);
            }

            CheckTaskUnlock();
        }

        public SoulEquip GetConfig()
        {
            return _config;
        }

        public void UpdateTaskValue(TaskType taskType, int value)
        {
            foreach (var task in _tasks)
            {
                if (task.TaskType != taskType)
                {
                    continue;
                }

                if (task.IsComplete())
                {
                    continue;
                }
                
                task.UpdateTaskValue(value);
                
            }
        }
        
        
        /// <summary>
        /// 检查前置解锁任务是否完成
        /// </summary>
        public void CheckTaskUnlock()
        {
            // 已经解锁了,则不再检查
            if (_isUnlock)
            {
                return;
            }

            // 检查任务是否完成
            var completeCount = 0;
            foreach (var task in _tasks)
            {
                if (task.IsComplete())
                {
                    completeCount++;
                    if (completeCount >= _config.TaskCompleteCount)
                    {
                        _isUnlock = true;
                        _manager.OnElementUpdate(_config.ID);
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// 添加互斥锁
        /// </summary>
        /// <param name="lockId"></param>
        public void AddLock(string lockId)
        {
            _lockIds.Add(lockId);
        }

        /// <summary>
        /// 移除互斥锁
        /// </summary>
        /// <param name="lockId"></param>
        public void RemoveLock(string lockId)
        {
            _lockIds.Remove(lockId);
        }

        public void AddChangeWeight(string id, int weight)
        {
            _changeWeightIds.Add(id);
            _changeWeights.Add(weight);
            _changeWeight += weight;
        }

        public void UpdateChangeWeight(string id, int weight)
        {
            var index = _changeWeightIds.IndexOf(id);
            if (index >= 0)
            {
                _changeWeight -= _changeWeights[index];
                _changeWeights[index] = weight;
                _changeWeight += weight;
            }
        }

        public void RemoveChangeWeight(string id)
        {
            var index = _changeWeightIds.IndexOf(id);
            if (index >= 0)
            {
                _changeWeight -= _changeWeights[index];
                _changeWeightIds.RemoveAt(index);
                _changeWeights.RemoveAt(index);
            }
        }

        /// <summary>
        /// 是否被锁定,包含前置锁和互斥锁
        /// </summary>
        /// <returns></returns>
        public bool IsUnlock()
        {
            // 如果有锁定的ID,则不解锁
            return _lockIds.Count <= 0 && _isUnlock;
        }

        /// <summary>
        /// 获取最终权重
        /// </summary>
        /// <returns></returns>
        public int GetFinalWeight()
        {
            // 被锁定的情况下没有权重
            if (!IsUnlock())
            {
                return 0;
            }

            // 这里可以根据需要计算最终权重
            // 例如，可以使用 _config 的某些属性来计算权重
            // 这里简单返回一个固定值，实际使用中可以根据需求修改
            var finalWeight = _config.RandomWeight + _changeWeight;
            if(finalWeight < 0)
            {
                finalWeight = 0;
            }
            
            return finalWeight;
        }
    }
}