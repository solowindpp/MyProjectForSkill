using System;
using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("血祭")]
    [Category("QUnity/Skill/Actions")]
    [HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class SacrificeNode : FlowControlNode
    {
        [RequiredField] private ValueInput<float> _percent;
        [RequiredField] private ValueInput<Entity> _entity;

        private FlowOutput _success;
        private FlowOutput _failed;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Target");
            _percent = AddValueInput<float>("MaxHp Percent");
            _success = AddFlowOutput("Success");
            _failed = AddFlowOutput("Faild");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive() && ECSHelper.Instance.NumericStash.Has(entity))
                {
                    var hp = entity.GetIntProperty(AttributesType.Hp);
                    if (hp > 0)
                    {
                        var maxHp = entity.GetIntProperty(AttributesType.MaxHp);
                        int reduceV = (int)(maxHp * this._percent.value);
                        if (reduceV > 0)
                        {
                            var nowHp = entity.AddHp(-reduceV);
                            try
                            {
                                f.Call(_success);
                            }
                            catch (Exception e)
                            {
                                QUnity.Logger.LogError(e);
                            }
                            finally
                            {
                                if (nowHp <= 0)
                                {
                                    //角色把自己献祭死了
                                    BattleGlobal.Instance.ToDie(entity);
                                }
                            }
                            return;
                        }
                        else
                        {
                            QUnity.Logger.LogError(
                                $"计算出来需要血祭的HP值小于等于0：{reduceV}，MaxHp:{maxHp},Pecent:{this._percent.value}");
                        }
                    }
                }

                f.Call(_failed);
            });
        }
    }
}
