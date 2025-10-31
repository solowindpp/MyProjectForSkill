using System.Collections.Generic;
using FlowCanvas;
using FlowCanvas.Nodes;
using NodeCanvas.Framework;
using NXII.Battle;
using NXII.Battle.ECS;
using NXII.Battle.ECS.Components;
using ParadoxNotion.Design;
using Scellecs.Morpeh;
using UnityEngine;

namespace GameMain.Scripts.NXII.Battle.Skills.FlowNodes.Actions
{
    [Name("反弹弹道")]
    [Category("QUnity/Skill/Actions")]
    [Description("反弹弹道")]
    [Color(FlowNodeColors.ActionColor)]
    public class ReboundBulletNode : FlowControlNode
    {
        [ExposeField] [RequiredField] [LayerMask] [SerializeField] [Name("反弹后目标层级")]
        public int _changedLayerMask;

        [ExposeField] [RequiredField] [SerializeField]
        private List<string> _tags = new();

        [ExposeField] [SerializeField] [Name("反弹角度偏移")]
        private Vector3 _angleOffset;

        [RequiredField] private ValueInput<Entity> _catchEntityValue;
        [RequiredField] private ValueInput<Entity> _fireEntityValue;
        private FlowInput _in;
        private FlowOutput _output;
        private FlowOutput _failure;

        protected override void RegisterPorts()
        {
            _catchEntityValue = AddValueInput<Entity>("CatchEntity");
            _fireEntityValue = AddValueInput<Entity>("FireEntity");
            _output = AddFlowOutput("Out");
            _failure = AddFlowOutput("Failure");

            _in = AddFlowInput("In", (f) =>
            {
                var entity = _catchEntityValue.value;
                var fireEntity = _fireEntityValue.value;

                if (!entity.IsAlive())
                {
                    f.Call(_failure);
                    return;
                }
                if (!ECSHelper.Instance.LineMoveStash.Has(entity) || !ECSHelper.Instance.TriggerDataStash.Has(entity))
                {
                    f.Call(_failure);
                    return;
                }

                ref var lineMoveComp = ref ECSHelper.Instance.LineMoveStash.Get(entity);
                ref var triggerDataComp = ref ECSHelper.Instance.TriggerDataStash.Get(entity);

                lineMoveComp.BaseData.NowTime = 0;
                lineMoveComp.Direction = Quaternion.LookRotation(lineMoveComp.Direction * -1f) * Quaternion.Euler(_angleOffset) * Vector3.forward;
                lineMoveComp.StartPosition = ECSHelper.Instance.PositionStash.Get(entity).position;
                lineMoveComp.BaseData.CurveSpeed = AnimationCurve.Linear(0, 1, 1, 1);
                triggerDataComp.LayerMask = _changedLayerMask;
                triggerDataComp.Tags = _tags;
                triggerDataComp.Entity = fireEntity;
                f.Call(_output);
            });
        }
    }
}
