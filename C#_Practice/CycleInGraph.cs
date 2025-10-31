/*
using System;
using System.ComponentModel.DataAnnotations;
using static System.Console;

class Program {
    static void Main(){
        int num = int.Parse(ReadLine()!);
        int[][] adj = new int[num + 1][];      // 1 .. num
        
        for (int i = 1 ; i <= num ; ++i) {
            string[] words = ReadLine()!.Trim().Split(null);
            int m = int.Parse(words[0]);
            adj[i] = new int[m];
            for (int j = 0 ; j < m ; ++j){
                adj[i][j] = int.Parse(words[j + 1]);
            }
        }

        string[] color = new string[num + 1];
        for (int i = 1; i <= num + 1; ++i){
            color[i] = "white";
        }
        var cycle = IsCyclic(adj, color, 1);
        if (!cycle){
            WriteLine("neni");
        }
        else{

        }

        }
    public object IsCyclic(List<int> adj, List<string> color, int current){

        if(color[current] == "grey"){
            return true;
        }

        color[current] = "grey";
        bool cyclic = false;
        for (int i=1; i < adj[current].Length; ++i){
            cyclic = IsCyclic(adj, color, adj[current][i]); 
            if (cyclic == true){
                return color;
            }
            color[current] = "black";
            return false;

        }

    public

    }
    }

*/