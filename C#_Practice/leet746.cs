// using System;
// using System.ComponentModel.DataAnnotations;

// public class Solution
// {
//     static void Main()
//     {
//         int[] a = [1, 100, 1, 1, 1, 100, 1, 1, 100, 1];
//         Console.WriteLine(MinCostClimbingStairs(a));
//     }
//     public static int MinCostClimbingStairs(int[] cost)
//     {
//         int n = cost.Length;
//         int[] dp = new int[n + 2];
//         dp[0] = 0; dp[1] = 0; dp[2] = Math.Min(dp[1], dp[2]);
//         for (int i = 3; i < n + 1; ++i)
//         {
//             dp[i] = dp[i - 1] < dp[i - 2] ? dp[i - 1] + cost[i - 1] : dp[i - 2] + cost[i - 2];
//         }
//         return dp[n];
//     }
// }