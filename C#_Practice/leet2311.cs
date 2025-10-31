// public class Solution2
// {
//     public int LongestSubsequence(string s, int k)
//     {
//         int digit = 1;
//         int total = 0;
//         int ans = 0;
//         int n = s.Length;
//         for (int i = n - 1; i >= 0; --i)
//         {
//             int current = s[i] - '0';
//             if (total + current * digit <= k)
//             {
//                 total += current * digit;
//                 ans++;
//             }
//             digit *= 2;
//         }
//         return ans;
//     }
// }