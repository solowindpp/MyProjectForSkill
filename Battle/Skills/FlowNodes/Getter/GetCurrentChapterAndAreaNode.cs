using FlowCanvas;
using FlowCanvas.Nodes;
using NodeCanvas.Framework;
using NXII.Battle.ECS;
using NXII.Battle.Scenes;
using ParadoxNotion.Design;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("获取当前章节和区域信息")]
    [Category("QUnity/Skill/Getter")]
    [Description("获取当前章节和区域信息")]
    [Color(FlowNodeColors.DefaultColor)]
    public class GetCurrentChapterAndAreaNode : FlowControlNode
    {
        private ValueOutput<int> _chapter;
        private ValueOutput<int> _area;
        private ValueOutput<int> _row;
        private ValueOutput<int> _column;
        private FlowOutput _out;

        private int _valueChapter;
        private int _valueArea;
        private int _valueRow;
        private int _valueColumn;

        protected override void RegisterPorts()
        {
            _chapter = AddValueOutput<int>("当前章节ID", () => _valueChapter);
            _area = AddValueOutput<int>("当前区域ID", () => _valueArea);
            _row = AddValueOutput<int>("当前区域行", () => _valueRow);
            _column = AddValueOutput<int>("当前区域列", () => _valueColumn);

            _out = AddFlowOutput("Out");

            AddFlowInput("In", (f) =>
            {
                var local = BattleGlobal.Instance.MyPlayer;

                if (local.IsAlive() && ECSHelper.Instance.DieTagStash.Has(local))
                {
                    _valueChapter = ECSHelper.Instance.ChapterInfoStash.Get(local).curChapterId;
                    _valueArea = ECSHelper.Instance.AreaInfoStash.Get(local).curAreaId;
                    _valueRow = ChapterController.Instance.CurrentAreaController.AreaInfo.RIndex;
                    _valueColumn = ChapterController.Instance.CurrentAreaController.AreaInfo.CIndex;
                }
                f.Call(_out);
            });
        }
    }
}
