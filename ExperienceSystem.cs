using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilnurPostavAutomat
{
    public class ExperienceSystem
    {
        private int currentExp;
        private int currentLevel;
        private int expToNextLevel;

        public ExperienceSystem(int currentExp, int currentLevel = 1)
        {
            this.currentExp = currentExp;
            this.currentLevel = currentLevel;
            expToNextLevel = 100 * currentLevel * currentLevel;
        }

        public string AddExperience(int exp)
        {
            currentExp += exp;
            while (currentExp >= expToNextLevel)
            {
                currentLevel++;
                currentExp -= expToNextLevel;
                expToNextLevel = 100 * currentLevel * currentLevel;
            }
            return "exp added";
        }

        public string GetProgress()
        {
            return $"уровень {currentLevel}: {currentExp}/{expToNextLevel} XP";
        }
    }
}
