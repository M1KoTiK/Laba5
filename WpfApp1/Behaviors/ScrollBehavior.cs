using System.Windows;
using System.Windows.Controls;

namespace GraphLab.Wpf.Behaviors;

public static class ScrollBehavior
{
    public static readonly DependencyProperty AutoScrollProperty = DependencyProperty.RegisterAttached(
        "AutoScroll",
        typeof(bool),
        typeof(ScrollBehavior),
        new PropertyMetadata(false, OnAutoScrollChanged));

    public static bool GetAutoScroll(DependencyObject element)
    {
        return (bool)element.GetValue(AutoScrollProperty);
    }

    public static void SetAutoScroll(DependencyObject element, bool value)
    {
        element.SetValue(AutoScrollProperty, value);
    }

    private static void OnAutoScrollChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not DataGrid grid)
        {
            return;
        }

        if ((bool)e.NewValue)
        {
            grid.SelectionChanged += OnSelectionChanged;
        }
        else
        {
            grid.SelectionChanged -= OnSelectionChanged;
        }
    }

    private static void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (sender is DataGrid grid && grid.SelectedItem != null)
        {
            grid.ScrollIntoView(grid.SelectedItem);
        }
    }
}
