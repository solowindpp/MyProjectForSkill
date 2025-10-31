using System;
using QkFramework.Systems.Api.Pool;
using UnityEngine;

namespace NXII.Battle
{
    public class FxView : MonoBehaviour
    {
        private ISpawnGameObject _view;

        public float Time = 0;

        private ParticleSystem[] _particleSystems=Array.Empty<ParticleSystem>();
        private void Start()
        {
            if (this._particleSystems.Length == 0)
            {
                _particleSystems = this.GetComponentsInChildren<ParticleSystem>();
            }
        }

        public void DelayDestroy(ISpawnGameObject view)
        {
            this._view = view;
            if (this._particleSystems.Length > 0)
            {
                for (int i = 0; i < this._particleSystems.Length; i++)
                {
                    var ps = this._particleSystems[i];
                    if (ps != null)
                    {
                        var em = ps.emission;
                        em.enabled = false;
                    }
                }
                this.Invoke(nameof(Restore), this.Time);
            }
            else
            {
                this.Restore();
            }
        }

        private void Restore()
        {
            if (this._view != null)
            {
                for (int i = 0; i < this._particleSystems.Length; i++)
                {
                    var ps = this._particleSystems[i];
                    if (ps != null)
                    {
                        var em = ps.emission;
                        em.enabled = true;
                    }
                }
                this._view.Restore();
            }
        }

        private void OnDisable()
        {
            this._view = null;
        }
    }
}
