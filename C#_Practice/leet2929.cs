// using System;
// using Gtk;
// using static System.Console;

// class Program
// {
//     static void Main()
//     {

//     }

//     static public long DistributeCandies(int n, int limit)
//     {
//         long comb2(int x) => (long)x * (x - 1) / 2;

//         if (n > 3 * limit)
//         {
//             return 0;
//         }
//         long result = comb2(n + 2);
//         if (n > limit)
//         {
//             result -= 3 * comb2(n - limit + 1);
//         }
//         if (n - 2 >= 2 * limit)
//         {
//             result += 3 * comb2(n - 2 * limit);
//         }
//         return result;
//     }

// }
