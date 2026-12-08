using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using GraphLab.Wpf.Algorithms;
using GraphLab.Wpf.Models;

namespace GraphLab.Wpf.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private const double CanvasWidth = 600;
    private const double CanvasHeight = 520;
    private const int MaxParsedVertex = 39;

    private static readonly Regex PairRegex = new(@"(\d+)\s*[-:\s]\s*(\d+)", RegexOptions.Compiled);

    private readonly DispatcherTimer timer = new();
    private readonly Random random = new();
    private readonly Dictionary<(int, int), EdgeViewModel> edgeLookup = new();

    private IGraph graph = new ListsGraph(1);
    private int vertexCount;
    private List<(int A, int B)> edgeList = new();
    private IReadOnlyList<SearchStep> steps = Array.Empty<SearchStep>();
    private int position;

    private bool isBreadthFirst = true;
    private bool useMatrix;
    private int startVertex;
    private int randomVertexCount = 8;
    private int randomDensity = 30;
    private double delayMs = 700;
    private bool isPlaying;
    private string edgesText = string.Empty;
    private string adjacencyText = string.Empty;
    private string statusText = string.Empty;
    private string orderText = string.Empty;
    private string treeText = string.Empty;
    private TraceRow? selectedRow;

    public MainViewModel()
    {
        timer.Interval = TimeSpan.FromMilliseconds(delayMs);
        timer.Tick += OnTimerTick;

        LoadLectureCommand = new RelayCommand(LoadLecture);
        GenerateCommand = new RelayCommand(GenerateRandom);
        ApplyEdgesCommand = new RelayCommand(ApplyEdgesText);
        PlayCommand = new RelayCommand(TogglePlay);
        StepCommand = new RelayCommand(StepForward, () => position < steps.Count);
        BackCommand = new RelayCommand(StepBack, () => position > 0);
        ResetCommand = new RelayCommand(Reset, () => position > 0);

        LoadLecture();
    }

    public ObservableCollection<VertexViewModel> Vertices { get; } = new();

    public ObservableCollection<EdgeViewModel> Edges { get; } = new();

    public ObservableCollection<int> VertexIds { get; } = new();

    public ObservableCollection<int> StructureItems { get; } = new();

    public ObservableCollection<TraceRow> TraceRows { get; } = new();

    public ICommand LoadLectureCommand { get; }

    public ICommand GenerateCommand { get; }

    public ICommand ApplyEdgesCommand { get; }

    public ICommand PlayCommand { get; }

    public ICommand StepCommand { get; }

    public ICommand BackCommand { get; }

    public ICommand ResetCommand { get; }

    public bool IsBreadthFirst
    {
        get => isBreadthFirst;
        set
        {
            if (!Set(ref isBreadthFirst, value))
            {
                return;
            }

            OnPropertyChanged(nameof(IsDepthFirst));
            OnPropertyChanged(nameof(StructureTitle));
            RebuildSteps();
        }
    }

    public bool IsDepthFirst
    {
        get => !isBreadthFirst;
        set => IsBreadthFirst = !value;
    }

    public bool UseMatrix
    {
        get => useMatrix;
        set
        {
            if (!Set(ref useMatrix, value))
            {
                return;
            }

            OnPropertyChanged(nameof(UseLists));
            CreateGraph();
            RebuildSteps();
        }
    }

    public bool UseLists
    {
        get => !useMatrix;
        set => UseMatrix = !value;
    }

    public int StartVertex
    {
        get => startVertex;
        set
        {
            if (value < 0 || value >= vertexCount)
            {
                return;
            }

            if (Set(ref startVertex, value))
            {
                RebuildSteps();
            }
        }
    }

    public int RandomVertexCount
    {
        get => randomVertexCount;
        set => Set(ref randomVertexCount, value);
    }

    public int RandomDensity
    {
        get => randomDensity;
        set => Set(ref randomDensity, value);
    }

    public double DelayMs
    {
        get => delayMs;
        set
        {
            if (Set(ref delayMs, value))
            {
                timer.Interval = TimeSpan.FromMilliseconds(value);
            }
        }
    }

    public bool IsPlaying
    {
        get => isPlaying;
        private set
        {
            if (Set(ref isPlaying, value))
            {
                OnPropertyChanged(nameof(PlayButtonText));
            }
        }
    }

    public string PlayButtonText => isPlaying ? "Пауза" : "Пуск";

    public string StructureTitle => isBreadthFirst
        ? "Очередь (первая вершина слева)"
        : "Стек (верхняя вершина справа)";

    public string EdgesText
    {
        get => edgesText;
        set => Set(ref edgesText, value);
    }

    public string AdjacencyText
    {
        get => adjacencyText;
        private set => Set(ref adjacencyText, value);
    }

    public string StatusText
    {
        get => statusText;
        private set => Set(ref statusText, value);
    }

    public string OrderText
    {
        get => orderText;
        private set => Set(ref orderText, value);
    }

    public string TreeText
    {
        get => treeText;
        private set => Set(ref treeText, value);
    }

    public TraceRow? SelectedRow
    {
        get => selectedRow;
        private set => Set(ref selectedRow, value);
    }

    private static List<(int A, int B)> Normalize(IEnumerable<(int A, int B)> edges)
    {
        var set = new SortedSet<(int A, int B)>();
        foreach (var (a, b) in edges)
        {
            if (a == b)
            {
                continue;
            }

            set.Add((Math.Min(a, b), Math.Max(a, b)));
        }

        return set.ToList();
    }

    private static Point[] CircleLayout(int n)
    {
        var points = new Point[n];
        double cx = CanvasWidth / 2;
        double cy = CanvasHeight / 2;
        double radius = Math.Min(CanvasWidth, CanvasHeight) / 2 - 40;

        for (int i = 0; i < n; i++)
        {
            double angle = -Math.PI / 2 + 2 * Math.PI * i / n;
            points[i] = new Point(cx + radius * Math.Cos(angle), cy + radius * Math.Sin(angle));
        }

        return points;
    }

    private void LoadLecture()
    {
        var edges = new List<(int A, int B)>
        {
            (0, 2), (1, 5), (1, 6), (1, 7), (2, 3), (2, 4), (2, 6), (3, 5), (4, 7)
        };

        var points = new[]
        {
            new Point(50, 260),
            new Point(540, 260),
            new Point(170, 260),
            new Point(260, 150),
            new Point(260, 370),
            new Point(390, 70),
            new Point(390, 260),
            new Point(390, 450)
        };

        LoadGraph(8, edges, points);
    }

    private void GenerateRandom()
    {
        var edges = new List<(int A, int B)>();
        for (int i = 0; i < randomVertexCount; i++)
        {
            for (int j = i + 1; j < randomVertexCount; j++)
            {
                if (random.Next(100) < randomDensity)
                {
                    edges.Add((i, j));
                }
            }
        }

        LoadGraph(randomVertexCount, edges, null);
    }

    private void ApplyEdgesText()
    {
        var edges = new List<(int A, int B)>();
        int max = 1;

        foreach (Match match in PairRegex.Matches(edgesText))
        {
            bool okA = int.TryParse(match.Groups[1].Value, out int a);
            bool okB = int.TryParse(match.Groups[2].Value, out int b);

            if (!okA || !okB || a > MaxParsedVertex || b > MaxParsedVertex)
            {
                StatusText = $"Номера вершин должны быть от 0 до {MaxParsedVertex}";
                return;
            }

            edges.Add((a, b));
            max = Math.Max(max, Math.Max(a, b));
        }

        if (edges.Count == 0)
        {
            StatusText = "Не удалось распознать рёбра. Формат: 0-1, 1-2, 2-3";
            return;
        }

        LoadGraph(max + 1, edges, null);
    }

    private void LoadGraph(int n, IEnumerable<(int A, int B)> edges, IReadOnlyList<Point>? points)
    {
        StopTimer();

        vertexCount = n;
        edgeList = Normalize(edges);
        var layout = points ?? CircleLayout(n);
        EdgesText = string.Join(", ", edgeList.Select(e => $"{e.A}-{e.B}"));

        Vertices.Clear();
        Edges.Clear();
        edgeLookup.Clear();
        VertexIds.Clear();

        for (int i = 0; i < n; i++)
        {
            Vertices.Add(new VertexViewModel(i, layout[i].X, layout[i].Y));
            VertexIds.Add(i);
        }

        foreach (var (a, b) in edgeList)
        {
            var edge = new EdgeViewModel(a, b, layout[a], layout[b]);
            Edges.Add(edge);
            edgeLookup[(a, b)] = edge;
        }

        startVertex = 0;
        OnPropertyChanged(nameof(StartVertex));

        CreateGraph();
        RebuildSteps();
    }

    private void CreateGraph()
    {
        graph = useMatrix ? new MatrixGraph(vertexCount) : new ListsGraph(vertexCount);
        foreach (var (a, b) in edgeList)
        {
            graph.AddEdge(a, b);
        }

        var lines = new List<string>();
        for (int i = 0; i < vertexCount; i++)
        {
            lines.Add($"{i} -> {string.Join(" ", graph.GetAdjacent(i))}");
        }

        AdjacencyText = string.Join(Environment.NewLine, lines);
    }

    private void RebuildSteps()
    {
        StopTimer();
        steps = GraphTraversal.Build(graph, startVertex, isBreadthFirst);
        position = 0;
        ApplyPosition();
    }

    private void ApplyPosition()
    {
        var structure = new List<int>();
        var visited = new bool[vertexCount];
        var tree = new List<(int, int)>();
        int current = -1;
        int discovered = -1;
        bool finished = position == steps.Count;

        if (position == 0)
        {
            structure.Add(startVertex);
            visited[startVertex] = true;
        }
        else
        {
            var step = steps[position - 1];
            structure.AddRange(step.StructureAfter);
            for (int i = 0; i < vertexCount; i++)
            {
                visited[i] = step.VisitedAfter[i];
            }

            tree.AddRange(step.TreeEdgesAfter);

            if (!finished)
            {
                current = step.Current;
                discovered = step.Discovered;
            }
        }

        foreach (var vertex in Vertices)
        {
            if (vertex.Id == current)
            {
                vertex.State = VertexState.Current;
            }
            else if (structure.Contains(vertex.Id))
            {
                vertex.State = VertexState.Queued;
            }
            else if (visited[vertex.Id])
            {
                vertex.State = VertexState.Done;
            }
            else
            {
                vertex.State = VertexState.Unvisited;
            }
        }

        var treeSet = tree.Select(e => (Math.Min(e.Item1, e.Item2), Math.Max(e.Item1, e.Item2))).ToHashSet();
        (int, int)? active = discovered >= 0
            ? (Math.Min(current, discovered), Math.Max(current, discovered))
            : null;

        foreach (var edge in Edges)
        {
            var key = (edge.From, edge.To);
            edge.IsTree = treeSet.Contains(key);
            edge.IsActive = active.HasValue && active.Value == key;
        }

        StructureItems.Clear();
        foreach (int v in structure)
        {
            StructureItems.Add(v);
        }

        SyncTraceRows();

        OrderText = string.Join(", ", new[] { startVertex }.Concat(tree.Select(e => e.Item2)));
        TreeText = tree.Count == 0 ? "—" : string.Join(", ", tree.Select(e => $"{e.Item1}-{e.Item2}"));
        StatusText = BuildStatus(finished, tree.Count + 1);

        CommandManager.InvalidateRequerySuggested();
    }

    private void SyncTraceRows()
    {
        while (TraceRows.Count > position)
        {
            TraceRows.RemoveAt(TraceRows.Count - 1);
        }

        while (TraceRows.Count < position)
        {
            int index = TraceRows.Count;
            var step = steps[index];
            TraceRows.Add(new TraceRow(index + 1, step.StructureBefore, step.VisitedBefore, step.NewVertex, step.TreeEdge));
        }

        SelectedRow = TraceRows.LastOrDefault();
    }

    private string BuildStatus(bool finished, int visitedCount)
    {
        string structureName = isBreadthFirst ? "очередь" : "стек";

        if (position == 0)
        {
            return $"Старт: вершина {startVertex} помещена в {structureName}";
        }

        var step = steps[position - 1];
        string text = step.Discovered >= 0
            ? $"Из вершины {step.Current} найдена новая вершина {step.Discovered}, ребро {step.Current}-{step.Discovered} добавлено в каркас"
            : $"У вершины {step.Current} нет непосещённых соседей, она удалена из структуры";

        if (finished)
        {
            text += $". Обход завершён, посещено {visitedCount} из {vertexCount}";
            if (visitedCount < vertexCount)
            {
                text += " (граф несвязный)";
            }
        }

        return text;
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (position >= steps.Count)
        {
            StopTimer();
            return;
        }

        position++;
        ApplyPosition();

        if (position >= steps.Count)
        {
            StopTimer();
        }
    }

    private void TogglePlay()
    {
        if (isPlaying)
        {
            StopTimer();
            return;
        }

        if (position >= steps.Count)
        {
            position = 0;
            ApplyPosition();
        }

        IsPlaying = true;
        timer.Start();
    }

    private void StopTimer()
    {
        timer.Stop();
        IsPlaying = false;
    }

    private void StepForward()
    {
        StopTimer();
        if (position < steps.Count)
        {
            position++;
            ApplyPosition();
        }
    }

    private void StepBack()
    {
        StopTimer();
        if (position > 0)
        {
            position--;
            ApplyPosition();
        }
    }

    private void Reset()
    {
        StopTimer();
        position = 0;
        ApplyPosition();
    }
}
