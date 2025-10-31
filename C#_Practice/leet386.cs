// using System;

// public class Solution
// {

//     static void Main()
//     {
//         Console.WriteLine(String.Join(" ",LexicalOrder(300)));
//     }
//     public static IList<int> LexicalOrder(int n)
//     {
//         IList<int> nums = new List<int>();
//         for (int i = 1; i <= 9; ++i)
//         {
//             Generate(i, n, nums);
//         }
//         return nums;
//     }

//     public static void Generate(int i, int limit, IList<int> nums)
//     {
//         if (i > limit) return;

//         nums.Add(i);

//         for (int j = 0; j <= 9; ++j)
//         {
//             int k = i * 10 + j;

//             if (k <= limit)
//             {
//                 Generate(k, limit, nums);
//             }
//             else
//             {
//                 break;
//             }
//         }

//     }
// }