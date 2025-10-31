using Mirror;
using NXII.Battle.Controls;
using NXII.MapEditor;
using QkFramework.Fsm;
using Scellecs.Morpeh;
using UnityEngine;

namespace NXII.Battle
{
    public interface IElement : IFsmElement
    {
    }

    public interface IRoomElement : IElement
    {
        void OnDisable();
    }


    public interface IBattleElement
    {
        /// <summary>
        /// 创建弹道
        /// </summary>
        /// <param name="fxName"></param>
        /// <param name="skillName"></param>
        /// <param name="target"></param>
        /// <param name="groupKey"></param>
        /// <param name="index"></param>
        /// <param name="totalCount"></param>
        /// <param name="transformInfo"></param>
        /// <param name="baseAtk"></param>
        /// <returns></returns>
        Entity CreateBullete(string fxName, string skillName, Entity target, string groupKey, int index, int totalCount,SkillType skillType,
            TransformInfo transformInfo,int baseAtk);
    }

    public interface INetworkElement : IElement, IBattleElement
    {
        /// <summary>
        /// 唯一ID，也是网络同步的ID
        /// </summary>
        uint UniqueId { get; }

        /// <summary>
        /// Player 的 UniqueId
        /// </summary>
        int Cid { get; }

        /// <summary>
        /// 预创建Entity时，用于之后查找预创建的Entity
        /// </summary>
        int PreCreateKey { get; }
    }

    public interface INumericElement : INetworkElement
    {
        SyncDictionary<int, int> NumericDic { get; }
    }

    public interface IAIElement : INetworkElement
    {
    }


    public interface IElementMover : INetworkElement
    {
        // public CharacterController CController { get; }
        void Move(Vector3 motion);
        void MoveToPoint(Vector3 point);
        void StopMove();
    }
}
