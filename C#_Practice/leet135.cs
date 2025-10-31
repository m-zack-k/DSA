/*
using System;
using static System.Console;

class Program
{
    static void Main()
    {
        int[] a = [1, 2, 2];
        WriteLine(Candy(a));
    }

    static public int Candy(int[] ratings)

    {
        int children = ratings.Length;
        int[] left = new int[children];
        int[] right = new int[children];
        Array.Fill<int>(left, 1);
        Array.Fill<int>(right, 1);

        for (int i = 1; i < children; ++i)
        {
            if (ratings[i - 1] < ratings[i]) left[i] = left[i - 1] + 1;
        }
        for (int i = children - 2; 0 <= i; --i)
        {
            if (ratings[i + 1] < ratings[i]) right[i] = right[i + 1] + 1;
        }
        int total = 0;
        for (int i = 0; i < children; ++i)
        {
            total += Math.Max(left[i], right[i]);
        }
        return total;
    }

}
*/
