namespace GraphLab.Wpf.ViewModels;

public enum VertexState
{
    Unvisited,
    Queued,
    Current,
    Done
}

public sealed class VertexViewModel : ViewModelBase
{
    public const double Radius = 20;

    private VertexState state;

    public VertexViewModel(int id, double x, double y)
    {
        Id = id;
        X = x;
        Y = y;
    }

    public int Id { get; }

    public double X { get; }

    public double Y { get; }

    public double Left => X - Radius;

    public double Top => Y - Radius;

    public VertexState State
    {
        get => state;
        set => Set(ref state, value);
    }
}
