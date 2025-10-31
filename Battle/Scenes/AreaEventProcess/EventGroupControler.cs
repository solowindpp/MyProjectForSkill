using NXII.Cmds;
using NXII.MapEditor;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using System.Collections.Generic;
using UnityEngine;

namespace NXII.Battle.Scenes.AreaEvent
{
    public class EventGroupControler
    {
        private EventGroupControl _eventGroupControl;

        private List<EventGroupProcess> _groupProcesses = new List<EventGroupProcess>();


        public bool IsCompleted { get; private set; } = false;
        public bool IsInitialized { get; private set; } = false;

        public EventGroupControler(EventGroupControl eventGroupControl)
        {
            this._eventGroupControl = eventGroupControl;

            // 事件组选择执行,先随机一个
            if (this._eventGroupControl.ImplementType == EventGroupImplementType.Select)
            {
                var randIndex = Random.Range(0, this._eventGroupControl.EventGroups.Count);
                var process = new EventGroupProcess(this._eventGroupControl.EventGroups[randIndex]);
                if (!process.IsInitialized())
                {
                    return;
                }

                this._groupProcesses.Add(process);
            }
            // 顺序或者并行执行
            else
            {
                foreach (var groupInfo in this._eventGroupControl.EventGroups)
                {
                    var process = new EventGroupProcess(groupInfo);
                    if (!process.IsInitialized())
                    {
                        return;
                    }

                    this._groupProcesses.Add(process);
                }
            }

            this.IsInitialized = true;
        }

        public void OnDestroy()
        {
            this._eventGroupControl = null;

            foreach (var process in this._groupProcesses)
            {
                process.OnDestroy();
            }

            this._groupProcesses.Clear();
        }

        public void Execute()
        {
            if (this._eventGroupControl == null || !this.IsInitialized)
            {
                return;
            }

            if (this.IsCompleted)
            {
                return;
            }

            var completedCount = 0;

            foreach (var process in this._groupProcesses)
            {
                if (process.IsCompleted)
                {
                    completedCount++;
                    continue;
                }

                process.Execute();
                // 事件组完成
                if (process.IsCompleted)
                {
                    completedCount++;
                }
                // 未完成，且顺序执行，当前组未完成，则不继续执行下一个组
                else if (this._eventGroupControl.ImplementType == EventGroupImplementType.Sequence)
                {
                    return;
                }
            }

            // 全部都完成了
            this.IsCompleted = completedCount >= this._groupProcesses.Count;
        }
    }
}
