using Unity.IL2CPP.CompilerServices;
using NXII.Battle.ECS.Components;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public class PlayerSkillSystem : UpdateSystem
    {
        private Filter _filter;

        public override void OnAwake()
        {
            this._filter = this.World.Filter.With<PlayerSkillComponent>().Build();
        }

        public override void OnUpdate(float deltaTime)
        {
            foreach (var entity in _filter)
            {
                ref var comp = ref ECSHelper.Instance.PlayerSkillStash.Get(entity);
                var specialSkill = comp.Controller.Special.GetSkill();
                this.FreshSkill(entity, specialSkill);
            }
        }

        private void FreshSkill(Entity entity,SkillInfo skillInfo)
        {
            if (skillInfo.Cd <= 0 || skillInfo.State == SkillState.None || skillInfo.State == SkillState.Loading ||
                skillInfo.State == SkillState.Destroy || skillInfo.State == SkillState.IsReady)
            {
                return;
            }

            if (skillInfo.State != SkillState.Cd && Time.time - skillInfo.EndTime < skillInfo.Cd)
            {
                skillInfo.State = SkillState.Cd;
                if (ECSHelper.Instance.EventStash.Has(entity))
                {
                    ECSHelper.Instance.EventStash.Get(entity).dispatcher.Publish(this,new EntityEventMessageDefine.SkillInCdEvent()
                    {
                        SkillId = skillInfo.Id,
                        SkillType = skillInfo.SkillType
                    });
                }
            }
            else if(skillInfo.State == SkillState.Cd&&Time.time - skillInfo.EndTime >= skillInfo.Cd)
            {
                //退出cd
                skillInfo.State = SkillState.IsReady;
                if (ECSHelper.Instance.EventStash.Has(entity))
                {
                    ECSHelper.Instance.EventStash.Get(entity).dispatcher.Publish(this,new EntityEventMessageDefine.SkillExitCdEvent()
                    {
                        SkillId = skillInfo.Id,
                        SkillType = skillInfo.SkillType
                    });
                }
            }
        }
    }
}
