using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;

// Standalone demonstration: not a copy or execution of the Fluent2 theme.
AppBuilder.Configure<Application>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
foreach (bool vertical in new[] { true, false })
{
    var scaledWhole = Probe(vertical, false, false);
    var visibleWhole = Probe(vertical, false, true);
    var scaledDrawing = Probe(vertical, true, false);
    Check(scaledWhole == (0, 0), "scaling the entire input surface misses the unscaled center");
    Check(visibleWhole == (1, 30), "visible strip still drags when entire surface is scaled");
    Check(scaledDrawing.Starts == 1 && scaledDrawing.Distance == 30, "full input surface accepts the center and drag");
    Console.WriteLine($"{(vertical ? "vertical" : "horizontal")}: whole-center={scaledWhole}; whole-visible={visibleWhole}; drawing-center={scaledDrawing}");
}

static (int Starts, double Distance) Probe(bool vertical, bool separateDrawing, bool pressVisibleStrip)
{
    var scale = new ScaleTransform(vertical ? 1d / 3 : 1, vertical ? 1 : 1d / 3);
    var origin = new RelativePoint(vertical ? 1 : 0.5, vertical ? 0.5 : 1, RelativeUnit.Relative);
    var thumb = new Thumb
    {
        Width = vertical ? 18 : 90, Height = vertical ? 90 : 18,
        HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left,
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Top,
        Margin = new Thickness(30),
        Template = new FuncControlTemplate<Thumb>((_, _) =>
        {
            var drawing = new Border { Background = Brushes.Blue };
            if (!separateDrawing) return drawing;
            drawing.RenderTransform = scale;
            drawing.RenderTransformOrigin = origin;
            return new Panel { Background = Brushes.Transparent, Children = { drawing } };
        })
    };
    if (!separateDrawing)
    {
        thumb.RenderTransform = scale;
        thumb.RenderTransformOrigin = origin;
    }
    var window = new Window { Width = 220, Height = 220, Content = thumb };
    int starts = 0;
    double distance = 0;
    thumb.DragStarted += (_, _) => ++starts;
    thumb.DragDelta += (_, e) => distance += vertical ? e.Vector.Y : e.Vector.X;
    window.Show();
    try
    {
        window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
        Check(thumb.Bounds.Size == new Size(vertical ? 18 : 90, vertical ? 90 : 18), "unscaled layout size");
        var center = thumb.Bounds.Center;
        if (pressVisibleStrip) center += vertical ? new Point(6, 0) : new Point(0, 6);
        var end = center + (vertical ? new Point(0, 30) : new Point(30, 0));
        window.MouseMove(center);
        window.MouseDown(center, MouseButton.Left);
        window.MouseMove(end);
        window.MouseUp(end, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        return (starts, distance);
    }
    finally { window.Close(); }
}
static void Check(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
