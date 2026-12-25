using System;
using System.Collections.Generic;
using System.Text;

namespace Adavanced_3
{
    internal class LeaderBoared
    {
        Dictionary<string, int> leaderBoard = new() { ["Ahmed"] = 500, ["Sara"] = 200, ["Ali"] = 800, ["Mona"] = 350 };
        
        public void PrintLeaderBoard()
        {
            Console.WriteLine("Leader Board:");
            foreach (var entry in leaderBoard)
            {
                Console.WriteLine($"{entry.Key}: {entry.Value}");
            }
            
        }
        public void Access()
        {
           var keys  = leaderBoard.Keys;
            Console.WriteLine(keys);
            var values = leaderBoard.Values;
            Console.WriteLine(values);
        }
        public void Score()
        {
            if(leaderBoard.ContainsValue(500))
            {
                Console.WriteLine("There is a score of 500.");
            }
            else
            {
                Console.WriteLine("There is no score of 500.");
            }

        }
        public void HighScore()
        {
            for(int i = 1000; i >= 0; i--)
            {
                if (leaderBoard.ContainsValue(i))
                {
                    Console.WriteLine($"The highest score is: {i}");
                    break;
                }
            }
        }
        public void RemoveScore()
        {
            var player = leaderBoard.FirstOrDefault(x => x.Value == 200);

            if (leaderBoard.ContainsKey(player.Key))
            {
                leaderBoard.Remove(player.Key);
                Console.WriteLine("Removed score: 200");
            }

            foreach (var item in leaderBoard)
            {
                Console.WriteLine($"Player: {item.Key}, Score: {item.Value}");
            }
        }
    }
}
