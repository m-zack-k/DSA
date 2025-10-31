// using System;

// public class Solution
// {
//     static void Main()
//     {
//         int[] a = [1, 4,2];
//         int[] b = [7, 6, 5];
//         int[] c = [2, 7, 1, 4, 11];
//         Console.WriteLine(MaxProfit(a));
//         Console.WriteLine(MaxProfit(b));
//         Console.WriteLine(MaxProfit(c));
//     }
//     public static int MaxProfit(int[] prices)
//     {
//         int n = prices.Length;
//         if (n == 1) return 0;
//         if (n == 2)
//         {
//             int dif = prices[1] - prices[0];
//             return dif > 0 ? dif : 0;
//         }

//         int[] difArray = new int[n - 1];
//         for (int i = 0; i < n - 1; ++i)
//         {
//             difArray[i] = prices[i + 1] - prices[i];
//         }
//         (int a, int b) = MaxSubarray(difArray);
//         int profit = prices[b + 1] - prices[a];
//         return profit > 0? profit : 0;


//     }

//     public static (int, int) MaxSubarray(int[] a)
//     {
//         int ans = a[0];
//         int maxEnding = a[0];
//         int[] startingIndex = new int[a.Length];
//         startingIndex[0] = 0;
//         int startIdx = 0;
//         int endIndex = 0;

//         for (int i = 1; i < a.Length; i++)
//         {
//             if (maxEnding + a[i] > a[i])
//             {
//                 maxEnding += a[i];
//                 startingIndex[i] = startingIndex[i - 1];
//                 if (maxEnding >= ans)
//                 {
//                     endIndex = i;
//                     startIdx = startingIndex[i];
//                     ans = maxEnding;
//                 }
//             }
//             else
//             {
//                 maxEnding = a[i];
//                 startingIndex[i] = i;
//                 if (maxEnding >= ans)
//                 {
//                     startIdx = i;
//                     endIndex = i;
//                     ans = maxEnding;
//                 }
//             }
//         }
//         return (startIdx, endIndex);
//     }
// }