using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using NXII.Battle.DoorControl;
using NXII.MapEditor;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using QkFramework.Systems.Api.Scene;
using QkFramework.Utils;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace NXII.Battle.Scenes
{
    /// <summary>
    /// Area控制器
    /// </summary>
    public class AreaController
    {
        public AreaInfo AreaInfo { get; private set; }
        public AreaState State { get; private set; } = AreaState.None;
        public bool IsLastArea { get; private set; } = false;

        private GameObject _root;

        private ISceneSystem _sceneSystem;

        private Vector3 _rootPosition = Vector3.zero;
        private Quaternion _rootRotation = Quaternion.identity;

        // 前置地块
        private AreaController _previousArea;
        private TransformInfo _previousTransform;

        // 入口的地块坐标（入口在前置地块的相对坐标）
        private TransformInfo _previousExitTransform;

        // 所有的入出口控制器
        private EnterDoorControl _enterDoorControl;
        private List<ExitDoorControl> _exitDoorControls = new List<ExitDoorControl>();

        private ISpawnGameObject _spawn;

        public void Init(AreaInfo areaInfo, ISceneSystem sceneSystem)
        {
            this._sceneSystem = sceneSystem;
            this.AreaInfo = areaInfo;
            this.IsLastArea = this.AreaInfo.ExitGates.Count == 0;
        }

        /// <summary>
        /// 加载地块
        /// </summary>
        /// <param name="areaInfo"></param>
        /// <param name="progressCallback"></param>
        // public async UniTask LoadArea(Action<float> progressCallback = null)
        // {
        //     var asset = $"Areas/{AreaInfo.AssetName}.unity";
        //     var scene = await this._sceneSystem.ChangeToRemoteScene(
        //         asset,
        //         progressCallback,
        //         false,
        //         LoadSceneMode.Additive
        //     );

        //     var list = scene.GetRootGameObjects();
        //     foreach (var go in list)
        //     {
        //         if (go.name != AreaInfo.AssetName)
        //             continue;

        //         this._root = go;
        //         this._rootPosition = go.transform.position;
        //         this._root.SetActive(false);
        //         break;
        //     }

        //     this.State = AreaState.Initialized;
        //     if (this._previousArea != null)
        //     {
        //         // 获取前面一个的出口，将自己的入口拼接过去
        //         // 计算出口的世界朝向
        //         var exitWorldRotation = this._previousArea.TransformRotation(this._previousExitTransform.Rotation);

        //         // 计算入口的局部朝向
        //         var enterLocalRotation = Quaternion.Euler(this.AreaInfo.EnterTransform.Rotation);

        //         // 让入口朝向与出口朝向相反（180度对齐），同时抵消入口自身的局部旋转
        //         // 新区域的根旋转 = 出口朝向 * 180度旋转 * 入口局部旋转的逆
        //         this._rootRotation = exitWorldRotation * Quaternion.Euler(0, 180, 0) * Quaternion.Inverse(enterLocalRotation);
        //         this._root.transform.rotation = this._rootRotation;

        //         QUnity.Logger.Log($"出口世界旋转:{exitWorldRotation}, 入口局部旋转:{enterLocalRotation}");
        //         QUnity.Logger.Log($"旋转之后的新区域Rotation:{this._root.transform.rotation}");

        //         // 计算旋转后的入口世界位置（相对于新区域根节点）
        //         var rotatedEnterPosition = this._rootRotation * this.AreaInfo.EnterTransform.Position;
        //         QUnity.Logger.Log($"旋转后入口位置:{rotatedEnterPosition}");


        //         // 获取前一个区域的出口的世界位置
        //         var exitWorldPosition = this._previousArea.TransformPosition(this._previousExitTransform.Position);
        //         QUnity.Logger.Log($"前一个区域的出口世界位置:{exitWorldPosition}");

        //         // 新区域根位置 = 出口世界位置 - 旋转后的入口位置，让入口点与出口点重合
        //         this._rootPosition = exitWorldPosition - rotatedEnterPosition;
        //         QUnity.Logger.Log($"新区域的RootPos:{this._rootPosition}");
        //         this._root.transform.position = this._rootPosition;
        //     }
        //     else
        //     {
        //         this._rootRotation = this._root.transform.rotation;
        //         this._rootPosition = this._root.transform.position;
        //     }

        //     // 打开地块
        //     this._root.SetActive(true);
        // }

        /// <summary>
        /// 加载地块
        /// </summary>
        /// <param name="areaInfo"></param>
        /// <param name="progressCallback"></param>
        public async UniTask OnlyLoadArea(Action<float> progressCallback = null)
        {
            var asset = $"Areas/{AreaInfo.AssetName}.unity";
            var scene = await this._sceneSystem.ChangeToRemoteScene(
                asset,
                progressCallback,
                false,
                LoadSceneMode.Additive
            );

            var list = scene.GetRootGameObjects();
            foreach (var go in list)
            {
                if (go.name != AreaInfo.AssetName)
                    continue;

                this._root = go;
                this._root.SetActive(false);
                break;
            }

            this.State = AreaState.Initialized;
            this._root.transform.rotation = this._rootRotation;
            this._root.transform.position = this._rootPosition;

            // 默认关闭区域
            this._root.SetActive(false);

            QUnity.Logger.Log($"[Area Load]Area:{this.AreaInfo.Name}, State:{this.State}");
        }

        /// <summary>
        /// 设置入口信息
        /// </summary>
        /// <param name="previousArea"></param>
        /// <param name="enterPosition"></param>
        public void SetEnterInfo(AreaController previousArea, TransformInfo previousExitTransform)
        {
            if (previousArea == null)
            {
                QUnity.Logger.LogError("Previous area is null, cannot set previous area.");
                return;
            }

            this._previousArea = previousArea;
            this._previousExitTransform = previousExitTransform;
        }

        // 预计算区域坐标和旋转
        public void PreCalculateTransform()
        {
            // 获取前面一个的出口，将自己的入口拼接过去
            // 计算出口的世界朝向
            var exitWorldRotation = this._previousArea.TransformRotation(this._previousExitTransform.Rotation);

            // 计算入口的局部朝向
            var enterLocalRotation = Quaternion.Euler(this.AreaInfo.EnterTransform.Rotation);

            // 让入口朝向与出口朝向相反（180度对齐），同时抵消入口自身的局部旋转
            // 新区域的根旋转 = 出口朝向 * 180度旋转 * 入口局部旋转的逆
            this._rootRotation = exitWorldRotation * Quaternion.Euler(0, 180, 0) * Quaternion.Inverse(enterLocalRotation);

            QUnity.Logger.Log($"出口世界旋转:{exitWorldRotation}, 入口局部旋转:{enterLocalRotation}");
            QUnity.Logger.Log($"旋转之后的新区域Rotation:{this._rootRotation}");

            // 计算旋转后的入口世界位置（相对于新区域根节点）
            var rotatedEnterPosition = this._rootRotation * this.AreaInfo.EnterTransform.Position;
            QUnity.Logger.Log($"旋转后入口位置:{rotatedEnterPosition}");

            // 获取前一个区域的出口的世界位置
            var exitWorldPosition = this._previousArea.TransformPosition(this._previousExitTransform.Position);
            QUnity.Logger.Log($"前一个区域的出口世界位置:{exitWorldPosition}");

            // 新区域根位置 = 出口世界位置 - 旋转后的入口位置，让入口点与出口点重合
            this._rootPosition = exitWorldPosition - rotatedEnterPosition;
            QUnity.Logger.Log($"新区域的RootPos:{this._rootPosition}");
        }

        /// <summary>
        /// 将地块相对坐标转化成世界坐标
        /// </summary>
        /// <param name="localPosition">地块内的局部坐标</param>
        /// <returns>世界坐标</returns>
        public Vector3 TransformPosition(Vector3 localPosition)
        {
            // 正确的变换：
            // 1. 将局部坐标(localPosition)应用地块的根旋转(_rootRotation)
            // 2. 然后再加上地块的根坐标(_rootPosition)
            return this._rootRotation * localPosition + this._rootPosition;
        }

        public Quaternion TransformRotation(Vector3 rotation)
        {
            return this._rootRotation * Quaternion.Euler(rotation);
        }

        public Vector3 TransformDirection(Vector3 direction)
        {
            return this._rootRotation * direction;
        }

        /// <summary>
        /// 获取出生点
        /// </summary>
        /// <param name="playerIndex"></param>
        /// <returns></returns>
        public Vector3 GetBronPoint(int playerIndex)
        {
            if (this.AreaInfo.BornPoints.Count == 0)
            {
                return this._root.transform.position;
            }

            if (playerIndex < 0 || playerIndex > this.AreaInfo.BornPoints.Count)
            {
                playerIndex = 0;
            }

            var bronPoint = this.AreaInfo.BornPoints[playerIndex];
            return this.TransformPosition(bronPoint.Position);
        }

        public DropLocationInfo GetDropLocationInfo()
        {
            return new DropLocationInfo()
            {
                // X和Z轴+1，Y轴不变
                Position = this.TransformPosition(this.AreaInfo.DropLocation.Position + new Vector3(0, 0, 1)),
                Rotation = this.AreaInfo.DropLocation.Rotation,
                Radius = this.AreaInfo.DropLocation.Radius,
            };
        }

        public void OnPreShow()
        {
            QUnity.Logger.Log($"AreaID: {this.AreaInfo.Id} 区域作为下一个出口地块提前显示");
            this.State = AreaState.PreShow;
            this._root.SetActive(true);
        }

        public void OnActiveArea()
        {
            QUnity.Logger.Log($"AreaID: {this.AreaInfo.Id} 区域被激活");
            this.State = AreaState.Activated;
            this._root.SetActive(true);
            this.InitEnterDoor();
            this.InitExitDoors();
        }

        public void OnStartFight()
        {
            this.State = AreaState.InFight;
            QUnity.Logger.Log($"AreaID: {this.AreaInfo.Id} 区域进入战斗");
            if (this._enterDoorControl != null)
            {
                this._enterDoorControl.OnAreaStartFight();
            }
        }

        public void OnSettlement()
        {
            this.State = AreaState.Settlement;
            QUnity.Logger.Log($"AreaID: {this.AreaInfo.Id} 区域进入结算状态");

            var goName = "Avatar/Item/ChestAll.prefab";
            this._spawn = QUnity.That.Get<IReferencePoolSystem>().Spawn(goName);
            Guard.RequireNotNull(this._spawn);
            this._spawn.Completed += (spawned) =>
            {
                this._spawn.Go.transform.position = this.TransformPosition(this.AreaInfo.DropLocation.Position);
            };
        }

        public void OnOver()
        {
            QUnity.Logger.Log($"AreaID: {this.AreaInfo.Id} 区域进入结束状态");
            this.State = AreaState.Over;
            this._spawn.Go.GetComponent<ChestAwardTrigger>().OnGet();
            // 出口可以被选择
            foreach (var doorControl in this._exitDoorControls)
            {
                doorControl.CanBeSelected();
            }
        }

        public void OnLevel(int nextAreaId)
        {
            QUnity.Logger.Log($"AreaID: {this.AreaInfo.Id} 区域玩家已经确认下一个区域ID: {nextAreaId}");
            // 进入下一个地块
            this.State = AreaState.Leave;
            foreach (var doorControl in this._exitDoorControls)
            {
                doorControl.OnBeSelected(nextAreaId);
            }
        }

        // 销毁
        public void OnDestroy()
        {
            foreach (var control in this._exitDoorControls)
            {
                control.Restore();
            }

            this._exitDoorControls.Clear();
            this.AreaInfo = null;
        }

        // 初始化入出口
        private void InitEnterDoor()
        {
            this._enterDoorControl = null;
            if (this.AreaInfo.EnterCheck == null || !this.AreaInfo.EnterCheck.isNeed)
            {
                return;
            }

            ISpawnGameObject spawn = QUnity
                .That.Get<IReferencePoolSystem>()
                .Spawn("Avatar/Level/Door/EnterDoor.prefab");
            Guard.RequireNotNull(spawn);
            spawn.Completed += (spawned) =>
            {
                this._enterDoorControl = spawn.Go.GetComponent<EnterDoorControl>();
                this._enterDoorControl.OnInit(this.AreaInfo.EnterCheck, spawn, this);
            };
        }

        private void InitExitDoors()
        {
            this._exitDoorControls.Clear();
            foreach (var gateInfo in this.AreaInfo.ExitGates)
            {
                if (gateInfo == null)
                {
                    continue;
                }

                ISpawnGameObject spawn = QUnity
                    .That.Get<IReferencePoolSystem>()
                    .Spawn("Avatar/Level/Door/ExitDoor.prefab");
                Guard.RequireNotNull(spawn);
                spawn.Completed += (spawned) =>
                {
                    var control = spawn.Go.GetComponent<ExitDoorControl>();
                    control.OnInit(gateInfo, spawn, this);
                    this._exitDoorControls.Add(control);
                };
            }
        }
    }
}
