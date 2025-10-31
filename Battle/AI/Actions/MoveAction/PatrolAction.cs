using System;
using NodeCanvas.Framework;
using NXII.Battle.ECS;
using NXII.Battle.States;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("巡逻")]
    [Category("QUnity")]
    public class PatrolAction : BaseMoveAction
    {
        [Serializable]
        public enum ECenterType
        {
            BornPoint,
            CurrentPosition,
            TargetPosition,
            DesignatedPosition,
        }

        [Name("巡逻次数")] public BBParameter<int> PatrolCount = 0;
        [Name("每次停顿时间")] public BBParameter<float> WaitTime = 0f;
        [Name("完成动画")] public BBParameter<string> CompleteAnimationName = "";
        [Name("完成动画淡入时间")] public BBParameter<float> CompleteAnimationFadeInTime = 0.23f;
        [Name("循环 or 折返")] public BBParameter<bool> LoopOrReverse = false;
        [Name("找到目标是否中断巡逻")] public BBParameter<bool> FindTargetBreakPatrol = true;

        [SerializeField] private BBParameter<ECenterType> _centerType = ECenterType.BornPoint;
        [SerializeField] private BBParameter<Vector3> _designatedPosition;

        [Name("优先随机")] public BBParameter<bool> PriorityRandom = false;
        [Name("随机内半径")] public BBParameter<float> RandomInnerRadius = 0f;
        [Name("随机外半径")] public BBParameter<float> RandomOuterRadius = 5f;
        [Name("停止距离阈值")] public BBParameter<float> stopDistanceThreshold = 0.1f;

        protected override string info => $"巡逻 \n 巡逻次数:{PatrolCount} \n 每次停顿时间:{WaitTime}s \n 中心类型:{_centerType} \n 随机范围:{RandomInnerRadius}~{RandomOuterRadius}";

        protected override int GetTargetStateType()
        {
            return EStates.Patrol;
        }

        protected override void OnExecute()
        {
            base.OnExecute(); // 写入通用参数到黑板

            var self = this.agent;

            if (!ValidateComponents(self))
            {
                this.EndAction(false);
                return;
            }

            // 将所有参数写入黑板
            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                hsmComp.hsm.Blackboard.Set("patrolCount", PatrolCount.GetValue());
                hsmComp.hsm.Blackboard.Set("waitTime", WaitTime.GetValue());
                hsmComp.hsm.Blackboard.Set("completeAnimationName", CompleteAnimationName.GetValue());
                hsmComp.hsm.Blackboard.Set("completeAnimationFadeIn", CompleteAnimationFadeInTime.GetValue());
                hsmComp.hsm.Blackboard.Set("loopOrReverse", LoopOrReverse.GetValue());
                hsmComp.hsm.Blackboard.Set("findTargetBreakPatrol", FindTargetBreakPatrol.GetValue());
                hsmComp.hsm.Blackboard.Set("centerType", (int)_centerType.GetValue());
                hsmComp.hsm.Blackboard.Set("designatedPosition", _designatedPosition.GetValue());
                hsmComp.hsm.Blackboard.Set("priorityRandom", PriorityRandom.GetValue());
                hsmComp.hsm.Blackboard.Set("randomInnerRadius", RandomInnerRadius.GetValue());
                hsmComp.hsm.Blackboard.Set("randomOuterRadius", RandomOuterRadius.GetValue());
                hsmComp.hsm.Blackboard.Set("stopDistanceThreshold", stopDistanceThreshold.GetValue());

                // 切换到Patrol状态
                hsmComp.hsm.ChangeState(EStates.Patrol);
            }
        }

#if UNITY_EDITOR

        protected override void OnTaskInspectorGUI()
        {
            base.OnTaskInspectorGUI();

            UnityEngine.GUILayout.BeginVertical();

            _centerType = (BBParameter<ECenterType>)NodeCanvas.Editor.BBParameterEditor.ParameterField("巡逻中心", _centerType);
            if (_centerType.value == ECenterType.DesignatedPosition)
                _designatedPosition = (BBParameter<Vector3>)NodeCanvas.Editor.BBParameterEditor.ParameterField("指定目标点", _designatedPosition);

            UnityEngine.GUILayout.EndVertical();
        }

#endif
    }
}
