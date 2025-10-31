using NodeCanvas.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions.ExitConditions
{
    [System.Serializable]
    public class ExitConditionDecorator
    {
        private List<ExitConditionTask> _exitConditions = new List<ExitConditionTask>();
        private bool _isInitialized;

        public List<ExitConditionTask> ExitConditions => _exitConditions;
        public bool IsInitialized => _isInitialized;

        /// <summary>
        /// 初始化装饰器
        /// </summary>
        public void Initialize(List<ExitConditionTask> exitConditions, ActionTask actionTask)
        {
            if (!_isInitialized)
            {
                _exitConditions.AddRange(exitConditions);
                _isInitialized = true;
            }

            foreach (var item in _exitConditions)
            {
                item.Initialize(actionTask);
            }
        }

        /// <summary>
        /// 检查是否应该退出
        /// </summary>
        public bool ShouldExit()
        {
            if (_exitConditions.Count == 0)
                return true;

            return _exitConditions.All(condition => condition?.ShouldExit() == true);
        }

        /// <summary>
        /// 重置所有退出条件
        /// </summary>
        public void Reset()
        {
            foreach (var condition in _exitConditions)
            {
                condition?.Reset();
            }
        }
    }
}
