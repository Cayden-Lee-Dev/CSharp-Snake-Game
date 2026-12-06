using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Snake
{
    public static class ScoreManager
    {
        private static string filePath = "scores.txt";

        public static void SaveScore(string name, int points)
        {
            // Format: Name|Points
            string line = name + "|" + points;
            
            // Append the new score to the file
            File.AppendAllLines(filePath, new string[] { line });
        }

        public static List<Points> LoadScores()
        {
            List<Points> scores = new List<Points>();

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length == 2)
                    {
                        // Try to parse the points, simple error handling
                        int p;
                        if (int.TryParse(parts[1], out p))
                        {
                            Points s = new Points(parts[0], p);
                            scores.Add(s);
                        }
                    }
                }
            }
            
            // Sort by points (highest first) and take top 10
            return scores.OrderByDescending(s => s.getPoint())
                         .ThenBy(s => s.getName())
                         .Take(10)
                         .ToList();
        }
    }
}
