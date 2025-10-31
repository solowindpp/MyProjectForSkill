using Mirror;
using NXII.Battle.ECS.Components;
using NXII.MapEditor;
using QkFramework;
using QkFramework.Utils;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.ECS
{
    public class EntityFactory : SingletonClass<EntityFactory>
    {
        /// <summary>
        /// 创建 Effect Entity
        /// </summary>
        /// <param name="assetName"></param>
        /// <param name="position"></param>
        /// <param name="quaternion"></param>
        /// <param name="scale"></param>
        /// <param name="offsetPos"></param>
        /// <param name="pivot"></param>
        /// <param name="offsetPositionType"></param>
        /// <param name="offsetAngle"></param>
        /// <param name="duration"></param>
        /// <returns></returns>
        public Entity CreateLocalEffect(string assetName,Vector3 position, Quaternion quaternion, Vector3 scale, Vector3 offsetPos,
            FollowPivot pivot, OffsetPositionType offsetPositionType, Vector3 offsetAngle,
            float duration = 0)
        {
            var entity = World.Default.CreateEntity();
            ref var assetComponent = ref ECSHelper.Instance.AssetStash.Add(entity);
            assetComponent.asset = $"FX/{assetName}.prefab";
            ref var positionComponent = ref ECSHelper.Instance.PositionStash.Add(entity);
            positionComponent.position = position;
            ref var rotationComponent = ref ECSHelper.Instance.RotationStash.Add(entity);
            rotationComponent.rotation = quaternion;
            ref var scaleComponent = ref ECSHelper.Instance.ScaleStash.Add(entity);
            scaleComponent.scale = scale;
            ref var offsetPositionComponent = ref ECSHelper.Instance.OffsetPositionStash.Add(entity);
            offsetPositionComponent.Value = offsetPos;
            offsetPositionComponent.Pivot = pivot;
            offsetPositionComponent.Type = offsetPositionType;
            ref var offsetAngleComponent = ref ECSHelper.Instance.OffsetAngleStash.Add(entity);
            offsetAngleComponent.Angle = offsetAngle;
            ref var durationComponent = ref ECSHelper.Instance.DurationStash.Add(entity);
            durationComponent.Value = duration;
            #if SKILL_DEBUG
            if (duration == 0)
            {
                QUnity.Logger.Log($"当前特效 {assetName} 没有设置持续时间，可能会导致特效无法正确销毁，请检查！");
            }
            #endif
            return entity;
        }

        [Server]
        public void Server_CreateBullet(int cid,uint fire, int ckey, string fxName, string skillName, uint targetUid,
            string groupKey, int index, int totalCount,SkillType skillType,
            TransformInfo transformInfo,int baseAtk)
        {
            var prefab = NetworkManager.singleton.spawnPrefabs.Find(prefab => prefab.name == "Bullet");
            var go = Object.Instantiate(prefab, transformInfo.Position, Quaternion.Euler(transformInfo.Rotation));
            go.transform.localScale = transformInfo.Scale;
            go.SetActive(false);
            var bullet = go.GetComponent<Bullet>();
            bullet.cid = cid;
            bullet.FxName = fxName;
            bullet.OwnerId = fire;
            bullet.TargetUid = targetUid;
            bullet.SkillName = skillName;
            bullet.GroupKey = groupKey;
            bullet.Index = index;
            bullet.TotalCount = totalCount;
            bullet.preCreateKey = ckey;
            bullet.SkillType = skillType;
            bullet.BaseAtk = baseAtk;
            go.SetActive(true);
            NetworkServer.Spawn(go);
        }

    }
}
