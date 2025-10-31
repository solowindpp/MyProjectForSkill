using Scellecs.Morpeh;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS.Components.QJSkill
{
    [System.Serializable]
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public struct FlightContinuationComponent : IComponent
    {
        public Vector3 endPosition;
        public Vector3 endForward;
        public Vector3 endUpAxis;
        public Quaternion endRotation;
        public bool isValid;
        public int producedFrame;
        public int consumedFrame;
        public float producedTime;
        public float lastSpeed;

        public bool IsValidForCurrentFrame()
        {
            return isValid &&
                   producedFrame > 0 &&
                   (Time.frameCount - producedFrame) <= 2 &&
                   consumedFrame != Time.frameCount;
        }

        public void MarkAsConsumed()
        {
            consumedFrame = Time.frameCount;
        }
    }
}
