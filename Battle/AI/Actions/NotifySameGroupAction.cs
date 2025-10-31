using System.Collections.Generic;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Helpers;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("同组通知")]
    [Category("QUnity")]
    public class NotifySameGroupAction : BaseActionTask
    {
        [Name("组标签(留空则使用自身)")]
        public BBParameter<string> GroupTag = new BBParameter<string>("");
        [Name("最大通知数量(0为不限制)")]
        public BBParameter<int> MaxNotifyCount = 0;
        [Name("强制更新目标")]
        public BBParameter<bool> ForceUpdateTarget = false;
        [Name("最大通知距离(0为不限制)")]
        public BBParameter<float> MaxNotifyDistance = 0f;

        protected override string info => "通知同组实体更新目标";

        protected override void OnExecute()
        {
            var self = this.agent;

            if (!self.IsAlive() || ECSHelper.Instance.DieTagStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            if (!ECSHelper.Instance.TargetStash.Has(self))
            {
                this.EndAction(false);
                return;
            }

            var selfTargetComp = ECSHelper.Instance.TargetStash.Get(self);
            var sourceTarget = selfTargetComp.Target;
            if (!sourceTarget.IsAlive() || ECSHelper.Instance.DieTagStash.Has(sourceTarget))
            {
                this.EndAction(false);
                return;
            }

            string tag = GroupTag.value;
            if (string.IsNullOrEmpty(tag))
            {
                if (!ECSHelper.Instance.MonsterGroupTagStash.Has(self))
                {
                    this.EndAction(false);
                    return;
                }

                tag = ECSHelper.Instance.MonsterGroupTagStash.Get(self).Tag;
                if (string.IsNullOrEmpty(tag))
                {
                    this.EndAction(false);
                    return;
                }
            }

            if (!ECSHelper.Instance.PositionStash.Has(self))
            {
                this.EndAction(false);
                return;
            }
            var selfPos = ECSHelper.Instance.PositionStash.Get(self).position;

            var candidates = new List<(Entity e, float dist)>(16);
            var filter = ECSHelper.Instance.MonsterFilter;
            foreach (var e in filter)
            {
                if (e.Id == self.Id) continue;
                if (!e.IsAlive()) continue;
                if (ECSHelper.Instance.DieTagStash.Has(e)) continue;
                if (!ECSHelper.Instance.MonsterGroupTagStash.Has(e)) continue;
                var groupTag = ECSHelper.Instance.MonsterGroupTagStash.Get(e).Tag;
                if (groupTag != tag) continue;
                if (!ECSHelper.Instance.PositionStash.Has(e)) continue;

                if (!ForceUpdateTarget.value)
                {
                    if (ECSHelper.Instance.TargetStash.Has(e))
                    {
                        var tc = ECSHelper.Instance.TargetStash.Get(e).Target;
                        if (tc.IsAlive())
                        {
                            continue;
                        }
                    }
                }

                var pos = ECSHelper.Instance.PositionStash.Get(e).position;
                var dist = Vector3.Distance(selfPos, pos);

                if (MaxNotifyDistance.value == 0 || dist <= MaxNotifyDistance.value)
                    candidates.Add((e, dist));
            }

            if (candidates.Count == 0)
            {
                this.EndAction(false);
                return;
            }

            candidates.Sort((a, b) => a.dist.CompareTo(b.dist));
            Debug.LogError(candidates.Count);

            int limit = MaxNotifyCount.value;
            int updated = 0;
            for (int i = 0; i < candidates.Count; i++)
            {
                if (limit > 0 && updated >= limit) break;

                var entity = candidates[i].e;
                ref var targetComp = ref ECSHelper.Instance.TargetStash.AddOrGet(entity);
                targetComp.Target = sourceTarget;
                updated++;
            }

            this.EndAction(updated > 0);
        }
    }
}
