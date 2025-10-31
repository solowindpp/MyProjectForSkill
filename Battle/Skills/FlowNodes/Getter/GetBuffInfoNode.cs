using FlowCanvas;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取BuffInfo")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取BuffInfo")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetBuffInfoNode : FlowControlNode
    {
        private Entity _fireEntity;
        private int _baseAtk;
        private float _critF;
        private float _critDamageF;
        private float _time;
        private int _count;
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            AddValueOutput<Entity>("FireEntity", () => this._fireEntity);
            AddValueOutput("Base Atk", () => _baseAtk);
            AddValueOutput("Base CritF", () => _critF);
            AddValueOutput("Base CritDamageF", () => _critDamageF);
            AddValueOutput("Time", () => _time);
            AddValueOutput("Count", () => _count);

            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                this._baseAtk = 0;
                if (this.graphAgent is IBuffInfo buffInfo)
                {
                    this._fireEntity = buffInfo.Info.FireEntity;
                    this._baseAtk = buffInfo.Info.BaseAtk;
                    this._critF = buffInfo.Info.CritF;
                    this._critDamageF = buffInfo.Info.CritDamageF;
                    this._time = buffInfo.Info.Time;
                    this._count = buffInfo.Info.Count;
                    f.Call(_out);
                }
                else
                {
                    QUnity.Logger.LogError($"当前GraphAgent 不是Buff");
                }
            });
        }
    }
}
