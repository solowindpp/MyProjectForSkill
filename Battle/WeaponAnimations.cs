using System;
using System.Collections.Generic;
using QkFramework;
using UnityEngine;
using UnityEngine.AI;

namespace NXII.Battle
{
    [Serializable]
    public class AnimationInfo
    {
        [SerializeField] public AnimationClip Clip;
        [SerializeField] public float Speed;
    }

    public class WeaponAnimations : MonoBehaviour
    {
        [SerializeField] public List<AnimationInfo> Animations = new();

        private Dictionary<string, AnimationInfo> _dicAnimations = new();

        private void Awake()
        {
            _dicAnimations.Clear();
            for (int i = 0; i < Animations.Count; i++)
            {
                var info = Animations[i];
                if (info.Clip == null) continue;
                string clipName = info.Clip.name;
                if (_dicAnimations.ContainsKey(clipName))
                {
                    QUnity.Logger.LogError($"[WeaponAnimations] Duplicate animation clip name: {clipName}");
                    continue;
                }
                _dicAnimations.Add(clipName, new AnimationInfo()
                {
                    Clip = info.Clip,
                    Speed = info.Speed
                });
            }
        }

        /// <summary>
        /// 获取动画信息
        /// </summary>
        /// <param name="animationName"></param>
        /// <returns></returns>
        public AnimationInfo GetAnimationInfo(string animationName)
        {
            if (this._dicAnimations.TryGetValue(animationName, out var animationInfo))
            {
                return animationInfo;
            }

            return null;
        }

    }
}
