using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.Configs;
using ParadoxNotion.Design;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取怪物表配置")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取怪物表配置")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetMonsterConfigNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private FlowOutput _output;

        private IMDBSystem _mdbSystem;
        private IMDBSystem MDBSystem => _mdbSystem ??= QUnity.That.Get<IMDBSystem>();

        private int _type;
        private int _faithType;
        private int _lv;

        protected override void RegisterPorts()
        {
            this._entity = AddValueInput<Entity>("MonsterEntity");
            AddValueOutput("Type", () => _type);
            AddValueOutput("FaithType", () => _faithType);
            AddValueOutput("Level", () => _lv);
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {

                var entity = this._entity.value;
                if (entity.IsAlive() && ECSHelper.Instance.MonsterConfigIDStash.Has(entity))
                {
                    this._type = this._faithType = this._lv = 0;
                    var comp  = ECSHelper.Instance.MonsterConfigIDStash.Get(entity);
                    var config = this.MDBSystem.GetRow<MonsterConfig>(comp.ID);
                    if (config != null)
                    {
                        this._type = config.Type;
                        this._faithType = config.FaithType;
                        this._lv = config.Lv;
                    }
                }

                f.Call(_output);
            });
        }
    }
}
