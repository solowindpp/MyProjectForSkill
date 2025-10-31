using DG.Tweening;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;
using UnityEngine.AI;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("瞬移到目标点")]
    [Category("QUnity/Skill/Actions")]
    [Description("瞬移到指定目标点，使用NavMesh验证落点")]
    [Color(FlowNodeColors.ActionColor)]
    [HasRefreshButton]
    public class TeleportToTargetNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueInput<Vector3> _targetPosition;
        private ValueInput<Vector3> _offsetAngle;
        private ValueInput<Entity> _lookTarget;

        [ExposeField, DelayedField, SerializeField, GatherPortsCallback, Name("是否需要朝向目标点")] private bool _needLookAtTarget;
        [ExposeField, DelayedField, SerializeField, Name("是否瞬间转身")] private bool _immediately;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("自身");
            _targetPosition = AddValueInput<Vector3>("目标点");
            if (_needLookAtTarget)
            {
                _offsetAngle = AddValueInput<Vector3>("方向偏移角度");
                _lookTarget = AddValueInput<Entity>("目标对象");
            }

            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = _entity.value;
                var targetPosition = _targetPosition.value;

                if (entity.Id == 0)
                {
                    f.Call(_output);
                    return;
                }

                TeleportToPosition(entity, targetPosition);

                if (_needLookAtTarget)
                {
                    var offsetAngle = _offsetAngle.value;
                    var lookTarget = _lookTarget.value;
                    LookAt(entity, lookTarget, offsetAngle, f);
                }
                else f.Call(_output);
            });
        }

        private void TeleportToPosition(Entity entity, Vector3 targetPosition)
        {
            if (ECSHelper.Instance.DieTagStash.Has(entity))
            {
                return;
            }

            var posComp = ECSHelper.Instance.PositionStash.Get(entity);
            var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
            var bodyRadiusComp = ECSHelper.Instance.BodyRadiusStash.Get(entity);
            var halfHeight = ECSHelper.Instance.BodyRadiusStash.Get(entity).Height / 2;

            Vector3 finalPosition;
            if (NavMesh.SamplePosition(targetPosition, out var navHit, bodyRadiusComp.Radius * 2f, NavMesh.AllAreas))
            {
                finalPosition = navHit.position;
            }
            else
            {
                finalPosition = posComp.position;
            }

            DoAreaTriggerEnter(posComp.position + Vector3.up * halfHeight, finalPosition + Vector3.up * halfHeight);
            Debug.DrawRay(finalPosition, Vector3.up, Color.red, 1f);

            var ccComp = ECSHelper.Instance.CharacterControllerStash.Get(_entity.value);
            ccComp.cc.excludeLayers = ~(1 << 10);
            var motion = finalPosition - posComp.position;
            (viewComp.View as IElementMover)?.Move(motion);
            ccComp.cc.excludeLayers = 0;
        }

        private void DoAreaTriggerEnter(Vector3 startHalfHeightPos, Vector3 endHalfHeightPos)
        {
            var count = Physics.RaycastNonAlloc(startHalfHeightPos, endHalfHeightPos, PhysicGlobal.CatchHits, 1 << 15);
            for (var i = 0; i < count; i++)
            {
                var hit = PhysicGlobal.CatchHits[i];
                var areaTrigger = hit.collider.gameObject.GetComponent<AreaTrigger>();
                if (areaTrigger != null)
                {
                    areaTrigger.DoTriggerEnter();
                }
            }
        }

        private void LookAt(Entity entity, Entity targetEntity, Vector3 offsetAngle, Flow f)
        {
            if (!entity.IsAlive() || !targetEntity.IsAlive())
            {
                QUnity.Logger.LogError("LookAtNode: 角色不存在");
                f.Call(_output);
                return;
            }

            var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
            var targetPosComp = ECSHelper.Instance.PositionStash.Get(targetEntity);
            var selfPos = viewComp.View.Transform.position;
            var targetPos = targetPosComp.position;
            ref var rotComp = ref ECSHelper.Instance.RotationStash.Get(entity);
            var dir = (targetPos - selfPos).normalized;
            dir.y = 0;
            var finalRotation = Quaternion.LookRotation(dir) * Quaternion.Euler(offsetAngle);
            if (_immediately)
            {
                rotComp.rotation = finalRotation;
                f.Call(_output);
            }
            else
            {
                DOTween.To(() =>
                    {
                        var comp = ECSHelper.Instance.RotationStash.Get(entity);
                        return comp.rotation;
                    }, (v) =>
                    {
                        ref var comp = ref ECSHelper.Instance.RotationStash.Get(entity);
                        comp.rotation = v;
                    }, finalRotation.eulerAngles, 0.03f).SetEase(Ease.Linear).onComplete = () => { f.Call(_output); };
            }
        }
    }
}
