using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.Pool;
using QkFramework.Tags;
using QkFramework.Utils;
using QkFramework.Utils.DataTypes;
using Scellecs.Morpeh;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using NXII.Battle.ECS;
using UnityEngine;

namespace NXII.Battle.Controls
{
    public class BuffInfo
    {
        public Entity FireEntity; //释放者

        /// <summary>
        /// 唯一id
        /// </summary>
        public long ID;

        public string Name;

        public int BaseAtk;

        public float CritF;
        public float CritDamageF;

        public float Time; //策划要的额外参数
        public int Count; //策划要的额外参数

        /// <summary>
        /// 开始时间
        /// </summary>
        public float StartTime;

        public float Duration;
        public float Interval;
        public BuffFlowController FlowController;
        public ISpawnGameObject Spawn;
    }

    /// <summary>
    /// Buff控制器
    /// </summary>
    public class BuffController : DisposableObject
    {
        private Entity _entity;
        private DictionaryList<string, List<BuffInfo>> _buffs = new();

        [Inject] public IReferencePoolSystem PoolSystem { get; set; }

        private long _netID = 0;
        private long _guidHash = 0;

        public BuffController(uint netID, Entity entity)
        {
            QUnity.That.Inject(this);
            this._netID = netID * 100000;
            this._guidHash = 0;
            this._entity = entity;
        }

        /// <summary>
        /// check tag
        /// </summary>
        /// <param name="tagContainer"></param>
        /// <param name="isAnd">true:与,false:或</param>
        /// <returns></returns>
        public int CheckTag(QKTagContainer tagContainer, bool isAnd = false)
        {
            int result = 0;
            foreach (var buffs in this._buffs)
            {
                foreach (var buff in buffs)
                {
                    if (buff.FlowController == null) continue;
                    if (isAnd)
                    {
                        if (buff.FlowController.tags.Contains(tagContainer))
                        {
                            result++;
                        }
                    }
                    else
                    {
                        foreach (var tag in tagContainer.Tags)
                        {
                            if (buff.FlowController.tags.ContainsTag(tag))
                            {
                                result++;
                                return result;
                            }
                        }
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 获取唯一Id
        /// </summary>
        /// <returns></returns>
        private long GenGuiId()
        {
            return this._netID += ++this._guidHash;
        }


        /// <summary>
        /// 是否包含指定名称的Buff
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool ContainsBuff(string name)
        {
            return this._buffs.ContainsKey(name);
        }

        /// <summary>
        /// 获取指定名称的Buff数量
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public int GetBuffCount(string name)
        {
            return this._buffs.TryGetValue(name)?.Count ?? 0;
        }

        /// <summary>
        /// 添加Buff
        /// </summary>
        /// <param name="fireEntity"></param>
        /// <param name="name"></param>
        /// <param name="baseAtk"></param>
        /// <param name="overlayType"></param>
        /// <param name="duration"></param>
        /// <param name="interval"></param>
        public async void AddBuff(Entity fireEntity, string name, float duration, float interval, int baseAtk,
            float critF,
            float critDamageF, float time, int count, Action<long> onComplete,
            BuffOverlayType overlayType = BuffOverlayType.Replace)
        {
            string asset = $"Buffs/{name}.prefab";
            var spawn = await PoolSystem.SpawnAsync(asset);
            Guard.RequireNotNull(spawn, $"不存在的buff资源：{asset}");

            if (!this._entity.IsAlive() || ECSHelper.Instance.DieTagStash.Has(this._entity))
            {
                QUnity.Logger.LogError($"{this._entity.Id} 添加buff失败，因为该角色已死亡");
                spawn.Restore();
                onComplete(0);
                return;
            }

            var newBuff = spawn.Go.GetComponent<BuffFlowController>();

            //判断buff是否被阻止添加
            foreach (var buffs in this._buffs)
            {
                if (buffs.Count > 0)
                {
                    var buff = buffs[0];
                    if (buff.FlowController.blockToAddTags.Contains(newBuff.tags))
                    {
                        //新的buff 被阻止 无法添加
                        spawn.Restore();
                        onComplete(0);
                        return;
                    }
                }
            }

            //判断此buff添加后，是否有buff会被移除
            this.RemoveBlockTagBuff(newBuff);

            BuffInfo buffInfo = null;
            if (overlayType != BuffOverlayType.None)
            {
                //判断buff 是否已经存在
                var buffs = this._buffs.TryGetValue(name);
                if (buffs is { Count: > 0 })
                {
                    buffInfo = buffs[0];
                    if (buffInfo != null)
                    {
                        if (overlayType == BuffOverlayType.Replace)
                        {
                            buffInfo.StartTime = Time.time;
                        }
                        else if (overlayType == BuffOverlayType.Add)
                        {
                            buffInfo.Duration += duration;
                        }

                        buffInfo.Interval = interval;
                        spawn.Restore(); //已存在 回收新的buff
                        onComplete(buffInfo.ID);
                        return;
                    }
                }
            }

            buffInfo = new BuffInfo()
            {
                FireEntity = fireEntity,
                Name = name,
                Duration = duration,
                Interval = interval,
                FlowController = newBuff,
                Spawn = spawn,
                StartTime = Time.time,
                BaseAtk = baseAtk,
                CritF = critF,
                CritDamageF = critDamageF,
                Time = time,
                Count = count,
                ID = this.GenGuiId()
            };
            //添加
            newBuff.Init(this._entity, buffInfo);
            if (!this._buffs.ContainsKey(name))
            {
                this._buffs.Add(name, new());
            }

            var self = _entity;
            if (ECSHelper.Instance.EventStash.Has(self))
            {
                var eventComp = ECSHelper.Instance.EventStash.Get(self);
                eventComp.dispatcher.Publish(this, new BattleEventDefine.AddBufferEvent()
                {
                    BuffController = this,
                    BuffInfo = buffInfo
                });
            }

            var v = this._buffs.GetValue(name);
            v.Add(buffInfo);

            //解决事件嵌套问题，延迟一帧触发
            await UniTask.Yield();
            if (v.Contains(buffInfo))
            {
                this.Fire(buffInfo);
            }

            onComplete(buffInfo.ID);
        }


        /// <summary>
        /// 判断此buff添加后，是否有buff会被移除
        /// </summary>
        /// <param name="newBuff"></param>
        private void RemoveBlockTagBuff(BuffFlowController newBuff)
        {
            for (int i = this._buffs.Count - 1; i >= 0; i--)
            {
                var buffs = this._buffs[i];
                for (int j = buffs.Count - 1; j >= 0; j--)
                {
                    var buff = buffs[j];
                    if (buff.FlowController.addToRemoveTags.Contains(newBuff.tags))
                    {
                        this.ReleaseBuff(buff);
                        buffs.RemoveAt(j);
                    }
                }
            }
        }

        private void Fire(BuffInfo buffInfo)
        {
            buffInfo.StartTime = Time.time;
            buffInfo.FlowController.Fire();
        }

        /// <summary>
        /// 移除buff
        /// </summary>
        /// <param name="name"></param>
        public void RemoveBuff(string name)
        {
            var buffs = this._buffs.TryGetValue(name);
            if (buffs is not { Count: > 0 }) return;

            for (int i = buffs.Count - 1; i >= 0; i--)
            {
                var buff = buffs[i];
                this.ReleaseBuff(buff);
                buffs.RemoveAt(i);
            }

            this._buffs.Remove(name);
        }

        /// <summary>
        /// 移除buff
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id">唯一id</param>
        public void RemoveBuff(string name, long id)
        {
            var buffs = this._buffs.TryGetValue(name);
            if (buffs == null) return;
            for (int i = buffs.Count - 1; i >= 0; i--)
            {
                var buff = buffs[i];
                if (string.Equals(buff.ID, id))
                {
                    this.ReleaseBuff(buff);
                    buffs.RemoveAt(i);
                    if (buffs.Count == 0)
                    {
                        this._buffs.Remove(name);
                    }

                    return;
                }
            }
        }

        /// <summary>
        /// 移除buff
        /// </summary>
        /// <param name="name"></param>
        /// <param name="id">唯一id</param>
        public void RemoveBuff(long id)
        {
            if (_buffs is not { Count: > 0 })
            {
                QUnity.Logger.LogError($"[RemoveBuff] 错误，Buff数量为0");
                return;
            }

            foreach (var buffs in _buffs)
            {
                for (int i = buffs.Count - 1; i >= 0; i--)
                {
                    var buff = buffs[i];
                    if (string.Equals(buff.ID, id))
                    {
                        this.ReleaseBuff(buff);
                        buffs.RemoveAt(i);
                        if (buffs.Count == 0)
                        {
                            this._buffs.Remove(buff.Name);
                        }

                        return;
                    }
                }
            }
        }

        /// <summary>
        /// 释放buff
        /// </summary>
        /// <param name="buff"></param>
        private void ReleaseBuff(BuffInfo buff)
        {
            if (buff == null) return;
            try
            {
                if (buff.FlowController != null)
                {
                    buff.FlowController.InterruptStop();
                    buff.FlowController.Release();
                    var self = _entity;
                    if (self.IsAlive() && ECSHelper.Instance.EventStash.Has(self))
                    {
                        var eventComp = ECSHelper.Instance.EventStash.Get(self);
                        eventComp.dispatcher.Publish<BattleEventDefine.RemoveBufferEvent>(this,
                            new BattleEventDefine.RemoveBufferEvent()
                            {
                                BufferID = buff.ID
                            });
                    }
                }
            }
            catch (Exception ex)
            {
                QUnity.Logger.LogError($"移除buff{buff.Spawn.Go.name}失败：{ex}");
            }
            finally
            {
                buff.Spawn.Restore();
            }
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                //销毁，释放资源
                for (int i = this._buffs.Count - 1; i >= 0; i--)
                {
                    var buffs = this._buffs[i];
                    for (int j = buffs.Count - 1; j >= 0; j--)
                    {
                        var buff = buffs[j];
                        this.ReleaseBuff(buff);
                        buffs.RemoveAt(j);
                    }
                }

                this._buffs.Clear();
            }

            base.Dispose(disposing);
        }

        public void Update()
        {
            for (int i = this._buffs.Count - 1; i >= 0; i--)
            {
                var buffs = this._buffs[i];

                for (int j = buffs.Count - 1; j >= 0; j--)
                {
                    var buff = buffs[j];
                    if (buff.FlowController.State == RuningState.Stopped)
                    {
                        //已被buff内部逻辑 主动停止
                        this.ReleaseBuff(buff);
                        buffs.RemoveAt(j);
                        if (buffs.Count == 0)
                        {
                            this._buffs.Remove(buff.Name);
                        }

                        continue;
                    }

                    if (Time.time - buff.StartTime > buff.Duration)
                    {
                        //时间到，移除
                        this.ReleaseBuff(buff);
                        buffs.RemoveAt(j);
                        if (buffs.Count == 0)
                        {
                            this._buffs.Remove(buff.Name);
                        }

                        continue;
                    }

                    if (buff.Interval > 0)
                    {
                        //间隔时间到，触发
                        if (Time.time - buff.StartTime > buff.Interval)
                        {
                            this.Fire(buff);
                        }
                    }

                    buff.FlowController.ManualUpdate();
                }
            }
        }
    }
}
