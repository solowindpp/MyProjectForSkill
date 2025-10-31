using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using NXII.ECS.Enums;
using ParadoxNotion.Design;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("八方向旋转")]
    [Category("QUnity")]
    public class EightDirectionRotateAction : BaseActionTask
    {
        [Name("旋转设置")]
        public BBParameter<EightDirection> targetDirection = EightDirection.Forward;
        [Name("角度容差")]
        public BBParameter<float> angleTolerance = 5f;

        private Quaternion _targetRotation;
        private bool _isRotating;
        private Quaternion _initialRotation;
        private float _selfAngularVelocity;

        private ref RotationComponent RotComp => ref ECSHelper.Instance.RotationStash.Get(this.agent);

        protected override string info => $"八方向旋转至{targetDirection.value}";

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!ECSHelper.Instance.RotationStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            _initialRotation = RotComp.rotation;

            float relativeAngle = (float)targetDirection.value;
            _targetRotation = _initialRotation * Quaternion.Euler(0, relativeAngle, 0);
            _isRotating = true;
            _selfAngularVelocity = self.GetFloatProperty(AttributesType.AngularVelocityF);
        }

        protected override void OnUpdate()
        {
            if (!_isRotating)
            {
                this.EndAction();
                return;
            }

            var self = this.agent;

            if (!ECSHelper.Instance.RotationStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            ref var rotComp = ref ECSHelper.Instance.RotationStash.Get(self);

            // 计算当前角度差
            float angleDifference = Quaternion.Angle(rotComp.rotation, _targetRotation);

            // 检查是否已经接近目标角度
            if (angleDifference <= angleTolerance.value)
            {
                rotComp.rotation = _targetRotation;
                _isRotating = false;
                this.EndAction(true);
                return;
            }


            var selfAngularVelocity = self.GetFloatProperty(AttributesType.AngularVelocityF) * Time.deltaTime;
            var rotTime = selfAngularVelocity / Vector3.Angle(rotComp.rotation * Vector3.forward, _targetRotation * Vector3.forward);
            rotComp.rotation = Quaternion.RotateTowards(rotComp.rotation, _targetRotation, rotTime);
        }

        protected override void OnStop()
        {
            _isRotating = false;
        }

        /// <summary>
        /// 设置旋转到指定的八方向（相对于当前朝向）
        /// </summary>
        /// <param name="direction">目标方向</param>
        public void SetTargetDirection(EightDirection direction)
        {
            targetDirection.value = direction;
        }
    }
}
