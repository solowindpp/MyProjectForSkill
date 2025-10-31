using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Audio;
using AT = QkFramework.Systems.Api.Audio.AudioType;
using UnityEngine;
using System.Collections.Generic;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("播放音乐音效")]
    [Category("QUnity/Skill/Actions")]
    [Description("播放音乐音效")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class PlayAudioNode : FlowControlNode
    {
        [SerializeField][Name("音频类型")][ExposeField] private AT _audioType = AT.SFX;
        [SerializeField][Name("是否循环")][ExposeField] private bool _isLoop = false;
        [SerializeField][Name("资源路径")][ExposeField] private List<string> _resPath = new();
        private ValueInput<float> _volume;
        private ValueInput<float> _fadeIn;
        private ValueInput<float> _fadeOut;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {

            _volume = AddValueInput<float>("Volume");
            _volume.SetDefaultAndSerializedValue(1f);
            _fadeIn = AddValueInput<float>("Fade In");
            _fadeOut = AddValueInput<float>("Fade Out");

            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var resPaths = this._resPath;
                if (resPaths != null && resPaths.Count > 0)
                {
                    int index = UnityEngine.Random.Range(0, resPaths.Count);
                    var path = resPaths[index];
                    var audioSystem = QUnity.That.Get<IAudioSystem>();
                    audioSystem.Play(path, _audioType, _volume.value, this._isLoop, _fadeIn.value, _fadeOut.value);
                }
                f.Call(_output);
            });
        }
    }
}