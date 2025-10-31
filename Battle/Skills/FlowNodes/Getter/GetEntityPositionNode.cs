using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取位置")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取Entity Position")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetEntityPositionNode : FlowControlNode
    {
        [ExposeField] [RequiredField] [SerializeField] [Name("位置偏移")]
        private Vector3 _offsetPosition = new();

        [RequiredField] private ValueInput<Entity> _entity;

        private ValueInput<Vector3> _direction;
        [RequiredField] private ValueOutput<Vector3> _value;

        private FlowOutput _output;
        private Vector3 _resultValue = new();

        protected override void RegisterPorts()
        {
            _value = AddValueOutput("Value", () => _resultValue);
            _entity = AddValueInput<Entity>("Entity");
            _direction = AddValueInput<Vector3>("Orientation");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (this._entity.value.IsAlive())
                {
                    var posComp = this._entity.value.GetComponent<PositionComponent>();
                    var rotComp = this._entity.value.GetComponent<RotationComponent>();

                    var pos = posComp.position;
                    var rot = rotComp.rotation;

                    if (!this._offsetPosition.Equals(Vector3.zero))
                    {
                        if (this._direction.value.Equals(Vector3.zero))
                        {
                            this._resultValue = pos + rot * _offsetPosition;
                        }
                        else
                        {
                            Quaternion newRot = Quaternion.FromToRotation(Vector3.forward, this._direction.value);
                            this._resultValue = pos + newRot * _offsetPosition;
                        }
                    }
                    else
                    {
                        this._resultValue = pos;
                    }
                }
                f.Call(_output);
            });
        }
    }
}
