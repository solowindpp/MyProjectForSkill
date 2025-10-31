using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using UnityEngine;
using Random = UnityEngine.Random;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;

namespace NoHotFix
{
    public class PlayAudio : PlayAudioBase
    {
        private ulong _musicGuid;
        private long _invokeGuid;

        [SerializeField] public bool IsAutoPlay = true;
        [SerializeField] public float DelayTime = 0;

        private void OnEnable()
        {
            if (!this.IsAutoPlay) return;
            this.Play();
        }

        /// <summary>
        /// 播放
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

            if (DelayTime == 0)
            {
                var audioSystem = QUnity.That?.Get<IAudioSystem>();
                if (audioSystem != null)
                    this._musicGuid = audioSystem.Play(asset, audioType, volume, loop, fadeIn, fadeOut);
            }
            else
            {
                this._invokeGuid =
                    QUnity.Mono.Invoke(
                        (v) =>
                        {
                            this._musicGuid = QUnity.That.Get<IAudioSystem>()
                                .Play(asset, audioType, volume, loop, fadeIn, fadeOut);
                        }, DelayTime);
            }
        }

        /// <summary>
        /// 停止播放
        /// </summary>
        public void Stop()
        {
            try
            {
                if (this._invokeGuid != 0 && this._musicGuid == 0)
                {
                    QUnity.Mono.CancelInvoke(this._invokeGuid);
                }
                else if (this._musicGuid != 0)
                {
                    QUnity.That.Get<IAudioSystem>()?.Stop(this._musicGuid);
                }
            }
            finally
            {
                this._invokeGuid = 0;
                this._musicGuid = 0;
            }
        }

        private void OnDisable()
        {
            if (this.audioType == AudioType.Music)
                this.Stop();
        }
    }
}