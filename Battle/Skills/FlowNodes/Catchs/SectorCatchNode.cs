using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using System.Linq;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("扇形捕捉")]
    [Category("QUnity/Skill/Catchs")]
    [Description("扇形范围捕捉")]
    [HasRefreshButton]
    [Color(FlowNodeColors.CatcherColor)]
    public class SectorCatchNode : FlowControlNode
    {
        [ExposeField] [SerializeField] [Name("位置偏移")]
        private Vector3 _offset = new();

        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("排除多个")]
        private bool _eliminatMany = false;

        [RequiredField] private ValueInput<LayerMask> _layerMask;
        [RequiredField] private ValueInput<string> _tag;
        [RequiredField] private ValueInput<string> _excludeTag;

        [RequiredField] private ValueInput<Vector3> _point;
        [RequiredField] private ValueInput<Vector3> _viewDir;
        [RequiredField] private ValueInput<float> _viewDistance;
        [RequiredField] private ValueInput<float> _viewAngle;
        [RequiredField] private ValueInput<Entity> _eliminatEntity;
        [RequiredField] private ValueInput<AutomaticArray<Entity>> _eliminatEntities;

        private AutomaticArray<Entity> _catchEntities = new(5);

        private int _count = 0;


        protected override void RegisterPorts()
        {
            _layerMask = AddValueInput<LayerMask>("LayerMask");
            _tag = AddValueInput<string>("Tag");
            _excludeTag = AddValueInput<string>("排除Tag");
            _point = AddValueInput<UnityEngine.Vector3>("位置");
            _viewDir = AddValueInput<Vector3>("方向");
            _viewDistance = AddValueInput<float>("半径");
            _viewAngle = AddValueInput<float>("角度");
            if (!_eliminatMany)
            {
                _eliminatEntity = AddValueInput<Entity>("排除Entity");
            }
            else
            {
                _eliminatEntities = AddValueInput<AutomaticArray<Entity>>("排除Entities");
            }

            var trueOut = AddFlowOutput("成功捕捉");
            var falseOut = AddFlowOutput("未捕捉到");
            AddValueOutput("Entities", () => _catchEntities);
            AddValueOutput<int>("Count", () => _count);

            AddFlowInput("In", (f) =>
            {
                var size = Physics.OverlapSphereNonAlloc(_point.value + this._offset, _viewDistance.value,
                    PhysicGlobal.CatchResults, this._layerMask.value);
                _catchEntities.Clear();
                Vector3 foward = _viewDir.value;
                for (int i = 0; i < size; i++)
                {
                    var collider = PhysicGlobal.CatchResults[i];
                    if (!string.IsNullOrEmpty(this._tag.value) && !collider.CompareTag(this._tag.value)) continue;
                    if (!string.IsNullOrEmpty(this._excludeTag.value) && collider.CompareTag(this._excludeTag.value)) continue;
                    Vector3 directionToTarget = (collider.transform.position - _point.value).normalized;
                    if (Vector3.Angle(foward, directionToTarget) < _viewAngle.value * 0.5f)
                    {
                        if (!collider.TryGetComponent<IElement>(out var element)) continue;
                        var entity = element.Entity;
                        if (CheckEntity(entity)) continue;
                        _catchEntities.Add(entity);
                    }
                }
                _count = _catchEntities.Count;
                f.Call(_count > 0 ? trueOut : falseOut);
            });
        }

        private bool CheckEntity(Entity entity)
        {
            if (!_eliminatMany)
            {
                return entity.Id == _eliminatEntity.value.Id;
            }
            else
            {
                var ees = _eliminatEntities.value;
                return ees != null && ees.Any(ee => entity.Id == ee.Id);
            }
        }
    }
}
