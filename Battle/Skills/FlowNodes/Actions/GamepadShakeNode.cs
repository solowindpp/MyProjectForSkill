using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("手柄震动")]
    [Category("QUnity/Skill/Actions")]
    [Description("手柄震动")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class GamepadShakeNode : FlowControlNode
    {
        private ValueInput<float> _lowFrequency;
        private ValueInput<float> _highFrequency;
        private ValueInput<float> _time;

        private FlowOutput _out;
        protected override void RegisterPorts()
        {
            _lowFrequency = AddValueInput<float>("Low frequency");
            _highFrequency = AddValueInput<float>("High frequency");
            _time = AddValueInput<float>("Time");
            _out = AddFlowOutput("Out");

            AddFlowInput("In",  (f) =>
            {
                QUnity.Mono.StartCoroutine(IEGamepadVibrate(this._lowFrequency.value, this._highFrequency.value, this._time.value));
                f.Call(_out);
            });
        }
        private IEnumerator IEGamepadVibrate(float low, float high, float time)
        {
            //防止因未连接手柄造成的 DebugError
            if (Gamepad.current == null)
                yield break;

            //设置手柄的 震动速度 以及 恢复震动 , 计时到达之后暂停震动
            Gamepad.current.SetMotorSpeeds(low, high);
            Gamepad.current.ResumeHaptics();
            var endTime =Time.time + time;

            while (Time.time < endTime)
            {
                Gamepad.current.ResumeHaptics();
                yield return null;
            }

            if (Gamepad.current == null)
                yield break;

            Gamepad.current.PauseHaptics();
        }

        public override void OnGraphDissable()
        {
            Gamepad.current?.PauseHaptics();
        }
    }
}
