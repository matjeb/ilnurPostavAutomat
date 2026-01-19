using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilnurPostavAutomat
{
    public class AchievementSystem
    {
        private List<Achievement> achievements;
        public List<Achievement> Achievements { get { return achievements; } }

        public AchievementSystem()
        {
            achievements = new List<Achievement>();
        }

        public void AddAchievement(Achievement achievement)
        {
            achievements.Add(achievement);
        }

        public bool UnlockAchievement(int achievementId)
        {
            foreach (Achievement achievement in achievements)
            {
                if (achievement.Id == achievementId)
                {
                    achievement.IsUnlocked = true;
                    return true;
                }
            }
            return false;
        }

        public Achievement GetAchievement(int achievementId)
        {
            foreach (Achievement achievement in achievements)
            {
                if (achievement.Id == achievementId)
                    return achievement;
            }
            return null;
        }

        public int GetUnlockedCount()
        {
            return GetAllUnlocked().Count;
        }

        public List<Achievement> GetAllUnlocked()
        {
            List<Achievement> unlockedAchievements = new List<Achievement>();
            foreach (Achievement achievement in achievements)
            {
                if (achievement.IsUnlocked) unlockedAchievements.Add(achievement);
            }
            return unlockedAchievements;
        }

        public string GetProgress()
        {
            return $"достижения: {GetUnlockedCount()}/{achievements.Count()}";
        }
    }
}
