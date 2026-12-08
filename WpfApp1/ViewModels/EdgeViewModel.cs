using System.Windows;

namespace GraphLab.Wpf.ViewModels;

public sealed class EdgeViewModel : ViewModelBase
{
    private bool isTree;
    private bool isActive;

    public EdgeViewModel(int from, int to, Point a, Point b)
    {
        From = from;
        To = to;
        X1 = a.X;
        Y1 = a.Y;
        X2 = b.X;
        Y2 = b.Y;
    }

    public int From { get; }

    public int To { get; }

    public double X1 { get; }

    public double Y1 { get; }

    public double X2 { get; }

    public double Y2 { get; }

    public bool IsTree
    {
        get => isTree;
        set => Set(ref isTree, value);
    }

    public bool IsActive
    {
        get => isActive;
        set => Set(ref isActive, value);
    }
}
