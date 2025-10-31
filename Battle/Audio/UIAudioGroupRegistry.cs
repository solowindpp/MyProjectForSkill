using System.Collections.Generic;
using UnityEngine;

namespace NoHotFix
{
    // 这个脚本是“全局电话本”，必须放在场景中
    public class UIAudioGroupRegistry : MonoBehaviour
    {
        public static UIAudioGroupRegistry Instance { get; private set; }

        private Dictionary<string, UIAudioGroup> _groups = new Dictionary<string, UIAudioGroup>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                // DontDestroyOnLoad(gameObject); // 如果你需要跨场景，就取消这行注释
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void RegisterGroup(string groupName, UIAudioGroup group)
        {
            if (string.IsNullOrEmpty(groupName)) return;
            _groups[groupName] = group;
        }

        // 4. 注销 (给 UIAudioGroup 用的)
        public void UnregisterGroup(string groupName)
        {
            // 【修正】在这里加上了感叹号 '!'
            if (!string.IsNullOrEmpty(groupName))
            {
                if (_groups.ContainsKey(groupName))
                {
                    _groups.Remove(groupName);
                }
            }
        }

        public UIAudioGroup GetGroup(string groupName)
        {
            _groups.TryGetValue(groupName, out var group);
            return group;
        }
    }
}