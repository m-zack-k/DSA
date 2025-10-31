

// using System;


// public class Solution
// {
//     public static void Main()
//     {
//         Console.WriteLine(FindKthNumber(300, 28));
//     }

//     public static int FindKthNumber(int n, int k)
//     {
//         int curr = 1;
//         k--; 

//         while (k > 0)
//         {
//             long steps = CountSteps(curr, n);

//             if (steps <= k)
//             {
//                 curr++;
//                 k -= (int)steps;
//             }
//             else
//             {
//                 curr *= 10;
//                 k--;
//             }
//         }

//         return curr;
//     }

//     private static long CountSteps(long curr, long n)
//     {
//         long steps = 0;
//         long first = curr;
//         long last = curr;

//         while (first <= n)
//         {
//             steps += Math.Min(n, last) - first + 1;
//             first *= 10;
//             last = last * 10 + 9;
//         }

//         return steps;
//     }
// }
