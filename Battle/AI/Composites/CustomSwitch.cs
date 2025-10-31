using System.Collections.Generic;
using NodeCanvas.Framework;
using NodeCanvas.Framework.Internal;
using ParadoxNotion.Design;
using UnityEngine;

namespace NodeCanvas.BehaviourTrees
{
    [Name("自定义开关选择器")]
    [Category("QUnity")]
    [ParadoxNotion.Design.Icon("IndexSwitcher")]
    [Color("b3ff7f")]
    [Description("根据指定的 int 或 enum 值，执行匹配的子节点。支持为每个子节点手动配置对应的 case 值。")]
    public class CustomSwitch : BTComposite
    {
        public enum CaseSelectionMode
        {
            IntBased = 0,
            EnumBased = 1
        }

        [System.Serializable]
        public class ChildCaseMapping
        {
            [Tooltip("该子节点对应的整数值")] public BBParameter<int> intValue = new BBParameter<int>(0);

            [Tooltip("该子节点对应的枚举值")] [BlackboardOnly]
            public BBObjectParameter enumValue = new BBObjectParameter(typeof(System.Enum));

            [Tooltip("子节点的显示名称（可选）")] public string description = "";
        }

        [Tooltip("如果为 true，当 case 值改变时会立即中断当前运行的子节点并执行新的子节点")]
        public bool dynamic = false;

        [Tooltip("选择模式：基于整数还是基于枚举")] public CaseSelectionMode selectionMode = CaseSelectionMode.IntBased;

        [ShowIf("selectionMode", 0)] [Tooltip("当前要匹配的整数值")]
        public BBParameter<int> currentIntCase = new BBParameter<int>(0);

        [ShowIf("selectionMode", 1)] [BlackboardOnly] [Tooltip("当前要匹配的枚举值")]
        public BBObjectParameter currentEnumCase = new BBObjectParameter(typeof(System.Enum));

        [Tooltip("当没有匹配的子节点时是否返回 Failure")] public bool returnFailureOnNoMatch = true;

        [SerializeField] private List<ChildCaseMapping> childrenCaseMappings = new List<ChildCaseMapping>();

        [System.NonSerialized] private int runningIndex = -1;

        [System.NonSerialized] private Dictionary<int, int> intCaseToIndexMap;

        [System.NonSerialized] private Dictionary<int, int> enumCaseToIndexMap;

        public override void OnChildConnected(int index)
        {
            if (childrenCaseMappings == null)
            {
                childrenCaseMappings = new List<ChildCaseMapping>();
            }

            if (childrenCaseMappings.Count < outConnections.Count)
            {
                var mapping = new ChildCaseMapping();
                mapping.intValue = new BBParameter<int>(index); // 默认使用索引作为值
                childrenCaseMappings.Insert(index, mapping);
            }
        }

        public override void OnChildDisconnected(int index)
        {
            if (childrenCaseMappings != null && index >= 0 && index < childrenCaseMappings.Count)
            {
                childrenCaseMappings.RemoveAt(index);
            }
        }

        public override void OnGraphStarted()
        {
            RebuildCaseMappings();
        }

        protected override Status OnExecute(Component agent, IBlackboard blackboard)
        {
            SyncChildrenMeta();

            if (outConnections.Count == 0)
            {
                return Status.Optional;
            }

            // 重建映射（如果需要）
            if (intCaseToIndexMap == null || enumCaseToIndexMap == null)
            {
                RebuildCaseMappings();
            }

            int targetIndex = -1;

            // 确定目标索引
            if (status == Status.Resting || dynamic)
            {
                if (selectionMode == CaseSelectionMode.IntBased)
                {
                    int currentCase = currentIntCase.value;
                    if (intCaseToIndexMap.ContainsKey(currentCase))
                    {
                        targetIndex = intCaseToIndexMap[currentCase];
                    }
                }
                else // EnumBased
                {
                    if (currentEnumCase.value != null)
                    {
                        int enumIntValue = (int)currentEnumCase.value;
                        if (enumCaseToIndexMap.ContainsKey(enumIntValue))
                        {
                            targetIndex = enumCaseToIndexMap[enumIntValue];
                        }
                    }
                }

                // 如果找不到匹配的索引
                if (targetIndex < 0 || targetIndex >= outConnections.Count)
                {
                    if (runningIndex >= 0 && runningIndex < outConnections.Count)
                    {
                        outConnections[runningIndex].Reset();
                    }

                    runningIndex = -1;
                    return returnFailureOnNoMatch ? Status.Failure : Status.Optional;
                }

                // 如果目标改变，重置之前运行的节点
                if (runningIndex != targetIndex && runningIndex >= 0 && runningIndex < outConnections.Count)
                {
                    outConnections[runningIndex].Reset();
                }

                runningIndex = targetIndex;
            }
            else
            {
                targetIndex = runningIndex;
            }

            // 执行目标节点
            if (targetIndex >= 0 && targetIndex < outConnections.Count)
            {
                status = outConnections[targetIndex].Execute(agent, blackboard);

                if (status != Status.Running)
                {
                    runningIndex = -1;
                }

                return status;
            }

            return returnFailureOnNoMatch ? Status.Failure : Status.Optional;
        }

        protected override void OnReset()
        {
            if (runningIndex >= 0 && runningIndex < outConnections.Count)
            {
                outConnections[runningIndex].Reset(true);
            }

            runningIndex = -1;
        }

        private void RebuildCaseMappings()
        {
            intCaseToIndexMap = new Dictionary<int, int>();
            enumCaseToIndexMap = new Dictionary<int, int>();

            for (int i = 0; i < childrenCaseMappings.Count && i < outConnections.Count; i++)
            {
                var mapping = childrenCaseMappings[i];
                if (mapping == null) continue;

                if (selectionMode == CaseSelectionMode.IntBased)
                {
                    int intVal = mapping.intValue != null ? mapping.intValue.value : i;
                    if (!intCaseToIndexMap.ContainsKey(intVal))
                    {
                        intCaseToIndexMap[intVal] = i;
                    }
                }
                else // EnumBased
                {
                    if (mapping.enumValue != null && mapping.enumValue.value != null)
                    {
                        int enumIntVal = (int)mapping.enumValue.value;
                        if (!enumCaseToIndexMap.ContainsKey(enumIntVal))
                        {
                            enumCaseToIndexMap[enumIntVal] = i;
                        }
                    }
                }
            }
        }

        private void SyncChildrenMeta()
        {
            while (childrenCaseMappings.Count < outConnections.Count)
            {
                var mapping = new ChildCaseMapping();
                mapping.intValue = new BBParameter<int>(childrenCaseMappings.Count);
                childrenCaseMappings.Add(mapping);
            }

            while (childrenCaseMappings.Count > outConnections.Count)
            {
                childrenCaseMappings.RemoveAt(childrenCaseMappings.Count - 1);
            }
        }

#if UNITY_EDITOR

        public override string GetConnectionInfo(int i)
        {
            var hasMeta = childrenCaseMappings != null && i >= 0 && i < childrenCaseMappings.Count;
            if (!hasMeta)
            {
                return i.ToString();
            }

            var mapping = childrenCaseMappings[i];
            var childName = (outConnections != null && i < outConnections.Count && outConnections[i].targetNode != null)
                ? outConnections[i].targetNode.name
                : ("子节点 " + i.ToString());

            if (selectionMode == CaseSelectionMode.IntBased)
            {
                int intVal = mapping.intValue != null ? mapping.intValue.value : i;
                string desc = !string.IsNullOrEmpty(mapping.description) ? $" ({mapping.description})" : "";
                return $"<b>Case {intVal}</b>{desc}\n<size=10>{childName}</size>";
            }
            else // EnumBased
            {
                if (mapping.enumValue != null && mapping.enumValue.value != null)
                {
                    string enumName = mapping.enumValue.value.ToString();
                    string desc = !string.IsNullOrEmpty(mapping.description) ? $" ({mapping.description})" : "";
                    return $"<b>{enumName}</b>{desc}\n<size=10>{childName}</size>";
                }

                return $"<color=red>未设置枚举</color>\n<size=10>{childName}</size>";
            }
        }

        protected override void OnNodeGUI()
        {
            if (dynamic)
            {
                GUILayout.Label("<b>动态</b>");
            }

            if (selectionMode == CaseSelectionMode.IntBased)
            {
                GUILayout.Label("当前值: " + currentIntCase.ToString());
            }
            else
            {
                GUILayout.Label("当前枚举: " + (currentEnumCase.value != null ? currentEnumCase.value.ToString() : "null"));
            }
        }

        protected override void OnNodeInspectorGUI()
        {
            SyncChildrenMeta();

            dynamic = UnityEditor.EditorGUILayout.Toggle(
                new GUIContent("动态模式", "开启后，当 case 值改变时会立即中断当前运行的子节点"), dynamic);

            selectionMode = (CaseSelectionMode)UnityEditor.EditorGUILayout.EnumPopup(
                new GUIContent("选择模式", "基于整数或枚举值进行匹配"), selectionMode);

            if (selectionMode == CaseSelectionMode.IntBased)
            {
                currentIntCase = (BBParameter<int>)NodeCanvas.Editor.BBParameterEditor.ParameterField(
                    EditorUtils.GetTempContent("当前整数值", null, "要匹配的整数值"), currentIntCase, false);
            }
            else
            {
                currentEnumCase = (BBObjectParameter)NodeCanvas.Editor.BBParameterEditor.ParameterField(
                    EditorUtils.GetTempContent("当前枚举值", null, "要匹配的枚举值"), currentEnumCase, false);
            }

            returnFailureOnNoMatch = UnityEditor.EditorGUILayout.Toggle(
                new GUIContent("无匹配返回失败", "当没有找到匹配的子节点时返回 Failure，否则返回 Optional"), returnFailureOnNoMatch);

            EditorUtils.Separator();
            EditorUtils.CoolLabel("子节点映射配置");

            if (outConnections.Count == 0)
            {
                UnityEditor.EditorGUILayout.HelpBox("请先连接子节点", UnityEditor.MessageType.Info);
                return;
            }

            var options = new EditorUtils.ReorderableListOptions();
            options.allowAdd = false;
            options.allowRemove = false;
            EditorUtils.ReorderableList(childrenCaseMappings, options, (i, picked) =>
            {
                if (i >= childrenCaseMappings.Count) return;
                var mapping = childrenCaseMappings[i];

                GUILayout.BeginVertical("box");
                var childName = outConnections[i].targetNode != null
                    ? outConnections[i].targetNode.name
                    : ("子节点 " + i.ToString());
                UnityEditor.EditorGUILayout.LabelField($"【索引 {i}】 {childName}", UnityEditor.EditorStyles.boldLabel);

                if (selectionMode == CaseSelectionMode.IntBased)
                {
                    mapping.intValue = (BBParameter<int>)NodeCanvas.Editor.BBParameterEditor.ParameterField(
                        EditorUtils.GetTempContent("匹配整数值", null, "当前值等于此整数时执行该子节点"), mapping.intValue, false);
                }
                else
                {
                    mapping.enumValue = (BBObjectParameter)NodeCanvas.Editor.BBParameterEditor.ParameterField(
                        EditorUtils.GetTempContent("匹配枚举值", null, "当前枚举等于此值时执行该子节点"), mapping.enumValue, false);
                }

                mapping.description = UnityEditor.EditorGUILayout.TextField(
                    new GUIContent("描述（可选）", "子节点的描述信息"), mapping.description);

                GUILayout.EndVertical();
            });

            // 显示映射预览
            EditorUtils.Separator();
            EditorUtils.CoolLabel("映射预览");
            GUILayout.BeginVertical("box");

            if (selectionMode == CaseSelectionMode.IntBased)
            {
                var tempMap = new Dictionary<int, List<int>>();
                for (int i = 0; i < childrenCaseMappings.Count && i < outConnections.Count; i++)
                {
                    var mapping = childrenCaseMappings[i];
                    int intVal = mapping.intValue != null ? mapping.intValue.value : i;
                    if (!tempMap.ContainsKey(intVal))
                    {
                        tempMap[intVal] = new List<int>();
                    }

                    tempMap[intVal].Add(i);
                }

                foreach (var kvp in tempMap)
                {
                    string indices = string.Join(", ", kvp.Value);
                    var style = kvp.Value.Count > 1
                        ? new GUIStyle(GUI.skin.label) { normal = { textColor = Color.red } }
                        : GUI.skin.label;
                    GUILayout.Label($"整数 {kvp.Key} → 子节点 [{indices}]", style);
                    if (kvp.Value.Count > 1)
                    {
                        UnityEditor.EditorGUILayout.HelpBox("警告：多个子节点映射到同一个整数值！只有第一个会被执行。",
                            UnityEditor.MessageType.Warning);
                    }
                }
            }
            else
            {
                var tempMap = new Dictionary<string, List<int>>();
                for (int i = 0; i < childrenCaseMappings.Count && i < outConnections.Count; i++)
                {
                    var mapping = childrenCaseMappings[i];
                    if (mapping.enumValue != null && mapping.enumValue.value != null)
                    {
                        string enumStr = mapping.enumValue.value.ToString();
                        if (!tempMap.ContainsKey(enumStr))
                        {
                            tempMap[enumStr] = new List<int>();
                        }

                        tempMap[enumStr].Add(i);
                    }
                    else
                    {
                        string key = "<未设置>";
                        if (!tempMap.ContainsKey(key))
                        {
                            tempMap[key] = new List<int>();
                        }

                        tempMap[key].Add(i);
                    }
                }

                foreach (var kvp in tempMap)
                {
                    string indices = string.Join(", ", kvp.Value);
                    var style = kvp.Value.Count > 1 || kvp.Key == "<未设置>"
                        ? new GUIStyle(GUI.skin.label) { normal = { textColor = Color.red } }
                        : GUI.skin.label;
                    GUILayout.Label($"{kvp.Key} → 子节点 [{indices}]", style);
                    if (kvp.Value.Count > 1)
                    {
                        UnityEditor.EditorGUILayout.HelpBox("警告：多个子节点映射到同一个枚举值！只有第一个会被执行。",
                            UnityEditor.MessageType.Warning);
                    }
                }
            }

            GUILayout.EndVertical();
        }
#endif
    }
}
