using System;
using Mirror;
using NXII.Configs;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Loader;
using QkFramework.Systems.Api.MDB;
using QkFramework.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace NXII.Battle
{
    public class DreamScene : NetworkBehaviour
    {
        [Header("熔炉出生点根节点")] public Transform PointRoot;
        [Header("镜头根节点")] public Transform CameraRoot;

        public Dictionary<int, FurnaceSelectComponent> Furnaces => _helper.Furnaces;

        private FurnaceSelectHelper _helper;

        public override async void OnStartServer()
        {
            QUnity.Logger.Log($"[DreamScene] OnStartServer");
            Guard.RequireNotNull(PointRoot);
            Guard.RequireNotNull(CameraRoot);
            //读表 创建 熔炉
            var mdbSystem = QUnity.That.Get<IMDBSystem>();
            var loaderSystem = QUnity.That.Get<ILoaderSystem>();
            var furnaces = mdbSystem.GetTable<Furnace>().Rows;
            Guard.RequireNotNull(furnaces, "[DreamScene Script] 获取熔炉配置错误...");

            this._helper = new FurnaceSelectHelper();
            this._helper.Init();

            for (int i = 0; i < furnaces.Count; i++)
            {
                var f = furnaces[i];
                var model = mdbSystem.GetRow<Model>(f.AssetId);
                Guard.RequireNotNull(model);
                var obj = await loaderSystem.LoadAssetAsync<GameObject>(model.Asset);
                //var obj = Prefabs[i];
                Guard.RequireNotNull(obj);
                var point = this.PointRoot.GetChild(i);
                var furnace = Instantiate(obj, point.position, point.rotation);
                var script = furnace.GetComponent<FurnaceSelectComponent>();

                script.Init(f.ID, i, this._helper);
                _helper.Furnaces.Add(f.ID, script);
                NetworkServer.Spawn(furnace);
            }
        }

        public void OnDestroy()
        {
            this._helper.UnBindInputAction();
        }
    }
}
