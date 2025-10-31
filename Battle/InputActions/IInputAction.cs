using Scellecs.Morpeh;

namespace NXII.Battle.InputActions
{
    public interface IInputAction
    {
        bool Excute(Entity player, bool force = false);
    }
}
