using QkFramework.Systems.Api.Pool;
using QkFramework.Utils;
using System;

namespace NXII.Battle.ECS
{
    public interface IAssetLoader : IDisposable
    {
    }


    /// <summary>
    /// 技能加载器
    /// </summary>
    public class AssetLoader<T> : DisposableObject, IAssetLoader
    {
        private T _data;
        private Action<T, int, ISpawnGameObject> _onComplete;
        private IReferencePoolSystem _poolSystem;

        public AssetLoader(IReferencePoolSystem poolSystem, T entity)
        {
            this._poolSystem = poolSystem;
            this._data = entity;
        }

        public void StartLoad(int index, string asset, Action<T, int, ISpawnGameObject> onComplete)
        {
            this._onComplete = onComplete;
            var spawn = this._poolSystem.Spawn(asset);
            Guard.RequireNotNull(spawn);
            spawn.Completed += (spawned) => { onComplete(this._data, index, spawn); };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this._onComplete = null;
                this._data = default;
            }

            base.Dispose(disposing);
        }
    }
}
