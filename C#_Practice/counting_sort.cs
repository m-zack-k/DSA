// using System;

// class Program
// {
//     static void Main()
//     {
//         int[] a = [2, 5, 3, 0, 2, 3, 0, 3];
//         Console.WriteLine(string.Join(" ", counting(a, 5)));
//     }

//     public static int[] counting(int[] a, int max)
//     {
//         int n = a.Length;
//         int[] b = new int[max + 1];
//         int[] c = new int[n];

//         foreach (int val in a)
//         {
//             b[val]++;
//         }
//         for (int i = 1; i < b.Length; ++i)
//         {
//             b[i] += b[i - 1];
//         }
//         for (int i = n - 1; i >= 0; --i)
//         {
//             c[b[a[i]] - 1] = a[i];
//             b[a[i]]--;
//         }
//         return c;
        
//     }
// }