using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("设置 Entity 缩放")]
    [Category("QUnity/Skill/Setter")]
    [Description("设置 Entity 缩放")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SetEntityScaleNode : FlowControlNode
    {
        [SerializeField] public bool _relative = false;
        [RequiredField] private ValueInput<Entity> _element;
        [ReferenceField] private ValueInput<Vector3> _scale;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _element = AddValueInput<Entity>("Target");
            _scale = AddValueInput<Vector3>("Scale");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (this._element.value.IsAlive())
                {
                    ref var scaleComp = ref this._element.value.GetComponent<ScaleComponent>();
                    scaleComp.scale = _relative
                        ? scaleComp.scale + this._scale.value
                        : this._scale.value;
                }

                f.Call(_output);
            });
        }
    }
}
