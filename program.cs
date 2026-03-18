using System;
using System.Collections.Generic;

class Program
{
    static void DFS(int city, Dictionary<int, List<int>> graph, HashSet<int> visited)
    {
        // Şəhəri ziyarət et
        visited.Add(city);
        Console.WriteLine("Ziyarət edildi: " + city);

        // Qonşu şəhərləri yoxla
        foreach (var neighbor in graph[city])
        {
            if (!visited.Contains(neighbor))
            {
                DFS(neighbor, graph, visited);
            }
        }
    }

    static void Main()
    {
        // Qrafın qurulması (şəhərlər və yollar)
        var graph = new Dictionary<int, List<int>>()
        {
            {1, new List<int>{2, 3}},
            {2, new List<int>{1, 4, 5}},
            {3, new List<int>{1, 6}},
            {4, new List<int>{2}},
            {5, new List<int>{2}},
            {6, new List<int>{3}}
        };

        var visited = new HashSet<int>();

        Console.WriteLine("DFS ilə gəzinti:");
        DFS(1, graph, visited);
    }
}
