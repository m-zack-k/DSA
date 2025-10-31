// using System;
// using System.IO;
// using static System.Console;

// class Program
// {
//     static void Main()
//     {
//         int[] nums = [0,2,1,2,3,2,4,2,5,3,2,4,1];


//         longest(nums, 2);
//     }


//     public static void longest(int[] a, int k)
//     {
//         int maxLen = 0;
//         int ending = 0;
//         int lower = -k;
//         int upper = k;

//         int[] dp = new int[a.Length];
//         dp[0] = 0;
//         int dif = 0;

//         for (int i = 1; i < a.Length; ++i)
//         {
//             dif = a[i] - a[i - 1];
//             if (lower <= dif && dif <= upper)
//             {
//                 dp[i] = dp[i - 1];
//                 lower = Math.Max(-k, lower - dif);
//                 upper = Math.Min(k, upper - dif);
//                 if (i - dp[i] > maxLen)
//                 {
//                     maxLen = i - dp[i];
//                     ending = i;
//                 }
//             }
//             else
//             {
//                 dp[i] = i;
//                 lower = -k;
//                 upper = k;
//             }
//         }

//         WriteLine($"The longest is between a[{dp[ending]}] and a[{ending}] ");
//     }


// }