using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components.QJSkill;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("七剑飞")]
    [Category("QUnity/QJ")]
    public class QJFlyAction : BaseActionTask
    {
        [Name("飞行速度")] public BBParameter<float> FlightSpeed = 1f;
        [Name("高度幂次")] public BBParameter<float> HeightPow = 0.5f;
        [Name("距离幂次")] public BBParameter<float> DistancePow = 0.5f;
        [Name("最大计算点位数")] public BBParameter<int> MaxPoints = 10;
        [Name("动态更新目标位置阈值")] public BBParameter<float> TargetPositionThreshold = 0.1f;
        [Name("曲线完成阈值")] public BBParameter<float> CurveCompletionThreshold = 1.2f;

        private AspectFactory<TransformAspect> _transformAspect;
        private BezierCurveHelper _bezierHelper;
        private Quaternion _startRotation;
        private bool _hasPassedTarget;
        private Vector3 _lastPosition;
        private Stash<FlightContinuationComponent> _stash;

        protected override void OnExecute()
        {
            if (!ValidateTarget())
                return;

            InitializeFlightParameters();
            CalculateInitialBezierCurve();
        }

        protected override void OnUpdate()
        {
            if (!ValidateTarget())
                return;

            UpdateFlightProgress();
            UpdateDynamicTarget();

            Vector3 currentPosition = CalculateCurrentPosition();

            if (CheckFlightCompletion(currentPosition))
                return;

            UpdateTransform(currentPosition);
            UpdateRotation();

            _lastPosition = currentPosition;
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

        private float GetTargetHeight()
        {
            var self = this.agent;
            if (!ECSHelper.Instance.TargetStash.Has(self)) return 0f;
            var targetComp = ECSHelper.Instance.TargetStash.Get(self);
            return ECSHelper.Instance.BodyRadiusStash.Has(targetComp.Target) ? ECSHelper.Instance.BodyRadiusStash.Get(targetComp.Target).Height : 0f;
        }

        /// <summary>
        /// 初始化飞行参数
        /// </summary>
        private bool TryReadFlightContinuation(out Vector3 startPos, out Quaternion startRot, out Vector3 upAxis)
        {
            var self = this.agent;
            if (ECSHelper.Instance.FlightContinuationStash.Has(self))
            {
                ref var comp = ref ECSHelper.Instance.FlightContinuationStash.Get(self);
                if (comp.IsValidForCurrentFrame())
                {
                    startPos = comp.endPosition;
                    startRot = comp.endRotation;
                    upAxis = comp.endUpAxis;
                    comp.MarkAsConsumed();
                    return true;
                }
            }
            else
            {
                ECSHelper.Instance.FlightContinuationStash.Add(self);
            }

            var aspect = _transformAspect.Get(this.agent);
            startPos = aspect.Translation.position;
            startRot = aspect.Rotation.rotation;
            upAxis = Vector3.up;
            return false;
        }

        private void InitializeFlightParameters()
        {
            _transformAspect = World.Default.GetAspectFactory<TransformAspect>();

            _bezierHelper = new BezierCurveHelper();
            _bezierHelper.UpAxis = new Vector3(Random.Range(-1f, 1f), Random.Range(0f, 1f), Random.Range(-1f, 1f));
            _bezierHelper.HeightPow = HeightPow.value;
            _bezierHelper.DistancePow = DistancePow.value;
            _bezierHelper.MaxPoints = MaxPoints.value;

            if (TryReadFlightContinuation(out var startPos, out var startRot, out var upAxis))
            {
                _bezierHelper.StartPosition = startPos;
                _startRotation = startRot;
                _bezierHelper.UpAxis = upAxis;
            }
            else
            {
                var aspect = _transformAspect.Get(this.agent);
                _bezierHelper.StartPosition = aspect.Translation.position;
                _startRotation = aspect.Rotation.rotation;
                _bezierHelper.UpAxis = Vector3.up;
            }

            _lastPosition = _bezierHelper.StartPosition;
            _bezierHelper.ResetProgress();
            _hasPassedTarget = false;
            _stash = ECSHelper.Instance.FlightContinuationStash;
        }

        /// <summary>
        /// 计算初始贝塞尔曲线
        /// </summary>
        private void CalculateInitialBezierCurve()
        {
            var targetComp = ECSHelper.Instance.TargetStash.Get(this.agent);
            var targetPosComp = ECSHelper.Instance.PositionStash.Get(targetComp.Target);
            _bezierHelper.TargetPosition = targetPosComp.position + Vector3.up * GetTargetHeight() * 0.7f;

            _bezierHelper.CalculateControlPoints(_bezierHelper.StartPosition, _bezierHelper.TargetPosition, _startRotation, Quaternion.identity);
        }

        /// <summary>
        /// 更新飞行进度
        /// </summary>
        private void UpdateFlightProgress()
        {
            _bezierHelper.UpdateProgress(FlightSpeed.value, Time.deltaTime);
        }

        /// <summary>
        /// 动态更新目标位置
        /// </summary>
        private void UpdateDynamicTarget()
        {
            var targetComp = ECSHelper.Instance.TargetStash.Get(this.agent);
            var targetPosComp = ECSHelper.Instance.PositionStash.Get(targetComp.Target);
            var currentTargetPosition = targetPosComp.position;

            if (Vector3.Distance(currentTargetPosition, _bezierHelper.TargetPosition) > TargetPositionThreshold.value)
            {
                _bezierHelper.TargetPosition = targetPosComp.position + Vector3.up * GetTargetHeight() * 0.7f;
                _bezierHelper.CalculateControlPoints(_bezierHelper.StartPosition, _bezierHelper.TargetPosition, _startRotation, Quaternion.identity);
            }
        }

        /// <summary>
        /// 计算当前位置
        /// </summary>
        private Vector3 CalculateCurrentPosition()
        {
            return _bezierHelper.GetCurrentPosition();
        }

        /// <summary>
        /// 检查飞行是否完成
        /// </summary>
        private bool CheckFlightCompletion(Vector3 currentPosition)
        {
            if (!_hasPassedTarget && _bezierHelper.IsCompleted(CurveCompletionThreshold.value))
            {
                Vector3 toTarget = _bezierHelper.TargetPosition - _lastPosition;
                Vector3 currentToTarget = _bezierHelper.TargetPosition - currentPosition;

                if (Vector3.Dot(toTarget.normalized, currentToTarget.normalized) < 0f)
                {
                    _hasPassedTarget = true;
                    WriteContinuationAtActionEnd();
                    this.EndAction(true);
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 更新变换位置
        /// </summary>
        private void UpdateTransform(Vector3 currentPosition)
        {
            var aspect = _transformAspect.Get(this.agent);
            ref var selfPosComp = ref aspect.Translation;
            var viewComp = ECSHelper.Instance.ViewStash.Get(this.agent);

            selfPosComp.position = currentPosition;
            viewComp.View.GameObject.transform.position = currentPosition;
        }

        /// <summary>
        /// 更新旋转朝向（使用贝塞尔曲线切线方向）
        /// </summary>
        private void UpdateRotation()
        {
            Vector3 tangentDirection = _bezierHelper.GetCurrentTangent();

            if (tangentDirection != Vector3.zero)
            {
                var aspect = _transformAspect.Get(this.agent);
                ref var selfRotComp = ref aspect.Rotation;
                var targetRotation = Quaternion.LookRotation(tangentDirection, _bezierHelper.UpAxis);
                selfRotComp.rotation = targetRotation;
            }
        }

        private void WriteContinuationAtActionEnd()
        {
            var endPos = _bezierHelper.CalculateCubicBezierPoint(1f, _bezierHelper.StartPosition, _bezierHelper.ControlPoint1, _bezierHelper.ControlPoint2, _bezierHelper.TargetPosition);
            var endTangent = _bezierHelper.CalculateCubicBezierTangent(1f, _bezierHelper.StartPosition, _bezierHelper.ControlPoint1, _bezierHelper.ControlPoint2, _bezierHelper.TargetPosition);
            if (endTangent == Vector3.zero)
                endTangent = (_bezierHelper.TargetPosition - _bezierHelper.StartPosition).normalized;
            var endRot = Quaternion.LookRotation(endTangent, _bezierHelper.UpAxis);

            ref var comp = ref _stash.Get(this.agent);
            comp.endPosition = endPos;
            comp.endForward = endTangent;
            comp.endUpAxis = _bezierHelper.UpAxis;
            comp.endRotation = endRot;
            comp.lastSpeed = FlightSpeed.value;
            comp.producedFrame = Time.frameCount;
            comp.producedTime = Time.time;
            comp.isValid = true;
        }
    }
}
