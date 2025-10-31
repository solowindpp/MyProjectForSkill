using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    /// <summary>
    /// 贝塞尔曲线计算帮助类，用于封装三次贝塞尔曲线相关的计算功能
    /// </summary>
    public class BezierCurveHelper
    {
        // 贝塞尔曲线相关变量
        public Vector3 StartPosition { get; set; }
        public Vector3 TargetPosition { get; set; }
        public Vector3 ControlPoint1 { get; private set; }
        public Vector3 ControlPoint2 { get; private set; }
        public float CurveProgress { get; set; }
        public Vector3 UpAxis { get; set; }

        // 参数
        public float HeightPow { get; set; } = 0.5f;
        public float DistancePow { get; set; } = 0.5f;
        public int MaxPoints { get; set; } = 10;

        public BezierCurveHelper()
        {
            CurveProgress = 0f;
            UpAxis = Vector3.up;
        }

        /// <summary>
        /// 计算三次贝塞尔曲线的两个控制点
        /// </summary>
        /// <param name="start">起始点</param>
        /// <param name="target">目标点</param>
        /// <param name="startRotation">起始旋转</param>
        /// <param name="endRotation">结束旋转</param>
        public void CalculateControlPoints(Vector3 start, Vector3 target, Quaternion startRotation, Quaternion endRotation)
        {
            Vector3 startForward = startRotation * Vector3.forward;
            Vector3 endForward = endRotation == Quaternion.identity ? UpAxis.normalized : endRotation * Vector3.forward;
            Vector3 toTarget = (target - start).normalized;
            float distance = Vector3.Distance(start, target);

            // 第一个控制点：基于起始朝向
            float control1Distance = distance * DistancePow * 0.5f;
            ControlPoint1 = start + startForward * control1Distance + UpAxis.normalized * (distance * HeightPow * 0.5f);

            // 第二个控制点：朝向目标但带有高度偏移
            float control2Distance = distance * DistancePow * 0.5f;
            Vector3 targetApproachDir = -toTarget; // 从目标反向
            ControlPoint2 = target + targetApproachDir * control2Distance + endForward * (distance * HeightPow * 0.3f);
        }

        /// <summary>
        /// 计算三次贝塞尔曲线上的点
        /// </summary>
        /// <param name="t">参数t (0-1)</param>
        /// <param name="p0">起始点</param>
        /// <param name="p1">第一个控制点</param>
        /// <param name="p2">第二个控制点</param>
        /// <param name="p3">结束点</param>
        /// <returns>曲线上的点</returns>
        public Vector3 CalculateCubicBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
        {
            float u = 1f - t;
            float tt = t * t;
            float uu = u * u;
            float uuu = uu * u;
            float ttt = tt * t;

            Vector3 point = uuu * p0; // (1-t)^3 * P0
            point += 3f * uu * t * p1; // 3(1-t)^2*t * P1
            point += 3f * u * tt * p2; // 3(1-t)*t^2 * P2
            point += ttt * p3; // t^3 * P3

            return point;
        }

        /// <summary>
        /// 计算当前曲线进度下的位置
        /// </summary>
        /// <returns>当前位置</returns>
        public Vector3 GetCurrentPosition()
        {
            return CalculateCubicBezierPoint(CurveProgress, StartPosition, ControlPoint1, ControlPoint2, TargetPosition);
        }

        /// <summary>
        /// 计算三次贝塞尔曲线在指定点的切线方向（用于更平滑的旋转）
        /// </summary>
        /// <param name="t">参数t (0-1)</param>
        /// <param name="p0">起始点</param>
        /// <param name="p1">第一个控制点</param>
        /// <param name="p2">第二个控制点</param>
        /// <param name="p3">结束点</param>
        /// <returns>切线方向</returns>
        public Vector3 CalculateCubicBezierTangent(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
        {
            float u = 1f - t;
            float uu = u * u;
            float tt = t * t;

            Vector3 tangent = -3f * uu * p0; // -3(1-t)^2 * P0
            tangent += 3f * uu * p1 - 6f * u * t * p1; // 3(1-t)^2 * P1 - 6(1-t)t * P1
            tangent += 6f * u * t * p2 - 3f * tt * p2; // 6(1-t)t * P2 - 3t^2 * P2
            tangent += 3f * tt * p3; // 3t^2 * P3

            return tangent.normalized;
        }

        /// <summary>
        /// 计算当前曲线进度下的切线方向
        /// </summary>
        /// <returns>切线方向</returns>
        public Vector3 GetCurrentTangent()
        {
            return CalculateCubicBezierTangent(CurveProgress, StartPosition, ControlPoint1, ControlPoint2, TargetPosition);
        }

        /// <summary>
        /// 估算三次贝塞尔曲线的长度（使用分段线性近似）
        /// </summary>
        /// <param name="p0">起始点</param>
        /// <param name="p1">第一个控制点</param>
        /// <param name="p2">第二个控制点</param>
        /// <param name="p3">结束点</param>
        /// <returns>曲线长度</returns>
        public float EstimateCurveLength(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
        {
            int segments = Mathf.Max(1, MaxPoints);
            float length = 0f;
            Vector3 previousPoint = p0;

            for (int i = 1; i <= segments; i++)
            {
                float t = (float)i / segments;
                Vector3 currentPoint = CalculateCubicBezierPoint(t, p0, p1, p2, p3);
                length += Vector3.Distance(previousPoint, currentPoint);
                previousPoint = currentPoint;
            }

            // 如果估算失败或为0，回退到起始-终点距离
            if (length <= 0f)
            {
                length = Vector3.Distance(p0, p3);
            }

            return length;
        }

        /// <summary>
        /// 估算当前曲线的长度
        /// </summary>
        /// <returns>曲线长度</returns>
        public float GetCurrentCurveLength()
        {
            return EstimateCurveLength(StartPosition, ControlPoint1, ControlPoint2, TargetPosition);
        }

        /// <summary>
        /// 更新曲线进度
        /// </summary>
        /// <param name="flightSpeed">飞行速度</param>
        /// <param name="deltaTime">时间增量</param>
        public void UpdateProgress(float flightSpeed, float deltaTime)
        {
            float curveLength = GetCurrentCurveLength();
            float deltaDistance = deltaTime * flightSpeed;
            float deltaProgress = curveLength > 0 ? deltaDistance / curveLength : deltaTime * flightSpeed;
            CurveProgress += deltaProgress;
            // CurveProgress = Mathf.Clamp01(CurveProgress);
        }

        /// <summary>
        /// 重置曲线进度
        /// </summary>
        public void ResetProgress()
        {
            CurveProgress = 0f;
        }

        /// <summary>
        /// 检查是否完成曲线
        /// </summary>
        /// <returns>是否完成</returns>
        public bool IsCompleted(float targetProgress = 1f)
        {
            return CurveProgress >= targetProgress;
        }
    }
}
