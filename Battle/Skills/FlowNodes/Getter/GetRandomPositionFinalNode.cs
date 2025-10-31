using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    /// <summary>
    /// 随机点类型
    /// </summary>
    enum RandomPointType
    {
        InCircle,
        OnCircle
    }
    
    [Name("获取随机点")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取随机点")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetRandomPositionFinalNode : FlowControlNode
    {
        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("随机点类型")]
        private RandomPointType _randomType = RandomPointType.InCircle;

        [ExposeField] [RequiredField] [SerializeField] [Name("半径")]
        private int _radius = 1;

        [ExposeField] [RequiredField] [SerializeField] [Name("位置偏移")]
        private Vector3 _offsetPosition = new Vector3();

        [RequiredField] private ValueInput<Vector3> _startPos;

        private ValueInput<float> _inputValue;
        private ValueInput<float> _inputAngle;
        private ValueInput<int> _inputCount;


        private ValueOutput<Vector3[]> _positions;
        private Vector3[] _resultValue;
        private FlowOutput _output;
        private float[] _angles;

        protected override void RegisterPorts()
        {
            _startPos = AddValueInput<Vector3>("Start Position");
            _positions = AddValueOutput("Positions", () => _resultValue);
            _output = AddFlowOutput("Out");

            if (_randomType == RandomPointType.InCircle)
            {
                _inputValue = AddValueInput<float>("Min Distance");
                _inputAngle = AddValueInput<float>("Min Interval Angle");
            }
            else
                _inputAngle = AddValueInput<float>("Min Interval Angle");

            _inputCount = AddValueInput<int>("Number");


            AddFlowInput("In", (f) =>
            {
                int _count = _inputCount.value;
                this._resultValue = new Vector3[_count];
                this._angles = new float[_count];
                float miniAngle = this._inputAngle.value;
                float areaAngle = 360f / _count;
                //int maxTryCount = 0;
                if (miniAngle != 0 && _count > (360 / (int)miniAngle))
                {
                    QUnity.Logger.LogError($"最小间隔角度*弹道数{_count}不能大于360");
                    //减少间距
                    for (int i = 0; i < _count; i++)
                    {
                        this._angles[i] = i * areaAngle;
                    }
                }
                else
                {
                    //直接平均化
                    for (int i = 0; i < _count; i++)
                    {
                        this._angles[i] = i * areaAngle;
                    }
                }

                float len = this._randomType == RandomPointType.OnCircle
                    ? this._radius
                    : UnityEngine.Random.Range(this._inputValue.value, this._radius);
                for (int i = 0; i < this._angles.Length; i++)
                {
                    var angle = this._angles[i];
                    var pos = _startPos.value + _offsetPosition +
                              new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * len;
                    this._resultValue[i] = pos;
                }

                f.Call(_output);
            });
        }

        private bool CheckAngle(float[] angles, float angle, float distance)
        {
            foreach (var pos in angles)
            {
                if (Mathf.Abs(pos - angle) < distance)
                    return false;
            }

            return true;
        }
    }
}