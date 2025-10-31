using NXII.Battle.Controls;
using NXII.Battle.ECS.Components;
using NXII.Configs;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using QkFramework.Systems.Api.Pool;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public sealed class AvatarCombineSystem : UpdateSystem
    {
        private Filter _filter;
        private IReferencePoolSystem _referencePoolSystem;
        private AspectFactory<PlayerSkinAspect> _aspect;
        private const string EMPTY_STATE = "New State";

        public override void OnAwake()
        {
            _filter = this.World.Filter
                .With<AvatarCombineRequest>()
                .With<ViewComponent>()
                .Extend<PlayerSkinAspect>()
                .With<WeaponInstancesComponent>()
                .Build();
            _aspect = this.World.GetAspectFactory<PlayerSkinAspect>();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in this._filter)
            {
                var avatarComp = ECSHelper.Instance.AvatarCombineRequestStash.Get(entity);
                var aspect = _aspect.Get(entity);
                var mdbSystem = QUnity.That.Get<IMDBSystem>();
                var weaponCfg = mdbSystem.GetRow<Weapon>(aspect.Weapon.id);
                var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
                var child = viewComp.View.Transform.GetComponentInChildren<SkinnedMeshRenderer>();

                // 保存旧的骨骼信息
                var oldBone = aspect.Bone.bone;
                var newBone = weaponCfg.Bone;

                // 检查是否只是武器更换且骨骼相同
                bool canOptimize = false;
                if (ECSHelper.Instance.OldWeaponStash.Has(entity))
                {
                    var oldWeaponComp = ECSHelper.Instance.OldWeaponStash.Get(entity);

                    // 如果骨骼相同且只是武器ID变化，且已有角色模型和武器实例
                    if (!string.IsNullOrEmpty(oldBone) && oldBone == newBone &&
                        oldWeaponComp.id != aspect.Weapon.id && oldWeaponComp.id != -1)
                    {
                        canOptimize = true;
                    }
                }

                // 更新骨骼信息
                aspect.Bone.bone = newBone;

                if (!canOptimize)
                {
                    var characterController = new UCharacterController(entity);
                    if (child) Object.DestroyImmediate(child.gameObject);
                    characterController.CreateInstance(aspect.Bone.bone, aspect.Head.id, aspect.Body.id, aspect.Hand.id, aspect.Foot.id, aspect.Weapon.id, avatarComp.Callback);
                }
                else
                {
                    if (child)
                    {
                        var characterController = new UCharacterController(entity);
                        characterController.ChangeWeaponOnly(aspect.Weapon.id, child.gameObject, avatarComp.Callback);
                    }
                }
            }
        }
    }
}
