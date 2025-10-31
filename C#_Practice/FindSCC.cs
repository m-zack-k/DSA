/*
using System;
using System.Collections.Generic;

class SCCGraph
{
    private int _n;
    private List<int>[] _graph;

    public SCCGraph(int n)
    {
        _n = n;
        _graph = new List<int>[n];
        for (int i = 0; i < n; i++)
            _graph[i] = new List<int>();
    }

    public void AddEdge(int from, int to)
    {
        _graph[from].Add(to);
    }

    public List<List<int>> GetSCCs()
    {
        int[] ord = new int[_n];
        int[] low = new int[_n];
        bool[] onStack = new bool[_n];
        Stack<int> stack = new Stack<int>();
        List<List<int>> components = new List<List<int>>();

        for (int i = 0; i < _n; i++) ord[i] = -1;

        int order = 0;

        void DFS(int v)
        {
            ord[v] = low[v] = order++;
            stack.Push(v);
            onStack[v] = true;

            foreach (var to in _graph[v])
            {
                if (ord[to] == -1)
                {
                    DFS(to);
                    low[v] = Math.Min(low[v], low[to]);
                }
                else if (onStack[to])
                {
                    low[v] = Math.Min(low[v], ord[to]);
                }
            }

            if (low[v] == ord[v])
            {
                var component = new List<int>();
                while (true)
                {
                    int u = stack.Pop();
                    onStack[u] = false;
                    component.Add(u + 1); 
                    if (u == v) break;
                }
                components.Add(component);
            }
        }

        for (int i = 0; i < _n; i++)
            if (ord[i] == -1)
                DFS(i);

        return components;
    }
}

class Program
{
    static void Main()
    {
        
        var lines = new List<string>();
        string line;
        while ((line = Console.ReadLine()) != null && line != "")
            lines.Add(line);
        //string[] lines = File.ReadAllLines("input.txt");

        int n = int.Parse(lines[0]);
        var graph = new SCCGraph(n);

        for (int i = 1; i < lines.Count; i++)
        {
            var parts = lines[i].Split();
            int a = int.Parse(parts[0]) - 1;
            int b = int.Parse(parts[1]) - 1;
            graph.AddEdge(a, b);
        }

        var sccs = graph.GetSCCs();

        foreach (var group in sccs)
        {
            Console.WriteLine(string.Join(" ", group));
        }
    }
}
*/
