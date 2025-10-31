using System.Collections.Generic;
using System.Linq;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.BehaviourTrees
{
    [Name("简单优先选择器")]
    [Category("QUnity")]
    [ParadoxNotion.Design.Icon("Priority")]
    [Color("b3ff7f")]
    [Description("根据整数优先级选择子节点；在动态模式下，可被更高优先级的子节点打断并抢占执行。支持按启用条件过滤与权重加成，并可设置切换阈值(Δ)以避免频繁切换。")]
    public class SimplePrioritySelector : BTComposite
    {
        [System.Serializable]
        public class ChildPriority
        {
            public BBParameter<int> priority = new BBParameter<int>(0);

            public BBParameter<bool> enabled = new BBParameter<bool>(true);

            public BBParameter<float> weight = new BBParameter<float>(1f);
        }

        [SerializeField]
        private bool dynamic = false;

        // 新增：动态模式切换阈值(Δ)。当(最佳-当前) <= Δ 时保持当前运行的子节点，避免抖动。
        [SerializeField]
        private int minSwitchDelta = 0;

        [SerializeField]
        private List<ChildPriority> childrenMeta = new List<ChildPriority>();

        [System.NonSerialized]
        private int runningIndex = -1;

        public override void OnChildConnected(int index)
        {
            if (childrenMeta == null) { childrenMeta = new List<ChildPriority>(); }
            if (childrenMeta.Count < outConnections.Count)
            {
                childrenMeta.Insert(index, new ChildPriority());
            }
        }

        public override void OnChildDisconnected(int index)
        {
            if (childrenMeta != null && index >= 0 && index < childrenMeta.Count)
            {
                childrenMeta.RemoveAt(index);
            }
        }

        protected override Status OnExecute(Component agent, IBlackboard bb)
        {
            // 同步元数据尺寸
            SyncChildrenMeta();

            if (outConnections.Count == 0)
            {
                return Status.Failure;
            }

            // 基于当前帧构建候选视图：将启用与禁用分组
            var normal = new List<(int index, float priority)>();
            var fallback = new List<(int index, float priority)>();
            for (int i = 0; i < outConnections.Count; i++)
            {
                var meta = childrenMeta[i];
                bool en = (meta == null || meta.enabled == null) ? true : meta.enabled.value;
                float w = (meta != null && meta.weight != null) ? meta.weight.value : 1f;
                if (w < 0f) w = 0f; // 保底，避免负权导致反转
                float effective = (meta != null && meta.priority != null) ? meta.priority.value * w : 0f;

                if (en)
                {
                    normal.Add((i, effective));
                }
                else
                {
                    fallback.Add((i, effective));
                }
            }

            if (normal.Count == 0 && fallback.Count == 0)
            {
                // 无任何子节点（理论不达），或全部被过滤
                if (runningIndex != -1 && runningIndex < outConnections.Count)
                {
                    outConnections[runningIndex].Reset(true);
                }
                runningIndex = -1;
                return Status.Failure;
            }

            // 排序：启用的在前（按有效值降序、索引升序），禁用的在后（同样规则）
            normal.Sort((a, b) =>
            {
                int cmp = b.priority.CompareTo(a.priority);
                return cmp != 0 ? cmp : a.index.CompareTo(b.index);
            });
            fallback.Sort((a, b) =>
            {
                int cmp = b.priority.CompareTo(a.priority);
                return cmp != 0 ? cmp : a.index.CompareTo(b.index);
            });

            var priorityView = new List<(int index, float priority)>(normal.Count + fallback.Count);
            priorityView.AddRange(normal);
            priorityView.AddRange(fallback);

            if (dynamic)
            {
                return ExecuteDynamic(priorityView, agent, bb);
            }
            else
            {
                return ExecuteStatic(priorityView, agent, bb);
            }
        }

        private Status ExecuteDynamic(List<(int index, float priority)> priorityView, Component agent, IBlackboard bb)
        {
            // 当前运行子节点是否仍在候选视图中与其有效优先级
            int currentInViewIdx = priorityView.FindIndex(p => p.index == runningIndex);
            float currEff = currentInViewIdx >= 0 ? priorityView[currentInViewIdx].priority : float.NegativeInfinity;

            // 若当前运行的是“兜底（禁用）”子节点，则不可被打断：直接继续执行直到完成
            bool currentIsFallback = false;
            if (runningIndex != -1 && runningIndex < childrenMeta.Count)
            {
                var cm = childrenMeta[runningIndex];
                currentIsFallback = (cm != null && cm.enabled != null && !cm.enabled.value);
            }
            if (currentIsFallback)
            {
                var runningConn = outConnections[runningIndex];
                var status = runningConn.Execute(agent, bb);
                if (status == Status.Running)
                {
                    return Status.Running;
                }
                else if (status == Status.Success)
                {
                    runningIndex = -1;
                    return Status.Success;
                }
                // Failure：按顺序（启用优先、禁用在后）尝试其余候选
                for (int i = 0; i < priorityView.Count; i++)
                {
                    int nextIndex = priorityView[i].index;
                    if (nextIndex == runningIndex) { continue; }

                    var nextConn = outConnections[nextIndex];
                    var nextStatus = nextConn.Execute(agent, bb);
                    if (nextStatus == Status.Running)
                    {
                        runningIndex = nextIndex;
                        return Status.Running;
                    }
                    else if (nextStatus == Status.Success)
                    {
                        runningIndex = -1;
                        return Status.Success;
                    }
                }
                runningIndex = -1;
                return Status.Failure;
            }

            // 先尝试“更高优先级集合”：仅当 effCandidate > currEff + Δ 时才视为更高，且只考虑启用子节点
            var tried = new HashSet<int>();
            for (int i = 0; i < priorityView.Count; i++)
            {
                var cand = priorityView[i];
                var meta = childrenMeta[cand.index];
                bool candEnabled = (meta == null || meta.enabled == null) ? true : meta.enabled.value;
                if (!candEnabled) { continue; } // 禁用子节点不参与更高优先级抢占集合

                if (cand.priority > currEff + (float)minSwitchDelta)
                {
                    tried.Add(cand.index);
                    var candConn = outConnections[cand.index];
                    var candStatus = candConn.Execute(agent, bb);

                    if (candStatus == Status.Running)
                    {
                        // 抢占：重置当前运行中的连接（若存在且在运行中）
                        if (runningIndex != -1 && runningIndex < outConnections.Count)
                        {
                            var currentConn = outConnections[runningIndex];
                            if (currentConn.status == Status.Running)
                            {
                                currentConn.Reset(true);
                            }
                        }
                        runningIndex = cand.index;
                        return Status.Running;
                    }
                    else if (candStatus == Status.Success)
                    {
                        if (runningIndex != -1 && runningIndex < outConnections.Count)
                        {
                            var currentConn = outConnections[runningIndex];
                            if (currentConn.status == Status.Running)
                            {
                                currentConn.Reset(true);
                            }
                        }
                        runningIndex = -1;
                        return Status.Success;
                    }
                    // Failure 则继续尝试下一个更高优先级候选
                }
            }

            // 若所有更高优先级候选均返回 Failure：若当前运行子节点仍可用，则继续执行它
            if (currentInViewIdx >= 0 && runningIndex != -1)
            {
                var runningConn = outConnections[runningIndex];
                var status = runningConn.Execute(agent, bb);
                if (status == Status.Running)
                {
                    return Status.Running;
                }
                else if (status == Status.Success)
                {
                    runningIndex = -1;
                    return Status.Success;
                }
                // 否则 Failure，落入回退阶段
            }

            // 顺序回退尝试：按有效优先级从高到低遍历剩余候选（排除已尝试的更高候选与当前运行索引）
            for (int i = 0; i < priorityView.Count; i++)
            {
                int nextIndex = priorityView[i].index;
                if (nextIndex == runningIndex) { continue; }
                if (tried.Contains(nextIndex)) { continue; }

                var nextConn = outConnections[nextIndex];
                var nextStatus = nextConn.Execute(agent, bb);

                if (nextStatus == Status.Running)
                {
                    runningIndex = nextIndex;
                    return Status.Running;
                }
                else if (nextStatus == Status.Success)
                {
                    runningIndex = -1;
                    return Status.Success;
                }
                // Failure 则继续尝试下一个候选
            }

            runningIndex = -1;
            return Status.Failure;
        }

        private Status ExecuteStatic(List<(int index, float priority)> priorityView, Component agent, IBlackboard bb)
        {
            if (runningIndex == -1)
            {
                runningIndex = priorityView[0].index;
            }

            var runningConnection = outConnections[runningIndex];
            var status = runningConnection.Execute(agent, bb);

            if (status == Status.Running)
            {
                return Status.Running;
            }
            else if (status == Status.Success)
            {
                runningIndex = -1;
                return Status.Success;
            }
            else // Status.Failure
            {
                // 在有效优先级视图中找到当前运行索引位置
                int currentPriorityIndex = -1;
                for (int i = 0; i < priorityView.Count; i++)
                {
                    if (priorityView[i].index == runningIndex)
                    {
                        currentPriorityIndex = i;
                        break;
                    }
                }

                // 依次尝试剩余候选
                for (int i = currentPriorityIndex + 1; i < priorityView.Count; i++)
                {
                    int nextIndex = priorityView[i].index;
                    runningIndex = nextIndex;
                    var nextConnection = outConnections[nextIndex];
                    var nextStatus = nextConnection.Execute(agent, bb);

                    if (nextStatus == Status.Running)
                    {
                        return Status.Running;
                    }
                    else if (nextStatus == Status.Success)
                    {
                        runningIndex = -1;
                        return Status.Success;
                    }
                    // 失败则继续
                }

                runningIndex = -1;
                return Status.Failure;
            }
        }

        protected override void OnReset()
        {
            if (runningIndex != -1 && runningIndex < outConnections.Count)
            {
                outConnections[runningIndex].Reset(true);
            }
            runningIndex = -1;
        }

        private void SyncChildrenMeta()
        {
            while (childrenMeta.Count < outConnections.Count)
            {
                childrenMeta.Add(new ChildPriority());
            }

            while (childrenMeta.Count > outConnections.Count)
            {
                childrenMeta.RemoveAt(childrenMeta.Count - 1);
            }
        }

#if UNITY_EDITOR

        public override string GetConnectionInfo(int i)
        {
            var hasMeta = childrenMeta != null && i >= 0 && i < childrenMeta.Count;
            if (!hasMeta) { return "无"; }
            var meta = childrenMeta[i];
            int p = meta.priority != null ? meta.priority.value : 0;
            float w = meta.weight != null ? meta.weight.value : 1f;
            bool en = meta.enabled != null ? meta.enabled.value : true;
            float eff = en ? p * Mathf.Max(0f, w) : 0f;
            var childName = (outConnections != null && i < outConnections.Count && outConnections[i].targetNode != null)
                ? outConnections[i].targetNode.name
                : ("子节点 " + i.ToString());
            var prefix = en ? string.Empty : "[已禁用] ";
            return string.Format("<size=12><b>{0}{1}</b></size>\nP(基础):{2}  W(权重):{3:0.##}\n<b>有效值:{4:0.##}</b>", prefix, childName, p, w, eff);
        }

        protected override void OnNodeGUI()
        {
            if (dynamic) { GUILayout.Label("<b>动态</b>"); }
        }

        protected override void OnNodeInspectorGUI()
        {
            SyncChildrenMeta();

            dynamic = UnityEditor.EditorGUILayout.Toggle(
                new GUIContent("动态模式", "开启后持续评估优先级，可被更高优先级子节点打断并抢占。"), dynamic);
            if (dynamic)
            {
                minSwitchDelta = UnityEditor.EditorGUILayout.IntField(
                    new GUIContent("切换阈值 Δ", "仅当（最佳 - 当前）> Δ 时才切换，避免频繁抖动。"), minSwitchDelta);
            }

            EditorUtils.Separator();
            EditorUtils.CoolLabel("子节点");

            if (outConnections.Count == 0)
            {
                UnityEditor.EditorGUILayout.HelpBox("请先连接子节点", UnityEditor.MessageType.Info);
                return;
            }

            var options = new EditorUtils.ReorderableListOptions();
            options.allowAdd = false;
            options.allowRemove = false;
            EditorUtils.ReorderableList(childrenMeta, options, (i, picked) =>
            {
                var meta = childrenMeta[i];
                GUILayout.BeginVertical("box");
                var childName = outConnections[i].targetNode != null ? outConnections[i].targetNode.name : ("子节点 " + i.ToString());
                UnityEditor.EditorGUILayout.LabelField(childName, UnityEditor.EditorStyles.boldLabel);

                meta.enabled = (BBParameter<bool>)NodeCanvas.Editor.BBParameterEditor.ParameterField(
                    EditorUtils.GetTempContent("启用", null, "为假：该子节点作为兜底参与（最低优先级），一旦运行将不会被其他子节点打断。"), meta.enabled, false);

                bool enNow = meta.enabled != null ? meta.enabled.value : true;

                UnityEditor.EditorGUI.BeginDisabledGroup(!enNow);
                meta.priority = (BBParameter<int>)NodeCanvas.Editor.BBParameterEditor.ParameterField(
                    EditorUtils.GetTempContent("优先级", null, "基础整数优先级。"), meta.priority, false);

                meta.weight = (BBParameter<float>)NodeCanvas.Editor.BBParameterEditor.ParameterField(
                    EditorUtils.GetTempContent("权重", null, "对基础优先级的倍率，最终有效优先级 = 优先级 * max(0, 权重)。"), meta.weight, false);
                UnityEditor.EditorGUI.EndDisabledGroup();

                int p = meta.priority != null ? meta.priority.value : 0;
                float w = meta.weight != null ? meta.weight.value : 1f;
                bool en = enNow;
                float eff = en ? p * Mathf.Max(0f, w) : 0f;
                UnityEditor.EditorGUILayout.LabelField("有效优先级", eff.ToString("0.##"));

                GUILayout.EndVertical();
            });
        }

#endif
    }
}
