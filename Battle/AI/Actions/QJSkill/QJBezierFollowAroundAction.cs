using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.Battle.ECS.Components.QJSkill;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("七剑贝塞尔跟随环绕")]
    [Category("QUnity/QJ")]
    public class QJBezierFollowAroundAction : BaseActionTask
    {
        [Name("飞行速度")] public BBParameter<float> FlightSpeed = new BBParameter<float>(10f);
        [Name("高度幂次")] public BBParameter<float> HeightPow = new BBParameter<float>(1f);
        [Name("距离幂次")] public BBParameter<float> DistancePow = new BBParameter<float>(1f);
        [Name("最大计算点位数")] public BBParameter<int> MaxPoints = new BBParameter<int>(50);
        [Name("动态更新目标位置阈值")] public BBParameter<float> TargetPositionThreshold = new BBParameter<float>(2f);
        [Name("曲线完成阈值")] public BBParameter<float> CurveCompletionThreshold = new BBParameter<float>(0.1f);

        private AspectFactory<TransformAspect> _transformAspect;
        private BezierCurveHelper _bezierHelper; // 贝塞尔曲线帮助类
        private Quaternion _startRotation;
        private Entity _targetEntity;
        private Vector3 _offsetPosition;
        private Vector3 _offsetRotation;
        private bool _isFollowTarget;
        private float _startTime;
        private float _nowSpeed;

        protected override void OnExecute()
        {
            var self = this.agent;
            if (!ECSHelper.Instance.FollowAroundMoveStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            if (ECSHelper.Instance.FlightContinuationStash.Has(self))
            {
                ECSHelper.Instance.FlightContinuationStash.Remove(self);
            }
            ECSHelper.Instance.QJGobackTagStash.AddOrGet(self);

            ref var followAroundComp = ref ECSHelper.Instance.FollowAroundMoveStash.Get(self);
            _targetEntity = followAroundComp.Target;
            _offsetPosition = followAroundComp.OffsetPosition ?? Vector3.zero;
            _offsetRotation = followAroundComp.OffsetRotation;
            _isFollowTarget = followAroundComp.IsFollowTarget;
            _startTime = followAroundComp.StartTime;
            _nowSpeed = followAroundComp.Speed;

            if (!_targetEntity.IsAlive())
            {
                this.EndAction(false);
                return;
            }

            InitializeFlightParameters();
            CalculateInitialBezierCurve();
        }

        protected override void OnUpdate()
        {
            if (_isFollowTarget && !_targetEntity.IsAlive())
            {
                this.EndAction(false);
                return;
            }

            UpdateFlightProgress();
            UpdateDynamicTarget();

            Vector3 currentPosition = CalculateCurrentPosition();

            if (CheckFlightCompletion())
                return;

            UpdateTransform(currentPosition);
            UpdateRotation();
        }

        protected override void OnStop()
        {
            var self = this.agent;
            ECSHelper.Instance.QJGobackTagStash.Remove(self);
        }

        /// <summary>
        /// 初始化飞行参数
        /// </summary>
        private void InitializeFlightParameters()
        {
            _transformAspect = World.Default.GetAspectFactory<TransformAspect>();

            _bezierHelper = new BezierCurveHelper();
            _bezierHelper.UpAxis = Vector3.up;
            _bezierHelper.HeightPow = HeightPow.value;
            _bezierHelper.DistancePow = DistancePow.value;
            _bezierHelper.MaxPoints = MaxPoints.value;

            var aspect = _transformAspect.Get(this.agent);
            _bezierHelper.StartPosition = aspect.Translation.position;
            _startRotation = aspect.Rotation.rotation;
            _bezierHelper.ResetProgress();
        }

        /// <summary>
        /// 计算初始贝塞尔曲线
        /// </summary>
        private void CalculateInitialBezierCurve()
        {
            if (_isFollowTarget)
            {
                var targetPosComp = ECSHelper.Instance.PositionStash.Get(_targetEntity);
                _bezierHelper.TargetPosition = targetPosComp.position + _offsetPosition;
            }
            else
            {
                var bornTransformComp = ECSHelper.Instance.BornTransformStash.Get(this.agent);
                _bezierHelper.TargetPosition = bornTransformComp.position + _offsetPosition;
            }

            _bezierHelper.CalculateControlPoints(_bezierHelper.StartPosition, _bezierHelper.TargetPosition, _startRotation, Quaternion.Euler(_offsetRotation));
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
            var currentTargetPosition = Vector3.zero;
            var timeOffset = Time.time - _startTime;
            var tmpAngle = timeOffset * _nowSpeed;
            tmpAngle %= 360;
            Quaternion rotation = Quaternion.Euler(0, tmpAngle, 0);
            if (_isFollowTarget)
            {
                var targetPosComp = ECSHelper.Instance.PositionStash.Get(_targetEntity);
                currentTargetPosition = targetPosComp.position + _offsetPosition;
            }
            else
            {
                var bornTransformComp = ECSHelper.Instance.BornTransformStash.Get(this.agent);
                currentTargetPosition = bornTransformComp.position + rotation * _offsetPosition;
            }

            if (Vector3.Distance(currentTargetPosition, _bezierHelper.TargetPosition) > TargetPositionThreshold.value)
            {
                _bezierHelper.TargetPosition = currentTargetPosition;
                _bezierHelper.CalculateControlPoints(_bezierHelper.StartPosition, _bezierHelper.TargetPosition, _startRotation, Quaternion.Euler(_offsetRotation));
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
        private bool CheckFlightCompletion()
        {
            if (_bezierHelper.IsCompleted(CurveCompletionThreshold.value))
            {
                var aspect = _transformAspect.Get(this.agent);
                ref var selfRotComp = ref aspect.Rotation;
                selfRotComp.rotation = Quaternion.Euler(_offsetRotation);

                if (ECSHelper.Instance.FlightContinuationStash.Has(this.agent))
                {
                    ECSHelper.Instance.FlightContinuationStash.Remove(this.agent);
                }

                this.EndAction(true);
                return true;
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
                var viewComp = ECSHelper.Instance.ViewStash.Get(this.agent);
                var targetRotation = Quaternion.LookRotation(tangentDirection, _bezierHelper.UpAxis);

                selfRotComp.rotation = targetRotation;
                viewComp.View.GameObject.transform.rotation = targetRotation;
            }
        }


    }
}
