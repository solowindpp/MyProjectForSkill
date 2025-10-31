using FlowCanvas;
using NodeCanvas.Framework;
using NXII.Battle.ECS;
using QkFramework;
using QkFramework.Actions;
using QkFramework.Tasks;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("播放 Timeline Action")]
    [Category("QUnity/Skill/Actions")]
    [HasRefreshButton]
    [ParadoxNotion.Design.Color(FlowNodeColors.TimelineColor)]
    public class PlayTimelineAction : FlowNode
    {
        private ValueInput<TextAsset> _config;
        private ValueInput<Entity> _entity;
        private ValueInput<float> _rate;
        private FlowOutput _output;
        private FlowOutput _complete;

        private ParallelTaskCollection _sequence;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _config = AddValueInput<TextAsset>("Config");
            _rate = AddValueInput<float>("Rate");
            _rate.SetDefaultAndSerializedValue(1);
            _output = AddFlowOutput("Out");
            _complete = AddFlowOutput("Complete");

            AddFlowInput("In", (f) =>
            {
                if (this._entity.value.IsAlive())
                {
                    if (ECSHelper.Instance.ActionDirectorStash.Has(this._entity.value))
                    {
                        var comp = ECSHelper.Instance.ActionDirectorStash.Get(this._entity.value);
                        var director = comp.director;
                        director.OnComplete = () =>
                        {
                            if (_complete != null)
                            {
                                f.Call(_complete);
                            }
                        };

                        var globalRate = 0f;
                        if (this._rate.value <= 0)
                        {
                            QUnity.Logger.LogError($"Timeline，速率不能小于等于0，为保证正常运行修正为1,当前技能{this._config.value.name}");
                            globalRate = 1;
                        }
                        else
                        {
                            globalRate = this._rate.value;
                        }

                        var atkSpeed = ECSHelper.Instance.MonsterTagStash.Has(this._entity.value)
                            ? this._entity.value.GetFloatProperty(AttributesType.AtkSpeedF)
                            : 1;

                        director.Play(this._config.value, this.graphAgent as GraphOwner, globalRate * atkSpeed);
                    }
                }

                f.Call(_output);
            });

            AddFlowInput("Break", (f) =>
            {
                var entity = this._entity.value;
                if (!entity.IsAlive()) return;
                if (ECSHelper.Instance.ActionDirectorStash.Has(entity))
                {
                    var comp = ECSHelper.Instance.ActionDirectorStash.Get(entity);
                    var director = comp.director;
                    director.Stop();
                }
            });
        }

        private void Release()
        {
            if (this._entity.value.IsAlive())
            {
                if (ECSHelper.Instance.ActionDirectorStash.Has(this._entity.value))
                {
                    var comp = ECSHelper.Instance.ActionDirectorStash.Get(this._entity.value);
                    var director = comp.director;
                    director.Stop();
                }
            }
        }

        public override void OnGraphStoped()
        {
            Release();
        }

        public override void OnGraphDissable()
        {
            Release();
        }
    }
}
