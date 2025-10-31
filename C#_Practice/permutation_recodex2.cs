/*using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using static System.Console;

class Program
{
    static void Main()
    {
        string input = In.ReadToEnd();

        //string[] lines = File.ReadAllLines("input.txt");
        //This is for executing the test of examples for Kosuke's PC

        string[] lines = input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        int n, k;
        string[] firstLine = lines[0].Split(' ');
    
        n = int.Parse(firstLine[0]);
        k = int.Parse(firstLine[1]);

        int[] permutation = lines[1]
            .Split(' ')
            .Select(int.Parse)
            .ToArray();

        PermutationAfterKsteps(permutation, n, k);
        

    }
    static void PermutationAfterKsteps(int[] permutaion, int n,int k){
        int currentIndex = GetIndexFromPermutation(permutaion);
        int IndexAfter = mod(currentIndex+k, Factorial(n));
        WriteLine(string.Join(" ", FindKthPermutation(n, IndexAfter)));
    }

    static int GetIndexFromPermutation(int[] perm)
{
    int n = perm.Length;
    int index = 0;
    bool[] used = new bool[n + 1];
    for (int i = 0; i < n; i++)
    {
        int count = 0;
        for (int j = 1; j < perm[i]; j++)
        {
            if (!used[j]) count++;
        }
        index += count * Factorial(n - i - 1);
        used[perm[i]] = true;
    }
    return index;
}
   
    static int[] FindKthPermutation(int n, int k)
{
    List<int> numbers = Enumerable.Range(1, n).ToList();
    int[] result = new int[n];

    for (int i = 0; i < n; i++)
    {
        int f = Factorial(n - i - 1);
        int index = k / f;
        result[i] = numbers[index];
        numbers.RemoveAt(index);
        k %= f;
    }

    return result;
}


    static List<int> GetPermutation(int n, int k, SortedSet<int> nums, List<int> result)
    {
        if (n == 0)
            return result;

        int value;

        if (k <= 1 || k <= Factorial(n-1))
        {
            value = (k == 0) ? nums.Max : nums.Min;
        }
        else
        {
            int index = k / Factorial(n-1);
            k = Factorial(n-1);
            if (k == 0) index--;
            value = nums.ToArray()[index];
        }

        result.Add(value);
        nums.Remove(value);
        return GetPermutation(n - 1, k, nums, result);
    }

    static int Factorial(int n){
        int result = 1;
        for (int i = n; i>1; --i){
            result *= i;
        }
        return result;
    }

    static int mod(int n, int m){
        return (n%m + m)%m;
    }
}
*/