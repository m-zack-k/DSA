// using System;
// using System.Collections.Generic;
// using System.Linq;

// class Program
// {
//     static bool is_clique(Dictionary<string, List<string>> graph, List<string> ids)
//     {
//         for (int i = 0; i < ids.Count; i++)
//         {
//             for (int j = i + 1; j < ids.Count; j++)
//             {
//                 string u = ids[i];
//                 string v = ids[j];
//                 if (!(graph[u].Contains(v) && graph[v].Contains(u)))
//                 {
//                     return false;
//                 }
//             }
//         }
//         return true;
//     }

//     static List<string> largest_clique(Dictionary<string, List<string>> graph)
//     {
//         List<string> vertices = graph.Keys.ToList();
//         List<string> maxClique = new List<string>();

//         void Search(int index, List<string> current)
//         {
//             if (index == vertices.Count)
//             {
//                 if (is_clique(graph, current) && current.Count > maxClique.Count)
//                 {
//                     maxClique = new List<string>(current);
//                 }
//                 return;
//             }

//             current.Add(vertices[index]);
//             Search(index + 1, current);
//             current.RemoveAt(current.Count - 1);

//             Search(index + 1, current);
//         }

//         Search(0, new List<string>());
//         return maxClique;
//     }

//     static void Main()
//     {
//         var my_graph = new Dictionary<string, List<string>>
//         {
//             ["a"] = new List<string> { "b", "c", "d", "e" },
//             ["b"] = new List<string> { "a", "c", "d", "e" },
//             ["c"] = new List<string> { "a", "b", "e" },
//             ["d"] = new List<string> { "a", "b" },
//             ["e"] = new List<string> { "a", "b", "c" }
//         };

//         Console.WriteLine(is_clique(my_graph, new List<string> { "a", "b", "d" })); // True
//         Console.WriteLine(is_clique(my_graph, new List<string> { "a", "c", "d" })); // False

//         List<string> c = largest_clique(my_graph);
//         Console.WriteLine(string.Join(" ", c)); // e.g., a b c e
//     }
// }
