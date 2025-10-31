// public class Solution {
//     public int LengthOfLongestSubstring(string s)
//     {
//         int n = s.Length;
//         int left = 0; int right = 0;
//         int maxLength = 0;
//         Dictionary<char, int> dict = new Dictionary<char, int>();

//         while (right < n)
//         {
//             char c = s[right];

//             if (dict.ContainsKey(c))
//             {
//                 maxLength = Math.Max(maxLength, right - left);
//                 left = Math.Max(left, dict[c] + 1);
//             }

//             dict[c] = right;
//             right++;
//         }
//         return Math.Max(maxLength, right - left);
//     }
// }