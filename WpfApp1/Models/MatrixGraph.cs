namespace GraphLab.Wpf.Models;

public sealed class MatrixGraph : IGraph
{
    private readonly int[,] matrix;

    public MatrixGraph(int size)
    {
        Size = size;
        matrix = new int[size, size];
    }

    public int Size { get; }

    public bool ContainsEdge(int v1, int v2)
    {
        return matrix[v1, v2] == 1;
    }

    public void AddEdge(int v1, int v2)
    {
        matrix[v1, v2] = 1;
        matrix[v2, v1] = 1;
    }

    public IEnumerable<int> GetAdjacent(int v)
    {
        for (int i = 0; i < Size; i++)
        {
            if (matrix[v, i] == 1)
            {
                yield return i;
            }
        }
    }
}
