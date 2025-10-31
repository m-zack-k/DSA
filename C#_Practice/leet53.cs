// using System;

// public class Solution {

    
//     public int MaxSubArray(int[] nums)
//     {
//         int ans = nums[0];
//         int maxEnd = nums[0];
//         for (int i = 1; i < nums.Length; ++i)
//         {
//             maxEnd = Math.Max(maxEnd + nums[i], nums[i]);

//             ans = Math.Max(ans, maxEnd);
//         }
//         return ans;

//     }
// }