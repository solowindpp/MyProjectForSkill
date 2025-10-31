using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using NXII.MapEditor;
using QkFramework.Actions;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [ParadoxNotion.Design.Name("创建掉落奖励")]
    [ParadoxNotion.Design.Category("QUnity/Skill/Actions")]
    [ParadoxNotion.Design.Description("创建掉落奖励")]
    [FlowNode.HasRefreshButton]
    [ParadoxNotion.Design.Color(FlowNodeColors.ActionColor)]
    public class CreateDropAwardNode : FlowControlNode
    {
        private ValueInput<AwardType> _awardType;
        [Required] private ValueInput<int> _id;
        [Required] private ValueInput<int> _num;
        private ValueInput<Vector3> _position;

        private FlowOutput _output;

        protected override void RegisterPorts()
        {
            this._awardType = AddValueInput<AwardType>("AwardType");
            this._id = AddValueInput<int>("ID");
            this._num = AddValueInput<int>("Num");
            this._position = AddValueInput<Vector3>("Position");
            _output = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var myPlayer = BattleGlobal.Instance.MyPlayer;
                if (myPlayer.IsAlive())
                {
                    if (ECSHelper.Instance.ViewStash.Has(myPlayer))
                    {
                        var viewComp = ECSHelper.Instance.ViewStash.Get(myPlayer);
                        if (viewComp.View is Player player)
                        {
                            player.CreateDropAwardRequest((int)this._awardType.value, this._id.value, this._num.value,
                                this._position.value);
                        }
                    }
                }

                f.Call(_output);
            });
        }
    }
}
