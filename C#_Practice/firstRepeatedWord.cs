// using System;
// using static System.Console;
// using System.Collections.Generic;

// class Program
// {
//     static void Main()
//     {
//         WriteLine(first_dup(ReadLine()));
//     }

//     static public string? first_dup(string s)
//     {
//         string ans = "";
//         Dictionary<string, int> map = new Dictionary<string, int>();
//         string[] words = s.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToArray();

//         for (int i = words.Length-1; i>=0; --i){
//             string current = words[i]; 
//             if(map.ContainsKey(current)){
//                 map[current]++;
//                 if (map[current] > 1) ans = current;
//             } else{
//                 map.Add(current, 1);
//             }
//         }

//         if (ans == "") return null;
//         else return ans;

//     }

// }
