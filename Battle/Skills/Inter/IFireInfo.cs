using Scellecs.Morpeh;

namespace NXII.Battle
{
    public interface IFireInfo
    {
        /// <summary>
        /// 当前Entity
        /// </summary>
        public Entity MySelf { get; }

        public RuningState State{ get; }

        void Stop();

        bool Fire();
    }
}
