using System.Collections.Generic;
using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;

namespace NXII.Battle.ECS.Components
{

    /// <summary>
    /// 玩家 footsteps 组件，控制脚本声等
    /// </summary>
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct FootstepComponent : IComponent
    {
        public List<SurfaceFootstepData> FootstepDatas;
        /// <summary>
        /// 步行步频
        /// </summary>
        public float WalkStepInterval;
        /// <summary>
        /// 跑步步频
        /// </summary>
        public float RunStepInterval;
        /// <summary>
        /// 当前表面标签
        /// </summary>  
        public SurfaceTag CurrentSurfaceTag;
        /// <summary>
        /// 是否在奔跑
        /// </summary>
        public bool IsRunning;
        /// <summary>
        /// 步频计时器
        /// </summary>
        public float StepTimer;
    }


    public enum SurfaceTag
    {
        None,
        /// <summary>
        /// 草地
        /// </summary>
        Grass,
        /// <summary>
        /// 沙漠
        /// </summary>
        Sand,
        /// <summary>
        /// 雪
        /// </summary>
        Snow,
        /// <summary>
        /// 碎石
        /// </summary>
        Gravel,
        /// <summary>
        /// 水
        /// </summary>
        Water,
    }

    [System.Serializable]
    public struct SurfaceFootstepData
    {
        public SurfaceTag Tag;
        public List<string> WalkClips;
        public List<string> RunClips;
        /// <summary>
        /// 步行音量
        /// </summary>
        public float WalkVolume;
        /// <summary>
        /// 跑步音量
        /// </summary>
        public float RunVolume;
    }
}
