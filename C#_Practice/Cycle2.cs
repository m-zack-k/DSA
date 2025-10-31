/*
using System;
using System.Collections.Generic;
using static System.Console;

class Program
{
    static int[] parentArray;
    static string[] color;
    static List<int> cyclePath;

    static void Main()
    {
        
        int num = int.Parse(ReadLine()!);
        int[][] adj = new int[num + 1][];
        
        
        for (int i = 1; i <= num; ++i)
        {
            string[] words = ReadLine()!.Trim().Split();
            int m = int.Parse(words[0]);
            adj[i] = new int[m];
            for (int j = 0; j < m; ++j)
            {
                adj[i][j] = int.Parse(words[j + 1]);
            }
        }
        
        // The below is for testing on my own PC, Ignore!!
        /*
        string[] lines = File.ReadAllLines("input.txt");
        int num = int.Parse(lines[0]);
        int[][] adj = new int[num + 1][];

        for (int i = 1; i <= num; ++i)
        {
            string[] words = lines[i].Trim().Split();
            int m = int.Parse(words[0]);
            adj[i] = new int[m];
            for (int j = 0; j < m; ++j)
            {
                adj[i][j] = int.Parse(words[j + 1]);
            }
        }
        

        color = new string[num + 1];
        parentArray = new int[num + 1];
        Array.Fill(color, "white");
        Array.Fill(parentArray, -1);
        cyclePath = new List<int>();

        for (int i = 1; i <= num; ++i)
        {
            if (color[i] == "white" && isCyclic(adj, i))
            {
                int cycleStart = cyclePath[^1]; 
                List<int> cycle = new List<int>();
                cycle.Add(cycleStart);
                for (int j = cyclePath.Count - 2; j >= 0; --j)
                {
                    cycle.Add(cyclePath[j]);
                    if (cyclePath[j] == cycleStart) break;
                }
                WriteLine(cycle.Count);
                WriteLine(string.Join(" ", cycle));
                return;
            }
        }

        WriteLine("neni");
    }

    static bool isCyclic(int[][] adj, int visitingVertex)
    {
        color[visitingVertex] = "grey";
        
        foreach (int neighbor in adj[visitingVertex])
        {
            if (color[neighbor] == "white")
            {
                parentArray[neighbor] = visitingVertex;
                if (isCyclic(adj, neighbor)) return true;
            }
            else if (color[neighbor] == "grey")
            {
                int current = visitingVertex;
                while (current != neighbor)
                {
                    cyclePath.Add(current);
                    current = parentArray[current];
                }
                cyclePath.Add(neighbor);
                return true;
            }
        }

        color[visitingVertex] = "black";
        return false;
    }
}

*/

