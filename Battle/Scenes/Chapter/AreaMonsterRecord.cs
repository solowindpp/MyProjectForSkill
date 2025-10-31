using System.Collections.Generic;

namespace NXII.Battle.Scenes
{
    public class AreaMonsterRecord
    {
        // 事件ID
        public string Tag { get; private set; }
        public int MonsterAliveCount { get; private set; }
        public int MonsterDeadCount { get; private set; }

        public AreaMonsterRecord(string tag)
        {
            Tag = tag;
            MonsterAliveCount = 0;
            MonsterDeadCount = 0;
        }

        public void OnMonsterCreate(int monsterID)
        {
            MonsterAliveCount++;
        }

        public void OnMonsterDead(int monsterID)
        {
            if (MonsterAliveCount > 0)
            {
                MonsterAliveCount--;
            }

            MonsterDeadCount++;
        }
    }


    public class AreaMonsterRecordManager
    {
        private Dictionary<string, AreaMonsterRecord> _records = new Dictionary<string, AreaMonsterRecord>();
        public int TotalAliveCount { get; private set; }
        public int TotalDeadCount { get; private set; }

        public void Reset()
        {
            _records.Clear();
            TotalAliveCount = 0;
            TotalDeadCount = 0;
        }

        public void OnCreateMonster(string tag, int monsterID)
        {
            AreaMonsterRecord record;
            if (!this._records.TryGetValue(tag, out record))
            {
                record = new AreaMonsterRecord(tag);
                _records[tag] = record;
            }

            record.OnMonsterCreate(monsterID);
            TotalAliveCount++;
        }

        public void OnDeadMonster(string tag, int monsterID)
        {
            AreaMonsterRecord record;
            if (!this._records.TryGetValue(tag, out record))
            {
                record = new AreaMonsterRecord(tag);
                _records[tag] = record;
            }

            record.OnMonsterDead(monsterID);
            if (TotalAliveCount > 0)
            {
                TotalAliveCount--;
            }

            TotalDeadCount++;
        }

        public AreaMonsterRecord GetRecordByTag(string tag)
        {
            if (_records.TryGetValue(tag, out var record))
            {
                return record;
            }
            else
            {
                return null;
            }
        }
    }
}
