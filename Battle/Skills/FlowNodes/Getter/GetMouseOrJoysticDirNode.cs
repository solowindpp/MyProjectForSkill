// using FlowCanvas;
// using FlowCanvas.Nodes;
// using NXII.Battle.ECS;
// using ParadoxNotion.Design;
// using Scellecs.Morpeh;
//
// namespace NXII.Battle.FlowNodes.Actions
// {
//     [Name("获取鼠标或摇杆朝向")]
//     [Category("QUnity/Skill/Getter")]
//     [Description("获取鼠标或摇杆朝向")]
//     [HasRefreshButton]
//     [Color(FlowNodeColors.DefaultColor)]
//     public class GetMouseOrJoysticDirNode : FlowControlNode
//     {
//         private ValueInput<Entity> _entity;
//
//         private Entity _result;
//         private FlowOutput _out;
//
//         protected override void RegisterPorts()
//         {
//             _entity = AddValueInput<Entity>("Entity");
//             AddValueOutput("Slot Entity", () => _result);
//
//             _out = AddFlowOutput("Out");
//
//             AddFlowInput("In", (f) =>
//             {
//                 var entity = this._entity.value;
//                 this._result = default;
//                 if (entity.IsAlive())
//                 {
//                     if (ECSHelper.Instance.OwnerStash.Has(entity))
//                     {
//                         var ownerComp = ECSHelper.Instance.OwnerStash.Get(entity);
//                         this._result = ownerComp.Owner;
//                     }
//                 }
//
//                 f.Call(this._out);
//             });
//         }
//     }
// }
