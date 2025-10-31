using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS.Components;
using NXII.Helpers;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("播放特效")]
    [Category("QUnity/Skill/Actions")]
    [Description("播放特效")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class PlayEffectNode : FlowControlNode
    {

        [RequiredField]
        [ExposeField]
        [SerializeField]
        [GatherPortsCallback]
        [DelayedField]
        [Name("使用输入的特效资源名")]
        private bool _useInputEffectName = false;

        [RequiredField]
        [ExposeField]
        [SerializeField]
        [Name("网络同步类型")]
        private NetSyncType _syncType = NetSyncType.None;

        [ExposeField]
        [SerializeField]
        [Name("特效资源名")]
        private string _effectName = "";

        [ExposeField, SerializeField, Name("中心点位置")]
        private FollowPivot _followPivot = FollowPivot.Bottom;

        [ExposeField]
        [SerializeField]
        [Name("缩放")]
        private Vector3 _scale = new Vector3(1, 1, 1);

        [ExposeField]
        [SerializeField]
        [Name("跟随目标位置")]
        private bool _isFollowPosition = true;

        [ExposeField]
        [SerializeField]
        [Name("跟随目标旋转")]
        private bool _isFollowRotation = false;

        private ValueInput<Entity> _fireEntity;
        private ValueInput<Vector3> _position;
        private ValueInput<Vector3> _offsetPosition;
        private ValueInput<OffsetPositionType> _offsetPositionType;
        private ValueInput<Vector3> _eulerAngles;
        private ValueInput<Vector3> _offsetAngle;
        private ValueInput<float> _duration;
        private ValueInput<Entity> _target;
        private ValueInput<string> _effectNameInput;

        private FlowOutput _output;
        private FlowOutput _outputViewCreated;
        private Entity _resultValue;

        protected override void RegisterPorts()
        {
            _fireEntity = AddValueInput<Entity>("Entity");
            if (_useInputEffectName)
            {
                _effectNameInput = AddValueInput<string>("Effect Name");
            }
            _position = AddValueInput<Vector3>("Position");
            _offsetPosition = AddValueInput<Vector3>("Offset Position");
            _offsetPositionType = AddValueInput<OffsetPositionType>("Offset Position Type");
            _eulerAngles = AddValueInput<Vector3>("Angle");
            _offsetAngle = AddValueInput<Vector3>("Offset Angle");
            _duration = AddValueInput<float>("ContinueTime(0:means infinite)");
            _target = AddValueInput<Entity>("Target");
            _output = AddFlowOutput("Out");
            _outputViewCreated = AddFlowOutput("ViewCreated");
            AddValueOutput("EffectEntity", () => _resultValue);

            AddFlowInput("In", (f) =>
            {
                _resultValue = BattleHelper.Instance.CreateEffect(_useInputEffectName ? this._effectNameInput.value : this._effectName, this._fireEntity.value,
                    this._position.value, this._offsetPosition.value, this._scale, this._offsetPositionType.value,
                    this._eulerAngles.value, this._offsetAngle.value, this._duration.value, this._target.value,
                    (view) => { f.Call(_outputViewCreated); }, this._followPivot, this._isFollowPosition,
                    this._isFollowRotation);
                f.Call(_output);
            });
        }
    }
}
