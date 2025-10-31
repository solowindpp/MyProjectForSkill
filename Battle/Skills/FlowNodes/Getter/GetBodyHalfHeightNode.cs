using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取Entity半高")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取Entity半高")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetBodyHalfHeightNode : FlowControlNode
    {
        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("是否为Vector3")]
        private bool _isVector3 = true;

        [SerializeField] [Name("偏移值")] public Vector3 _offsetValue = new Vector3();
        [RequiredField] private ValueInput<Entity> _entity;

        private FlowOutput _out;
        private FlowOutput _falseOut;

        private Vector3 _resultValue;
        private float _resultFloatValue;
        private float _radius;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            if (this._isVector3)
            {
                AddValueOutput("Half Height", () => _resultValue);
            }
            else
            {
                AddValueOutput("Half Height", () => _resultFloatValue);
            }
            AddValueOutput("Radius", () => _radius);
            _out = AddFlowOutput("Out");
            AddFlowInput("In", (f) =>
            {
                if (this._entity.value.IsAlive() && ECSHelper.Instance.BodyRadiusStash.Has(this._entity.value))
                {
                    var component = ECSHelper.Instance.BodyRadiusStash.Get(this._entity.value);
                    this._radius = component.Radius;
                    if (this._isVector3)
                    {
                        this._resultValue = new Vector3(0, component.Height * 0.5f, 0) + this._offsetValue;
                    }
                    else
                    {
                        this._resultFloatValue = component.Height * 0.5f + this._offsetValue.y;
                    }
                }
                f.Call(_out);
            });
        }
    }
}
