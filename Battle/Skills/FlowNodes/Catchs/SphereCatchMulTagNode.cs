using System.Collections.Generic;
using System.Linq;
using FlowCanvas;
using FlowCanvas.Nodes;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("圆形捕捉(多Tag)")]
    [Category("QUnity/Skill/Catchs")]
    [Description("圆形范围捕捉(多Tag)")]
    [HasRefreshButton]
    [Color(FlowNodeColors.CatcherColor)]
    public class SphereCatchMulTagNode : FlowControlNode
    {
        [ExposeField] [RequiredField] [LayerMask] [SerializeField]
        public int _layerMask;

        [ExposeField] [RequiredField] [SerializeField]
        private List<string> _tags = new();


        [ExposeField] [SerializeField] [Name("位置偏移")]
        private Vector3 _offset = new Vector3();

        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("排除多个")]
        private bool _eliminatMany = false;

        [RequiredField] private ValueInput<string> _excludeTag;
        [RequiredField] private ValueInput<Vector3> _point;
        [RequiredField] private ValueInput<float> _radius;
        [RequiredField] private ValueInput<Entity> _eliminatEntity;
        [RequiredField] private ValueInput<AutomaticArray<Entity>> _eliminatEntities;

        private AutomaticArray<Entity> _catchEntities = new(5);

        protected override void RegisterPorts()
        {
            _excludeTag = AddValueInput<string>("排除Tag");
            _radius = AddValueInput<float>("半径");
            _point = AddValueInput<UnityEngine.Vector3>("位置");

            if (!_eliminatMany)
            {
                _eliminatEntity = AddValueInput<Entity>("Exclude Element");
            }
            else
            {
                _eliminatEntities = AddValueInput<AutomaticArray<Entity>>("Exclude Elements");
            }

            var trueOut = AddFlowOutput("Success Catched");
            var falseOut = AddFlowOutput("No Catch");
            AddValueOutput("Entities", () => _catchEntities);
            AddFlowInput("In", (f) =>
            {
                var size = Physics.OverlapSphereNonAlloc(_point.value + this._offset, _radius.value,
                    PhysicGlobal.CatchResults,
                    this._layerMask);

                _catchEntities.Clear();
                for (int i = 0; i < size; i++)
                {
                    var collider = PhysicGlobal.CatchResults[i];
                    if(!string.IsNullOrEmpty(this._excludeTag.value) && collider.CompareTag(this._excludeTag.value)) continue;
                    if (_tags.Count > 0 && !this._tags.Contains(collider.tag)) continue;
                    if (!collider.TryGetComponent<IElement>(out var element)) continue;
                    var entity = element.Entity;
                    if (CheckEntity(entity)) continue;
                    _catchEntities.Add(entity);
                }

                f.Call(_catchEntities.Count > 0 ? trueOut : falseOut);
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
