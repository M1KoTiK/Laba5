using GraphLab.Wpf.Models;

namespace GraphLab.Wpf.Algorithms;

public static class GraphTraversal
{
    public static IReadOnlyList<SearchStep> Build(IGraph graph, int startVertex, bool breadthFirst)
    {
        var steps = new List<SearchStep>();
        var visited = new bool[graph.Size];
        var structure = new List<int> { startVertex };
        var tree = new List<(int From, int To)>();
        visited[startVertex] = true;

        while (structure.Count > 0)
        {
            string structureBefore = string.Join(" ", structure);
            string visitedBefore = FormatVisited(visited);
            int current = breadthFirst ? structure[0] : structure[^1];
            int next = graph.GetAdjacent(current).FirstOrDefault(v => !visited[v], -1);
            string newVertex = "NO";
            string edge = string.Empty;

            if (next >= 0)
            {
                visited[next] = true;
                structure.Add(next);
                tree.Add((current, next));
                newVertex = next.ToString();
                edge = $"{current}-{next}";
            }
            else if (breadthFirst)
            {
                structure.RemoveAt(0);
            }
            else
            {
                structure.RemoveAt(structure.Count - 1);
            }

            steps.Add(new SearchStep
            {
                StructureBefore = structureBefore,
                VisitedBefore = visitedBefore,
                NewVertex = newVertex,
                TreeEdge = edge,
                Current = current,
                Discovered = next,
                StructureAfter = structure.ToArray(),
                VisitedAfter = visited.ToArray(),
                TreeEdgesAfter = tree.ToArray()
            });
        }

        return steps;
    }

    private static string FormatVisited(bool[] visited)
    {
        return new string(visited.Select(v => v ? '+' : '-').ToArray());
    }
}
