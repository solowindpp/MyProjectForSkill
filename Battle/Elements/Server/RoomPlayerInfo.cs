namespace NXII.Battle.Server
{
    class RoomPlayerInfo
    {
        private string _playerId;
        private int _curAreaId = -1; // 当前地块ID，进入地块时更新
        private int _selectedAreaId = 0; // 玩家选择的地块ID
        private bool _isReady = false; // 玩家是否准备好

        public RoomPlayerInfo(string playerId)
        {
            _playerId = playerId;
        }

        public string GetPlayerId()
        {
            return _playerId;
        }

        public bool IsReady()
        {
            return _isReady;
        }

        public void SetReady(bool isReady)
        {
            _isReady = isReady;
        }

        public int GetCurAreaId()
        {
            return _curAreaId;
        }

        public int GetSelectedAreaId()
        {
            return _selectedAreaId;
        }

        public int OnSelectArea(int areaId)
        {
            _selectedAreaId = areaId;
            return _selectedAreaId;
        }

        public void OnEnterArea(int areaId)
        {
            _curAreaId = areaId;
            _selectedAreaId = 0;
        }
    }
}