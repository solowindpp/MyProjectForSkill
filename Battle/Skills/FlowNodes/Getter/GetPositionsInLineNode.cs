using System;
using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("直线上平均获取多个发射点")]
    [Category("QUnity/Skill/Getter")]
    [Description("直线上平均获取多个发射点")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetPositionsInLineNode : FlowControlNode
    {
        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("是否轮询")]
        private bool _isLoop = false;

        [RequiredField] private ValueInput<Vector3> _direction;
        [RequiredField] private ValueInput<Vector3> _startPosition;
        [RequiredField] private ValueInput<Vector3> _center;
        [RequiredField] private ValueInput<float> _length;
        [RequiredField] private ValueInput<int> _count;
        private ValueInput<float> _duration;
        private ValueOutput<Vector3[]> _outPositions;
        private ValueOutput<Vector3> _outPosition;
        private ValueOutput<Vector3> _outDirection;

        private FlowOutput _output;
        private Vector3[] _positionsValue;
        private Vector3 _positionValue;

        protected override void RegisterPorts()
        {
            _direction = AddValueInput<Vector3>("Direction");
            _startPosition = AddValueInput<Vector3>("Start Position");
            _center = AddValueInput<Vector3>("Center Offset");
            _length = AddValueInput<float>("Length");
            _count = AddValueInput<int>("Number");

            if (this._isLoop)
            {
                _duration = AddValueInput<float>("间隔时间");
                _outPosition = AddValueOutput<Vector3>("位置", () => _positionValue);
            }
            else
            {
                _outPositions = AddValueOutput<Vector3[]>("位置", () => _positionsValue);
            }

            _outDirection = AddValueOutput<Vector3>("朝向", () => _direction.value);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (_count.value <= 0)
                {
                    //count 为0时，直接返回空数组
                    _positionsValue = Array.Empty<Vector3>();
                    f.Call(_output);
                    return;
                }

                _positionsValue = new Vector3[_count.value];
                var len = _length.value / _count.value;
                var quater = Quaternion.LookRotation(_direction.value);
                for (int i = 0; i < _count.value; i++)
                {
                    var pos = new Vector3(i * len, 0, 0);
                    pos += _center.value;
                    pos = quater * pos;
                    pos += _startPosition.value;
                    _positionsValue[i] = pos;
                    if (this._isLoop)
                    {
                        if (this._duration.value == 0)
                        {
                            this._positionValue = pos;
                            f.Call(_output);
                        }
                        else
                        {
                            QUnity.Mono.Invoke((v) =>
                            {
                                this._positionValue = (Vector3)v;
                                f.Call(_output);
                            }, this._duration.value * i, pos);
                        }
                    }
                }

                if (!this._isLoop)
                {
                    f.Call(_output);
                }
            });
        }
    }
}
