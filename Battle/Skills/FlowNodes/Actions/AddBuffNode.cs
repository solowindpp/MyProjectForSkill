using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("添加 Buffer")]
    [Category("QUnity/Skill/Actions")]
    [Description("添加 Buffer")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class AddBuffNode : FlowControlNode
    {
        [ExposeField] [RequiredField] [SerializeField] [Name("Buff名称")]
        private string _buffName = "";

        [ExposeField] [RequiredField] [SerializeField] [Name("叠加类型")]
        private BuffOverlayType _addType = BuffOverlayType.Replace;
        [RequiredField] private ValueInput<Entity> _fire;
        [RequiredField] private ValueInput<Entity> _target;
        [RequiredField] private ValueInput<float> _duration;
        [RequiredField] private ValueInput<float> _interval;
        [RequiredField] private ValueInput<int> _baseAtk;
        [RequiredField] private ValueInput<float> _baseCritF;
        [RequiredField] private ValueInput<float> _baseCritDamageF;
        [RequiredField] private ValueInput<float> _time;
        [RequiredField] private ValueInput<int> _count;


        private long _id;
        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            _fire = AddValueInput<Entity>("Fire");
            _target = AddValueInput<Entity>("Target");
            _duration = AddValueInput<float>("Duration");
            _interval = AddValueInput<float>("Interval");
            _baseAtk = AddValueInput<int>("BaseAtk");
            _baseCritF= AddValueInput<float>("BaseCritF");
            _baseCritDamageF= AddValueInput<float>("BaseCritDamageF");
            _time = AddValueInput<float>("Time");
            _count = AddValueInput<int>("Count");

            AddValueOutput("Id", () => this._id);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._target.value;
                if (entity.IsAlive())
                {
                    if (string.IsNullOrEmpty(this._buffName))
                    {
                        QUnity.Logger.LogError($"AddBuffNode 错误，Buff名称为空");
                        f.Call(_output);
                        return;
                    }

                    if (ECSHelper.Instance.BuffStash.Has(entity))
                    {
                        ref var buffComp = ref ECSHelper.Instance.BuffStash.Get(entity);
                        buffComp.Controller.AddBuff(this._fire.value,this._buffName, this._duration.value, this._interval.value,
                            this._baseAtk.value,this._baseCritF.value,this._baseCritDamageF.value,this._time.value,this._count.value, (id) =>
                            {
                                this._id = id;
                                f.Call(_output);
                            }, this._addType);
                    }
                    else
                    {
                        QUnity.Logger.LogError($"AddBuffNode 错误，Buff组件不存在");
                        this._id = 0;
                        f.Call(_output);
                    }
                }
            });
        }
    }
}
