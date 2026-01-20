using System;
using System.Collections.Generic;

namespace GraphPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            // ===== GRAPH INITIALIZATION =====
            int n = 5; // number of vertices (0 to 4)
            Graph graph = new Graph(n);

            // ===== ADD EDGES (UNDIRECTED) =====
            graph.AddEdge(0, 1);
            graph.AddEdge(0, 2);
            graph.AddEdge(1, 3);
            graph.AddEdge(2, 4);

            // ===== DFS =====
            Console.WriteLine("DFS Traversal:");
            graph.DFS(0);



            // ===== BFS =====
            Console.WriteLine("\nBFS Traversal:");
            graph.BFS(0);

            // ===== CYCLE DETECTION =====
            Console.WriteLine("\nCycle Present:");
            Console.WriteLine(graph.HasCycle());
        }
    }

    // ================= GRAPH DEFINITION =================
    class Graph
    {
        private int _n;
        private List<int>[] _adj;

        public Graph(int n)
        {
            _n = n;
            _adj = new List<int>[n];

            for (int i = 0; i < n; i++)
                _adj[i] = new List<int>();
        }

        // Undirected graph
        public void AddEdge(int u, int v)
        {
            _adj[u].Add(v);
            _adj[v].Add(u);
        }

        // ================= DFS =================
        public void DFS(int start)
        {
            bool[] visited = new bool[_n];
            DFSUtil(start, visited);
        }

        private void DFSUtil(int node, bool[] visited)
        {
            visited[node] = true;
            Console.Write(node + " ");

            foreach (int neighbor in _adj[node])
            {
                if (!visited[neighbor])
                    DFSUtil(neighbor, visited);
            }
        }

        // ================= BFS =================
        public void BFS(int start)
        {
            bool[] visited = new bool[_n];
            Queue<int> queue = new Queue<int>();

            visited[start] = true;
            queue.Enqueue(start);

            while (queue.Count > 0)
            {
                int node = queue.Dequeue();
                Console.Write(node + " ");

                foreach (int neighbor in _adj[node])
                {
                    if (!visited[neighbor])
                    {
                        visited[neighbor] = true;
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        public bool HasCycle()
        {
            bool[] visited = new bool[_n];

            for (int i = 0; i < _n; i++)
            {
                if (!visited[i] && HasCycleDFS(i, -1, visited))
                    return true;
            }
            return false;
        }

        private bool HasCycleDFS(int node, int parent, bool[] visited)
        {
            visited[node] = true;

            foreach (int neighbor in _adj[node])
            {
                if (!visited[neighbor])
                {
                    if (HasCycleDFS(neighbor, node, visited))
                        return true;
                }
                else if (neighbor != parent)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
