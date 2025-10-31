using NXII.Configs;
using QkFramework;
using QkFramework.Injection;
using QkFramework.Systems.Api.MDB;
using System.Collections.Generic;

namespace NXII.Battle.GameAchievement
{
    public class GameAchievementInfo
    {
        private static readonly GameAchievementInfo _instance = new GameAchievementInfo();
        public static GameAchievementInfo Instance => _instance;
        
        private List<GameAchievement> _achievements = new List<GameAchievement>();
        
        public void OnInit()
        {
            _achievements.Clear();
            
            // 读取所有成就并初始化
            var configs = QUnity.That.Get<IMDBSystem>().GetTable<Achievement>().Rows;
            foreach (var config in configs)
            {
                // 查询是否有已保存的成就进度记录
                // todo

                var achievement = new GameAchievement(config);
                
                _achievements.Add(achievement);
            }
        }
    }
}