using System;
using System.Linq;
using Animancer;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using UnityEngine;
using Random = UnityEngine.Random;

namespace NXII.Battle
{
    /// <summary>
    /// 控制脚步声组件
    /// </summary>
    public class FootstepMonoComponent : MonoBehaviour
    {
        private IElement _element;
        private IElement Element => this._element ?? this.transform.parent.GetComponent<IElement>();
        private IAudioSystem _audioSystem;
        [SerializeField] private StringAsset _EventName;
        private AnimancerComponent _Animancer;

        private void Start()
        {
            this._audioSystem = QUnity.That.Get<IAudioSystem>();
            this._Animancer = this.GetComponent<AnimancerComponent>();
            if (this._Animancer == null)
            {
                QUnity.Logger.LogError($"FootstepMonoComponent 缺少 AnimancerComponent 组件");
                return;
            }

            _Animancer.Events.AddTo(_EventName, this.OnFootstep);
        }


        private void OnDestroy()
        {
            if (this._Animancer != null)
            {
                _Animancer.Events.Remove(_EventName, this.OnFootstep);
            }
        }

        public void OnFootstep()
        {
            if (this.Element == null) return;
            var entity = this.Element.Entity;
            if (!entity.IsAlive()) return;
            if (!ECSHelper.Instance.PositionStash.Has(entity) ||
                !ECSHelper.Instance.FootstepStash.Has(entity)) return;

            var posComp = ECSHelper.Instance.PositionStash.Get(entity);
            ref var comp = ref ECSHelper.Instance.FootstepStash.Get(entity);

            if (ECSHelper.Instance.PlayerTagStash.Has(entity))
            {
                if (!ECSHelper.Instance.CharacterControllerStash.Has(entity)) return;

                var ccComp = ECSHelper.Instance.CharacterControllerStash.Get(entity);
                var velocity = ccComp.cc.velocity;
                var isGrounded = ccComp.cc.isGrounded;
                // 检查角色是否在移动且在地面上
                if (velocity.magnitude > 0.1f && isGrounded)
                {
                    // 检测当前地面材质
                    CheckCurrentSurface(posComp.position, ref comp);
                    // 检测是否在奔跑
                    CheckIsRunning(ref comp);
                    PlayFootstep(ref comp, posComp.position);
                }
            }
            else
            {
                // 检测当前地面材质
                CheckCurrentSurface(posComp.position, ref comp);
                // 检测是否在奔跑
                comp.IsRunning = true;
                PlayFootstep(ref comp, posComp.position);
            }
        }

        private void CheckCurrentSurface(Vector3 position, ref FootstepComponent comp)
        {
            // 从角色位置向下发射射线检测地面
            if (Physics.Raycast(
                    position + Vector3.up * 0.1f,
                    Vector3.down,
                    out RaycastHit hit,
                    0.3f))
            {
                switch (hit.collider.tag)
                {
                    case "Grass":
                        comp.CurrentSurfaceTag = SurfaceTag.Grass;
                        break;
                    case "Sand":
                        comp.CurrentSurfaceTag = SurfaceTag.Sand;
                        break;
                    case "Snow":
                        comp.CurrentSurfaceTag = SurfaceTag.Snow;
                        break;
                    case "Gravel":
                        comp.CurrentSurfaceTag = SurfaceTag.Gravel;
                        break;
                    case "Water":
                        comp.CurrentSurfaceTag = SurfaceTag.Water;
                        break;
                    default:
                        comp.CurrentSurfaceTag = SurfaceTag.Gravel;
                        break;
                }
            }
        }

        private void CheckIsRunning(ref FootstepComponent comp)
        {
            // 检测是否奔跑
            comp.IsRunning = true;
        }

        private void PlayFootstep(ref FootstepComponent comp, Vector3 position)
        {
            var currentSurfaceTag = comp.CurrentSurfaceTag;
            // 查找当前地面材质对应的脚步声数据
            var surfaceData = comp.FootstepDatas.FirstOrDefault(s => s.Tag == currentSurfaceTag);
            // 根据是否奔跑选择对应的音频片段数组
            var clips = comp.IsRunning ? surfaceData.RunClips : surfaceData.WalkClips;
            if (clips == null || clips.Count == 0)
                return;

            // 随机选择一个音频片段避免重复感
            int randomIndex = Random.Range(0, clips.Count);
            string clip = clips[randomIndex];
            // 设置音量并播放
            float volume = comp.IsRunning ? surfaceData.RunVolume : surfaceData.WalkVolume;
            this._audioSystem.Play3D(clip, position, QkFramework.Systems.Api.Audio.AudioType.SFX, volume);
        }
    }
}
