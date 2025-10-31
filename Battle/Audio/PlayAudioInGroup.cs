using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using UnityEngine;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;

namespace NoHotFix
{
    [AddComponentMenu("UI音效/组内音效播放器")]
    public class PlayAudioInGroup : MonoBehaviour
    {
        [Header("音效配置")]
        [SerializeField] public string sfx = "";
        [SerializeField] public float volume = 1;

        [Header("分组设置 (二选一)")]
        [Tooltip("（推荐）指定一个组的名称（字符串）。这个名称必须和场景中 UIAudioGroup 上的 GroupName 一致。")]
        [SerializeField] private string _targetGroupName; // 【修改】
        
        [Tooltip("（备用）自动在父级中查找。如果上面的名称指定了，会优先用名称。")]
        [SerializeField] private bool _autoFindInParent = true;

        private UIAudioGroup _myGroup;

        private void Awake()
        {
            // 【核心逻辑】
            // 1. 优先使用你指定的组名称（字符串）
            if (!string.IsNullOrEmpty(_targetGroupName))
            {
                if (UIAudioGroupRegistry.Instance != null)
                {
                    _myGroup = UIAudioGroupRegistry.Instance.GetGroup(_targetGroupName);
                }
                
                if (_myGroup == null)
                {
                    // 警告：在预制件里指定了一个名字，但场景里找不到
                    Debug.LogWarning($"PlayAudioInGroup: 在注册表中找不到名为 '{_targetGroupName}' 的 UIAudioGroup!", this);
                }
            }
            
            // 2. 如果没有指定名称，并且允许自动查找
            if (_myGroup == null && _autoFindInParent)
            {
                _myGroup = GetComponentInParent<UIAudioGroup>();
            }
        }

        // ... Play() 方法和 OnEnable() 保持不变 ...

        private void OnEnable()
        {
            Play();
        }

        public void Play()
        {
            bool canPlay = true;
            if (_myGroup != null)
            {
                canPlay = _myGroup.RequestPlay();
            }
            if (canPlay && !string.IsNullOrEmpty(sfx))
            {
                QUnity.That.Get<IAudioSystem>().Play(sfx, AudioType.SFX, volume, false);
            }
        }
    }
}