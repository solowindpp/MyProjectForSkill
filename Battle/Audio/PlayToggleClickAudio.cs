using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using UnityEngine;
using UnityEngine.UI;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;


namespace NoHotFix
{
    [AddComponentMenu("UI音效/Toggle点击音效")]
    public class PlayToggleClickAudio : MonoBehaviour
    {
        [SerializeField] public string sfx = "";
        [SerializeField] public float volume = 1;

        private ulong _musicGuid;
        private Toggle _toggle;
        private ulong _guid = 0;

        private void Awake()
        {
            this._toggle = GetComponent<Toggle>();
        }

        private void OnEnable()
        {
            if (this._toggle != null)
            {
                this._toggle.onValueChanged.AddListener(this.ToggleSelected);
            }
        }

        private void ToggleSelected(bool isOn)
        {
            if (isOn)
                this._musicGuid = QUnity.That.Get<IAudioSystem>().Play(sfx, AudioType.SFX, volume, false);
        }

        private void OnDisable()
        {
            if (this._toggle != null)
            {
                this._toggle.onValueChanged.RemoveListener(this.ToggleSelected);
            }

            if (this._guid != 0)
            {
                QUnity.That.Get<IAudioSystem>()?.Stop(this._musicGuid);
            }
        }
    }
}