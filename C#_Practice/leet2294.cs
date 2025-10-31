
using System;

public class Solution {
    
    static void Main(){
        int[] nums = [3, 1, 3, 4, 2];
        Console.WriteLine(PartitionArray(nums, 0));
    }
    
    
    public static  int PartitionArray(int[] nums, int k)
    {
        sortBy(nums, n => n);
        Console.WriteLine(nums);
        int ans = 1;
        int min = nums[0];
        for (int i = 1; i < nums.Length; ++i)
        {
            if (nums[i] - min > k)
            {
                min = nums[i];
                ans++;
            }
        }
        return ans;
    }
    
    public static T[] sortBy<T, U>(T[] array, Func<T, U> f) where U : IComparable<U>
    {
        if (array.Length < 2) return array;

        int mid = array.Length / 2;

        T[] left = new T[mid];
        T[] right = new T[array.Length - mid];

        Array.Copy(array, 0, left, 0, mid);
        Array.Copy(array, mid, right, 0, array.Length - mid);

        left = sortBy(left, f);
        right = sortBy(right, f);

        return Merge(left, right, f);
    }

    public static T[] Merge<T, U>(T[] a, T[] b, Func<T, U> f)
     where U : IComparable<U>
    {
        T[] c = new T[a.Length + b.Length];

        int i = 0, j = 0;

        for (int k = 0; k < c.Length; ++k)
        {
            if (i == a.Length)
            {
                c[k] = b[j];
                ++j;
            }
            else if (j == b.Length)
            {
                c[k] = a[i];
                ++i;
            }
            else if (f(a[i]).CompareTo(f(b[j])) < 0)
            {
                c[k] = a[i];
                i++;
            }
            else
            {
                c[k] = b[j];
                ++j;
            }

        }
        return c;
    }
}