// using System;

// public class Solution {

//     static void Main()
//     {
//         Console.WriteLine(NumSquares(int.Parse(Console.ReadLine())));
//     }
//     public static int NumSquares(int n)
//     {
//         List<int> sqList = new List<int>();
//         for (int i = 1; i*i <= n; ++i)
//         {
//             sqList.Add(i * i);
//             Console.WriteLine(i * i);
//         }
//         int[] dp = new int[n + 1];
//         Array.Fill(dp, int.MaxValue);
//         dp[0] = 0;


//         for (int i = 1; i <= n; ++i)
//         {
//             foreach (int sq in sqList)
//             {
//                 if (sq > i) break;
//                 if (dp[i - sq] + 1 < dp[i]) dp[i] = dp[i - sq] + 1;

//             }
//         }
//         return dp[n];
//     }
// }