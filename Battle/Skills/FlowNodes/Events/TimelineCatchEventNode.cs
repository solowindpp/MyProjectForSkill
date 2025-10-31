using FlowCanvas;
using ParadoxNotion.Design;
using ParadoxNotion.Services;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using System.Collections.Generic;
using QkFramework;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    public class CatchEventData
    {
        public CatchType CatchType;
        public List<Entity> @Entities;
        public int Layer;
        public string Tag;
        public string Key;
    }

    public enum CatchType
    {
        /// <summary>
        /// 单一目标
        /// </summary>
        Single,

        /// <summary>
        /// 范围捕捉
        /// </summary>
        Multiple
    }

    [Name("Timeline 内捕捉事件")]
    [Category("QUnity/Skill/Event")]
    [Description("Timeline 内捕捉事件")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.EventColor)]
    public class TimelineCatchEventNode : CustomEventNode
    {
        [Name("Key")] [SerializeField] public string _key = string.Empty;

        [SerializeField] [ExposeField] [GatherPortsCallback] [DelayedField] [Name("捕捉类型")]
        private CatchType _catchType = CatchType.Single;

        private FlowOutput _onCatchedOut;

        Flow _startFlow = Flow.New;

        private int _layer;
        private string _tag;

        #region Single

        private Entity _entity;

        #endregion

        #region Multiple

        private AutomaticArray<Entity> _entities = new AutomaticArray<Entity>(5);
        private int _count;

        #endregion


        protected override void RegisterPorts()
        {
            _onCatchedOut = AddFlowOutput("OnCatch");

            AddValueOutput("Layer", () => _layer, "Layer");
            AddValueOutput("Tag", () => _tag, "Tag");

            switch (_catchType)
            {
                case CatchType.Single:
                    AddValueOutput("Entity", () => _entity, "Entity");
                    break;
                case CatchType.Multiple:
                    _entities = new AutomaticArray<Entity>(5);
                    AddValueOutput("Entites", () => _entities);
                    AddValueOutput("Count", () => _count);
                    break;
            }
        }

        protected override void Subscribe(EventRouter router)
        {
            router.onCustomEvent += OnCustomEvent;
        }

        protected override void UnSubscribe(EventRouter router)
        {
            router.onCustomEvent -= OnCustomEvent;
        }

        void OnCustomEvent(string name, ParadoxNotion.IEventData data)
        {
            if (this.graphAgent is IFireInfo fireInfo)
            {
                if (fireInfo.State != RuningState.Running)
                {
                    return;
                }
            }

            switch (name)
            {
                case SkillDefine.OnTimelineCatchEvent:
                    var eventData = data.valueBoxed as CatchEventData;
                    if (eventData == null) return;
                    string key = eventData.Key;
                    if (!string.IsNullOrEmpty(this._key) && !this._key.Equals(key))
                    {
                        //QUnity.Logger.LogError($" TimelineCatchEventNode: Key 不匹配, Expect {this._key}, Get {key}");
                        return; // 不匹配的事件
                    }

                    _layer = eventData.Layer;
                    _tag = eventData.Tag;
                    if (eventData.CatchType == CatchType.Single)
                    {
                        if (eventData.Entities.Count > 0)
                            _entity = eventData.Entities[0];
                    }
                    else
                    {
                        this._entities.Clear();
                        this._entities.AddRange(eventData.Entities);
                        _count = _entities.Count;
                    }

                    this._startFlow.Call(_onCatchedOut);
                    break;
                default:
                    break;
            }
        }
    }
}
