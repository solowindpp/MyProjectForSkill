using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Animations
{
    [Name("追踪移动")]
    [Category("QUnity/Skill/Animator")]
    [Description("追踪移动")]
    [FlowNode.HasRefreshButton]
    [Color("FF8A48")]
    public class FollowMoveNode : FlowControlNode
    {
        [SerializeField, ExposeField]
        [Name("到达目标距离自动销毁")]
        private bool _autoDestroy = true;

        private ValueInput<Entity> _entity;
        private ValueInput<Entity> _targetEntity;
        private ValueInput<float> _moveSpeed;
        private ValueInput<float> _judgeDistance;
        private ValueInput<AnimationCurve> _curvePos;
        private ValueInput<AnimationCurve> _curveSpeed;
        private ValueInput<float> _curvePosPower;


        private Entity _resultEntity;

        private FlowOutput _outArrive;
        private FlowOutput _outMove;
        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _targetEntity = AddValueInput<Entity>("目标Entity");
            _moveSpeed = AddValueInput<float>("最大速度");
            _judgeDistance = AddValueInput<float>("到达目标距离");
            _curvePos = AddValueInput<AnimationCurve>("位置偏移曲线");
            _curvePosPower = AddValueInput<float>("位置偏移曲线倍率");
            _curvePosPower.SetDefaultAndSerializedValue(1);
            _curveSpeed = AddValueInput<AnimationCurve>("移动-速度曲线");

            AddValueOutput<Entity>("Entity", () => this._resultEntity);

            _output = AddFlowOutput("Out");
            _outArrive = AddFlowOutput("到达目标距离");
            _outMove = AddFlowOutput("移动中");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    if (!ECSHelper.Instance.FollowMoveStash.Has(entity))
                    {
                        var curvePos = this._curvePos.value ?? AnimationCurve.Linear(0, 0, 0, 0);
                        var curveSpeed = this._curveSpeed.value ?? AnimationCurve.Linear(0, 1, 1, 1);

                        ref var followMoveComp = ref ECSHelper.Instance.FollowMoveStash.Add(entity);
                        followMoveComp.StartPosition = ECSHelper.Instance.PositionStash.Get(entity).position;
                        followMoveComp.Target = this._targetEntity.value;
                        followMoveComp.Speed = this._moveSpeed.value;
                        followMoveComp.BaseData.CurveOffsetPosition = curvePos;
                        followMoveComp.BaseData.OffsetPositionPower = this._curvePosPower.value;
                        followMoveComp.BaseData.CurveSpeed = curveSpeed;
                        followMoveComp.JudgeDistance = this._judgeDistance.value;
                        followMoveComp.OnArrive = () =>
                        {
                            f.Call(_outArrive);
                            return _autoDestroy;
                        };
                        followMoveComp.OnMove = (entity) =>
                        {
                            this._resultEntity = entity;
                            f.Call(_outMove);
                        };
                    }
                }

                f.Call(_output);
            });

            AddFlowInput("Break", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.FollowMoveStash.Has(entity))
                    {
                        ECSHelper.Instance.FollowMoveStash.Remove(entity);
                    }
                }
            });
        }
    }
}
