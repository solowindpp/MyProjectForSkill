using NXII.MapEditor;

namespace NXII.Battle.Scenes.AreaEvent
{
    public interface IEventEffect
    {
        public void OnDestroy();
        public int GetEffectType();
        public void OnComplete();
    }
}
