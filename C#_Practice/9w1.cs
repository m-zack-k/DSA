// using System;
// using static System.Console;

// class Program
// {
//     static void Main()
//     {
//         int[] a = [3, 34, 4, 12, 5, 2];
//         WriteLine(subsetSum(a, 9));
//     }

//     static bool subsetSum(int[] a, int k)
//     {
//         bool[,] dp = new bool[a.Length + 1, k + 1];
//         for (int i = 1; i <= a.Length; ++i)
//         {
//             dp[i, 0] = true;
//         }

//         for (int i = 1; i <= a.Length; ++i)
//         {
//             for (int j = 1; j <= k; ++j)
//             {
//                 if (j < a[i - 1])
//                 {
//                     dp[i, j] = dp[i - 1, j];
//                 }
//                 else
//                 {
//                     dp[i, j] = dp[i - 1, j] || dp[i - 1, j - a[i - 1]];
//                 }
//             }
//         }
//         return dp[a.Length, k];
        
//     }
// }
