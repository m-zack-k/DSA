// using System;
// using System.Transactions;
// using Gtk;

// public class Solution
// {
//     public static void Main()
//     {
//         Console.WriteLine(MaxDifference("aaaaabbc"));
//         Console.WriteLine(MaxDifference("abcabcab"));
//         Console.WriteLine(MaxDifference("yzyyys"));
//     }
//     public static int MaxDifference(string s)
//     {
//         Dictionary<char, int> a = new Dictionary<char, int>();
        
//         for (int i = 0; i < s.Length; ++i)
//         {
//             if (a.ContainsKey(s[i]))
//                 a[s[i]]++;
//             else
//                 a[s[i]] = 1;
//         }
//         int oddMax = int.MinValue;
//         int evenMin = int.MaxValue;

//         foreach (var entry in a)
//         {
//             int freq = entry.Value;
//             if (freq % 2 == 1)
//             {
//                 oddMax = Math.Max(oddMax, freq);
//             }
//             else
//             {
//                 evenMin = Math.Min(evenMin, freq);
//             }
//         }
//         return oddMax - evenMin;
//     }
// }