using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilnurPostavAutomat
{
    public class PlayerScore
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }

        public PlayerScore(string playerName, int score)
        {
            PlayerName = playerName;
            Score = score;
        }
    }
}
