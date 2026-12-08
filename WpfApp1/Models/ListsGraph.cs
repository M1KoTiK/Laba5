namespace GraphLab.Wpf.Models;

public sealed class ListsGraph : IGraph
{
    private readonly List<int>[] vertexes;

    public ListsGraph(int size)
    {
        Size = size;
        vertexes = new List<int>[size];
        for (int i = 0; i < size; i++)
        {
            vertexes[i] = new List<int>();
        }
    }

    public int Size { get; }

    public bool ContainsEdge(int v1, int v2)
    {
        return vertexes[v1].Contains(v2);
    }

    public void AddEdge(int v1, int v2)
    {
        if (ContainsEdge(v1, v2))
        {
            return;
        }

        InsertSorted(vertexes[v1], v2);
        InsertSorted(vertexes[v2], v1);
    }

    public IEnumerable<int> GetAdjacent(int v)
    {
        return vertexes[v];
    }

    private static void InsertSorted(List<int> list, int value)
    {
        int index = list.BinarySearch(value);
        if (index < 0)
        {
            index = ~index;
        }

        list.Insert(index, value);
    }
}
