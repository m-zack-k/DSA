// using System;

// public class Solution
// {

//     static void Main()
//     {
//         Console.WriteLine(FindKthNumber(681692778, 351251360));
//     }
//     public static int FindKthNumber(int n, int k)
//     {
//         if (k == 1) return 1;
//         IList<int> nums = new List<int>();
//         return Generater(n, k, nums);
//     }

//     public static int Generater(int n, int k, IList<int> nums)
//     {
//         int i = 1;
//         int count = 0;
//         while (count != k)
//         {
//             count = Generate(n, i, nums, count, k);
//             ++i;
//         }
//         return count;
        
//     }

//     public static int Generate(int i, int limit, IList<int> nums, int count, int goal)
//     {

//         nums.Add(i);
//         if (count == goal) return i;
//         count++;

//         for (int j = 0; j <= 9; ++j)
//         {
//             int k = i * 10 + j;

//             if (k <= limit)
//             {
//                  Generate(k, limit, nums, count, goal);
//             }
//             else
//             {
//                 return count;
//             }
//         }
//         return 0;
//     }
// }