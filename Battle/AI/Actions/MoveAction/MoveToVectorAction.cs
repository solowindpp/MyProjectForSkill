using System.Collections.Generic;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.Scenes;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;
using NXII.Battle.States;
using GameMain.Scripts.NXII.Helpers;
using UnityEngine.AI;
using NXII.ECS.Enums;

namespace GameMain.Scripts.NXII.Battle.AI.Actions
{
    [Name("移动至目标点")]
    [Category("QUnity")]
    public class MoveToVectorAction : BaseMoveAction
    {
        [Name("目标位置")] public BBParameter<List<Vector3>> TargetVector = new ();
        [Name("移动速度")] public BBParameter<float> speed = 0f;
        [Name("停止距离阈值")] public BBParameter<float> stopDistanceThreshold = 0.1f;
        [Name("旋转朝向目标")] public BBParameter<bool> rotateToTarget = false;
        [Name("超时(秒)")] public BBParameter<float> timeThreshold = 10f;
        [Name("完成后对齐角度")] public BBParameter<bool> faceOnSuccess = false;

        [SerializeField] private Vector3 _successFacingDirection = default;
        [SerializeField] private float _angleFinishThreshold = 0.1f;
        private bool _isFinishedMove;
        private Vector3 _targetPosition;
        private float _startTime;

        protected override string info => "移动至目标点";

        protected override int GetTargetStateType()
        {
            return EStates.MoveToVector;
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

            // 计算目标位置（保留原有逻辑）
            var targetPos = default(Vector3);
            if (!ECSHelper.Instance.GroupStash.Has(self) || TargetVector.value.Count <= 0)
            {
                targetPos = TargetVector.value[0];
            }
            else if (ECSHelper.Instance.GroupStash.Has(self))
            {
                var groupComp = ECSHelper.Instance.GroupStash.Get(self);
                if (groupComp.index > TargetVector.value.Count - 1 || groupComp.index < 0)
                {
                    EndAction(false);
                    return;
                }

                targetPos = TargetVector.value[groupComp.index];
            }
            else
            {
                EndAction(false);
                return;
            }

            var targetPosition = ChapterController.Instance.TransformAreaPoint(targetPos);
            if (NavMesh.SamplePosition(targetPosition, out var hit, 10, NavMesh.AllAreas))
            {
                targetPosition = hit.position;
            }
            else
            {
                EndAction(false);
                return;
            }

            // 将所有参数写入黑板
            if (ECSHelper.Instance.HsmStash.Has(self))
            {
                var hsmComp = ECSHelper.Instance.HsmStash.Get(self);
                hsmComp.hsm.Blackboard.Set("targetPosition", targetPosition);
                hsmComp.hsm.Blackboard.Set("customSpeed", speed.GetValue());
                hsmComp.hsm.Blackboard.Set("stopDistanceThreshold", stopDistanceThreshold.GetValue());
                hsmComp.hsm.Blackboard.Set("rotateToTarget", rotateToTarget.GetValue());
                hsmComp.hsm.Blackboard.Set("timeThreshold", timeThreshold.GetValue());
                hsmComp.hsm.Blackboard.Set("faceOnSuccess", faceOnSuccess.GetValue());
                hsmComp.hsm.Blackboard.Set("successFacingDirection", _successFacingDirection);
                hsmComp.hsm.Blackboard.Set("angleFinishThreshold", _angleFinishThreshold);

                // 切换到MoveToVector状态
                hsmComp.hsm.ChangeState(EStates.MoveToVector);
            }
        }

        protected override bool ValidateComponents(Entity self)
        {
            // Use BaseMoveAction's stricter validation
            return base.ValidateComponents(self);
        }

#if UNITY_EDITOR

        protected override void OnTaskInspectorGUI()
        {
            base.OnTaskInspectorGUI();

            GUILayout.BeginVertical();

            if (faceOnSuccess.value)
            {
                _successFacingDirection = UnityEditor.EditorGUILayout.Vector3Field("完成后朝向(世界Y)", _successFacingDirection);
                _angleFinishThreshold = UnityEditor.EditorGUILayout.FloatField("完成后朝向角度阈值", _angleFinishThreshold);
            }
            GUILayout.EndVertical();
        }

#endif
    }
}
