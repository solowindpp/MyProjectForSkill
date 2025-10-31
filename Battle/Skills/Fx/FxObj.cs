using QkFramework;
using QkFramework.Systems.Api.Pool;
using UnityEngine;

namespace NXII.Battle
{
    public class FxObj : MonoBehaviour
    {
        private ISpawnGameObject _spawn;

        public void Init(ISpawnGameObject spawnGameObject, float duration)
        {
            this._spawn = spawnGameObject;
            if (duration > 0)
            {
                QUnity.Mono.Invoke(this.Spawn, duration);
            }
        }

        private void Spawn(object obj)
        {
            this._spawn?.Restore();
        }
    }
}