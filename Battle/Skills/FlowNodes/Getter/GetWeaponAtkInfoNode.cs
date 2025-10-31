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
    [Name("获取武器攻击信息")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取武器攻击信息")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetWeaponAtkInfoNode : FlowControlNode
    {
        [RequiredField] private ValueInput<Entity> _entity;

        private FlowOutput _output;
        private float _resultValueFloat1;
        private float _resultValueFloat2;
        private int _resultValueInt;
        private int _resultQuality;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _output = AddFlowOutput("Out");
            AddValueOutput<float>("武器攻击总时长", () => _resultValueFloat1);
            AddValueOutput<float>("武器基础秒伤", () => _resultValueFloat2);
            AddValueOutput<int>("武器攻击总段数", () => _resultValueInt);
            AddValueOutput<int>("武器品质", () => _resultQuality);

            AddFlowInput("In", (f) =>
            {
                var self = this._entity.value;
                var skillComp = ECSHelper.Instance.PlayerSkillStash.Get(self);
                var mdbSystem = QUnity.That.Get<IMDBSystem>();
                _resultValueFloat1 = _resultValueFloat2 = 0f;
                _resultValueInt = 0;

                int count = skillComp.Controller.Normal.Count;

                if (count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        var skill = skillComp.Controller.Normal.GetSkill(i);
                        if (skill == null) continue;
                        var skillConfig = mdbSystem.GetRow<SkillConfig>(skill.Id);
                        _resultValueFloat1 += skillConfig.Time;
                    }

                    _resultValueInt = count;
                }

                var weaponComp = ECSHelper.Instance.WeaponStash.Get(self);
                var weaponConfig = mdbSystem.GetRow<Weapon>(weaponComp.id);
                _resultValueFloat2 = weaponConfig.SAtk;
                _resultQuality = weaponConfig.Quality;
                _output.Call(f);
            });
        }
    }
}
