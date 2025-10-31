using NodeCanvas.Framework;
using Scellecs.Morpeh;
using System;

namespace NXII.Battle
{
    abstract public class BaseActionTask : ActionTask
    {
        public sealed override Type agentType => typeof(Entity);

        new public Entity agent => ((IFireInfo)base.ownerSystemAgent).MySelf;
    }
}