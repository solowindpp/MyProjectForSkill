using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace HotFix.Battle.BTree
{
    [Name("一次性节点")]
    [Category("QUnity")]
    public class OnceCondition : BaseConditionTask
    {
        public BBParameter<int> CheckCount = 1;

        private int _checkedCount = 0;
        private bool _alreadyChecked = false;

        protected override string info => $"只检查{CheckCount.value}次";

        protected override bool OnCheck()
        {
            if (_alreadyChecked) return false;

            _checkedCount++;
            if (_checkedCount >= CheckCount.value) _alreadyChecked = true;
            return true;
        }
    }
}
