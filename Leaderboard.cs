using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ilnurPostavAutomat
{
    public class Leaderboard
    {
        List<PlayerScore> playerScores;
        public Leaderboard()
        {
            playerScores = new List<PlayerScore>();
        }

        public void AddScore(string playerName, int score)
        {
            playerScores.Add(new PlayerScore(playerName, score));
        }

        public string GetTopPlayers(int n)
        {
            string s = "";
            playerScores.OrderByDescending(x => x.Score);
            for (int i = 0; i < n; i++)
            {
                s += $"{playerScores[i].PlayerName} ({playerScores[i].Score} ";
            }
            return s;
        }

        public int GetAverageScore()
        {
            int aver = 0;
            foreach (PlayerScore score in playerScores)
            {
                aver += score.Score;
            }
            return aver / playerScores.Count;
        }
    }
}
