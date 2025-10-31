using System;
using Mirror;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using Object = UnityEngine.Object;

namespace NXII.Battle.ECS.Components
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct ViewComponent : IComponent, IDisposable
    {
        public IElement View;

        public void Dispose()
        {
            if (this.View == null) return;
            if (this.View is INetworkElement networkElement)
            {
                if (NetworkServer.active)
                {
                    if (ECSHelper.Instance.AvatarStash.Has(networkElement.Entity))
                    {
                        var avatarComp = ECSHelper.Instance.AvatarStash.Get(networkElement.Entity);
                        avatarComp.Spawn.Go?.transform.SetParent(null);// 销毁时需要将父物体设置为null，否则会导致内存泄漏
                    }
                    NetworkServer.Destroy(this.View.GameObject);
                }
                // else
                // {
                //     var mySelf = BattleGlobal.Instance.MyPlayer;
                //     if (mySelf.IsAlive())
                //     {
                //         var viewComp = ECSHelper.Instance.ViewStash.Get(mySelf);
                //         var player = viewComp.View as Player;
                //         player?.DestroyGameObjectRequest(networkElement.UniqueId);
                //     }
                // }
            }
            else
            {
                if (this.View is IRoomElement roomElement)
                {
                    roomElement.OnDisable();
                }

                if (this.View == null || this.View.GameObject == null || this.View.GameObject.Equals(null)) return;
                Object.Destroy(this.View.GameObject);
            }
        }
    }
}
