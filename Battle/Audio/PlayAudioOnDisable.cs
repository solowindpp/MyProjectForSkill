using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using UnityEngine;
using Random = UnityEngine.Random;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;

namespace NoHotFix
{
    // 和 PlayAudioBase 继承关系保持一致
    public class PlayAudioOnDisable : PlayAudioBase
    {
        // 我们不再需要 IsAutoPlay 和 DelayTime，因为总是在禁用时立即播放
        // 如果你需要延迟播放退场音效，可以再把它们加回来

        // 当组件或其所在的GameObject被禁用时，这个函数会自动被调用
        private void OnDisable()
        {
            this.Play();
        }

        /// <summary>
        /// 播放逻辑和原来的脚本完全一样
        /// </summary>
        public void Play()
        {
            if (musicList.Count == 0) return;
            
            string asset = string.Empty;
            if (musicList.Count > 1)
            {
                int randomIndex = Random.Range(0, musicList.Count);
                asset = musicList[randomIndex];
            }
            else
            {
                asset = musicList[0];
            }

            // 直接播放，因为QkFramework的音频系统是全局的，
            // 即使这个对象被禁用了，声音依然可以正常播放完毕。
            var audioSystem = QUnity.That?.Get<IAudioSystem>();
            if (audioSystem != null)
            {
                // 注意：这里我们不需要记录 musicGuid，因为退场音效通常是“一次性”的，播放后就不需要再控制它了
                audioSystem.Play(asset, audioType, volume, loop, fadeIn, fadeOut);
            }
        }

        // 我们不再需要 Stop 和 OnEnable 方法，因为这个脚本的职责非常单一
    }
}