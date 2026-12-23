namespace C_1SecondTryHomeWork
{
    using System;
    using System.Collections.Generic;

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            // список уровней
            List<int> playerLevels = new List<int> { 5, 22, 14, 45, 3, 20, 80 };

            Predicate<int> isReadyForRaid = level => level >= 20;

            List<int> raidTeam = playerLevels.FindAll(level => level >= 20);

            Console.WriteLine("Игроки, подходящие для рейда (уровень 20+)");
            foreach (int lvl in raidTeam)
            {
                Console.WriteLine($" Игрок {lvl} уровня");
            }

            List<string> strings = new List<string>();
            var result = strings
                .Where(s => s.StartsWith('!'))
                .Where(s => s.Length > 5)
                .ToList();
        }

        static bool IsReadyForRaid(int level)
        {
            return level >= 20;
        }

        static bool IsNotReadyForRaid(int level)
        {
            return level < 20;
        }
    }

}