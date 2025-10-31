// public class Solution {
//     public int MaximumDifference(int[] nums)
//     {
//         int n = nums.Length;
//         int max = -1;
//         int maxdif = -1;

//         for (int i = n - 1; i >= 0; --i)
//         {
//             if (max - nums[i] > maxdif)
//             {
//                 maxdif = max - nums[i];
//             }
//             if (nums[i] > max)
//             {
//                 max = nums[i];
//             }
//         }
//         return maxdif;
//     }
// }