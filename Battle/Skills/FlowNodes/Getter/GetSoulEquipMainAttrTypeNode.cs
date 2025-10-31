using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Configs;
using ParadoxNotion.Design;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取当前技能所属灵魂配件信息")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取当前技能所属灵魂配件信息")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetSoulEquipMainAttrTypeNode : FlowControlNode
    {
        private FlowOutput _out;
        private int _resultValue;
        private int _soulEquipId;
        private int _soulEquipQuality;

        protected override void RegisterPorts()
        {
            _out = AddFlowOutput("Out");
            AddValueOutput("Type", () => _resultValue);
            AddValueOutput("SoulEquipId", () => _soulEquipId);
            AddValueOutput("SoulEquipQuality", () => _soulEquipQuality);

            AddFlowInput("In", (f) =>
            {
                _resultValue = _soulEquipQuality = 0;
                if (this.graphAgent is ISkillInfo skillInfo)
                {
                    _resultValue = (int)skillInfo.Info.SkillType;
                    _soulEquipId = skillInfo.Info.SoulEquipId;
                    if (_soulEquipId != 0)
                    {
                        var config = QUnity.That.Get<IMDBSystem>().GetRow<SoulEquip>(_soulEquipId);
                        if (config != null)
                        {
                            _soulEquipQuality = config.Quality;
                        }
                        else
                        {
                            QUnity.Logger.LogError($"找不到灵魂配件配置，Id:{_soulEquipId}");
                        }
                    }
                }
                else
                {
                    QUnity.Logger.LogError("Graph Agent is not ISkillInfo");
                }

                f.Call(this._out);
            });
        }
    }
}
