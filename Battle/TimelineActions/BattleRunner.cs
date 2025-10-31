using QkFramework;
using QkFramework.Tasks;
using System;
using System.Collections.Generic;

namespace NXII.Battle
{
    public class BattleRunner : Runner
    {
        private static BattleRunner _updateRunner;
        public static BattleRunner Scheduler => _updateRunner ??= new BattleRunner();

        private readonly List<IProcess> _updateRoutines = new();

        private static bool _pause;

        /// <summary>
        /// 暂停运行器
        /// </summary>
        public static bool Pause
        {
            get => _pause;
            set => _pause = value;
        }

        public BattleRunner()
        {
            QUnity.Logger.Log("BattleRunner-BattleRunner");
            QUnity.Mono.OnTick += Update;
            StartCoroutine(new RunnerProcess("BattleRunner", Coroutines, ReadyTask, FlushingOperation));
        }

        private void StartCoroutine(IProcess process)
        {
            var routines = _updateRoutines;
            if (!routines.Contains(process))
            {
                routines.Add(process);
            }
        }

        private void Update(float deltaTime)
        {
            if (Pause) return;
            ExecuteRoutines(_updateRoutines, deltaTime);
        }

        private void ExecuteRoutines(List<IProcess> arr, float deltaTime)
        {
            if (arr != null && arr.Count > 0)
            {
                for (var index = 0; index < arr.Count; index++)
                {
                    var task = arr[index];
                    var st = task.Process(deltaTime);
                    if (st == TaskStatus.Success)
                    {
                        arr.RemoveAt(index);
                        index--;
                    }
                }
            }
        }
    }
}