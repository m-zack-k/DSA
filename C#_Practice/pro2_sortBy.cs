// // using System;


// //     static void Main()
// //     {
// //         string[] a = { "lemon", "apple", "pineapple", "pear", "fig" };
// //         string[] b = sortBy(a, t => t.Length);
// //         Console.WriteLine(String.Join(" ", b));

// //         int[] nums = { 5, 2, 9, 1, 3 };
// //         int[] sortedNums = sortBy(nums, n => n);
// //         Console.WriteLine(String.Join(" ", sortedNums));

// //         string[] fruits = { "banana", "apple", "cherry", "date" };
// //         string[] sortedFruits = sortBy(fruits, s => s);
// //         Console.WriteLine(String.Join(" ", sortedFruits)); // Expected: apple banana cherry date

// //         string[] words = { "kite", "bat", "cat", "zebra" };
// //         string[] sortedByLastChar = sortBy(words, w => w[w.Length - 1]);
// //         Console.WriteLine(String.Join(" ", sortedByLastChar));






// //     }

    // public static T[] sortBy<T, U>(T[] array, Func<T, U> f) where U : IComparable<U>
    // {
    //     if (array.Length < 2) return array;

    //     int mid = array.Length / 2;

    //     T[] left = new T[mid];
    //     T[] right = new T[array.Length - mid];

    //     Array.Copy(array, 0, left, 0, mid);
    //     Array.Copy(array, mid, right, 0, array.Length - mid);

    //     left = sortBy(left, f);
    //     right = sortBy(right, f);

    //     return Merge(left, right, f);
    // }

    // public static T[] Merge<T, U>(T[] a, T[] b, Func<T, U> f)
    //  where U : IComparable<U>
    // {
    //     T[] c = new T[a.Length + b.Length];

    //     int i = 0, j = 0;

    //     for (int k = 0; k < c.Length; ++k)
    //     {
    //         if (i == a.Length)
    //         {
    //             c[k] = b[j];
    //             ++j;
    //         }
    //         else if (j == b.Length)
    //         {
    //             c[k] = a[i];
    //             ++i;
    //         }
    //         else if (f(a[i]).CompareTo(f(b[j])) < 0)
    //         {
    //             c[k] = a[i];
    //             i++;
    //         }
    //         else
    //         {
    //             c[k] = b[j];
    //             ++j;
    //         }

    //     }
    //     return c;
    // }

// // }
