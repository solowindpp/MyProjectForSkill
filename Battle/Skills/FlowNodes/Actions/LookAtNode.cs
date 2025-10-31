using DG.Tweening;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("朝向目标")]
    [Category("QUnity/Skill/Actions")]
    [Description("朝向目标")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class LookAtNode : FlowControlNode
    {
        [ExposeField, DelayedField, SerializeField, GatherPortsCallback] [Name("是否是方向")]
        private bool _isDir = false;

        [ExposeField, SerializeField, Name("是否立即转向")]
        private bool _immdiate = false;

        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueInput<Entity> _targetEntity;
        private ValueInput<float> _duration;

        private ValueInput<Vector3> _dir;
        private Vector3 _result;
        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            if (!this._isDir)
            {
                _targetEntity = AddValueInput<Entity>("目标");
            }
            else
            {
                _dir = AddValueInput<Vector3>("方向");
            }

            if (!this._immdiate)
            {
                this._duration = AddValueInput<float>("Duration");
                this._duration.SetDefaultAndSerializedValue(0.03f);
            }

            AddValueOutput<Vector3>("朝向", () => this._result);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = _entity.value;
                Entity target = default;

                if (!this._isDir)
                {
                    target = _targetEntity.value;
                }

                if (entity.IsAlive() && target.IsAlive())
                {
                    Vector3 dir;
                    if (!this._isDir)
                    {
                        var posComp = ECSHelper.Instance.PositionStash.Get(target);
                        var eposComp = ECSHelper.Instance.PositionStash.Get(entity);
                        dir = posComp.position - eposComp.position;
                    }
                    else
                    {
                        dir = this._dir.value;
                    }

                    _result = dir.normalized;

                    if (_immdiate)
                    {
                        ref var rotComp = ref ECSHelper.Instance.RotationStash.Get(entity);
                        rotComp.rotation = Quaternion.LookRotation(_result);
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
                            }, Quaternion.LookRotation(_result).eulerAngles, this._duration.value)
                            .SetEase(Ease.Linear).onComplete = () => { f.Call(_output); };
                    }
                }
                else
                {
                    f.Call(_output);
                }
            });
        }
    }
}
