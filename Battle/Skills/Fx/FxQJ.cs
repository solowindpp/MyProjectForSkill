using NXII.Configs;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.Pool;
using UnityEngine;
using Random = UnityEngine.Random;

namespace NXII.Battle
{
    /// <summary>
    /// 七剑大招 用于加载模型的特效脚本
    /// </summary>
    public class FxQJ : MonoBehaviour
    {
        /// <summary>
        /// 品质
        /// </summary>
        public Quality quality = Quality.None;

        /// <summary>
        /// 根节点
        /// </summary>
        public Transform root;
        private ISpawnGameObject _spawn;

        private async void Start()
        {
            if (this._spawn != null) return;
            //开始加载
            var mdbSystem = QUnity.That.Get<IMDBSystem>();
            var weapons = mdbSystem.GetTable<Configs.Weapon>().Rows.GetWeaponsByQuality(this.quality);
            int count = weapons.Count;
            if (count > 0)
            {
                int index = Random.Range(0, count);
                var weapon = weapons[index];
                var modelConfig = mdbSystem.GetRow<Model>(weapon.ShowAsset);
                if (modelConfig == null)
                {
                    QUnity.Logger.LogError($"找不到武器模型，模型ID:{weapon.ShowAsset}");
                    return;
                }

                var poolSystem = QUnity.That.Get<IReferencePoolSystem>();
                this._spawn = await poolSystem.SpawnAsync(modelConfig.Asset, Vector3.zero, this.root ?? this.transform);
                this._spawn.Go.transform.localPosition = Vector3.zero;
                this._spawn.Go.transform.localRotation = Quaternion.identity;
            }
        }

        private void OnDestroy()
        {
            this._spawn?.Restore();
            this._spawn = null;
        }
    }
}
