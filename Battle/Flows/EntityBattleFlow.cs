using System.Collections.Generic;
using NXII.Battle.FlowNodes.Actions;
using NXII.Battle.Flows;
using Scellecs.Morpeh;

namespace NXII.Battle
{
    public static class EntityBattleFlow
    {
        private static List<IBeforeHurtFlow> _beforeHurtHandlers = new();
        private static List<IHurtingFlow> _hurtingHandlers = new();
        private static List<IAfterHurtFlow> _afterHurtHandlers = new();

        #region BeforeHurt

        public static void AddBeforeHurtFlow(IBeforeHurtFlow flow)
        {
            if (!_beforeHurtHandlers.Contains(flow))
            {
                _beforeHurtHandlers.Add(flow);
            }
        }

        public static void OnBeforeHurt(ref BeforeHurtData data)
        {
            foreach (var handler in _beforeHurtHandlers)
            {
                var r = handler.OnBeforeHurt(ref data);
                if (!r) break;
            }
        }

        #endregion

        #region Hurting

        public static void AddHurtingFlow(IHurtingFlow flow)
        {
            if (!_hurtingHandlers.Contains(flow))
            {
                _hurtingHandlers.Add(flow);
            }
        }

        public static void OnHurting(ref HurtingData data)
        {
            foreach (var handler in _hurtingHandlers)
            {
                var r = handler.OnHurting(ref data);
                if (!r) break;
            }
        }

        #endregion

        #region AfterHurt

        public static void AddAfterHurtFlow(IAfterHurtFlow flow)
        {
            if (!_afterHurtHandlers.Contains(flow))
            {
                _afterHurtHandlers.Add(flow);
            }
        }

        public static void OnAfterHurt(ref AfterHurtData data)
        {
            foreach (var handler in _afterHurtHandlers)
            {
                var r = handler.OnAfterHurt(ref data);
                if (!r) break;
            }
        }

        #endregion

        public static void Clear()
        {
            _beforeHurtHandlers.Clear();
            _hurtingHandlers.Clear();
            _afterHurtHandlers.Clear();
        }
    }
}
