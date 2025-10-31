// // using System;
// // using System.Collections.Generic;
// // using GLib;

// // public class Solution {

// //     static void Main()
// //     {
// //         Console.WriteLine(ClearStars("aaa"));
// //     }
// //     public static string ClearStars(string s)
// //     {
// //         int i = 0;
// //         List<char> list = new List<char>();
// //         int size;
// //         while (i < s.Length)
// //         {
// //             if (s[i] == '*')
// //             {
// //                 size = list.Count - 1;
// //                 list[0] = list[size];
// //                 list.RemoveAt(size);

// //                 int j = 0;
// //                 int leftChild;

// //                 while ((leftChild = 2 * j + 1) < size)
// //                 {
// //                     int rightChild = leftChild + 1;
// //                     int smallerChild = leftChild;

// //                     if (rightChild < size && list[leftChild] >= list[rightChild])
// //                     {
// //                         smallerChild = rightChild;
// //                     }

// //                     // If the current node is smaller than the larger child, swap them
// //                     if (list[j] >= list[smallerChild])
// //                     {
// //                         (list[j], list[smallerChild]) = (list[smallerChild], list[j]);
// //                         j = smallerChild;
// //                     }
// //                     else
// //                     {
// //                         break; // Heap property is satisfied, exit loop
// //                     }
// //                 }

// //             }
// //             else
// //             {
// //                 size = list.Count();
// //                 list.Add(s[i]);

// //                 while (size != 0)
// //                 {
// //                     int child = (size - 1) / 2;
// //                     if (list[size] <= list[i])
// //                     {
// //                         char tmp = list[size]; list[size] = list[i]; list[i] = tmp;
// //                     }
// //                 }
// //             }
// //             ++i;
// //         }
// //         return String.Join("", list);
// //     }
// // }

// using System;
// using System.Collections.Generic;

// public class Solution
// {
//     public static void Main()
//     {
//         Console.WriteLine(ClearStars("aaba*"));   // Output: "aab"
//         Console.WriteLine(ClearStars("abc"));     // Output: "abc"
//         Console.WriteLine(ClearStars("cb*a*"));   // Output: "c"
//     }

//     public static string ClearStars(string s)
//     {
//         var result = new List<char>();

//         foreach (char c in s)
//         {
//             if (c == '*')
//             {
//                 if (result.Count > 0)
//                 {
//                     // Remove the smallest character from result
//                     char minChar = char.MaxValue;
//                     int minIndex = -1;

//                     for (int i = 0; i < result.Count; i++)
//                     {
//                         if (result[i] < minChar)
//                         {
//                             minChar = result[i];
//                             minIndex = i;
//                         }
//                     }

//                     if (minIndex != -1)
//                         result.RemoveAt(minIndex);
//                 }
//             }
//             else
//             {
//                 result.Add(c);
//             }
//         }

//         return new string(result.ToArray());
//     }
// }
