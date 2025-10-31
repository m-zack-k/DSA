// using System;
// using GLib;

// public class Solution2099 {
//     public int[] MaxSubsequence(int[] nums, int k)
//     {
//         int[] idx = Enumerable.Range(0, nums.Length).ToArray();
//         var idxOfLargest = idx.OrderByDescending(i => nums[i]).Take(3).OrderBy(i => i).ToArray();
//         var ans = idxOfLargest.Select(i => nums[i]).ToArray();
//         return ans;
//     }

//     public class Solution {
//         public bool CheckPrimeFrequency(int[] nums)
//         {
//             Dictionary<int, int> freq = new Dictionary<int, int>();
//             foreach (int num in nums)
//             {
//                 if (freq.ContainsKey(num)) freq[num]++;
//                 else freq[num] = 1;
//             }
//             foreach (var items in freq)
//             {
//                 if (isPrime(items.Value)) return true;
//             }
//             return false;
//         }

//     public bool isPrime(int num){
//         if (num == 2) return true;
//         else if (num%2 == 0) return false;
//         else{
//             for (int i=3; i*i<=n; ++i){
//                 if (num%i == 0) return false;
//             }
//         }
//         return true;
//     }
// }
// }