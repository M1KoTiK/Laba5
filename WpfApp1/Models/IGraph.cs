namespace GraphLab.Wpf.Models;

public interface IGraph
{
    int Size { get; }

    bool ContainsEdge(int v1, int v2);

    void AddEdge(int v1, int v2);

    IEnumerable<int> GetAdjacent(int v);
}
