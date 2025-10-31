namespace NXII.Battle.Scenes.AreaEvent
{
    public interface IAreaEvent
    {
        public bool IsCompleted { get; }
        public bool CheckTask();
    }
    
    public abstract class EventDecorator : IAreaEvent
    {
        protected IAreaEvent _event;

        public EventDecorator(IAreaEvent areaEvent)
        {
            _event = areaEvent;
        }

        public bool IsCompleted => _event.IsCompleted;

        public virtual bool CheckTask()
        {
            return _event.CheckTask();
        }
    }
}