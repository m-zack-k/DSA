/*
using System;
using System.IO;
using System.Linq;
using static System.Console;

class Program
{
    static void Main()
    {
        Maxtreasure();
    }

    static void Maxtreasure()
    {
        string input = In.ReadToEnd();

        //string[] lines = File.ReadAllLines("input.txt");
        //This is for executing the test of examples for Kosuke's PC

        string[] lines = input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);

        int capacity = int.Parse(lines[0]);
        int n = int.Parse(lines[1]);
        int[,] valueArr = new int[capacity+1, n+1];//[value, ...Array: num of each treasure]
        string[] nameArr = new string[n];
        int[,] treasureArr = new int[n,2]; //[weight, value]
        int maxValue = 0;
        int weightOfMax = 0;

        for(int i=2; i<lines.Length; ++i){
            string[] line = lines[i].Split();
            nameArr[i-2] = line[0];
            treasureArr[i-2,0] = int.Parse(line[1]);
            treasureArr[i-2,1] = int.Parse(line[2]);
        }

        for (int i=0; i<=capacity; ++i){
            for (int j =0; j<n; ++j){
                int preWeight = i-treasureArr[j,0];
                if(preWeight>=0){
                    int currentValue = valueArr[preWeight,0]+treasureArr[j,1];
                    if (valueArr[i,0]<currentValue){
                    valueArr[i,0] = currentValue;
                    if (currentValue > maxValue){
                        maxValue = currentValue;
                        weightOfMax = i;
                    }
                    for (int k=1; k<n+1; ++k){
                        valueArr[i, k] = valueArr[preWeight,k];
                        if (k==j+1) valueArr[i,k]++;
                    }
                    }
                }
            }
        }
        WriteLine(maxValue);
        for (int i=1; i<n+1; ++i){
            if (valueArr[weightOfMax,i] !=0){
                WriteLine($"{nameArr[i-1]} {valueArr[weightOfMax,i]}");

            }
        }


    }
}
*/