using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components.QJSkill;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("随机绕飞")]
    [Category("QUnity")]
    public class RandomCircleFlyAction : BaseActionTask
    {
        [Name("飞行速度")] public BBParameter<float> FlightSpeed = 8f;
        [Name("高度幂次")] public BBParameter<float> HeightPow = 0.5f;
        [Name("距离幂次")] public BBParameter<float> DistancePow = 0.5f;
        [Name("最大计算点位数")] public BBParameter<int> MaxPoints = 10;
        [Name("半径")] public BBParameter<float> Radius = 5f;
        [Name("曲线完成阈值")] public BBParameter<float> CurveCompletionThreshold = 1.2f;
        [Name("最大点位完成数")] public BBParameter<int> MaxPointCompletionCount = 1;
        //[Name("分布集中度(0均匀-1集中)")] public BBParameter<float> DistributionBias = 0.3f;
        //[Name("方向混合比例(0随机-1反射)")] public BBParameter<float> BlendFactor = 0.5f;
        [Name("XY最小随机分量")] public BBParameter<Vector2> MinRandomXZ = Vector2.one * -1;
        [Name("XY最大随机分量")] public BBParameter<Vector2> MaxRandomXZ = Vector2.one;
        [Name("最小初始高度分量")] public BBParameter<float> MinInitialY = 0.1f;

        private AspectFactory<TransformAspect> _transformAspect;
        private Stash<FlightContinuationComponent> _stash;
        private BezierCurveHelper _bezierHelper; // 贝塞尔曲线帮助类
        private float _completedPointCount;
        private Vector3 _sphereCenter;
        private Vector3 _currentTargetPos;
        private Quaternion _startRotation;
        private bool _justHandoff;

        protected override void OnExecute()
        {
            if (!ValidateTarget())
                return;

            InitializeFlightParameters();
            InitializeSphereParameters();
            PickNewLocalOffset();
        }

        protected override void OnUpdate()
        {
            if (!ValidateTarget())
                return;

            UpdateSphereCenter();

            if (_justHandoff)
            {
                var aspect = _transformAspect.Get(this.agent);
                ref var selfPosComp = ref aspect.Translation;
                ref var selfRotComp = ref aspect.Rotation;
                var viewComp = ECSHelper.Instance.ViewStash.Get(this.agent);

                float lerpFactor = Mathf.Clamp01(Time.deltaTime * 10f);
                Vector3 targetPos = Vector3.Lerp(selfPosComp.position, _bezierHelper.StartPosition, lerpFactor);
                Quaternion targetRot = Quaternion.Slerp(selfRotComp.rotation, _startRotation, lerpFactor);

                selfPosComp.position = targetPos;
                viewComp.View.GameObject.transform.position = targetPos;
                selfRotComp.rotation = targetRot;
                _bezierHelper.ResetProgress();
                _justHandoff = false;
                return;
            }

            if (HasArrived())
            {
                WriteContinuationAtSegmentEnd();
                _completedPointCount++;

                if (_completedPointCount >= MaxPointCompletionCount.value)
                {
                    this.EndAction(true);
                    return;
                }

                PickNewLocalOffset();
                return;
            }

            MoveTowardsTarget();
        }

        /// <summary>
        /// 验证目标是否有效
        /// </summary>
        private bool ValidateTarget()
        {
            var self = this.agent;
            if (!ECSHelper.Instance.TargetStash.Has(self))
            {
                this.EndAction(false);
                return false;
            }

            var targetComp = ECSHelper.Instance.TargetStash.Get(self);
            if (!targetComp.Target.IsAlive())
            {
                this.EndAction(false);
                return false;
            }

            return true;
        }

        /// <summary>
        /// 初始化飞行参数
        /// </summary>
        private void InitializeFlightParameters()
        {
            _completedPointCount = 0;
            _transformAspect = World.Default.GetAspectFactory<TransformAspect>();
            _stash = ECSHelper.Instance.FlightContinuationStash;

            _bezierHelper = new BezierCurveHelper();
            _bezierHelper.UpAxis = Vector3.up;
            _bezierHelper.HeightPow = HeightPow.value;
            _bezierHelper.DistancePow = DistancePow.value;
            _bezierHelper.MaxPoints = MaxPoints.value;

            var aspect = _transformAspect.Get(this.agent);
            _bezierHelper.StartPosition = aspect.Translation.position;
            _startRotation = aspect.Rotation.rotation;

            if (_stash.Has(this.agent))
            {
                ref var comp = ref _stash.Get(this.agent);
                if (comp.IsValidForCurrentFrame())
                {
                    _bezierHelper.StartPosition = comp.endPosition;
                    _startRotation = comp.endRotation;
                    _bezierHelper.UpAxis = comp.endUpAxis;
                    comp.MarkAsConsumed();
                    _justHandoff = true; // 切换后一帧不推进
                }
            }
        }

        /// <summary>
        /// 初始化球心与到达阈值
        /// </summary>
        private void InitializeSphereParameters()
        {
            UpdateSphereCenter();
        }

        /// <summary>
        /// 每帧根据目标刷新球心
        /// </summary>
        private void UpdateSphereCenter()
        {
            var targetComp = ECSHelper.Instance.TargetStash.Get(this.agent);
            var targetPosComp = ECSHelper.Instance.PositionStash.Get(targetComp.Target);
            _sphereCenter = targetPosComp.position;
        }

        /// <summary>
        /// 是否到达当前目标点（基于贝塞尔曲线进度）
        /// </summary>
        private bool HasArrived()
        {
            return _bezierHelper.IsCompleted(CurveCompletionThreshold.value);
        }

        /// <summary>
        /// 采样新的目标点（相对球心的本地偏移）并初始化贝塞尔曲线
        /// </summary>
        private void PickNewLocalOffset()
        {
            var self = this.agent;
            var aspect = _transformAspect.Get(self);

            _bezierHelper.StartPosition = aspect.Translation.position;
            _startRotation = aspect.Rotation.rotation;

            var dir = GenerateConstrainedRandomDirection(_bezierHelper.StartPosition, _currentTargetPos, _sphereCenter,
                _completedPointCount == 0 ? Vector3.up : null);
            _currentTargetPos = _sphereCenter + dir * Radius.value;
            _bezierHelper.TargetPosition = _currentTargetPos;
            _bezierHelper.ResetProgress();

            _bezierHelper.CalculateControlPoints(_bezierHelper.StartPosition, _currentTargetPos, _startRotation, Quaternion.identity);
        }

        /// <summary>
        /// 基于实体旋转方向和球心法线生成约束的随机方向
        /// </summary>
        private Vector3 GenerateConstrainedRandomDirection(Vector3 startPos, Vector3 endPos, Vector3 sphereCenter, Vector3? upAxis = null)
        {
            var dir2Target = upAxis != null ? _startRotation * Vector3.forward : endPos - startPos;
            var dir2Sphere = sphereCenter - startPos;
            var up = upAxis ?? dir2Sphere.normalized;
            var reflect = Vector3.Reflect(dir2Target, up);
            var sign = Mathf.Sign(reflect.z);
            var randomXY = Vector2.Lerp(MinRandomXZ.value, MaxRandomXZ.value, Random.value);
            reflect.x = randomXY.x;
            reflect.y = randomXY.y;
            reflect.z = Random.Range(0f, sign);

            return reflect.normalized;
        }
        /*private Vector3 GenerateConstrainedRandomDirection(Vector3 startPos, Vector3 endPos, Vector3 sphereCenter, Vector3? upAxis = null)
        {
            // 基础方向：首次飞行用朝前方向，否则用上一段终点方向
            var dir2Target = upAxis != null ? _startRotation * Vector3.forward : endPos - startPos;
            var dir2Sphere = sphereCenter - startPos;
            var up = upAxis ?? dir2Sphere.normalized;

            // 反射向量（用于确定大致绕飞方向）
            var reflect = Vector3.Reflect(dir2Target, up);
            var signZ = Mathf.Sign(reflect.z);

            // 在上半球采样一个随机方向，theta 范围可调节以控制分布集中度
            float thetaMax =
                Mathf.Lerp(Mathf.PI / 2f, Mathf.PI / 6f, Mathf.Clamp01(DistributionBias.value)); // bias 越大，越集中在上方
            float theta = Random.Range(0f, thetaMax);
            float phi = Random.Range(0f, 2f * Mathf.PI);
            float sinTheta = Mathf.Sin(theta);
            Vector3 randomDir = new Vector3(
                sinTheta * Mathf.Cos(phi),
                Mathf.Cos(theta),
                sinTheta * Mathf.Sin(phi)
            );

            // 应用 z 符号约束，避免折返
            if (Mathf.Sign(randomDir.z) != signZ)
            {
                randomDir.z *= -1f;
            }

            // 将随机方向与反射方向混合，保留几何意义同时引入随机性
            Vector3 finalDir =
                Vector3.Slerp(randomDir.normalized, reflect.normalized, Mathf.Clamp01(BlendFactor.value));

            // 避免 action 切换时瞬间掉落：如果 upAxis 存在，保持一定的初始高度分量
            if (upAxis != null && finalDir.y < MinInitialY.value)
            {
                finalDir.y = MinInitialY.value;
                finalDir.Normalize();
            }

            return finalDir.normalized;
        }*/

        private void WriteContinuationAtSegmentEnd()
        {
            var self = this.agent;
            if (_stash == null)
            {
                _stash = ECSHelper.Instance.FlightContinuationStash;
            }

            ref var comp = ref _stash.Get(self);
            var endPos = _bezierHelper.CalculateCubicBezierPoint(1f, _bezierHelper.StartPosition,
                _bezierHelper.ControlPoint1, _bezierHelper.ControlPoint2, _currentTargetPos);
            var endTangent = _bezierHelper.CalculateCubicBezierTangent(1f, _bezierHelper.StartPosition,
                _bezierHelper.ControlPoint1, _bezierHelper.ControlPoint2, _currentTargetPos);
            if (endTangent == Vector3.zero)
                endTangent = (_currentTargetPos - _bezierHelper.StartPosition).normalized;
            var endRot = Quaternion.LookRotation(endTangent, _bezierHelper.UpAxis);

            comp.endPosition = endPos;
            comp.endForward = endTangent;
            comp.endUpAxis = _bezierHelper.UpAxis;
            comp.endRotation = endRot;
            comp.lastSpeed = FlightSpeed.value;
            comp.producedFrame = Time.frameCount;
            comp.producedTime = Time.time;
            comp.isValid = true;
        }

        /// <summary>
        /// 使用贝塞尔曲线移动到目标点
        /// </summary>
        private void MoveTowardsTarget()
        {
            _bezierHelper.UpdateProgress(FlightSpeed.value, Time.deltaTime);

            Vector3 currentPosition = _bezierHelper.GetCurrentPosition();

            var self = this.agent;
            var aspect = _transformAspect.Get(self);
            ref var selfPosComp = ref aspect.Translation;
            ref var selfRotComp = ref aspect.Rotation;
            var viewComp = ECSHelper.Instance.ViewStash.Get(self);

            selfPosComp.position = currentPosition;
            viewComp.View.GameObject.transform.position = currentPosition;

            Vector3 tangentDirection = _bezierHelper.GetCurrentTangent();

            if (tangentDirection != Vector3.zero)
            {
                var targetRotation = Quaternion.LookRotation(tangentDirection, _bezierHelper.UpAxis);
                selfRotComp.rotation = targetRotation;
            }
        }
    }
}
