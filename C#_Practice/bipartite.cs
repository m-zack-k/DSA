/*
using System;
using static System.Console;
using System.Collections.Generic;

class Program
{

    public static void Main(){
        string input = In.ReadToEnd();

        //string[] lines = File.ReadAllLines("input.txt");

        string[] lines = input.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        int numOfCities = int.Parse(lines[0]);
        List<int>[] g = new List<int>[numOfCities + 1];
        for (int i = 0; i <= numOfCities; i++) {
            g[i] = new List<int>();
        }
        for (int i = 2; i < lines.Length; ++i){
            string[] line = lines[i].Split(' ');
            g[int.Parse(line[0])].Add(int.Parse(line[1]));
            g[int.Parse(line[1])].Add(int.Parse(line[0]));
        }
        if (!IsBipartite(g, numOfCities, out int[] colors)) WriteLine("Nelze");
        else{
            List<int> group1 = new List<int>();
            List<int> group2 = new List<int>();

            for (int i = 1; i <= numOfCities; ++i)
            {
                if (colors[i] == colors[1])
                    group1.Add(i);
                else
                    group2.Add(i);
            }

            WriteLine(string.Join(" ", group1));
            WriteLine(string.Join(" ", group2));
        }


    }

    public static bool IsBipartite(List<int>[] g, int numOfCities, out int[] colors){
        colors = new int[numOfCities + 1];
        Array.Fill(colors, 0);

        for (int startNode = 1; startNode <= numOfCities; startNode++){
            if (colors[startNode] == 0){
                Queue<int> queue = new Queue<int>();
                queue.Enqueue(startNode);
                colors[startNode] = 1;

                while(queue.Count > 0){
                    int node = queue.Dequeue();

                    foreach (var neighbor in g[node]){
                        if (colors[neighbor] == 0){
                            colors[neighbor] = -colors[node];
                            queue.Enqueue(neighbor);
                        }
                        else if (colors[neighbor] == colors[node]) return false;

                    }
                }
            }
        }
        return true;

    }


}

*/


