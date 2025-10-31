
/*
using System;
using System.ComponentModel.DataAnnotations;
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

        FindPermutation(permutation, n, k);
        

    }

    static void FindPermutation(int[] current, int n, int k)
    {
        k = mod(k, Factorial(n));
        for (int i = 1; i <=k; ++i){
            current = NextPermutation(current);
        }

        WriteLine(string.Join(" ", current));         

    }

    static int[] NextPermutation(int[] current){
        int pivot = -1;
        for (int i = current.Length -2; i>=0; --i){
            if (current[i] < current[i+1]){
                pivot = i;
                break;
            }
        }
        if (pivot != -1){
            for (int j = current.Length-1; j > pivot; --j ){
                if (current[j] > current[pivot]){
                    (current[pivot], current[j]) = (current[j], current[pivot]);
                    break;
                }
            }
            Array.Reverse(current, pivot+1, current.Length - (pivot + 1));
        } else{
            Array.Sort(current);
        }
        return current;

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