// using System;

// public class Solution {

//     static void Main()
//     {
//         Console.WriteLine(MinMaxDifference(11891));
//     }
//     public static int MinMaxDifference(int num)
//     {
//         string numStr = num.ToString();
//         string maxStr = "";
//         string minStr = "";
//         char digit = 'a';
//         for (int i = 0; i < numStr.Length; ++i)
//         {
//             if (numStr[i] != '9')
//             {
//                 digit = numStr[i];
//                 break;
//             }
//         }
//         for (int i = 0; i < numStr.Length; ++i)
//         {
//             if (numStr[i] == digit)
//             {
//                 maxStr += '9';
//             }
//             else
//             {
//                 maxStr += numStr[i];
//             }
//         }
//         Console.WriteLine(maxStr);
//         digit = 'a';
//         for (int i = 0; i < numStr.Length; ++i)
//         {
//             if (numStr[i] != '0')
//             {
//                 digit = numStr[i];
//                 break;
//             }
//         }
//         for (int i = 0; i < numStr.Length; ++i)
//         {
//             if (numStr[i] == digit)
//             {
//                 minStr += '0';
//             }
//             else
//             {
//                 minStr += numStr[i];
//             }
//         }
//         Console.WriteLine(minStr);
//         return int.Parse(maxStr) - int.Parse(minStr);
//     }
// }