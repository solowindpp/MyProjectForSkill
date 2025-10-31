using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using NXII.Battle.RandomPool;
using NXII.Battle.Scenes.AreaEvent;
using NXII.Cmds;
using NXII.MapEditor;
using NXII.MapEditor.Runtime.Scripts.Serialization;
using QkFramework;
using QkFramework.Events;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Api.Loader;
using QkFramework.Systems.Api.Scene;
using QkFramework.Utils;
using UnityEngine;

namespace NXII.Battle.Scenes
{
    /// <summary>
    /// 章节控制器
    /// </summary>
    public class ChapterController : SingletonClass<ChapterController>
    {
        [Inject] public ILoaderSystem LoaderSystem { get; set; }

        [Inject] public ISceneSystem SceneSystem { get; set; }

        DeserializationFunction _deserialization = new();

        ChapterInfo _chapterInfo;

        public AreaController CurrentAreaController { get; private set; } = new();
        public int FirstAreaId { get; private set; } = 0;
        private Dictionary<int, AreaController> _areaControllers = new();

        // 随机器
        private System.Random _random = new System.Random(8888);

        private List<EventGroupControler> _eventProcess = new List<EventGroupControler>();

        // 事件ID， 怪物数量
        private AreaMonsterRecordManager _monsterRecordManager = new AreaMonsterRecordManager();

        private WeightRandomPool _qualityRandomPool = new WeightRandomPool("QualityPool");

        // 地块管理器，当前的地块
        public ChapterController()
        {
            QUnity.That.Inject(this);

            var eventDispatcher = QUnity.That.Get<IEventDispatcher>();
            eventDispatcher.Subscribe<BattleEventDefine.AreaMonsterCreateEvent>(
                this.OnAreaMonsterCreate
            );
            eventDispatcher.Subscribe<BattleEventDefine.AreaMonsterDeathEvent>(
                this.OnAreaMonsterDeath
            );
        }

        public void InitRandomSeed(int seed)
        {
            // 设置随机种子
            _random = new System.Random(seed);
            // 初始化权重随机池
            this._qualityRandomPool.Clear();
            this._qualityRandomPool.AddItem((int)Quality.White, 100);
            this._qualityRandomPool.AddItem((int)Quality.Green, 0);
            this._qualityRandomPool.AddItem((int)Quality.Purple, 0);
            this._qualityRandomPool.AddItem((int)Quality.Orange, 0);
            this._qualityRandomPool.AddItem((int)Quality.Red, 0);
        }

        /// <summary>
        /// 重置章节控制器
        /// </summary>
        public void ResetController()
        {
            this._chapterInfo = null;
            this.CurrentAreaController = null;
            this._areaControllers.Clear();
            this._eventProcess.Clear();
            this._monsterRecordManager.Reset();
        }

        public ChapterInfo GetCurChapterInfo()
        {
            return this._chapterInfo;
        }

        public int GetCurChapterId()
        {
            if (this._chapterInfo == null)
            {
                return 0;
            }

            return this._chapterInfo.Index;
        }

        public int GetCurAreaId()
        {
            if (this._chapterInfo == null)
            {
                return -1;
            }

            return this.CurrentAreaController.AreaInfo.Id;
        }

        public int RandQuantity()
        {
            return this._qualityRandomPool.DrawOne();
        }

        // 获取资源类型概率
        public ChapterRandomParam GetCommonRandParam()
        {
            return this._chapterInfo.RandomParam;
        }

        public AreaState GetCurAreaState()
        {
            if (this.CurrentAreaController == null)
            {
                return AreaState.None;
            }

            return this.CurrentAreaController.State;
        }

        public Vector3 GetChapterBronPoint(int playerIndex)
        {
            if (this._chapterInfo == null || this.FirstAreaId == 0)
            {
                return Vector3.zero;
            }

            if (this._areaControllers.TryGetValue(this.FirstAreaId, out var areaController))
            {
                return areaController.GetBronPoint(playerIndex);
            }

            return Vector3.zero;
        }

        public bool IsLastArea()
        {
            return this.CurrentAreaController.IsLastArea;
        }

        public Vector3 TransformAreaPoint(Vector3 position)
        {
            if (this._chapterInfo == null || this.CurrentAreaController.AreaInfo == null)
            {
                return position;
            }

            return this.CurrentAreaController.TransformPosition(position);
        }

        /// <summary>
        /// 初始化章节数据
        /// </summary>
        /// <param name="chapterAsset"></param>
        public async UniTask InitChapter(int chapterIndex)
        {
            // 初始化章节控制器
            var chapterInfo = await LoaderSystem.LoadAssetAsync<TextAsset>(
                $"MapData/Chapter/Chapter_{chapterIndex}.json"
            );
            if (string.IsNullOrEmpty(chapterInfo.text))
            {
                QUnity.Logger.LogError($"加载章节信息失败: {chapterIndex}");
                return;
            }

            var chapterData = _deserialization.Deserialize<ChapterInfo>(chapterInfo.text);
            this._chapterInfo = chapterData;

            this.LoadChapter(progress =>
                QUnity.Logger.Log($"加载章节 {chapterIndex} 进度: {progress * 100}%")
            );
        }

        /// <summary>
        /// 进行地块随机
        /// </summary>
        // public void InitFirstArea()
        // {
        //     // 初始地块
        //     var firstAreaInfo = this._chapterInfo.Areas.Find((area) => area.CIndex == 0 && area.RIndex == 0
        //     );
        //     if (firstAreaInfo == null)
        //     {
        //         QUnity.Logger.LogError($"章节信息中没有找到初始地块: {this._chapterInfo.name}");
        //         return;
        //     }

        //     var controller = new AreaController();
        //     controller.Init(firstAreaInfo, this.SceneSystem);
        //     this._areaControllers.Add(controller.AreaInfo.Id, controller);
        //     // 设置当前地块控制器
        //     this.ChangeCurArea(controller);
        // }

        /// <summary>
        /// 当切换章节时加载初始地块
        /// </summary>
        // public async UniTask LoadChapterArea()
        // {
        //     if (this._chapterInfo == null)
        //     {
        //         QUnity.Logger.LogError("章节信息未初始化，请先调用 Init 方法");
        //         return;
        //     }

        //     // 初始地块
        //     await this.CurrentAreaController.LoadArea(null);
        // }

        /// <summary>
        /// 确认新的地块时调用
        /// </summary>
        public void OnChangeCurArea(int areaId)
        {
            QUnity.Logger.Log($"AreaID: {areaId} 确认下一个地块");

            if (!this._areaControllers.TryGetValue(areaId, out var controller))
            {
                // error
                return;
            }

            if (this.CurrentAreaController != null)
            {
                if (this.CurrentAreaController.AreaInfo.Id == areaId)
                {
                    return;
                }

                // 离开区域
                this.CurrentAreaController.OnLevel(areaId);
            }

            // 设置新的当前区域
            this.ChangeCurArea(controller);

            // 加载当前地块
            // if (this.CurrentAreaController.State == AreaState.None)
            // {
            //     await this.CurrentAreaController.OnlyLoadArea();
            // }

            // 随机出口
            // this.RandNextArea(this.CurrentAreaController);

            // 改变地块状态
            this.CurrentAreaController.OnActiveArea();

            // 显示出口地块
            foreach (var gateInfo in this.CurrentAreaController.AreaInfo.ExitGates)
            {
                if (this._areaControllers.TryGetValue(gateInfo.GetNextAreaId(), out var nextController))
                {
                    nextController.OnPreShow();
                }
            }

            // 重置怪物记录管理器
            // this._monsterRecordManager.Reset();

            // 异步加载出口地块
            // this.LoadNextArea();
        }

        public void InitAreaEvents()
        {
            this.InitAreaEvent();
        }

        public void ExecuteAreaEvent()
        {
            if (this.CurrentAreaController == null)
            {
                return;
            }

            if (this.CurrentAreaController.State == AreaState.InFight)
            {
                var allComplete = true;
                foreach (var process in this._eventProcess)
                {
                    process.Execute();
                    if (!process.IsCompleted)
                    {
                        allComplete = false;
                    }
                }

                // 如果所有事件都完成了，切换地块状态
                if (allComplete)
                {
                    QUnity.Logger.Log($"所有事件都完成了,地块:{this.CurrentAreaController.AreaInfo.Id}进行结算");
                    QUnity.That.Get<ICmdSystem>().Excute<AreaSettlementCommand>();
                }
            }
            // 地图结算之后需要
            else if (
                this.CurrentAreaController.State >= AreaState.Settlement
                && this._eventProcess.Count > 0
            )
            {
                // 清理事件
                foreach (var process in this._eventProcess)
                {
                    process.OnDestroy();
                }

                this._eventProcess.Clear();
            }
        }

        private void ChangeCurArea(AreaController areaController)
        {
            this.CurrentAreaController = areaController;
            this._qualityRandomPool.UpdateWeight((int)Quality.White, areaController.AreaInfo.AwardQuality.White);
            this._qualityRandomPool.UpdateWeight((int)Quality.Green, areaController.AreaInfo.AwardQuality.Green);
            this._qualityRandomPool.UpdateWeight((int)Quality.Purple, areaController.AreaInfo.AwardQuality.Purple);
            this._qualityRandomPool.UpdateWeight((int)Quality.Orange, areaController.AreaInfo.AwardQuality.Orange);
            this._qualityRandomPool.UpdateWeight((int)Quality.Red, areaController.AreaInfo.AwardQuality.Red);
        }


        private void InitAreaEvent()
        {
            if (this._chapterInfo == null)
            {
                return;
            }

            if (this.CurrentAreaController == null)
            {
                return;
            }

            // 本区域已经初始化事件了，不需要重复执行
            if (this._eventProcess.Count > 0)
            {
                return;
            }

            foreach (var control in this.CurrentAreaController.AreaInfo.EventGroupControls)
            {
                var process = new EventGroupControler(control);
                if (process.IsInitialized)
                {
                    this._eventProcess.Add(process);
                }
            }
        }

        private async void LoadChapter(Action<float> progressCallback)
        {
            if (this._chapterInfo == null)
                return;

            var asset =
                $"Chapter_{this._chapterInfo.Index}/Chapter_{this._chapterInfo.Index}.unity";
            await SceneSystem.ChangeToRemoteScene(asset, progressCallback, true);
        }

        // private async void LoadNextArea()
        // {
        //     // 加载出口地块
        //     var loadTasks = new List<UniTask>();
        //     foreach (var exitInfo in this.CurrentAreaController.AreaInfo.ExitGates)
        //     {
        //         var nextAreaId = exitInfo.GetNextAreaId();
        //         if (nextAreaId == 0)
        //         {
        //             // 没有下一个地块，跳过
        //             continue;
        //         }

        //         var nextAreaInfo = this._chapterInfo.Areas.Find((area) => area.Id == nextAreaId);
        //         if (nextAreaInfo == null)
        //         {
        //             exitInfo.SetNextAreaId(-1);
        //             QUnity.Logger.LogError($"章节信息中没有找到指定地块: {nextAreaId}");
        //             continue;
        //         }

        //         var nextControl = new AreaController();
        //         nextControl.Init(nextAreaInfo, this.SceneSystem);
        //         nextControl.SetEnterInfo(
        //             this.CurrentAreaController,
        //             exitInfo.TransformInfo
        //         );
        //         this._areaControllers.Add(nextAreaInfo.Id, nextControl);

        //         var task = nextControl.LoadArea();
        //         loadTasks.Add(task);
        //     }

        //     // 等待所有场景加载完成
        //     await UniTask.WhenAll(loadTasks);
        //     Debug.Log("所有出口地块加载完成！");
        // }

        private void RandNextArea(AreaController areaController)
        {
            if (areaController.AreaInfo.ExitGates.Count == 0)
            {
                return;
            }

            foreach (var gateInfo in areaController.AreaInfo.ExitGates)
            {
                var areaInfo = this.RandAreaInfo(areaController.AreaInfo.CIndex + 1, gateInfo.LinkRIndex);
                if (areaInfo == null)
                {
                    QUnity.Logger.LogError(
                        $"章节信息中没有找到指定地块: C{areaController.AreaInfo.CIndex + 1}, R{gateInfo.LinkRIndex}"
                    );
                    gateInfo.SetNextAreaId(-1);
                }
                else
                {
                    gateInfo.SetNextAreaId(areaInfo.Id);
                }
            }
        }

        private AreaInfo RandAreaInfo(int cIndex, int rIndex)
        {
            var list = this._chapterInfo.Areas.FindAll(area => area.CIndex == cIndex && area.RIndex == rIndex);
            if (list.Count == 0)
            {
                return null;
            }

            var randPool = new WeightRandomPool($"Chapter{this._chapterInfo.Index}_C{cIndex}_R{rIndex}");
            for (var index = 0; index < list.Count; index++)
            {
                var area = list[index];
                if (area.Weight <= 0)
                {
                    continue;
                }
                randPool.AddItem(index + 1, area.Weight);
            }

            if (randPool.Count == 0)
            {
                return null;
            }

            var randIndex = randPool.DrawOne() - 1;
            if (randIndex < 0 || randIndex >= list.Count)
            {
                QUnity.Logger.LogError(
                    $"章节地块随机失败: C{cIndex}, R{rIndex}, PoolCount: {randPool.Count}, TotalWeight: {randPool.TotalWeight}");
                return null;
            }

            return list[randIndex];
        }

        //--------------------------------------------------------------------------------------------------------------
        // 怪物数量记录
        public int GetMonsterAliveCount(string tag)
        {
            if (tag == string.Empty)
            {
                return this._monsterRecordManager.TotalAliveCount;
            }

            var record = this._monsterRecordManager.GetRecordByTag(tag);

            if (record == null)
            {
                return 0;
            }

            return record.MonsterAliveCount;
        }

        public int GetMonsterDeadCount(string tag)
        {
            if (tag == string.Empty)
            {
                return this._monsterRecordManager.TotalDeadCount;
            }

            var record = this._monsterRecordManager.GetRecordByTag(tag);

            if (record == null)
            {
                return 0;
            }

            return record.MonsterDeadCount;
        }

        private void OnAreaMonsterCreate(object sender, EventArgs args)
        {
            if (this.CurrentAreaController == null)
            {
                QUnity.Logger.LogError("当前地块控制器未初始化，无法处理怪物创建事件");
                return;
            }

            var evt = args as BattleEventDefine.AreaMonsterCreateEvent;

            this._monsterRecordManager.OnCreateMonster(evt.EventID, evt.MonsterID);
            QUnity.Logger.Log(
                $"Monster Created!! MonsterID: {evt.MonsterID},  TotalAliveCount: {this._monsterRecordManager.TotalAliveCount}"
            );
        }

        private void OnAreaMonsterDeath(object sender, EventArgs args)
        {
            if (this.CurrentAreaController == null)
            {
                QUnity.Logger.LogError("当前地块控制器未初始化，无法处理怪物死亡事件");
                return;
            }

            var evt = args as BattleEventDefine.AreaMonsterDeathEvent;
            this._monsterRecordManager.OnDeadMonster(evt.EventID, evt.MonsterID);
            QUnity.Logger.Log(
                $"Monster Death!! MonsterID: {evt.MonsterID},  TotalAliveCount: {this._monsterRecordManager.TotalAliveCount}, TotalDeadCount: {this._monsterRecordManager.TotalDeadCount}"
            );
        }
        //--------------------------------------------------------------------------------------------------------------
        public void InitAllArea()
        {
            // 初始地块
            var firstAreaInfo = this._chapterInfo.Areas.Find((area) => area.CIndex == 0 && area.RIndex == 0);
            if (firstAreaInfo == null)
            {
                QUnity.Logger.LogError($"章节信息中没有找到初始地块: {this._chapterInfo.name}");
                return;
            }

            this.FirstAreaId = firstAreaInfo.Id;
            // 初始化初始地块
            var firstAreaController = this.InitAreaController(firstAreaInfo);
            // this.ChangeCurArea(firstAreaController);
            QUnity.Logger.Log($"[Area Init]FirstArea:{firstAreaController.AreaInfo.AssetName}, AreaID:{firstAreaController.AreaInfo.Id}, Init Success");
        }

        public async UniTask LoadAllArea()
        {
            // 加载出口地块
            var loadTasks = new List<UniTask>();
            foreach (var areaController in this._areaControllers.Values)
            {
                // 加载还没有被加载的地块
                if (areaController.State != AreaState.None)
                {
                    continue;
                }

                var task = areaController.OnlyLoadArea();
                loadTasks.Add(task);
            }

            // 等待所有场景加载完成
            await UniTask.WhenAll(loadTasks);
            Debug.Log("所有出口地块加载完成！");
        }

        private AreaController InitAreaController(AreaInfo areaInfo, AreaController enterArea = null)
        {
            var controller = new AreaController();
            controller.Init(areaInfo, this.SceneSystem);

            QUnity.Logger.Log($"[Area Init]Area:{controller.AreaInfo.AssetName}, AreaID:{controller.AreaInfo.Id}, RIndex: {controller.AreaInfo.RIndex}, CIndex: {controller.AreaInfo.CIndex}, EnterArea: {(enterArea == null ? "null" : enterArea.AreaInfo.AssetName)}");

            // 有入口,需要设置入口信息,计算当前区域的旋转坐标
            if (enterArea != null)
            {
                // 找到出口是这个区域的出口
                var exitGateInfo = enterArea.AreaInfo.ExitGates.Find((gate) => gate.GetNextAreaId() == areaInfo.Id);
                if (exitGateInfo == null)
                {
                    QUnity.Logger.LogError($"[Area Init]Area:{controller.AreaInfo.AssetName}, AreaID:{controller.AreaInfo.Id}, EnterArea: {enterArea.AreaInfo.AssetName},  ExitGates: {string.Join(",", enterArea.AreaInfo.ExitGates.Select((gate) => gate.GetNextAreaId()))}, 没有找到这个区域的出口");
                }
                // 设置自己的入口和旋转坐标信息
                else
                {
                    controller.SetEnterInfo(enterArea, exitGateInfo.TransformInfo);
                    controller.PreCalculateTransform();
                }
            }

            // 随机出口
            this.RandNextArea(controller);
            QUnity.Logger.Log($"[Area Init]Area:{controller.AreaInfo.AssetName}, AreaID:{controller.AreaInfo.Id}, State:{controller.State}, ExitGates: {string.Join(",", controller.AreaInfo.ExitGates.Select((gate) => gate.GetNextAreaId()))}");

            this._areaControllers.Add(controller.AreaInfo.Id, controller);

            // 初始化出口地块
            foreach (var gateInfo in controller.AreaInfo.ExitGates)
            {
                if (gateInfo.GetNextAreaId() == 0)
                {
                    continue;
                }

                var nextAreaInfo = this._chapterInfo.Areas.Find((area) => area.Id == gateInfo.GetNextAreaId());
                if (nextAreaInfo == null)
                {
                    QUnity.Logger.LogError($"章节信息中没有找到出口地块: {this._chapterInfo.name}, AreaId: {gateInfo.GetNextAreaId()}");
                    continue;
                }

                this.InitAreaController(nextAreaInfo, controller);
            }

            return controller;
        }
    }
}
