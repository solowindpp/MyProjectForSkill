using NXII.MapEditor;
using QkFramework.Utils;
using System.Collections.Generic;

namespace NXII.Battle.Server
{
    /// <summary>
    /// 在服务器端存储的房间信息
    /// </summary>
    public class RoomInfo : SingletonClass<RoomInfo>
    {
        private Dictionary<string, RoomPlayerInfo> _players = new Dictionary<string, RoomPlayerInfo>();
        // private int _curChapterId = 0; // 当前章节ID
        // private int _curAreaId = 0; // 当前地块ID

        // public int GetCurChapterId()
        // {
        //     return _curChapterId;
        // }
        //
        // public int GetCurAreaId()
        // {
        //     return _curAreaId;
        // }

        /// <summary>
        /// 玩家进入房间
        /// </summary>
        /// <param name="playerId"></param>
        public int PlayerJoinRoom(string playerId)
        {
            if (_players.ContainsKey(playerId))
            {
                return -1;
            }

            _players.Add(playerId, new RoomPlayerInfo(playerId));
            return _players.Count - 1;
        }

        
        // public void RoomChangeChapter(int chapterId)
        // {
        //     _curChapterId = chapterId;
        //     _curAreaId = 0; // 获取当前章节初始地块ID
        // }
        //
        // public void RoomChangeArea(int areaId)
        // {
        //     _curAreaId = areaId;
        // }

        /// <summary>
        /// 玩家进入了新的地块
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="areaId"></param>
        public bool PlayerEnterArea(string playerId, int areaId)
        {
            if (!_players.TryGetValue(playerId, out RoomPlayerInfo playerInfo))
            {
                return false;
            }
            
            playerInfo.OnEnterArea(areaId);

            foreach (var element in this._players)
            {
                if (element.Value.GetCurAreaId() != areaId)
                {
                    return false;
                }
            }

            return true;
        }


        /// <summary>
        /// 玩家选择地块
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="areaId">0代表取消选择</param>
        public bool PlayerSelectArea(string playerId, int areaId)
        {
            if (!_players.TryGetValue(playerId, out RoomPlayerInfo playerInfo))
            {
                return false;
            }

            playerInfo.OnSelectArea(areaId);
            if (areaId == 0)
            {
                return false;
            }

            foreach (var element in this._players)
            {
                if (element.Value.GetSelectedAreaId() != areaId)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 检查是否全部选择了一个地块
        /// </summary>
        /// <returns></returns>
        public bool CheckSelectedArea()
        {
            var firstAreaId = -1;
            foreach (var playerInfo in this._players.Values)
            {
                var selectedAreaId = playerInfo.GetSelectedAreaId();
                if (selectedAreaId == 0)
                {
                    return false;
                }

                if (firstAreaId == -1)
                {
                    firstAreaId = selectedAreaId;
                    continue;
                }

                // 有玩家选择的地块不一致
                if (firstAreaId != selectedAreaId)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 玩家准备去下一个章节
        /// </summary>
        /// <param name="playerId"></param>
        /// <param name="readyToBattle"></param>
        /// <returns></returns>
        public bool PlayerReadyNextChapter(string playerId, bool readyToBattle)
        {
            if (!_players.TryGetValue(playerId, out RoomPlayerInfo playerInfo))
            {
                return false;
            }

            playerInfo.SetReady(readyToBattle);
            // 检查所有玩家是否都准备好了
            foreach (var element in this._players)
            {
                if (!element.Value.IsReady())
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 检查所有玩家是否进入了同一个地块
        /// </summary>
        /// <param name="areaId"></param>
        /// <returns></returns>
        public bool CheckAllEnterArea(int areaId)
        {
            var firstAreaId = -1;
            foreach (var element in this._players)
            {
                if (firstAreaId == -1)
                {
                    firstAreaId = element.Value.GetCurAreaId();
                    continue;
                }

                if (firstAreaId != element.Value.GetCurAreaId())
                {
                    return false;
                }
            }

            return true;
        }
    }
}