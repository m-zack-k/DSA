// using System;
// using Gtk;

// class Program
// {
//     static void Main()
//     {
//         average();
//     }

//     public static void average()
//     {
//         string[] lines = File.ReadAllLines("races.csv");
//         int n = lines.Length;
//         Dictionary<string, int> map = new Dictionary<string, int>();
//         Dictionary<string, int> count = new Dictionary<string, int>();
//         for (int i = 0; i < n; ++i)
//         {
//             string[] data = lines[i].Split(',', StringSplitOptions.RemoveEmptyEntries);
//             string horse = data[1];
//             int time = toSeconds(data[2]);
//             if (map.ContainsKey(horse))
//             {
//                 map[horse] += time;
//                 count[horse]++;
//             }
//             else
//             {
//                 map[horse] = time;
//                 count[horse] = 1;
//             }
//         }
//         var sortedmap = map.Select(pair => new { name = pair.Key, time = (int)Math.Round((double)pair.Value/count[pair.Key]) }).OrderBy(entry => entry.time);

//         foreach (var entry in sortedmap)
//         {
//             Console.WriteLine($"{entry.name}: {toMinSec(entry.time)}");
//         }
//     }
//     public static int toSeconds(string minSec)
//     {
//         string[] time = minSec.Split(':', StringSplitOptions.RemoveEmptyEntries);
//         int min = int.Parse(time[0]);
//         int sec = int.Parse(time[1]);
//         return 60 * min + sec;
//     }

//     public static string toMinSec(int sec)
//     {
//         int left = sec / 60;
//         int right = sec % 60;
//         string time = $"{left}:{right:D2}";
//         return time; 
//     }
// }