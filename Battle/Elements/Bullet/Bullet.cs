using System.Collections.Generic;
using Mirror;
using NXII.Battle.ECS;
using QkFramework;
using UnityEngine;

namespace NXII.Battle
{
    /// <summary>
    /// 弹道
    /// </summary>
    public class Bullet : SimpleNetworkElement, IElementMover
    {
        public override ElementType EType => ElementType.Bullet;

        [HideInInspector][SyncVar] public string FxName;
        [HideInInspector][SyncVar] public uint OwnerId = 0;
        [HideInInspector][SyncVar] public uint TargetUid = 0;
        [HideInInspector][SyncVar] public string SkillName = string.Empty;
        [HideInInspector][SyncVar] public SkillType SkillType = SkillType.None;

        [HideInInspector][SyncVar] public string GroupKey = string.Empty;
        [HideInInspector][SyncVar] public int Index = 0;
        [HideInInspector][SyncVar] public int TotalCount = 0;

        [HideInInspector][SyncVar] public int BaseAtk = 0;

        protected override void InitComponents()
        {
            ref var viewComp = ref ECSHelper.Instance.ViewStash.Add(this.Entity);
            viewComp.View = this;
            ref var posComp = ref ECSHelper.Instance.PositionStash.Add(this.Entity);
            posComp.position = this.transform.position;
            ref var rotComp = ref ECSHelper.Instance.RotationStash.Add(this.Entity);
            rotComp.rotation = this.transform.rotation;
            ref var scaleComp = ref ECSHelper.Instance.ScaleStash.Add(this.Entity);
            scaleComp.scale = this.transform.localScale;

            ref var bornTransformComp = ref ECSHelper.Instance.BornTransformStash.Add(this.Entity);
            bornTransformComp.position = this.transform.position;
            bornTransformComp.angle = this.transform.eulerAngles;
            bornTransformComp.scale = this.transform.localScale;

            //添加属性
            ref var numericComp = ref ECSHelper.Instance.NumericStash.Add(this.Entity);
            numericComp.numericDic = new();
            this.Entity.InitProperties(new Dictionary<int, int>(){
                    { (int)AttributesType.NormalAtkBase, this.BaseAtk },
                });

            Dictionary<uint, NetworkIdentity> spawned =
                NetworkServer.active ? NetworkServer.spawned : NetworkClient.spawned;

            if (this.OwnerId != 0)
            {
                if (spawned.TryGetValue(this.OwnerId, out var ownerEntity))
                {
                    ref var ownerComp = ref ECSHelper.Instance.OwnerStash.Add(this.Entity);
                    ownerComp.Owner = ownerEntity.GetComponent<IElement>().Entity;
                }
            }

            if (!string.IsNullOrEmpty(this.FxName))
            {
                ref var assetComp = ref ECSHelper.Instance.AssetStash.Add(this.Entity);
                assetComp.asset = $"FX/{this.FxName}.prefab";
            }
            else
            {
                QUnity.Logger.LogError($"Bullet's fx {this.FxName} is null!");
            }


            if (this.TargetUid != 0)
            {
                if (spawned.TryGetValue(this.TargetUid, out var targetEntity))
                {
                    ref var targetComp = ref ECSHelper.Instance.TargetStash.Add(this.Entity);
                    targetComp.Target = targetEntity.GetComponent<IElement>().Entity;
                }
            }

            if (!string.IsNullOrEmpty(this.GroupKey))
            {
                ref var groupComp = ref ECSHelper.Instance.GroupStash.Add(this.Entity);
                groupComp.key = this.GroupKey;
                groupComp.index = this.Index;
                groupComp.count = this.TotalCount;
            }

            ref var skillComp = ref ECSHelper.Instance.SkillStash.Add(this.Entity);
            skillComp.Skills = new SkillInfo[1]
            {
                new()
                {
                    Asset = $"Skills/Bullet/{this.SkillName}.prefab",
                    Cd = 0,
                    ComboTime = 0,
                    EndTime = 0,
                    Id = 0,
                    SkillType = this.SkillType
                }
            };
        }

        public void Move(Vector3 motion)
        {
            if (ECSHelper.Instance.PositionStash.Has(this.Entity))
            {
                ref var posComp = ref ECSHelper.Instance.PositionStash.Get(this.Entity);
                posComp.position += motion;
            }
        }

        public void MoveToPoint(Vector3 point)
        {
            if (ECSHelper.Instance.PositionStash.Has(this.Entity))
            {
                ref var posComp = ref ECSHelper.Instance.PositionStash.Get(this.Entity);
                posComp.position = point;
            }
        }

        public void StopMove()
        {
        }
    }
}
