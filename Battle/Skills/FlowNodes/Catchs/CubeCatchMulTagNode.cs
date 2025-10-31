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
    [Name("矩形范围捕捉(多Tag)")]
    [Category("QUnity/Skill/Catchs")]
    [Description("矩形范围捕捉(多Tag)")]
    [HasRefreshButton]
    [Color(FlowNodeColors.CatcherColor)]
    public class CubeCatchMulTagNode : FlowControlNode
    {
        [ExposeField] [RequiredField] [LayerMask] [SerializeField]
        public int _layerMask;

        [ExposeField] [RequiredField] [SerializeField]
        private List<string> _tags = new();

        [ExposeField] [SerializeField] private Vector3 _offset = new Vector3();

        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("排除多个")]
        private bool _eliminatMany = false;

        private ValueInput<Vector3> _point;
        private ValueInput<Vector3> _halfExtents;
        private ValueInput<Vector3> _angle;
        private ValueInput<Entity> _eliminatEntity;
        private ValueInput<AutomaticArray<Entity>> _eliminatEntities;
        private AutomaticArray<Entity> _catchEntities = new(5);

        protected override void RegisterPorts()
        {
            _point = AddValueInput<UnityEngine.Vector3>("Position");
            _halfExtents = AddValueInput<UnityEngine.Vector3>("HalfExtents");
            _angle = AddValueInput<UnityEngine.Vector3>("Angle");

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
                //将offset 进行旋转
                var quat = Quaternion.Euler(_angle.value);
                var offset = quat * this._offset;

                _catchEntities.Clear();
                var size = Physics.OverlapBoxNonAlloc(_point.value + offset, _halfExtents.value,
                    PhysicGlobal.CatchResults, quat, this._layerMask);
                for (int i = 0; i < size; i++)
                {
                    var collider = PhysicGlobal.CatchResults[i];
                    if (!this._tags.Contains(collider.tag)) continue;
                    var element = collider.GetComponent<IElement>();
                    if (element == null) continue;
                    if (CheckEntity(element.Entity)) continue;
                    _catchEntities.Add(element.Entity);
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