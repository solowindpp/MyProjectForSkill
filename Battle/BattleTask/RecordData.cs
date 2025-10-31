using System;

namespace NXII.Battle.BattleTask
{
    // 任务,当前值
    public class StringKeyValueTask
    {
        protected string CompleteValue = string.Empty;
        private string _keyValue = string.Empty;
        private bool _isComplete = false;
        private Action _onComplete;

        public void ResetData()
        {
            // 重置最大值
            _keyValue = string.Empty;
            _isComplete = false;
        }

        public void CheckComplete()
        {
            // 判断是否完成
            if (_keyValue != CompleteValue)
            {
                _isComplete = false;
                return;
            }

            _isComplete = true;
            // 任务完成回调
            if (_onComplete == null)
            {
                return;
            }

            _onComplete.Invoke();
            _onComplete = null;
        }

        public bool IsComplete()
        {
            return this._isComplete;
        }

        public void OnTaskComplete(Action onTaskComplete)
        {
            // 任务完成回调
            _onComplete = onTaskComplete;
        }

        public string GetTaskValue()
        {
            return _keyValue;
        }

        public string GetCompleteValue()
        {
            return CompleteValue;
        }


        // 更新记录
        public bool UpdateData(string value)
        {
            // 已经完成的任务不再更新
            if (_isComplete)
            {
                return true;
            }

            // 更新最大值
            if (value != _keyValue)
            {
                _keyValue = value;
                CheckComplete();
            }

            return _isComplete;
        }
    }

    // 任务,累计值
    public class AccumulateValueTask
    {
        protected int CompleteValue = 0;
        private int _accumulateValue = 0;
        private bool _isComplete = false;
        private Action _onComplete;

        public void ResetData()
        {
            // 重置累计值
            _accumulateValue = 0;
        }

        public void CheckComplete()
        {
            // 判断是否完成
            if (_accumulateValue < CompleteValue)
            {
                _isComplete = false;
                return;
            }

            _isComplete = true;
            // 任务完成回调
            if (_onComplete == null)
            {
                return;
            }

            _onComplete.Invoke();
            _onComplete = null;
        }

        public bool IsComplete()
        {
            return this._isComplete;
        }

        public void OnTaskComplete(Action onTaskComplete)
        {
            // 任务完成回调
            _onComplete = onTaskComplete;
        }

        public int GetTaskValue()
        {
            return _accumulateValue;
        }

        public int GetCompleteValue()
        {
            return CompleteValue;
        }

        // 更新数值
        public bool UpdateData(int value)
        {
            // 已经完成的任务不再更新
            if (this._isComplete)
            {
                return true;
            }

            // 累加值
            _accumulateValue += value;
            CheckComplete();
            return this._isComplete;
        }
    }

    // 任务,最大值
    public class MaxValueTask
    {
        protected int CompleteValue = 0;
        private int _maxValue;
        private bool _isComplete = false;
        private Action _onComplete;

        public void ResetData()
        {
            // 重置最大值
            _maxValue = 0;
            _isComplete = false;
        }

        public void CheckComplete()
        {
            // 判断是否完成
            if (_maxValue < CompleteValue)
            {
                _isComplete = false;
                return;
            }

            _isComplete = true;
            // 任务完成回调
            if (_onComplete == null)
            {
                return;
            }

            _onComplete.Invoke();
            _onComplete = null;
        }

        public bool IsComplete()
        {
            return this._isComplete;
        }

        public void OnTaskComplete(Action onTaskComplete)
        {
            // 任务完成回调
            _onComplete = onTaskComplete;
        }

        public int GetTaskValue()
        {
            return _maxValue;
        }

        public int GetCompleteValue()
        {
            return CompleteValue;
        }

        // 更新记录
        public bool UpdateData(int value)
        {
            // 已经完成的任务不再更新
            if (this._isComplete)
            {
                return true;
            }

            // 更新最大值
            if (value > _maxValue)
            {
                _maxValue = value;
                CheckComplete();
            }

            return this._isComplete;
        }
    }


    // 用于记录最小值
    public class MinValueTask
    {
        protected int CompleteValue = 0;
        private int _minValue = -1;
        private bool _isComplete = false;
        private Action _onComplete;

        public void ResetData()
        {
            // 重置最小值
            _minValue = -1;
            _isComplete = false;
        }

        public void CheckComplete()
        {
            // 判断是否完成
            if (_minValue >= CompleteValue)
            {
                _isComplete = false;
                return;
            }

            _isComplete = true;
            // 任务完成回调
            if (_onComplete == null)
            {
                return;
            }

            _onComplete.Invoke();
            _onComplete = null;
        }

        public bool IsComplete()
        {
            return this._isComplete;
        }

        public void OnTaskComplete(Action onTaskComplete)
        {
            // 任务完成回调
            _onComplete = onTaskComplete;
        }

        public int GetTaskValue()
        {
            return _minValue;
        }

        public int GetCompleteValue()
        {
            return CompleteValue;
        }

        // 更新记录
        public bool UpdateData(int value)
        {
            // 已经完成的任务不再更新
            if (this._isComplete)
            {
                return true;
            }

            // 更新最大值
            if (value < _minValue || _minValue < 0)
            {
                _minValue = value;
                CheckComplete();
            }

            return this._isComplete;
        }
    }
}