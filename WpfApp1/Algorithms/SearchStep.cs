namespace GraphLab.Wpf.Algorithms;

public sealed class SearchStep
{
    public required string StructureBefore { get; init; }

    public required string VisitedBefore { get; init; }

    public required string NewVertex { get; init; }

    public required string TreeEdge { get; init; }

    public required int Current { get; init; }

    public required int Discovered { get; init; }

    public required IReadOnlyList<int> StructureAfter { get; init; }

    public required IReadOnlyList<bool> VisitedAfter { get; init; }

    public required IReadOnlyList<(int From, int To)> TreeEdgesAfter { get; init; }
}
