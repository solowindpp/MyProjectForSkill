using NXII.MapEditor;

namespace NXII.Battle.Scenes.AreaEvent
{
    public interface IEventCondition
    {
        public void OnDestroy();
        public void Reset();
        public int GetTaskType();
        public bool IsComplete();
        public bool CheckComplete();
    }
}
