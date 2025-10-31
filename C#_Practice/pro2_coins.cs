// using System;
// using System.ComponentModel.DataAnnotations;

// class Program
// {
//     static void Main()
//     {
//         int[] coins = [1, 10, 6, 3];
//         Console.WriteLine(max_win(coins));
//     }
//     public static int max_win(int[] coins)
//     {
//         int n = coins.Length;
//         int[,] dp = new int[n, n];
//         int[] sum = new int[n];
//         sum[0] = coins[0];
//         for (int i = 1; i < n; ++i)
//         {
//             sum[i] = coins[i] + sum[i - 1];
//         }
//         for (int i = 0; i < n; ++i)
//         {
//             for (int j = 0; j < n - i; ++j)
//             {
//                 int start = j;
//                 int end = i + j;
//                 if (start == end)
//                 {
//                     dp[start, end] = coins[start];
//                 }
//                 else if (start + 1 == end)
//                 {
//                     dp[start, end] = Math.Max(coins[start], coins[end]);
//                 }
//                 else
//                 {
//                     int firstChoice = coins[start] + sum[end] - sum[start + 1] + coins[start + 1] - dp[start + 1, end];
//                     int secondChoice = coins[end] + sum[end - 1] - sum[start] + coins[start] - dp[start, end - 1];

//                     dp[start, end] = Math.Max(firstChoice, secondChoice);
//                 }

//             }
//         }
//         return dp[0, n - 1];
//     }
// }