using UnityEngine;

namespace NoHotFix
{
    [AddComponentMenu("UI音效/音效组计时器")]
    public class UIAudioGroup : MonoBehaviour
    {
        [Header("组设置")]
        [Tooltip("给这个组起一个全局唯一的英文名，例如 'SceneRaycastGroup'")]
        [SerializeField] public string GroupName; // 【新增】
        
        [Tooltip("组内音效的最短播放间隔，例如0.2秒")]
        [SerializeField] public float CooldownDuration = 0.2f;

        private float _lastPlayTime;
        
        // 【新增】在 Start 时注册自己
        private void Start()
        {
            if (UIAudioGroupRegistry.Instance != null)
            {
                UIAudioGroupRegistry.Instance.RegisterGroup(GroupName, this);
            }
        }

        // 【新增】在销毁时注销自己
        private void OnDestroy()
        {
            if (UIAudioGroupRegistry.Instance != null)
            {
                UIAudioGroupRegistry.Instance.UnregisterGroup(GroupName);
            }
        }

        public bool RequestPlay()
        {
            if (Time.time < _lastPlayTime + CooldownDuration)
            {
                return false; 
            }
            _lastPlayTime = Time.time;
            return true;
        }
    }
}