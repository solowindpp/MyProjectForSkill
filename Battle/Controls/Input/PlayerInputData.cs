using Mirror;
using UnityEngine;

namespace NXII.Battle.Controls
{
    /// <summary>
    /// 玩家输入数据
    /// </summary>
    public struct PlayerInputData
    {
        public bool NormalAttack;
        public bool SpecialAttack;
        public bool InstantDodge;
        public bool BigAttack;
        public bool Move;
        public bool HealthVial;
        /// <summary>
        /// 摇杆值
        /// </summary>
        public Vector2 Axis;
        /// <summary>
        /// 摄像机前方向
        /// </summary>
        public Vector3 CameraForward;
        /// <summary>
        /// 鼠标朝向
        /// </summary>
        public Vector2 MouseDir;

        public override string ToString()
        {
            return $"NormalAttack:{this.NormalAttack},SpecialAttack:{this.SpecialAttack},InstantDodge:{this.InstantDodge},BigAttack:{this.BigAttack},Move:{this.Move},Axis:{this.Axis},CameraForward:{this.CameraForward},MouseDir:{this.MouseDir}";
        }
    }

    public static class PlayerInputDataReaderWriter
    {
        public static void WriteAnimationCurve(this NetworkWriter writer, PlayerInputData data)
        {
            writer.WriteBool(data.NormalAttack);
            writer.WriteBool(data.SpecialAttack);
            writer.WriteBool(data.InstantDodge);
            writer.WriteBool(data.BigAttack);
            writer.WriteBool(data.Move);
            writer.WriteBool(data.HealthVial);
            writer.WriteVector2(data.Axis);
            writer.WriteVector3(data.CameraForward);
            writer.WriteVector2(data.MouseDir);
        }

        public static PlayerInputData ReadAnimationCurve(this NetworkReader reader)
        {
            PlayerInputData data = new PlayerInputData();
            data.NormalAttack = reader.ReadBool();
            data.SpecialAttack = reader.ReadBool();
            data.InstantDodge = reader.ReadBool();
            data.BigAttack = reader.ReadBool();
            data.Move = reader.ReadBool();
            data.HealthVial = reader.ReadBool();
            data.Axis = reader.ReadVector2();
            data.CameraForward = reader.ReadVector3();
            data.MouseDir = reader.ReadVector2();
            return data;
        }
    }
}
