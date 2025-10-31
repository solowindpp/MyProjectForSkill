using Animancer;
using Mirror;
using QkFramework;
using System.Collections.Generic;
using UnityEngine;

namespace NXII.Battle.Extensions
{
    [AddComponentMenu("Network/Network Animancer")]
    public class NetworkAnimancer : NetworkBehaviour
    {
        // [Header("Authority")]
        // [Tooltip(
        //     "Set to true if animations come from owner client,  set to false if animations always come from server")]
        // public bool clientAuthority;
        //
        // public AnimancerComponent Animancer;
        //
        // double _nextSendTime;
        // int[] _animationHash;
        // float[] _layerWeight;
        // Dictionary<int, AnimationClip> _animations = new();
        // bool _isInitialized = false;
        // double nextSendTime;
        //
        // bool SendMessagesAllowed
        // {
        //     get
        //     {
        //         if (isServer)
        //         {
        //             if (!clientAuthority)
        //                 return true;
        //             if (netIdentity != null && netIdentity.connectionToClient == null)
        //                 return true;
        //         }
        //
        //         return (isOwned && clientAuthority);
        //     }
        // }
        //
        // private void Initialize()
        // {
        //     int count = this.Animancer.Layers.Count;
        //     _animationHash = new int[count];
        //     _layerWeight = new float[count];
        // }
        //
        //
        // void FixedUpdate()
        // {
        //     if (!this.Animancer.enabled || !this.Animancer.IsGraphInitialized) return;
        //     if (!SendMessagesAllowed) return;
        //
        //     if (!_isInitialized)
        //     {
        //         this._isInitialized = true;
        //         this.Initialize();
        //     }
        //
        //     for (int i = 0; i < this.Animancer.Layers.Count; i++)
        //     {
        //         int stateHash;
        //         float normalizedTime;
        //         if (!CheckAnimStateChanged(out stateHash, out normalizedTime, i))
        //         {
        //             continue;
        //         }
        //
        //         using NetworkWriterPooled writer = NetworkWriterPool.Get();
        //         SendAnimationMessage(stateHash, normalizedTime, i, _layerWeight[i], writer.ToArray());
        //     }
        // }
        //
        // private AnimationClip GetClip(int clipHash)
        // {
        //     if (this._animations.TryGetValue(clipHash, out var clip))
        //     {
        //         return clip;
        //     }
        //     else
        //     {
        //         foreach (var c in this.Animancer.Animator.runtimeAnimatorController.animationClips)
        //         {
        //             int hash = c.name.GetHashCode();
        //             if (hash == clipHash)
        //             {
        //                 clip = c;
        //                 this._animations.Add(hash, clip);
        //                 break;
        //             }
        //         }
        //
        //         return clip;
        //     }
        // }
        //
        // void SendAnimationMessage(int stateHash, float normalizedTime, int layerId, float weight, byte[] parameters)
        // {
        //     if (isServer)
        //     {
        //         RpcOnAnimationClientMessage(stateHash, normalizedTime, layerId, weight, parameters);
        //     }
        //     else if (isClient)
        //     {
        //         CmdOnAnimationServerMessage(stateHash, normalizedTime, layerId, weight, parameters);
        //     }
        // }
        //
        // [Command]
        // void CmdOnAnimationServerMessage(int stateHash, float normalizedTime, int layerId, float weight,
        //     byte[] parameters)
        // {
        //     // Ignore messages from client if not in client authority mode
        //     if (!clientAuthority)
        //         return;
        //
        //     //Debug.Log($"OnAnimationMessage for netId {netId}");
        //
        //     // handle and broadcast
        //     using NetworkReaderPooled networkReader = NetworkReaderPool.Get(parameters);
        //     HandleAnimMsg(stateHash, normalizedTime, layerId, weight, networkReader);
        //     RpcOnAnimationClientMessage(stateHash, normalizedTime, layerId, weight, parameters);
        // }
        //
        // [ClientRpc]
        // void RpcOnAnimationClientMessage(int stateHash, float normalizedTime, int layerId, float weight,
        //     byte[] parameters)
        // {
        //     using NetworkReaderPooled networkReader = NetworkReaderPool.Get(parameters);
        //     HandleAnimMsg(stateHash, normalizedTime, layerId, weight, networkReader);
        // }
        //
        //
        // void HandleAnimMsg(int stateHash, float normalizedTime, int layerId, float weight, NetworkReader reader)
        // {
        //     if (isOwned && clientAuthority)
        //         return;
        //
        //     if (this.Animancer.Animator.runtimeAnimatorController == null) return;
        //
        //     // usually transitions will be triggered by parameters, if not, play anims directly.
        //     // NOTE: this plays "animations", not transitions, so any transitions will be skipped.
        //     // NOTE: there is no API to play a transition(?)
        //     if (stateHash != 0 && this.Animancer.enabled)
        //     {
        //         var clip = this.GetClip(stateHash);
        //         //Guard.RequireNotNull(clip);
        //         var state = this.Animancer.Play(clip);
        //         state.NormalizedTime = normalizedTime;
        //         state.Weight = weight;
        //     }
        //
        //     this.Animancer.Layers.GetLayer(layerId).Weight = weight;
        // }
        //
        //
        // bool CheckAnimStateChanged(out int stateHash, out float normalizedTime, int layerIndex)
        // {
        //     bool change = false;
        //     stateHash = 0;
        //     normalizedTime = 0;
        //     //
        //     float lw = this.Animancer.Layers.GetLayer(layerIndex).Weight;
        //     if (Mathf.Abs(lw - _layerWeight[layerIndex]) > 0.001f)
        //     {
        //         _layerWeight[layerIndex] = lw;
        //         change = true;
        //     }
        //
        //     var layer = this.Animancer.Layers.GetLayer(layerIndex);
        //     var state = layer.CurrentState;
        //     if (state == null)
        //     {
        //         // no state
        //         return false;
        //     }
        //
        //     var clipHash = this._animationHash[layerIndex];
        //     stateHash = state.Clip.name.GetHashCode();
        //
        //     if (stateHash != clipHash)
        //     {
        //         _animationHash[layerIndex] = stateHash;
        //         normalizedTime = state.NormalizedTime;
        //         return true;
        //     }
        //
        //     return change;
        // }
    }
}
