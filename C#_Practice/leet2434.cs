// using System;

// public class Solution
// {
    

// }

// class Program
// {
//     public static string RobotWithString(string s)
//     {
//         int n = s.Length;
//         char[] minFrom = new char[n];
//         minFrom[n - 1] = s[n - 1];

//         for (int i = n - 2; i >= 0; i--)
//         {
//             minFrom[i] = (char)Math.Min(s[i], minFrom[i + 1]);
//         }
//         Stack<char> stack = new Stack<char>();
//         string ans = "";
//         int index = 0;

//         while (index < n)
//         {
//             stack.Push(s[index]);

//             while (stack.Count > 0 && (index == n - 1 || stack.Peek() <= minFrom[index + 1]))
//             {
//                 ans += stack.Pop();
//             }

//             index++;
//         }
//         while (stack.Count > 0)
//         {
//             ans += stack.Pop();
//         }
//         return ans;
//     }


//     static void Main()
//     {
//         Console.WriteLine(RobotWithString("vzhofnpo"));
//     }
// }
