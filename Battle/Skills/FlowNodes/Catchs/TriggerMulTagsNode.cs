using System.Collections.Generic;
using FlowCanvas;
using FlowCanvas.Nodes;
using NodeCanvas.Framework;
using NXII.Battle.ECS;
using ParadoxNotion;
using ParadoxNotion.Design;
using QkFramework;
using QkFramework.Utils.IO;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace NXII.Battle.FlowNodes.Actions
{
    [Name("触发器检测(多Tag)")]
    [Category("QUnity/Skill/Catchs")]
    [Description("触发器检测(多Tag)")]
    [FlowNode.HasRefreshButton]
    [Color(FlowNodeColors.CatcherColor)]
    public class TriggerMulTagsNode : FlowControlNode
    {
        [ExposeField] [RequiredField] [LayerMask] [SerializeField]
        public int _layerMask;

        [ExposeField] [RequiredField] [SerializeField]
        private List<string> _tags = new();

        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("排除多个")]
        private bool _eliminatMany = false;

        [SerializeField, ExposeField] [GatherPortsCallback] [DelayedField] [Name("捕捉阻挡物")]
        private bool _judgeObstacle = false;


        [RequiredField] private ValueInput<Entity> _entity;
        [RequiredField] private ValueInput<Entity> _eliminatEntity;
        [RequiredField] private ValueInput<AutomaticArray<Entity>> _eliminatEntities;

        private ValueOutput<Collider> _outputCollider;
        private Collider _resultCollider;
        private Entity _catchEntity;
        private string _tag = "";
        private int _layer = 0;

        #region FlowOutputs

        private FlowOutput _onTriggerEnter;
        private FlowOutput _onTriggerStay;
        private FlowOutput _onTriggerExit;

        private FlowOutput _onCatchObstacle;
        private Flow _outFlow;

        #endregion

        protected override void RegisterPorts()
        {
            _entity = AddValueInput<Entity>("触发器Entity");

            if (!_eliminatMany)
            {
                _eliminatEntity = AddValueInput<Entity>("排除Entity");
            }
            else
            {
                _eliminatEntities = AddValueInput<AutomaticArray<Entity>>("排除Entities");
            }

            if (_judgeObstacle)
            {
                _outputCollider = AddValueOutput<Collider>("阻挡物Collider", () => _resultCollider);
                _onCatchObstacle = AddFlowOutput("OnCatchObstacle");
            }

            _onTriggerEnter = AddFlowOutput("OnTriggerEnter");
            _onTriggerStay = AddFlowOutput("OnTriggerStay");
            _onTriggerExit = AddFlowOutput("OnTriggerExit");

            AddValueOutput("Entity", () => _catchEntity);
            AddValueOutput("Tag", () => _tag);
            AddValueOutput("Layer", () => _layer);

            AddFlowInput("In", (f) =>
            {
                this._outFlow = f;
                var entity = this._entity.value;
                if (entity.IsAlive())
                {
                    if (ECSHelper.Instance.AvatarStash.Has(entity))
                    {
                        var avatar = ECSHelper.Instance.AvatarStash.Get(entity);
                        this.AddTriggerHelper(entity);
                    }
                    else
                    {
                        ref var assetComp = ref ECSHelper.Instance.AssetStash.Get(entity);
                        assetComp.OnViewCreated = this.AddTriggerHelper;
                    }

                    ref var triggerDataComp = ref ECSHelper.Instance.TriggerDataStash.AddOrGet(entity);
                    triggerDataComp.LayerMask = this._layerMask;
                    triggerDataComp.Tags = this._tags;
                    triggerDataComp.Entity = entity;
                }
            });

            AddFlowInput("Break", (f) => { this.RemoveListener(); });
        }

        private void AddTriggerHelper(Entity entity)
        {
            if (ECSHelper.Instance.AvatarStash.Has(entity))
            {
                var avatarComp = ECSHelper.Instance.AvatarStash.Get(entity);
                var go = avatarComp.Spawn.Go;
                var colliders = go.GetComponentsInChildren<Collider>();
                for (int i = 0; i < colliders.Length; i++)
                {
                    var c = colliders[i];
                    if (this._onTriggerEnter.isConnected || this._onCatchObstacle.isConnected)
                    {
                        TriggerEnter triggerEnter = c.gameObject.GetAddComponent<TriggerEnter>();
                        triggerEnter.OnTriggerEnterAction = this.OnTriggerEnter;
                        triggerEnter.Init(entity);
                    }

                    if (this._onTriggerStay.isConnected)
                    {
                        TriggerStay triggerStay = c.gameObject.GetAddComponent<TriggerStay>();
                        triggerStay.OnTriggerStayAction = this.OnTriggerStay;
                        triggerStay.Init(entity);
                    }

                    if (this._onTriggerExit.isConnected)
                    {
                        TriggerExit triggerExit = c.gameObject.GetAddComponent<TriggerExit>();
                        triggerExit.OnTriggerExitAction = this.OnTriggerExit;
                        triggerExit.Init(entity);
                    }
                }
            }
            else
            {
                QUnity.Logger.LogError(
                    $"TriggerMulTagsNode AddTriggerHelper Error: Entity {entity.Id} not has AvatarComponent");
            }
        }

        private void OnTriggerEnter(Entity entity, Collider collider, object userData)
        {
            if (entity.IsAlive() && CheckEntity(entity, collider, out this._catchEntity))
            {
                this._tag = collider.tag;
                this._layer = collider.gameObject.layer;
                this._outFlow.Call(this._onTriggerEnter);
            }
            else if (this.CheckObstacle(collider) && this._judgeObstacle)
            {
                this._tag = collider.tag;
                this._layer = collider.gameObject.layer;
                this._resultCollider = collider;
                this._outFlow.Call(this._onCatchObstacle);
            }
        }


        private void OnTriggerStay(Entity entity, Collider collider, object userData)
        {
            if (CheckEntity(entity, collider, out this._catchEntity))
            {
                this._tag = collider.tag;
                this._layer = collider.gameObject.layer;
                this._outFlow.Call(this._onTriggerStay);
            }
        }


        private void OnTriggerExit(Entity entity, Collider collider, object userData)
        {
            if (CheckEntity(entity, collider, out this._catchEntity))
            {
                this._tag = collider.tag;
                this._layer = collider.gameObject.layer;
                this._outFlow.Call(this._onTriggerExit);
            }
        }


        private bool CheckObstacle(Collider collider)
        {
            if (collider == null) return false;
            if (collider.gameObject.layer == LayerMask.NameToLayer("Obstacle"))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 检查是否捕捉有效
        /// </summary>
        /// <param name="collider"></param>
        /// <returns></returns>
        private bool CheckEntity(Entity entity, Collider collider, out Entity outEntity)
        {
            outEntity = default;
            if (!entity.IsAlive()) return false;
            if (!ECSHelper.Instance.TriggerDataStash.Has(entity)) return false;

            //判断layer
            var triggerDataComp = ECSHelper.Instance.TriggerDataStash.Get(entity);
            if ((triggerDataComp.LayerMask & (1 << collider.gameObject.layer)) == 0) return false;
            if (triggerDataComp.Tags.Count > 0 && !triggerDataComp.Tags.Contains(collider.tag)) return false;
            var link = collider.GetComponentInParent<IElement>();
            if (link != null)
            {
                outEntity = link.Entity;
                if (!_eliminatMany)
                {
                    return outEntity.Id != _eliminatEntity.value.Id;
                }
                else if (_eliminatEntities.value != null)
                {
                    var ees = _eliminatEntities.value;
                    for (int i = 0; i < ees.Count; i++)
                    {
                        var eliminatEntity = ees[i];
                        if (outEntity.Id == eliminatEntity.Id) return false;
                    }

                    return true;
                }
            }

            return false;
        }


        private void RemoveListener()
        {
            var entity = this._entity.value;
            if (entity.IsAlive())
            {
                if (ECSHelper.Instance.AvatarStash.Has(entity))
                {
                    var avatarComp = ECSHelper.Instance.AvatarStash.Get(entity);
                    var go = avatarComp.Spawn.Go;
                    var colliders = go.GetComponentsInChildren<Collider>();
                    for (int i = 0; i < colliders.Length; i++)
                    {
                        var c = colliders[i];
                        if (this._onTriggerEnter.isConnected || this._onCatchObstacle.isConnected)
                        {
                            TriggerEnter triggerEnter = c.gameObject.GetComponent<TriggerEnter>();
                            triggerEnter?.Reset();
                        }

                        if (this._onTriggerStay.isConnected)
                        {
                            TriggerStay triggerStay = c.gameObject.GetComponent<TriggerStay>();
                            triggerStay?.Reset();
                        }

                        if (this._onTriggerExit.isConnected)
                        {
                            TriggerExit triggerExit = c.gameObject.GetComponent<TriggerExit>();
                            triggerExit?.Reset();
                        }
                    }
                }

                if (ECSHelper.Instance.TriggerDataStash.Has(entity))
                {
                    ECSHelper.Instance.TriggerDataStash.TryRemove(entity);
                }
            }
        }


        public override void OnGraphDissable()
        {
            this.RemoveListener();
        }
    }
}
