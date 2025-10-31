// using System;
// using static System.Console;

// class Program
// {
//     static void Main()
//     {
//         thief();
//     }

//     static public void thief(){
//         int[] data = ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
//         int n = data.Length;
//         int[] max = new int[n]; int[] houses = new int[n];
//         if (n == 0)
//         {
//             WriteLine($"total loot = 0");
//             return;
//         }
//         if (n == 1)
//         {
//             WriteLine($"total loot = {data[0]}");
//             WriteLine(data[0]);
//             return;
//         }
//         max[0] = data[0];
//         max[1] = Math.Max(data[0], data[1]);
//         for (int i = 2; i < n; ++i)
//         {
//             max[i] = Math.Max(max[i - 1], max[i - 2] + data[i]);
//         }
//         int idx = n - 1;
//         while (idx >= 0)
//         {
//             if (idx == 0)
//             {
//                 houses[0] = data[0];
//                 break;
//             }
//             else if (max[idx] == max[idx - 1])
//             {
//                 idx--;
//             }
//             else
//             {
//                 houses[idx] = data[idx];
//                 idx -= 2;
//             }
//         } 
//         WriteLine($"total loot = {max[data.Length-1]}");
//         WriteLine(string.Join(" ", houses));}
// }
