// using System;

// class Program {
//     public static void Main(){
//         Console.WriteLine(firstWins(5, 3, 4));
//         Console.WriteLine(firstWins(11, 5, 4));
//         Console.WriteLine(firstWins(10, 5, 4));
//         Console.WriteLine(firstWins(9, 5, 4));
//         Console.WriteLine(firstWins(5, 1, 1));
//         Console.WriteLine(firstWins(6, 1, 1));
//         Console.WriteLine(firstWins(6, 2, 2));
//         Console.WriteLine(firstWins(4, 3, 2));
//         Console.WriteLine(firstWins(4, 3, 2));  // Output: True
//         Console.WriteLine(firstWins(5, 3, 2));  // Output: False
//         Console.WriteLine(firstWins(6, 2, 3));  // Output: True
//         Console.WriteLine(firstWins(7, 2, 3));  // Output: False

//     }

//     public static bool firstWins(int n, int a, int b){
//         bool[,] dp = new bool[3,n+1];
//         dp[1, 0] = false; dp[2, 0] = false;
//         dp[1, 1] = true; dp[2, 1] = true;
//         for (int i=2; i<=n; ++i){
//             if (i - a >= 0){
//                 dp[1, i] = !(dp[2, i-1]) || !(dp[2, i-a]);
//             } else {
//                 dp[1,i] = !(dp[2, i-1]);
//             }
//             if (i - b >= 0){
//                 dp[2,i] = !(dp[1, i-1]) || !(dp[1, i-b]);
//             } else {
//                 dp[2,i] = !(dp[1, i-1]);
//             }
//         }
//         return dp[1, n];
//     }
// }