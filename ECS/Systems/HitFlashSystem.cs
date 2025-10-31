using System.Collections.Generic;
using NXII.Battle.ECS.Components;
using QkFramework;
using QkFramework.Utils;
using Scellecs.Morpeh;
using Scellecs.Morpeh.Addons.Systems;
using Unity.IL2CPP.CompilerServices;
using UnityEngine;

namespace NXII.Battle.ECS
{
    [Il2CppSetOption(Option.NullChecks, false)]
    [Il2CppSetOption(Option.ArrayBoundsChecks, false)]
    [Il2CppSetOption(Option.DivideByZeroChecks, false)]
    public class HitFlashSystem : UpdateSystem
    {
        private Filter _filter;

        public override void OnAwake()
        {
            _filter = World.Filter.With<HitFlashComponent>().With<ViewComponent>().Build();
        }

        public override void OnUpdate(float deltaTime)
        {
            var time = Time.time;
            foreach (var entity in _filter)
            {
                ref var comp = ref ECSHelper.Instance.HitFlashStash.Get(entity);
                if (!comp.Initialized)
                {
                    InitializeMaterials(entity, ref comp);
                    comp.StartTime = time;
                    comp.Initialized = true;
                }

                var elapsed = time - comp.StartTime;
                var total = comp.RiseDuration + comp.HoldDuration + comp.FallDuration;
                if (elapsed >= total)
                {
                    ResetMaterials(comp.Materials);
                    ECSHelper.Instance.HitFlashStash.Remove(entity);
                    continue;
                }

                float value;
                if (elapsed < comp.RiseDuration)
                {
                    value = Mathf.Clamp01(elapsed / Mathf.Max(0.0001f, comp.RiseDuration));
                }
                else if (elapsed < comp.RiseDuration + comp.HoldDuration)
                {
                    value = 1f;
                }
                else
                {
                    var fallElapsed = elapsed - comp.RiseDuration - comp.HoldDuration;
                    value = 1f - Mathf.Clamp01(fallElapsed / Mathf.Max(0.0001f, comp.FallDuration));
                }

                if (comp.Materials != null)
                {
                    for (int i = 0; i < comp.Materials.Count; i++)
                    {
                        var mat = comp.Materials[i];
                        if (mat != null)
                        {
                            mat.SetFloat("_Float0", value);
                        }
                    }
                }
            }
        }

        private void InitializeMaterials(Entity entity, ref HitFlashComponent comp)
        {
            var viewComp = ECSHelper.Instance.ViewStash.Get(entity);
            var go = viewComp.View?.GameObject;
            if (go == null)
            {
                QUnity.Logger.LogError("HitFlashSystem: View GameObject is null");
                comp.Materials = new List<Material>();
                return;
            }

            var renderers = go.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var shader = Shader.Find("HDRP/WH/MonsterLit");
            if (shader == null)
            {
                QUnity.Logger.LogError("HitFlashSystem: Shader HDRP/WH/MonsterLit not found");
            }

            var matList = new List<Material>();
            for (int r = 0; r < renderers.Length; r++)
            {
                var renderer = renderers[r];
                var mats = renderer.materials;
                if (mats == null || mats.Length == 0)
                    continue;

                for (int m = 0; m < mats.Length; m++)
                {
                    var inst = mats[m];
                    if (inst == null || inst.shader != shader)
                        continue;
                    inst.SetFloat("_Float0", 0f);
                    matList.Add(inst);
                }
            }

            comp.Materials = matList;
        }

        private void ResetMaterials(List<Material> mats)
        {
            if (mats == null) return;
            for (int i = 0; i < mats.Count; i++)
            {
                var mat = mats[i];
                if (mat != null)
                {
                    mat.SetFloat("_Float0", 0f);
                }
            }
        }
    }
}
