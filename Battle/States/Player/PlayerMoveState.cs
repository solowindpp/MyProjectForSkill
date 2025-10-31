using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace NXII.Battle.States
{
    /// <summary>
    ///  Walk & Run状态
    /// </summary>
    public class PlayerMoveState : PlayerBaseState
    {
        public override int StateType => EStates.Move;
        private float _rotationVelocity = 0;
        private float _turnSmoothTime = 0.15f;
        private Stash<InputComponent> _inputStash;
        private Stash<NumericComponent> _numericStash;
        private Stash<CameraComponent> _cameraStash;
        private Stash<AnimatorComponent> _animatorStash;
        private AspectFactory<TransformAspect> _transform;

        private int _state = -1;
        private const float TurnSmoothTime = 0.15f;

        public override void Enter(IFsmElement element)
        {
            base.Enter(element);
            var world = World.Default;
            this._inputStash = world.GetStash<InputComponent>();
            this._numericStash = world.GetStash<NumericComponent>();
            this._transform = world.GetAspectFactory<TransformAspect>();
            this._cameraStash = world.GetStash<CameraComponent>();
            this._animatorStash = world.GetStash<AnimatorComponent>();
        }

        public override void Update(IFsmElement element)
        {
            base.Update(element);
            this.ChangeAnimation(element);
        }

        private void ChangeAnimation(IFsmElement element)
        {
            var entity = element.Entity;
            if (!this._inputStash.Has(entity) || !this._animatorStash.Has(entity)) return;

            var axisComp = _inputStash.Get(entity);
            var axis = axisComp.Controller.Axis;
            if (axis == Vector2.zero)
            {
                element.Hsm.ChangeState(EStates.IDLE);
                return;
            }

            if (axis.magnitude >= 0.3f && this._state != 1)
            {
                this._state = 1;
                var animatorComp = this._animatorStash.Get(entity);
                var lastState = element.Hsm.LastState();
                if (lastState != null && lastState.StateType == EStates.IDLE)
                {
                    animatorComp.controller.PlayAnimation("Run_A");
                }
                else
                {
                    animatorComp.controller.PlayAnimation("Run_A");
                }
            }
            else if (axis.magnitude < 0.3f && this._state != 0)
            {
                this._state = 0;
                var animatorComp = this._animatorStash.Get(entity);
                var lastState = element.Hsm.LastState();
                if (lastState != null && lastState.StateType == EStates.IDLE)
                {
                    animatorComp.controller.PlayAnimation("Walk_A");
                }
                else
                {
                    animatorComp.controller.PlayAnimation("Walk_A");
                }
            }

            float targetSpeed = axis == Vector2.zero
                ? 0.0f
                : entity.GetAttributeAsFloat(AttributesType.MoveF);
            // if (Math.Abs(nowSpeed - targetSpeed) > float.Epsilon)
            // {
            //     numericComp.Set(AttributesType.CurrentMoveSpeedBase, targetSpeed);
            //     numericComp.Update(AttributesType.CurrentMoveSpeed);
            // }
            if (targetSpeed == 0) return;
            var dir = GetDir(axis, entity);
            //move
            var speed = entity.GetFloatProperty(AttributesType.MoveF);
            ref var moveComp = ref entity.AddOrGet<MoveRequest>();
            moveComp.moveOffset = dir * (speed * Time.deltaTime);
        }

        private Vector3 GetDir(Vector2 axis, Entity entity)
        {
            var transform = this._transform.Get(entity);
            Vector3 forward = transform.Rotation.rotation * Vector3.forward;
            Vector3 angle = transform.Rotation.rotation.eulerAngles;
            if (axis == Vector2.zero)
            {
                // 如果摇杆没有输入，直接返回当前方向
                return forward;
            }

            var cameraComp = this._cameraStash.Get(entity);
            var dir = cameraComp.cc.GetViewDirection(axis);
            var angleSpeed = entity.GetFloatProperty(AttributesType.AngularVelocityF);
            var targetAngleY = Vector3.SignedAngle(Vector3.forward, dir, Vector3.up);
            var rotTime = Vector3.Angle(forward, dir) / angleSpeed;
            float rotationVelocity = 0;
            float angleY = Mathf.SmoothDampAngle(angle.y, targetAngleY, ref rotationVelocity,
                rotTime * TurnSmoothTime);
            var newQ = Quaternion.Euler(angle.x, angleY, angle.z);
            ref var rot = ref transform.Rotation;
            rot.rotation = newQ;
            return dir;
        }

        public override void Exit(IFsmElement element)
        {
            this._state = -1;
            base.Exit(element);
        }
    }
}
