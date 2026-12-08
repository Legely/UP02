using System;

namespace GraphPathFinder.Core
{
    /// <summary>Модель взвешенного графа на основе матрицы смежности.</summary>
    public class GraphModel
    {
        public int VertexCount { get; private set; }
        public string[] Names { get; set; }
        public double?[,] Matrix { get; private set; }

        public GraphModel(int vertexCount)
        {
            if (vertexCount < 1) throw new ArgumentException("Число вершин должно быть не меньше 1.");
            VertexCount = vertexCount;
            Matrix = new double?[vertexCount, vertexCount];
            Names = new string[vertexCount];
            for (int i = 0; i < vertexCount; i++) Names[i] = ((char)('A' + i)).ToString();
        }

        /// <summary>Задаёт ребро (i, j) весом w. При directed = false ребро добавляется в обе стороны.</summary>
        public void SetEdge(int i, int j, double w, bool directed = false)
        {
            Matrix[i, j] = w;
            if (!directed) Matrix[j, i] = w;
        }

        public bool HasEdge(int i, int j) => Matrix[i, j].HasValue;
    }
}
