// using System;
// using System.ComponentModel.DataAnnotations;
// using Gtk;
// public class Solution
// {
//     static void Main()
//     {
//         Console.WriteLine(ClimbStairs(4));
//     }

//     public static int ClimbStairs(int n)
//     {
//         if (n == 1) return 1;
//         int[] ways = new int[n + 1];
//         ways[1] = 1;
//         ways[2] = 2;
//         for (int i = 3; i <= n; ++i)
//         {
//             ways[i] = ways[i - 2] + ways[i - 1];
//         }
//         return ways[n];
//     }
// }