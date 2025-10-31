using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;

namespace NXII.Battle.ECS
{
    /// <summary>
    /// Transform Aspect
    /// </summary>
    public struct PlayerSkinAspect : IAspect, IFilterExtension
    {
        public Entity Entity { get; set; }

        public ref BodyComponent Body => ref this._bodyStash.Get(this.Entity);
        public ref BoneComponent Bone => ref this._boneStash.Get(this.Entity);
        public ref FootComponent Foot => ref this._footStash.Get(this.Entity);
        public ref HandComponent Hand => ref this._handStash.Get(this.Entity);
        public ref HeadComponent Head => ref this._headStash.Get(this.Entity);
        public ref WeaponComponent Weapon => ref this._weaponStash.Get(this.Entity);

        private Stash<BodyComponent> _bodyStash;
        private Stash<BoneComponent> _boneStash;
        private Stash<FootComponent> _footStash;
        private Stash<HandComponent> _handStash;
        private Stash<HeadComponent> _headStash;
        private Stash<WeaponComponent> _weaponStash;

        public void OnGetAspectFactory(World world)
        {
            this._bodyStash = world.GetStash<BodyComponent>();
            this._boneStash = world.GetStash<BoneComponent>();
            this._footStash = world.GetStash<FootComponent>();
            this._handStash = world.GetStash<HandComponent>();
            this._headStash = world.GetStash<HeadComponent>();
            this._weaponStash = world.GetStash<WeaponComponent>();
        }

        public FilterBuilder Extend(FilterBuilder rootFilter) => rootFilter.With<BodyComponent>().With<BoneComponent>()
            .With<FootComponent>()
            .With<HandComponent>().With<HeadComponent>().With<WeaponComponent>();
    }
}