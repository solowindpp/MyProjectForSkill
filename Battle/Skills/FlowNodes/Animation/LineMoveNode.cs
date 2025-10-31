using UnityEngine;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Animations
{
    [Name("直线运动")]
    [Category("QUnity/Skill/Animator")]
    [Description("直线运动")]
    [Color(FlowNodeColors.AnimationColor)]
    public class LineMoveNode : FlowControlNode
    {
        [SerializeField, ExposeField]
        [Name("到达最远距离自动销毁")]
        private bool _autoDestroy = true;

        [SerializeField, ExposeField]
        [Name("自动控制朝向")]
        private bool _controlRotation = true;

        private ValueInput<Entity> _entity;
        private ValueInput<Vector3> _direction;
        private ValueInput<float> _maxDistance;
        private ValueInput<float> _moveSpeed;
        private ValueInput<AnimationCurve> _curvePos;
        private ValueInput<AnimationCurve> _curveSpeed;
        private ValueInput<float> _curvePosPower;

        private FlowOutput _output;
        private FlowOutput _outArrive;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _direction = AddValueInput<Vector3>("方向向量");
            _maxDistance = AddValueInput<float>("最大距离");
            _moveSpeed = AddValueInput<float>("最大速度");
            _curvePos = AddValueInput<AnimationCurve>("位置偏移曲线");
            _curvePosPower = AddValueInput<float>("位置偏移曲线倍率");
            _curvePosPower.SetDefaultAndSerializedValue(1);
            _curveSpeed = AddValueInput<AnimationCurve>("移动-速度曲线");

            _output = AddFlowOutput("Out");
            _outArrive = AddFlowOutput("到达最远距离");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    this.AddLineMoveComponent(entity, f);
                }

                f.Call(_output);
            });

            AddFlowInput("改变方向", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    this.AddLineMoveComponent(entity, f);
                }
            });

            AddFlowInput("Break", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    ECSHelper.Instance.LineMoveStash.TryRemove(entity);
                }
            });
        }

        private void AddLineMoveComponent(Entity entity, Flow f)
        {
            if (!ECSHelper.Instance.LineMoveStash.Has(entity))
            {
                ECSHelper.Instance.LineMoveStash.Add(entity);
            }

            var curvePos = this._curvePos.value ?? AnimationCurve.Linear(0, 0, 0, 0);
            var curveSpeed = this._curveSpeed.value ?? AnimationCurve.Linear(0, 1, 1, 1);


            ref var lineMoveComp = ref ECSHelper.Instance.LineMoveStash.Get(entity);
            lineMoveComp.BaseData.NowTime = 0;
            lineMoveComp.StartPosition = ECSHelper.Instance.PositionStash.Get(entity).position;
            lineMoveComp.Direction = this._direction.value;
            lineMoveComp.Speed = this._moveSpeed.value;
            lineMoveComp.MaxDistance = this._maxDistance.value;
            lineMoveComp.BaseData.CurveOffsetPosition = curvePos;
            lineMoveComp.BaseData.OffsetPositionPower = this._curvePosPower.value;
            lineMoveComp.BaseData.CurveSpeed = curveSpeed;
            lineMoveComp.BaseData.AutoRotation = this._controlRotation;
            lineMoveComp.BaseData.Duration = this._maxDistance.value > 0 ? this._maxDistance.value : 1;
            lineMoveComp.ArriveMaxDistanceCallback = () =>
            {
                f.Call(_outArrive);
                return _autoDestroy;
            };
        }
    }
}
