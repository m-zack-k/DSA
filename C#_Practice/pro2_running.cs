// using System;


// class Program
// {
//     static void Main()
//     {
//         for (int i = 1; i < 20; ++i)
//         {
//             Console.WriteLine(ways(i));
//         }
//     }
//     public static int ways(int n)
//     {
//         if (n <= 3)
//         {
//             if (n == 1) return 1;
//             else if (n == 2) return 1;
//             else return 3;
//         }
//         else
//         {
//             int[,] dp = new int[4, n + 1];
//             dp[1, 1] = dp[1, 3] = dp[2, 2] = dp[2, 3] = dp[3, 3] = 1;
//             dp[1, 2] = dp[2, 1] = dp[3, 1] = dp[3, 2] = 0;
//             for (int i = 4; i <= n; ++i)
//             {
//                 dp[1, i] = dp[2, i - 1] + dp[3, i - 1];
//                 dp[2, i] = dp[1, i - 2] + dp[2,i-2] + dp[3, i - 2];
//                 dp[3, i] = dp[1, i - 3] + dp[2, i - 3];
//             }
//             return dp[1, n] + dp[2, n] + dp[3, n];
//         }
        
//     } 
// } 