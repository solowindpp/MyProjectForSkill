using System.Collections.Generic;
using UnityEngine;

namespace NoHotFix
{
    [System.Serializable]
    public class ParticleData
    {
        public float originalAlpha;
        public ParticleSystem particleSystem;
    }
    public class FxAlphaControl : MonoBehaviour
    {
        public List<ParticleData> particleDatas = new ();
        
        /// <summary>
        /// 设置透明度
        /// </summary>
        /// <param name="alpha"></param>
        public void SetAlpha(float alpha)
        {
            foreach (var particleData in this.particleDatas)
            {
                var main = particleData.particleSystem.main;
                var color = main.startColor.color;
                color.a = alpha * particleData.originalAlpha;
                main.startColor = color;
            }
        }
    }
}

