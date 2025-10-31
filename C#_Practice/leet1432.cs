// public class Solution {
//     public int MaxDiff(int num) {
//         string numStr = num.ToString();
//         int n = numStr.Length;
//         char digit = 'a';
//         string max = "";
//         string min = "";
//         for (int i = 0; i < n; ++i)
//         {
//             if (numStr[i] != '9')
//             {
//                 digit = numStr[i];
//                 break;
//             }
//         }
//         for (int i = 0; i < n; ++i)
//         {
//             if (numStr[i] == digit)
//             {
//                 max += '9';
//             }
//             else
//             {
//                 max += numStr[i];
//             }
//         }
//         digit = 'a';
//         bool isFirst = false;
//         if (numStr[0] != '1')
//         {
//             digit = numStr[0];
//             isFirst = true;
//         }
//         else
//         {
//             for (int i = 1; i < n; ++i)
//             {
//                 if (numStr[i] != '0' && numStr[i] != '1')
//                 {
//                     digit = numStr[i];
//                     break;
//                 }
//             }
//         }
//         for (int i = 0; i < n; ++i)
//         {
//             if (numStr[i] == digit)
//             {
//                 min += isFirst? '1' : '0';
//             }
//             else
//             {
//                 min += numStr[i];
//             }
//         }
//         return int.Parse(max) - int.Parse(min);
//     }
// }