using System.Collections.Generic;
using UnityEngine;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;


namespace NoHotFix
{
    public abstract class PlayAudioBase : MonoBehaviour
    {
        [SerializeField] public List<string> musicList = new();
        [SerializeField] public AudioType audioType = AudioType.Music;
        [SerializeField] public float volume = 1;
        [SerializeField] public bool loop = true;
        [SerializeField] public float fadeIn = 0;
        [SerializeField] public float fadeOut = 0;
    }
}