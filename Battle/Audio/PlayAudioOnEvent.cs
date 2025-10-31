using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using UnityEngine;
using AudioType = QkFramework.Systems.Api.Audio.AudioType;
using NoHotFix; // <-- 1. 添加 UIAudioGroup 的 using 声明

namespace NoHotFix // 或者你常用的命名空间
{
    [AddComponentMenu("UI音效/通用事件音效 (带分组)")] // <-- 可以改个名字方便区分
    public class PlayAudioOnEvent : MonoBehaviour
    {
        [Header("音效设置")]
        [SerializeField] public string sfx = "";
        [SerializeField] public float volume = 1;

        // --- 2. 添加分组设置 ---
        [Header("分组设置 (二选一)")]
        [Tooltip("（推荐）指定一个组的名称（字符串）。这个名称必须和场景中 UIAudioGroup 上的 GroupName 一致。")]
        [SerializeField] private string _targetGroupName; 
        
        [Tooltip("（备用）自动在父级中查找。如果上面的名称指定了，会优先用名称。")]
        [SerializeField] private bool _autoFindInParent = true;

        private UIAudioGroup _myGroup; // 用来存放找到的组
        // --- 分组设置结束 ---

        // --- 3. 添加 Awake 方法来查找组 ---
        private void Awake()
        {
            // 优先使用你指定的组名称（字符串）
            if (!string.IsNullOrEmpty(_targetGroupName))
            {
                // 确保注册表存在
                if (UIAudioGroupRegistry.Instance != null) 
                {
                    _myGroup = UIAudioGroupRegistry.Instance.GetGroup(_targetGroupName);
                }
                
                if (_myGroup == null)
                {
                    Debug.LogWarning($"PlayAudioOnEvent: 在注册表中找不到名为 '{_targetGroupName}' 的 UIAudioGroup!", this);
                }
            }
            
            // 如果没有指定名称，并且允许自动查找
            if (_myGroup == null && _autoFindInParent)
            {
                _myGroup = GetComponentInParent<UIAudioGroup>();
            }
        }
        // --- Awake 结束 ---

        /// <summary>
        /// 这是给 Button、EventTrigger 或代码直接调用的方法
        /// </summary>
        public void Play()
        {
            if (string.IsNullOrEmpty(sfx)) return;

            // --- 4. 在播放前加入请求许可逻辑 ---
            bool canPlay = true; 
            if (_myGroup != null)
            {
                canPlay = _myGroup.RequestPlay(); // 向组长请求许可
            }
            // --- 请求许可结束 ---

            // 只有获得许可才播放
            if (canPlay) 
            {
                QUnity.That.Get<IAudioSystem>().Play(sfx, AudioType.SFX, volume, false);
            }
        }

        /// <summary>
        /// 这是专门为 Toggle 的 onValueChanged 事件准备的重载方法
        /// </summary>
        public void Play(bool isOn)
        {
            // 只有在Toggle被“开启”时才尝试播放音效
            if (isOn)
            {
                // 直接调用上面的 Play() 方法，它内部已经包含了请求许可的逻辑
                Play(); 
            }
        }
    }
}