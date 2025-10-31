using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Directables.Tasks.ClipTasks;
using ParadoxNotion.Design;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("屏幕震动")]
    [Category("QUnity/Skill/Actions")]
    [Description("屏幕震动")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class ShakeCameraNode : FlowControlNode
    {
        [SerializeField, ExposeField, RequiredField] [Name("震动时间")]
        private float _setShakeTime = 0.1f;

        [RequiredField] private ValueInput<string> _asset;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {

            _asset = AddValueInput<string>("ImpulseAsset(xxx.prefab)");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                if (!string.IsNullOrEmpty(this._asset.value))
                {
                    ScreamShake shake = new();
                    shake.Init(this._setShakeTime, this._asset.value);
                    shake.Start();
                }
                f.Call(_output);
            });
        }
    }
}
