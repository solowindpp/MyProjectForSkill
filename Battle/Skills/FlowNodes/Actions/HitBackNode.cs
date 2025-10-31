using FlowCanvas;
using FlowCanvas.Nodes;
using Mirror;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    public enum BehitMode
    {
        Range,
        PlayerForward
    }

    [Name("击退")]
    [Category("QUnity/Skill/Actions")]
    [Description("击退")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class HitBackNode : FlowControlNode
    {
        [ExposeField] [RequiredField] [SerializeField] [Name("叠加类型")]
        private BehitType _addType = BehitType.OnlyOne;

        [ExposeField] [RequiredField] [SerializeField] [Name("击退类型")]
        private BehitMode _behitMode = BehitMode.PlayerForward;

        [RequiredField] private ValueInput<Entity> _selfEntity;
        [RequiredField] private ValueInput<Entity> _targetEntity;
        [RequiredField] private ValueInput<float> _distance;
        [RequiredField] private ValueInput<AnimationCurve> _speedCurve;
        [RequiredField] private ValueInput<float> _duration;
        [RequiredField] private ValueInput<Vector3> _dir;
        private ValueInput<float> _knockbackTime;

        private FlowOutput _onHitBackEnd;
        private FlowOutput _output;
        private Flow _flow;
        private Entity _beHitEntity;

        protected override void RegisterPorts()
        {
            _selfEntity = AddValueInput<Entity>("自身");
            _targetEntity = AddValueInput<Entity>("目标");
            _distance = AddValueInput<float>("距离");
            _speedCurve = AddValueInput<AnimationCurve>("速度曲线");
            _duration = AddValueInput<float>("持续时间(控制多久删除组件)");
            _dir = AddValueInput<Vector3>("朝向");
            _knockbackTime = AddValueInput<float>("击退时间");
            _onHitBackEnd = AddFlowOutput("击退结束");
            AddValueOutput("被击中单位", () => _beHitEntity);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = _targetEntity.value;
                this._flow = f;
                if (entity.IsAlive() && !ECSHelper.Instance.CannotControlTagStash.Has(entity))
                {
                    var selfViewComp = ECSHelper.Instance.ViewStash.Get(this._selfEntity.value);
                    var targetViewComp = ECSHelper.Instance.ViewStash.Get(entity);
                    Quaternion rot;
                    if (this._behitMode == BehitMode.PlayerForward)
                    {
                        var rotComp = ECSHelper.Instance.RotationStash.Get(this._selfEntity.value);
                        rot = Quaternion.LookRotation(rotComp.rotation * Vector3.back, Vector3.up);
                    }
                    else
                    {
                        var selfPos = ECSHelper.Instance.PositionStash.Get(this._selfEntity.value).position;
                        var targetPos = ECSHelper.Instance.PositionStash.Get(entity).position;
                        var dir = (selfPos - targetPos).normalized;
                        rot = Quaternion.LookRotation(dir, Vector3.up);
                    }

                    Vector3 finalDirection = rot * this._dir.value.normalized;

                    if (selfViewComp.View is Player player)
                    {
                        if (targetViewComp.View is INetworkElement networkElement)
                        {
                            player.HitBackRequest(
                                networkElement.UniqueId,
                                this._distance.value,
                                this._speedCurve?.value ?? AnimationCurve.Linear(0, 0, 1, 1),
                                this._duration.value,
                                finalDirection,
                                this._addType,
                                this._knockbackTime.value
                            );
                        }
                    }
                    else
                    {
                        AddComp(entity, finalDirection);
                    }
                }

                f.Call(_output);
            });
        }

        private void AddComp(Entity entity, Vector3 finalDirection)
        {
            if (!ECSHelper.Instance.NetworkIdentityStash.Has(entity))
            {
                QUnity.Logger.LogError("AddComp: Target view component is null or has invalid NetworkIdentity");
            }

            var networkIdentityComp = ECSHelper.Instance.NetworkIdentityStash.Get(entity);

            var serverPlayer = GetLocalPlayer();
            if (serverPlayer != null)
            {
                serverPlayer.MonsterHitBackRPC(
                    networkIdentityComp.networkIdentity.connectionToClient,
                    this._distance.value,
                    this._speedCurve?.value ?? AnimationCurve.Linear(0, 0, 1, 1),
                    this._duration.value,
                    finalDirection,
                    this._addType,
                    this._knockbackTime.value
                );

                if (ECSHelper.Instance.BeHitBackStash.Has(entity))
                {
                    ref var comp = ref ECSHelper.Instance.BeHitBackStash.Get(entity);
                    comp.OnHitBackEnd = OnHitBackEnd;
                }
            }
            else
            {
                QUnity.Logger.LogError("AddComp: 无法获取服务器玩家实例，无法处理怪物发起的击退逻辑");
            }
        }

        private void OnHitBackEnd(Entity entity)
        {
            _beHitEntity = entity;
            this._flow.Call(this._onHitBackEnd);
        }

        public static Player GetLocalPlayer()
        {
            var localPlayerEntity = BattleGlobal.Instance.MyPlayer;
            if (!localPlayerEntity.IsAlive()) return null;

            if (ECSHelper.Instance.ViewStash.Has(localPlayerEntity))
            {
                var viewComp = ECSHelper.Instance.ViewStash.Get(localPlayerEntity);
                if (viewComp.View is Player player)
                {
                    return player;
                }
            }

            return null;
        }
    }
}
