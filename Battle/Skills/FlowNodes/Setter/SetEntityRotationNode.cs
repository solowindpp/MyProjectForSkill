using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("设置 Entity Rotation值")]
    [Category("QUnity/Skill/Setter")]
    [Description("设置 Entity Rotation")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SetElementRotationNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueInput<Vector3> _angle;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Target");
            _angle = AddValueInput<Vector3>("Angle");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (this._entity.value.Id != 0)
                {
                    ref var rotComp = ref this._entity.value.GetComponent<RotationComponent>();
                    rotComp.rotation = Quaternion.Euler(this._angle.value);
                }

                f.Call(_output);
            });
        }
    }
}