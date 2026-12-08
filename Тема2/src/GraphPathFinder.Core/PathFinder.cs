using System;
using System.Collections.Generic;

namespace GraphPathFinder.Core
{
    /// <summary>Алгоритмы поиска кратчайших путей: Дейкстра и Флойд–Уоршелл.</summary>
    public static class PathFinder
    {
        /// <summary>Алгоритм Дейкстры от источника (O(n^2), простой выбор минимума).
        /// prev[i] — вершина, из которой пришли в i на кратчайшем пути.</summary>
        public static double[] Dijkstra(GraphModel g, int source, out int[] prev)
        {
            int n = g.VertexCount;
            var dist = new double[n];
            var done = new bool[n];
            prev = new int[n];
            for (int i = 0; i < n; i++) { dist[i] = double.PositiveInfinity; prev[i] = -1; }
            dist[source] = 0;

            for (int step = 0; step < n; step++)
            {
                int u = -1; double best = double.PositiveInfinity;
                for (int i = 0; i < n; i++)
                    if (!done[i] && dist[i] < best) { best = dist[i]; u = i; }
                if (u < 0) break; // оставшиеся вершины недостижимы
                done[u] = true;
                for (int v = 0; v < n; v++)
                {
                    if (u == v || !g.HasEdge(u, v)) continue;
                    double nd = dist[u] + g.Matrix[u, v].Value;
                    if (nd < dist[v]) { dist[v] = nd; prev[v] = u; }
                }
            }
            return dist;
        }

        /// <summary>Восстановление маршрута по массиву предшественников. null — путь не существует.</summary>
        public static List<int> RestorePath(int source, int target, int[] prev)
        {
            var path = new List<int>();
            int v = target;
            while (v != -1)
            {
                path.Add(v);
                if (v == source) { path.Reverse(); return path; }
                v = prev[v];
            }
            return null;
        }

        /// <summary>Алгоритм Флойда–Уоршелла: кратчайшие пути между всеми парами вершин.
        /// next[i, j] — следующая вершина на кратчайшем пути из i в j.</summary>
        public static double[,] Floyd(GraphModel g, out int?[,] next)
        {
            int n = g.VertexCount;
            var d = new double[n, n];
            next = new int?[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    if (i == j) { d[i, j] = 0; continue; }
                    if (g.HasEdge(i, j)) { d[i, j] = g.Matrix[i, j].Value; next[i, j] = j; }
                    else d[i, j] = double.PositiveInfinity;
                }
            for (int k = 0; k < n; k++)
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        if (d[i, k] + d[k, j] < d[i, j])
                        {
                            d[i, j] = d[i, k] + d[k, j];
                            next[i, j] = next[i, k];
                        }
            return d;
        }

        /// <summary>Восстановление пути по матрице next из алгоритма Флойда.</summary>
        public static List<int> RestoreFloydPath(int i, int j, int?[,] next)
        {
            if (i == j) return new List<int> { i };
            if (!next[i, j].HasValue) return null;
            var path = new List<int> { i };
            while (i != j) { i = next[i, j].Value; path.Add(i); }
            return path;
        }
    }
}
