// using FlowCanvas;
// using FlowCanvas.Nodes;
// using NodeCanvas.Framework;
// using ParadoxNotion.Design;
// using UnityEngine;
//
// namespace NXII.Battle.FlowNodes.Actions
// {
//     [Name("获取全局属性")]
//     [Category("QUnity/Skill/Getter")]
//     [Description("获取全局属性")]
//     [HasRefreshButton]
//     [Color(FlowNodeColors.ActionColor)]
//     public class GetGlobalSettingNode : FlowControlNode
//     {
//         [ExposeField, SerializeField, Name("属性类型")]
//         private GlobalSettingPropertyType _property = GlobalSettingPropertyType.HpPercent;
//
//         private ValueInput<IElement> _entity;
//         private float _result = 0;
//
//         private FlowOutput _out;
//
//         protected override void RegisterPorts()
//         {
//             _out = AddFlowOutput("Out");
//             _entity = AddValueInput<IElement>("施法者");
//
//             AddValueOutput<float>("具体float值", () => this._result);
//
//             AddFlowInput("In", (f) =>
//             {
//                 if (this._entity.value == null) return;
//
//                 var blackboard = GlobalBlackboard.Find("Global");
//                 if (blackboard == null) return;
//
//                 switch (this._property)
//                 {
//                     case GlobalSettingPropertyType.HpPercent:
//
//                         blackboard.
//                         break;
//                     case GlobalSettingPropertyType.MoveSpeedPercent:
//                         this._result = world.GlobalSettingComponent.MoveSpeedPercent;
//                         break;
//                 }
//
//                 _out.Call(f);
//             });
//         }
//     }
// }