// using System;
// using System.IO;
// using static System.Console;

// class Program
// {
//     static void Main()
//     {

//         string[] lines = File.ReadAllLines("mch.in");

//         //string input = In.ReadToEnd();

//         //string[] lines = File.ReadAllLines("input.txt");
//         //This is for executing the test of examples for Kosuke's PC

//         //string[] lines = input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        
//         int firstLine = int.Parse(lines[0]);
//         int totalMatrices = firstLine - 1;
//         int[] matrices = new int[firstLine];
//         for (int i=1; i<lines.Length; ++i){
//             matrices[i-1] = int.Parse(lines[i]);
//         }  
        
//         Optimazation(totalMatrices, matrices);

//     }
    
//     static void Optimazation(int n, int[] matrices)
// {
//     int[,] CostTable = new int[n+1, n+1];
//     int[,] splitPoints = new int[n+1, n+1]; 


//     for (int length = 2; length <= n; ++length){
//         for (int i = 1; i <= n - length+1; ++i){
//             int j = i + length - 1;
//             CostTable[i,j] = int.MaxValue;
//             for (int k = i; k<j; ++k){
//                 int cost = CostTable[i,k] + CostTable[k+1,j] + matrices[i -1]*matrices[k]*matrices[j];
//                 if (cost < CostTable[i,j]){
//                     CostTable[i,j] = cost;
//                     splitPoints[i,j] = k;
//                 }
//             }
//         }
//     }
//     WriteLine(MatricesOrder(splitPoints, 1,n));
//     WriteLine(CostTable[1,n]);
// }

//    static string MatricesOrder(int[,] splitPoints, int i, int j){
//     if (i == j) return $"A{i}";
//     int k = splitPoints[i,j];
//     string left = MatricesOrder(splitPoints, i, k);
//     string right = MatricesOrder(splitPoints, k+1, j);
//     return $"({left}*{right})";
//    }
// }