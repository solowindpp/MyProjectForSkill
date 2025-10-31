using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Directables;
using ParadoxNotion.Design;
using QkFramework.Actions;
using Scellecs.Morpeh;
using UnityEngine;

namespace HotFix
{
    [ParadoxNotion.Design.Name("获取Entity 朝向")]
    [ParadoxNotion.Design.Category("QUnity/Skill/Getter")]
    [ParadoxNotion.Design.Description("获取Entity Toward")]
    [HasRefreshButton]
    [ParadoxNotion.Design.Color(FlowNodeColors.DefaultColor)]
    public class GetEntityTowardNode : FlowControlNode
    {
        [MenuName("朝向")] [OptionParam(typeof(TowardType))]
        public int Toward = TowardType.Forward;

        [ExposeField] [SerializeField] [ParadoxNotion.Design.Name("位置偏移")]
        private Vector3 _offsetPos = new Vector3();

        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueInput<Vector3> _offsetAngle;

        [RequiredField] private ValueOutput<Vector3> _value;
        [RequiredField] private ValueOutput<Vector3> _angle;
        [RequiredField] private ValueOutput<Vector3> _position;


        private FlowOutput _output;
        private Vector3 _resultValue = Vector3.zero;
        private Vector3 _resultAngle = Vector3.zero;
        private Vector3 _resultPosition = Vector3.zero;

        protected override void RegisterPorts()
        {
            this._value = AddValueOutput<Vector3>("方向向量", () => _resultValue);
            this._position = AddValueOutput("位置", () => _resultPosition);
            this._angle = AddValueOutput<Vector3>("朝向(角度)", () => _resultAngle);
            this._entity = AddValueInput<Entity>("Entity");
            this._offsetAngle = AddValueInput<Vector3>("角度偏移");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (this._entity.value.IsAlive())
                {
                    var posComp = ECSHelper.Instance.PositionStash.Get(this._entity.value);
                    var rotComp = ECSHelper.Instance.RotationStash.Get(this._entity.value);
                    this._resultPosition = posComp.position;
                    this._resultAngle = rotComp.rotation.eulerAngles;

                    if (this._offsetAngle.value != Vector3.zero)
                        this._resultAngle += this._offsetAngle.value;

                    var quat = Quaternion.Euler(this._resultAngle);

                    switch (this.Toward)
                    {
                        case TowardType.Forward:
                            this._resultValue = quat * Vector3.forward;
                            break;
                        case TowardType.Back:
                            this._resultValue = quat * Vector3.back;
                            break;
                        case TowardType.Left:
                            this._resultValue = quat * Vector3.left;
                            break;
                        case TowardType.Right:
                            this._resultValue = quat * Vector3.right;
                            break;
                    }

                    if (this._offsetPos != Vector3.zero)
                    {
                        this._resultPosition += quat * this._offsetPos;
                    }
                }

                f.Call(_output);
            });
        }
    }
}
