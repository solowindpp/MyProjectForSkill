using FlowCanvas;
using NXII.Battle.ECS;
using NXII.MapEditor;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("创建弹道")]
    [QkFramework.Actions.Category("QUnity/Skill/Actions")]
    [Description("创建弹道")]
    [HasRefreshButton]
    [ParadoxNotion.Design.Color(FlowNodeColors.TimelineColor)]
    public class CreateBulletNode : FlowNode
    {
        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("使用分组")]
        private bool _useGroup = true;

        private ValueInput<Entity> _entity;
        private ValueInput<Entity> _target;

        [RequiredField] private ValueInput<string> _fxName;
        [RequiredField] private ValueInput<string> _skillName;
        [RequiredField] private ValueInput<SkillType> _skillType;

        [RequiredField] private ValueInput<Vector3> _startPos;
        [RequiredField] private ValueInput<Vector3> _startAngle;
        private ValueInput<Vector3> _scale;
        private ValueInput<Vector3> _direction;

        #region 分组

        private ValueInput<string> _groupKey;
        private ValueInput<int> _index;
        private ValueInput<int> _totalCount;

        #endregion

        private ValueInput<int> _normalAtk;

        private Entity _resultEntity;
        private FlowOutput _out;

        protected override void RegisterPorts()
        {
            this._entity = AddValueInput<Entity>("FireEntity");
            this._target = AddValueInput<Entity>("TargetEntity");
            this._skillName = AddValueInput<string>("SkillName");
            this._skillType = AddValueInput<SkillType>("SkillType");
            this._fxName = AddValueInput<string>("FxName");
            this._startPos = AddValueInput<Vector3>("Positon");
            this._startAngle = AddValueInput<Vector3>("Angle");
            this._scale = AddValueInput<Vector3>("Scale");
            this._scale.SetDefaultAndSerializedValue(Vector3.one);


            AddValueOutput<Entity>("Entity", () => this._resultEntity);

            if (this._useGroup)
            {
                this._groupKey = AddValueInput<string>("Group Key");
                this._groupKey.SetDefaultAndSerializedValue(System.Guid.NewGuid().ToString());
                this._index = AddValueInput<int>("Index Of Group");
                this._totalCount = AddValueInput<int>("TotalCount In Group");
            }

            this._normalAtk = AddValueInput<int>("NormalAtk");

            this._out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.ViewStash.Has(entity))
                    {
                        var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
                        if (viewComp.View is IBattleElement element)
                        {
                            string groupKey = this._useGroup ? this._groupKey.value : string.Empty;
                            int index = this._useGroup ? this._index.value : 0;
                            int totalCount = this._useGroup ? this._totalCount.value : 1;

                            Entity target = default;
                            if (this._target.value.IsAlive())
                            {
                                target= this._target.value;
                            }
                            else
                            {
                                target = ECSHelper.Instance.TargetStash.Has(entity)
                                    ? ECSHelper.Instance.TargetStash.Get(entity).Target
                                    : default;
                            }

                            this._resultEntity = element.CreateBullete(this._fxName.value, this._skillName.value,
                                target, groupKey, index,
                                totalCount,this._skillType.value, new TransformInfo()
                                {
                                    Position = this._startPos.value,
                                    Rotation = this._startAngle.value,
                                    Scale = this._scale.value
                                },this._normalAtk.value);
                        }
                    }
                }
                f.Call(this._out);
            });
        }
    }
}
