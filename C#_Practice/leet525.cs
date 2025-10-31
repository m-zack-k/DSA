// using System;
// using System.IO;
// using static System.Console;

// class Program
// {
//     static void Main()
//     {
//         int[] nums = [1,1,0,0,1,1,0,1,1];
//         WriteLine(FindMaxLength(nums));
//     }


//     public static int FindMaxLength(int[] nums)
//     {
//         int sum = 0, maxLength = 0;
//         Dictionary<int, int> map = new Dictionary<int, int>();
//         map[0] = -1;

//         for (int i = 0; i < nums.Length; ++i)
//         {
//             sum += (nums[i] == 1) ? +1 : -1;
//             if (!map.ContainsKey(sum))
//             {
//                 map[sum] = i;
//             }
//             else
//             {
//                 maxLength = Math.Max(maxLength, i - map[sum]);
//             }
//         }
//         return maxLength;
//     }
// }