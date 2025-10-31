using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取角色到鼠标方向")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取角色到鼠标方向")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetPlayerToMouseDirNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;
        private ValueOutput _value;
        private FlowOutput _out;

        private Vector3 _axis;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Entity");
            _value = AddValueOutput("Value", () => _axis);
            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = _entity.value;
                if (entity.IsAlive() && ECSHelper.Instance.InputStash.Has(_entity.value))
                {
                    var inputComp = ECSHelper.Instance.InputStash.Get(entity);
                    if (inputComp.Controller.MouseDir != Vector2.zero)
                    {
                        //鼠标输入
                        _axis = new Vector3(inputComp.Controller.MouseDir.x, inputComp.Controller.MouseDir.y, 0);
                    }
                    else
                    {
                        //手柄输入
                        _axis =  new Vector3(inputComp.Controller.Axis.x, inputComp.Controller.Axis.y, 0);
                    }

                    // Debug.LogError($"Axis:({_axis.x},{_axis.y},{_axis.z})");
                }

                f.Call(_out);
            });
        }
    }
}
