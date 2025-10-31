using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取出生时Transform")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取出生时Transform")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetBornTransformNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;

        private Vector3 _position;
        private Vector3 _angle;
        private Vector3 _scale;

        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            this._entity = AddValueInput<Entity>("Entity");
            AddValueOutput("Position", () => _position);
            AddValueOutput("Angle", () => _angle);
            AddValueOutput("Scale", () => _scale);
            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                this._position = Vector3.zero;
                this._angle = Vector3.zero;
                this._scale = Vector3.one;

                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.BornTransformStash.Has(entity))
                    {
                        var comp = ECSHelper.Instance.BornTransformStash.Get(entity);
                        this._position = comp.position;
                        this._angle = comp.angle;
                        this._scale = comp.scale;
                    }
                }
                f.Call(_out);
            });
        }
    }
}
