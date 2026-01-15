using System;
using System.Collections.Generic;
using System.Linq;

class MST
{
    // Define vertices
    static string[] vertices = { "A", "B", "C", "D" };

    // Define edges as list of tuples (vertex1, vertex2, weight)
    static List<(string, string, int)> edges = new List<(string, string, int)>
    {
        ("A", "B", 1),
        ("C", "D", 2),
        ("A", "C", 3),
        ("B", "C", 4),
        ("B", "D", 5)
    };

    // Adjacency list for graph representation
    static Dictionary<string, List<(string, int)>> graph = new Dictionary<string, List<(string, int)>>();

    static void Main(string[] args)
    {
        // Build adjacency list
        BuildGraph();

        Console.WriteLine("=== Minimum Spanning Tree Algorithms ===\n");

        // Run Prim's algorithm
        Console.WriteLine("Prim's Algorithm (starting from A):");
        var primResult = PrimMST();
        PrintResult(primResult);

        Console.WriteLine("\nKruskal's Algorithm:");
        var kruskalResult = KruskalMST();
        PrintResult(kruskalResult);

        Console.WriteLine("\nPress any key to exit");
        Console.ReadKey();
    }

    static void BuildGraph()
    {
        foreach (var vertex in vertices)
        {
            graph[vertex] = new List<(string, int)>();
        }

        foreach (var (u, v, w) in edges)
        {
            graph[u].Add((v, w));
            graph[v].Add((u, w)); // Undirected graph
        }
    }

    static List<(string, string, int)> PrimMST()
    {
        var mst = new List<(string, string, int)>();
        var visited = new HashSet<string>();
        var priorityQueue = new SortedSet<(int, string, string)>(); // (weight, from, to)

        // Start from vertex A
        visited.Add("A");

        // Add all edges from A to priority queue
        foreach (var (neighbor, weight) in graph["A"])
        {
            priorityQueue.Add((weight, "A", neighbor));
        }

        while (priorityQueue.Count > 0 && visited.Count < vertices.Length)
        {
            var (weight, from, to) = priorityQueue.Min;
            priorityQueue.Remove(priorityQueue.Min);

            if (visited.Contains(to)) continue;

            visited.Add(to);
            mst.Add((from, to, weight));

            // Add edges from newly visited vertex
            foreach (var (neighbor, edgeWeight) in graph[to])
            {
                if (!visited.Contains(neighbor))
                {
                    priorityQueue.Add((edgeWeight, to, neighbor));
                }
            }
        }

        return mst;
    }

    static List<(string, string, int)> KruskalMST()
    {
        var mst = new List<(string, string, int)>();
        var parent = new Dictionary<string, string>();
        var rank = new Dictionary<string, int>();

        // Initialize union-find
        foreach (var vertex in vertices)
        {
            parent[vertex] = vertex;
            rank[vertex] = 0;
        }

        // Sort edges by weight
        var sortedEdges = edges.OrderBy(e => e.Item3).ToList();

        foreach (var (u, v, w) in sortedEdges)
        {
            if (Find(parent, u) != Find(parent, v))
            {
                Union(parent, rank, u, v);
                mst.Add((u, v, w));
            }
        }

        return mst;
    }

    static string Find(Dictionary<string, string> parent, string vertex)
    {
        if (parent[vertex] != vertex)
        {
            parent[vertex] = Find(parent, parent[vertex]); // Path compression
        }
        return parent[vertex];
    }

    static void Union(Dictionary<string, string> parent, Dictionary<string, int> rank, string u, string v)
    {
        string rootU = Find(parent, u);
        string rootV = Find(parent, v);

        if (rank[rootU] < rank[rootV])
        {
            parent[rootU] = rootV;
        }
        else if (rank[rootU] > rank[rootV])
        {
            parent[rootV] = rootU;
        }
        else
        {
            parent[rootV] = rootU;
            rank[rootU]++;
        }
    }

    static void PrintResult(List<(string, string, int)> mst)
    {
        Console.WriteLine("Selected edges:");
        int totalWeight = 0;
        foreach (var (u, v, w) in mst)
        {
            Console.WriteLine($"  ({u}, {v}) with weight {w}");
            totalWeight += w;
        }
        Console.WriteLine($"Total weight: {totalWeight}");
    }
}