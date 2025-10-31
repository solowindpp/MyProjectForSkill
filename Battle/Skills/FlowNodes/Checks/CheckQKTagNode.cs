using FlowCanvas;
using FlowCanvas.Nodes;
using NXII.Battle.ECS;
using ParadoxNotion.Design;
using QkFramework.Tags;
using Scellecs.Morpeh;

namespace NXII.Battle.FlowNodes.Actions
{
    public enum CheckTagType
    {
        Buff,
        Skill
    }

    [Name("检查QKTag")]
    [Category("QUnity/Skill/Checks")]
    [Description("检查QKTag")]
    [HasRefreshButton]
    [Color(FlowNodeColors.DefaultColor)]
    public class CheckQKTagNode : FlowControlNode
    {
        private ValueInput<Entity> _entity;

        [Name("TagType")] public CheckTagType _tagType = CheckTagType.Buff;
        [Name("True:与,False:或")] public bool _isAnd = false;

        [Name("Tags")][ExposeField] public QKTagContainer tags = new();

        private int _tagCount;

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("Target");
            var trueOut = AddFlowOutput("True");
            var falseOut = AddFlowOutput("False");

            if (_isAnd)
            {
                //与才有数量输出
                AddValueOutput("Count", () => _tagCount);
            }


            AddFlowInput("input", (f) =>
            {
                this._tagCount = 0;
                var entity = this._entity.value;
                if (!entity.IsAlive() || ECSHelper.Instance.DieTagStash.Has(entity) || !ECSHelper.Instance.BuffStash.Has( entity))
                {
                    f.Call(falseOut);
                    return;
                }

                switch (this._tagType)
                {
                    case CheckTagType.Buff:
                        var buffComp = ECSHelper.Instance.BuffStash.Get(entity);
                        this._tagCount = buffComp.Controller.CheckTag(this.tags, this._isAnd);
                        f.Call(this._tagCount == 0 ? falseOut : trueOut);
                        break;
                    case CheckTagType.Skill:
                        //临时处理 todo...
                        f.Call(this._tagCount == 0 ? falseOut : trueOut);
                        break;
                }
            });
        }
    }
}
