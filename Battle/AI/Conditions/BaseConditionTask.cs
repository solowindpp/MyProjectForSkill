using NodeCanvas.Framework;
using NXII.Battle;
using Scellecs.Morpeh;
using System;

namespace HotFix.Battle.BTree
{
    abstract public class BaseConditionTask : ConditionTask
    {
        public sealed override Type agentType => typeof(Entity);

        new public Entity agent => ((IFireInfo)base.ownerSystemAgent).MySelf;
    }
}