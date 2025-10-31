using NXII.MapEditor;
using System.Collections.Generic;
using UnityEngine;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventGroupProcess
    {
        private EventGroup _eventGroup;

        private List<AreaEventProcess> _eventProcesses = new List<AreaEventProcess>();

        private bool _isCompleted = false;


        public EventGroupProcess(EventGroup eventGroup)
        {
            // 事件组选择执行,先随机一个
            if (eventGroup.ExecuteType == EventGroupExecuteType.Select)
            {
                var randIndex = Random.Range(0, eventGroup.Events.Count);
                var process = new AreaEventProcess(eventGroup.Events[randIndex]);
                if (!process.IsInitialized())
                {
                    return;
                }

                this._eventProcesses.Add(process);
            }
            // 顺序或者并行执行
            else
            {
                foreach (var eventInfo in eventGroup.Events)
                {
                    var process = new AreaEventProcess(eventInfo);
                    if (!process.IsInitialized())
                    {
                        // Elong Test
                        // return;
                        continue;
                    }

                    this._eventProcesses.Add(process);
                }
            }

            this._eventGroup = eventGroup;
        }

        public void OnDestroy()
        {
            foreach (var process in this._eventProcesses)
            {
                process.OnDestroy();
            }

            this._eventProcesses.Clear();
            this._eventGroup = null;
        }

        public bool IsCompleted
        {
            get { return _isCompleted; }
        }

        public bool IsInitialized()
        {
            return _eventGroup != null && _eventProcesses.Count > 0;
        }

        public void Execute()
        {
            if (this._isCompleted)
            {
                return;
            }

            var completedCount = 0;

            foreach (var process in this._eventProcesses)
            {
                if (process.IsCompleted)
                {
                    completedCount++;
                    continue;
                }

                if (process.CheckEvent())
                {
                    completedCount++;
                }

                // 顺序执行
                if (this._eventGroup.ExecuteType == EventGroupExecuteType.Sequence)
                {
                    return;
                }

                // 并行执行
            }

            if (completedCount < this._eventProcesses.Count)
            {
                return;
            }

            // 全部都完成了
            this._isCompleted = true;
        }
    }
}
