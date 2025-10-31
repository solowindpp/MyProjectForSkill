using Cysharp.Threading.Tasks;
using MagicaCloth2;
using NXII.Configs;
using UnityEngine;
using System.Threading.Tasks;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.Pool;
using Scellecs.Morpeh;
using System;
using System.Collections;
using System.Collections.Generic;
using Object = UnityEngine.Object;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;

namespace NXII.Battle.Controls
{
    /// <summary>
    /// UCharacterController 类用于管理角色的模型加载、装备更换及合并。
    /// 它通过组合不同的身体部件（头、胸、手、脚）以及武器来生成完整的角色模型。
    /// </summary>
    public class UCharacterController
    {
        /// <summary>
        /// GameObject reference
        /// </summary>
        public GameObject Instance { get; private set; }

        /// <summary>
        /// Equipment informations
        /// </summary>
        private string skeleton;
        private string equipment_head;
        private string equipment_body;
        private string equipment_hand;
        private string equipment_foot;
        private List<string> equipment_weapon;
        private UCombineSkinnedMgr _combineSkinnedMgr;
        private Entity _entity;

        private const int DEFULAT_SECTION_NUM = 4;
        private const string PREV_ROOT_BONE_PATH = "Avatar/Player/";

        private ref WeaponInstancesComponent WeaponInstancesComp => ref ECSHelper.Instance.WeaponInstancesStash.Get(_entity);

        public UCharacterController(Entity entity)
        {
            this._entity = entity;
            _combineSkinnedMgr = new UCombineSkinnedMgr();
            equipment_weapon = new List<string>();
        }

        /// <summary>
        /// 异步创建角色实例并加载装备
        /// </summary>
        public async void CreateInstance(string skeleton, int head, int body, int hand, int foot, int weapon,
            Action<GameObject, Entity> callback, bool combine = false)
        {
            var mdbSystem = QUnity.That.Get<IMDBSystem>();
            var weaponCfg = mdbSystem.GetRow<Weapon>(weapon);
            var bodyData = mdbSystem.GetRow<FashionConfig>(body);
            var footData = mdbSystem.GetRow<FashionConfig>(foot);
            var handData = mdbSystem.GetRow<FashionConfig>(hand);
            var headData = mdbSystem.GetRow<FashionConfig>(head);
            var bodyAsset = mdbSystem.GetRow<Model>(bodyData.ModeId);
            var footAsset = mdbSystem.GetRow<Model>(footData.ModeId);
            var handAsset = mdbSystem.GetRow<Model>(handData.ModeId);
            var headAsset = mdbSystem.GetRow<Model>(headData.ModeId);
            var newBone = PREV_ROOT_BONE_PATH + skeleton;

            this.skeleton = newBone;
            this.equipment_head = headAsset.Asset;
            this.equipment_body = bodyAsset.Asset;
            this.equipment_hand = handAsset.Asset;
            this.equipment_foot = footAsset.Asset;
            this.equipment_weapon.Clear();
            foreach (var item in weaponCfg.AssetId)
            {
                var weaponData = mdbSystem.GetRow<Model>(item);
                this.equipment_weapon.Add(weaponData.Asset);
            }

            // 创建骨骼对象
            this.Instance = await GetAssetByReferencePool(this.skeleton, Vector3.one * 9999);

            var clothes = Instance.GetComponentsInChildren<MagicaCloth>();
            foreach (var cloth in clothes)
            {
                cloth.enabled = false;
            }

            await Combine(combine);
            await ChangeWeapon(Instance);

            callback?.Invoke(Instance, _entity);
        }

        private async Task ChangeWeapon(GameObject instance)
        {
            var socketBindBone = instance.GetComponentInChildren<SocketBindBoneComponent>();

            if (socketBindBone != null && socketBindBone.WeaponSockets is { Length: > 0 })
            {
                foreach (var item in WeaponInstancesComp.WeaponList)
                {
                    UnityEngine.Object.DestroyImmediate(item);
                }

                WeaponInstancesComp.WeaponList.Clear();

                for (int i = 0; i < this.equipment_weapon.Count; i++)
                {
                    var weaponPath = this.equipment_weapon[i];
                    var go = await GetAssetByReferencePool(weaponPath);

                    go.transform.SetParent(socketBindBone.WeaponSockets[i]);
                    go.transform.localPosition = Vector3.zero;
                    go.transform.localRotation = Quaternion.identity;
                    WeaponInstancesComp.WeaponList.Add(go);
                }
            }
            else if (!socketBindBone)
            {
                QUnity.Logger.LogError($"[AvatarComponent] SocketBindBoneComponent is null");
            }
            else if (socketBindBone.WeaponSockets == null || socketBindBone.WeaponSockets.Length == 0)
            {
                QUnity.Logger.LogError($"[AvatarComponent] SocketBindBone.WeaponSockets is null or empty");
            }
        }

        /// <summary>
        /// 合并角色各部件的网格和材质。
        /// </summary>
        /// <param name="combine">是否执行合并操作。</param>
        private async Task Combine(bool combine = false)
        {
            // 初始化装备数组
            string[] equipments = new string[DEFULAT_SECTION_NUM];
            equipments[0] = equipment_head;
            equipments[1] = equipment_body;
            equipments[2] = equipment_hand;
            equipments[3] = equipment_foot;

            uint renderingLayerMask = 0;

            // 创建并收集各部件的 SkinnedMeshRenderer
            List<SkinnedMeshRenderer> meshes = new List<SkinnedMeshRenderer>();
            GameObject[] objects = new GameObject[DEFULAT_SECTION_NUM];
            for (int i = 0; i < equipments.Length; i++)
            {
                objects[i] = await GetAssetByReferencePool(equipments[i], Vector3.one * 9999);
                var tmpMeshes = objects[i].GetComponentsInChildren<SkinnedMeshRenderer>();

                // 如果未找到 SkinnedMeshRenderer，记录错误日志并退出
                if (tmpMeshes is not { Length: > 0 })
                {
                    QUnity.Logger.LogError(
                        $"[UCharacterController] {equipments[i]} is not found child SkinnedMeshRenderer");
                    return;
                }

                if (i == 1)
                {
                    renderingLayerMask = tmpMeshes[0].renderingLayerMask;
                }

                var resultMeshes = new List<SkinnedMeshRenderer>();
                foreach (var mesh in tmpMeshes)
                {
                    if (mesh.gameObject.activeInHierarchy)
                    {
                        resultMeshes.Add(mesh);
                    }
                }

                meshes.AddRange(resultMeshes);
            }

            // 合并网格
            _combineSkinnedMgr.CombineObject(Instance, meshes, renderingLayerMask, combine);
            // Instance.SetActive(false);

            // 删除临时资源
            for (int i = 0; i < objects.Length; i++)
            {
                GameObject.DestroyImmediate(objects[i].gameObject);
            }

            var cloths = Instance.GetComponentsInChildren<MagicaCloth>();
            foreach (var cloth in cloths)
            {
                cloth.enabled = true;
            }
        }

        /// <summary>
        /// 仅更换武器，不重建整个角色
        /// </summary>
        /// <param name="weaponId">新武器ID</param>
        /// <param name="instance">角色实例</param>
        /// <param name="callback">完成回调</param>
        public async void ChangeWeaponOnly(int weaponId, GameObject instance, Action<GameObject, Entity> callback)
        {
            var mdbSystem = QUnity.That.Get<IMDBSystem>();
            var weaponCfg = mdbSystem.GetRow<Weapon>(weaponId);
            Instance = instance;

            // 更新武器配置列表
            this.equipment_weapon.Clear();
            foreach (var item in weaponCfg.AssetId)
            {
                var weaponData = mdbSystem.GetRow<Model>(item);
                this.equipment_weapon.Add(weaponData.Asset);
            }

            // 只更换武器
            await ChangeWeapon(Instance);

            callback?.Invoke(Instance, _entity);
        }

        private async Task<GameObject> GetAssetByReferencePool(string path, Vector3 location = default(Vector3))
        {
            return (await QUnity.That.Get<IReferencePoolSystem>().SpawnAsync(path, location)).Go;
        }
    }
}
