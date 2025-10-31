// using System;

// class Solution3
// {
//     public static void Main()
//     {
//         Box[] boxes = {
//         new Box(3, 3, 3),   // A
//         new Box(10, 5, 5),  // B
//         new Box(5, 10, 2),  // D
//         new Box(4, 8, 4)    // C
//     };

//         Console.WriteLine(maxHeight(boxes));
//     }
//     public class Box
//     {
//         public int width, depth, height;

//         public Box(int width, int depth, int height)
//         {
//             this.width = width; this.depth = depth; this.height = height;

//         }
//     }

//     public static int maxHeight(Box[] b)
//     {
//         Array.Sort(b, (r, s) =>
//         {
//             if (r.width != s.width)
//             {
//                 return r.width.CompareTo(s.width);
//             }
//             else
//             {
//                 return r.depth.CompareTo(s.depth);
//             }
//         }
//         );
//         int n = b.Length;
//         int[] dp = new int[n];
//         int max = 0;
//         for (int i = 0; i < n; ++i)
//         {
//             dp[i] = b[i].height;
//             for (int j = 0; j < i; ++j)
//             {
//                 if (b[j].width < b[i].width && b[j].depth < b[i].depth)
//                 {
//                     dp[i] = Math.Max(dp[i], dp[j] + b[i].height);

//                 }

//             }
//             max = Math.Max(max, dp[i]);
//         }
//         return max;

//     }

// }


