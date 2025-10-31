using System.Collections.Generic;
using Animancer;
using QkFramework;
using UnityEngine;

namespace NXII.Battle
{

    public class CharacterAnimations : MonoBehaviour
    {
        [SerializeField] public List<ClipTransition> Animations = new();
        private Dictionary<string, ClipTransition> _dicAnimations = new();

        private void Awake()
        {
            _dicAnimations.Clear();
            foreach (var info in Animations)
            {
                if (info.Clip == null) continue;
                string clipName = info.Clip.name;
                if (!_dicAnimations.TryAdd(clipName, info))
                {
                    QUnity.Logger.LogError($"[WeaponAnimations] Duplicate animation clip name: {clipName}");
                }
            }
        }

        /// <summary>
        /// 获取动画信息
        /// </summary>
        /// <param name="animationName"></param>
        /// <returns></returns>
        public ClipTransition GetAnimationInfo(string animationName)
        {
            return this._dicAnimations.GetValueOrDefault(animationName);
        }
    }
}
