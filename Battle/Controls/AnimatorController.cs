using System;
using System.Collections.Generic;
using Animancer;
using QkFramework;
using QkFramework.Utils;
using UnityEngine;

namespace NXII.Battle.Controls
{
    public class AnimatorController : DisposableObject
    {
        private AnimancerComponent _animancer;
        private CharacterAnimations _weaponAnimations;
        private AnimancerState _state;
        // private Dictionary<string, Action> _onEndEvents = new();

        /// <summary>
        /// all animation infos
        /// </summary>
        public List<ClipTransition> AllAnimations => this._weaponAnimations?.Animations;


        public AnimatorController(AnimancerComponent animancer, GameObject go)
        {
            this._animancer = animancer;
            this._weaponAnimations = go.GetComponent<CharacterAnimations>();
            if (_weaponAnimations == null)
            {
                QUnity.Logger.LogError($"[AnimatorController] go is not has WeaponAnimations, go={go.name}");
                return;
            }

            var animator = go.GetComponent<Animator>();
            animator.enabled = true;
            this._animancer.Animator = animator;
            if (this._animancer.Layers.Count == 0)
            {
                this._animancer.Layers.Add(); //添加第一层layer
                this._animancer.Layers.Add(); //添加第二层layer
            }

            // //注册End事件
            // foreach (var clipTransition in this._weaponAnimations.Animations)
            // {
            //     clipTransition.Events.OnEnd += this.OnAnimationFinished;
            // }
        }

        // public void RegisterEndEvent(string animationName, Action onEndEvent)
        // {
        //     if (this._onEndEvents.ContainsKey(animationName))
        //     {
        //         this._onEndEvents[animationName] += onEndEvent;
        //     }
        //     else
        //     {
        //         this._onEndEvents.Add(animationName, onEndEvent);
        //     }
        // }

        // public void UnRegisterEndEvent(string animationName, Action onEndEvent)
        // {
        //     if(this._onEndEvents.ContainsKey(animationName))
        //     {
        //         this._onEndEvents[animationName] -= onEndEvent;
        //     }
        // }

        /// <summary>
        /// 获取当前动画状态
        /// </summary>
        /// <param name="layerIndex"></param>
        /// <returns></returns>
        public AnimancerState GetCurrentState(int layerIndex = 0)
        {
            if (layerIndex < this._animancer.Layers.Count)
            {
                var layer = this._animancer.Layers.GetLayer(layerIndex);
                return layer.CurrentState;
            }

            return null;
        }


        // private void OnAnimationFinished()
        // {
        //     var state = AnimancerEvent.Current.State;
        //     if (state == null) return;
        //     if (this._onEndEvents.TryGetValue(state.Clip.name, out var onEndEvent))
        //     {
        //         try
        //         {
        //             onEndEvent?.Invoke();
        //         }
        //         catch (Exception e)
        //         {
        //             QUnity.Logger.LogError($"[AnimatorController] OnAnimationFinished error, animationName={state.Clip.name}, error={e}");
        //         }
        //         finally
        //         {
                    
        //         }
        //     }
        // }

        /// <summary>
        /// 是否有当前动画
        /// </summary>
        /// <param name="animationName"></param>
        /// <returns></returns>
        public bool HasAnimation(string animationName)
        {
            if (this._weaponAnimations == null) return false;
            return this._weaponAnimations.GetAnimationInfo(animationName) != null;
        }


        /// <summary>
        /// 尝试获取动画信息
        /// </summary>
        /// <param name="animationName"></param>
        /// <param name="clipTransition"></param>
        /// <returns></returns>
        public bool TryGetAnimationInfo(string animationName, out ClipTransition clipTransition)
        {
            clipTransition = null;
            if (this._weaponAnimations == null) return false;
            return this._weaponAnimations.GetAnimationInfo(animationName) is not null;
        }


        /// <summary>
        /// 播放动画
        /// </summary>
        /// <param name="clipTransition"></param>
        /// <param name="layerIndex"></param>
        /// <param name="playRatePower"></param>
        public void PlayAnimation(ClipTransition clipTransition, int layerIndex = 0, float playRatePower = 1f)
        {
            if (clipTransition == null)
            {
                QUnity.Logger.LogError($"[AnimatorController] PlayAnimation failed, clipTransition is null.");
                return;
            }
            layerIndex = layerIndex < this._animancer.Layers.Count ? layerIndex : 0;
            var layer = this._animancer.Layers.GetLayer(layerIndex);
            this._state = layer.Play(clipTransition);
            this._state.Speed = clipTransition.Speed * playRatePower;
            return;
        }


        /// <summary>
        /// 播放animation
        /// </summary>
        /// <param name="animationName"></param>
        /// <param name="layerIndex"></param>
        /// <param name="playRatePower"></param>
        public AnimancerState PlayAnimation(string animationName, int layerIndex = 0, float playRatePower = 1f)
        {
            if (string.IsNullOrEmpty(animationName))
            {
                QUnity.Logger.LogError($"[AnimatorController] PlayAnimation failed, animationName is null or empty.");
                return null;
            }

#if STATE_DEBUG
            QUnity.Logger.LogError(animationName);
#endif
            var aniInfo = this._weaponAnimations.GetAnimationInfo(animationName);
            if (aniInfo == null)
            {
                QUnity.Logger.LogError(
                    $"[AnimatorController] PlayAnimation failed, GameObject: {_weaponAnimations.gameObject}, animationName: {animationName} not found.");
                return null;
            }

            aniInfo.NormalizedStartTime = 0;
            layerIndex = layerIndex < this._animancer.Layers.Count ? layerIndex : 0;
            var layer = this._animancer.Layers.GetLayer(layerIndex);
            this._state = layer.Play(aniInfo);
            this._state.Speed = aniInfo.Speed * playRatePower;
            // QUnity.Logger.Log($"[AnimatorController] PlayAnimation, animationName: {animationName}, fadeIn: {fadeIn}, fadeMode: {fadeMode}, playRatePower: {playRatePower}");
            return this._state;
        }

        /// <summary>
        /// 停止当前动画
        /// </summary>
        /// <param name="layerIndex"></param>
        public void StopCurrentAnimation(int layerIndex)
        {
            if (layerIndex < this._animancer.Layers.Count)
            {
                var layer = this._animancer.Layers.GetLayer(layerIndex);
                layer.Stop();
            }
        }

        /// <summary>
        /// 暂停
        /// </summary>
        public void Pause()
        {
            this._animancer.Graph.PauseGraph();
            this._animancer.Animator.enabled = false;
        }

        /// <summary>
        /// 恢复
        /// </summary>
        public void Resume()
        {
            this._animancer.Graph.UnpauseGraph();
            this._animancer.Animator.enabled = true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // if (this._weaponAnimations != null)
                // {
                //     //注销End事件
                //     foreach (var clipTransition in this._weaponAnimations.Animations)
                //     {
                //         clipTransition.Events.OnEnd -= this.OnAnimationFinished;
                //     }
                // }
                // foreach (var key in this._onEndEvents.Keys)
                // {
                //     this._onEndEvents[key] = null;
                // }
                // this._onEndEvents.Clear();
            }
            base.Dispose(disposing);
        }
    }
}
