using NXII.MapEditor;
using System.Collections.Generic;
using QkFramework;

namespace NXII.Battle.Scenes.AreaEvent
{
    // 单独一个事件的处理器
    public class AreaEventProcess
    {
        private IEventInfo _eventInfo;

        // 触发事件
        private EventNode _triggerEvent;

        // 完成事件
        private EventNode _completionEvent;

        private bool _isCompleted = false;

        public AreaEventProcess(IEventInfo eventInfo)
        {
            this._isCompleted = false;

            this._triggerEvent = new EventNode(eventInfo, true);
            if (!this._triggerEvent.IsInitialized())
            {
                // 没有初始化成功
                return;
            }

            this._completionEvent = new EventNode(eventInfo, false);
            if (!this._completionEvent.IsInitialized())
            {
                // 没有初始化成功
                return;
            }

            this._eventInfo = eventInfo;
        }

        public void OnDestroy()
        {
            if (this._triggerEvent != null)
            {
                this._triggerEvent.OnDestroy();
                this._triggerEvent = null;
            }

            if (this._completionEvent != null)
            {
                this._completionEvent.OnDestroy();
                this._completionEvent = null;
            }

            this._eventInfo = null;
        }

        public bool IsCompleted
        {
            get { return _isCompleted; }
        }

        public bool IsInitialized()
        {
            return _eventInfo != null;
        }

        public bool CheckEvent()
        {
            if (this._eventInfo == null || this._triggerEvent == null)
            {
                return false;
            }

            // 已经全部完成了
            if (this._isCompleted)
            {
                return true;
            }

            if (!this._triggerEvent.IsCompleted())
            {
                if (this._triggerEvent.CheckComplete())
                {
                    QUnity.Logger.Log(
                        $"[AreaEvent] TriggerEvent completed: {this._eventInfo.Id} - {this._eventInfo.Name}");
                }

                return false;
            }

            // 没有完成事件
            if (this._completionEvent == null)
            {
                this._isCompleted = true;
                return true;
            }

            this._isCompleted = this._completionEvent.CheckComplete();
            if (this._isCompleted)
            {
                QUnity.Logger.Log(
                    $"[AreaEvent] CompletionEvent completed: {this._eventInfo.Id} - {this._eventInfo.Name}");
            }

            // 循环的CompletionEvent，需要重复执行TriggerEvent
            if (!_isCompleted && this._completionEvent.IsLooping())
            {
                this._triggerEvent.Reset();
            }

            return this._isCompleted;
        }
    }
}
