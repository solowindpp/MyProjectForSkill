using FlowCanvas;
using FlowCanvas.Nodes;
using Mirror;
using NXII.Battle.ECS;
using NXII.Cmds;
using ParadoxNotion.Design;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Cmd;
using QkFramework.Systems.Cmd;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("创建实体")]
    [Category("QUnity/Skill/Actions")]
    [Description("创建实体")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.ActionColor)]
    public class CreateEntityNode : FlowControlNode
    {
        [SerializeField, ExposeField]
        [GatherPortsCallback]
        [DelayedField]
        [Name("使用分组")]
        private bool _useGroup = false;

        private ValueInput<ElementType> _elementType;
        private ValueInput<Entity> _entity;
        private ValueInput<int> _id;
        private ValueInput<int> _count;
        private ValueInput<Vector3> _position;
        private ValueInput<Vector3> _rotation;
        private ValueInput<Vector3> _scale;

        #region 分组
        private ValueInput<string> _groupKey;
        #endregion

        private FlowOutput _success;
        private FlowOutput _fail;

        protected override void RegisterPorts()
        {
            _elementType = AddValueInput<ElementType>("元素类型");
            _entity = AddValueInput<Entity>("发起者");
            _id = AddValueInput<int>("目标ID");
            _count = AddValueInput<int>("数量");
            _position = AddValueInput<Vector3>("位置");
            _rotation = AddValueInput<Vector3>("旋转");
            _scale = AddValueInput<Vector3>("缩放");
            _scale.SetDefaultAndSerializedValue(Vector3.one);

            if (this._useGroup)
            {
                this._groupKey = AddValueInput<string>("Group Key");
                this._groupKey.SetDefaultAndSerializedValue(System.Guid.NewGuid().ToString());
            }


            _success = AddFlowOutput("成功");
            _fail = AddFlowOutput("失败");

            AddFlowInput("In", (f) =>
             {
                var entity = _entity.value;
                if (!entity.IsAlive() || ECSHelper.Instance.DieTagStash.Has(entity))
                {
                    f.Call(_fail);
                    return;
                }

                var transformInfo = new MapEditor.TransformInfo
                {
                    Position = _position.value,
                    Rotation = _rotation.value,
                    Scale = _scale.value,
                };

                var local = ECSHelper.Instance.ViewStash.Get(BattleGlobal.Instance.MyPlayer).View;
                if (local is not Player localPlayer)
                {
                    f.Call(_fail);
                    return;
                }

                for (int i = 0; i < _count.value; i++)
                {
                    switch (_elementType.value)
                    {
                        case ElementType.Monster:
                            localPlayer.Server_CreateMonster(_id.value, string.Empty, transformInfo, 0, 0, this._groupKey?.value ?? string.Empty,i,this._count.value);
                            break;
                    }
                }

                f.Call(_success);
            });
        }
    }
}
