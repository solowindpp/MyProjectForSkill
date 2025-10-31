using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using UnityEngine;
using UnityEngine.UI;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;


namespace NoHotFix
{
    [AddComponentMenu("UI音效/按钮点击音效")]
    public class PlayButtonClickAudio : MonoBehaviour
    {
        [SerializeField] public string sfx = "";
        [SerializeField] public float volume = 1;
        
        private ulong _musicGuid;
        private Button _button;
        private ulong _guid = 0;
        private void Awake()
        {
            this._button = GetComponent<Button>();
        }

        private void OnEnable()
        {
            if (this._button != null)
            {
                this._button.onClick.AddListener(this.BtnClick);
            }
        }

        private void BtnClick()
        {
            this._musicGuid = QUnity.That.Get<IAudioSystem>().Play(sfx, AudioType.SFX, volume, false);
        }

        private void OnDisable()
        {
            if (this._button != null)
            {
                this._button.onClick.RemoveListener(this.BtnClick);
            }
            if (this._guid != 0)
            {
                QUnity.That.Get<IAudioSystem>()?.Stop(this._musicGuid);
            }
        }
    }
}