namespace ilnurPostavAutomat
{
    class Program
    {
        static int PositiveIntInput(string str)
        {
            Console.WriteLine(str);
            string n = Console.ReadLine();
            while (true)
            {
                if (int.TryParse(n, out int _n))
                {
                    return _n;
                }
                else Console.WriteLine("ильнур, не ломайте код пажеее");
                n = Console.ReadLine();
            }
        }

        static void Main()
        {
            ExperienceSystem expSystem = new ExperienceSystem(0);
            Console.WriteLine(expSystem.GetProgress());
            expSystem.AddExperience(150);
            Console.WriteLine(expSystem.GetProgress());
            expSystem.AddExperience(1000003);
            Console.WriteLine(expSystem.GetProgress());

            AchievementSystem system = new AchievementSystem();
            system.AddAchievement(new Achievement { Id = 1, Name = "Первые шаги", Description = "Начните игру" });
            system.AddAchievement(new Achievement { Id = 2, Name = "Коллекционер", Description = "Соберите 10 предметов" });

            system.UnlockAchievement(1);
            Console.WriteLine(system.GetProgress()); // "Достижения: 1/2"
            //foreach (Achievement achievement in system.Achievements) Console.WriteLine(achievement.Name);

            Console.WriteLine();
            Leaderboard leaderboard = new Leaderboard();
            leaderboard.AddScore("Иван", 1500);
            leaderboard.AddScore("Мария", 2000);
            leaderboard.AddScore("Петр", 1200);

            var top3 = leaderboard.GetTopPlayers(3);
            Console.WriteLine(top3);
            Console.WriteLine(leaderboard.GetAverageScore()); // 1566.67
        }
    }
}



