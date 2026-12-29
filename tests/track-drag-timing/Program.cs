using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;

AppBuilder.Configure<Application>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
if (args.Length != 1 || args[0] is not ("old" or "new"))
    throw new ArgumentException("Pass old for 12.2.1 or new for 12.2.2.");
bool old = args[0] == "old";

// This is a deliberately controlled routed-event diagnostic, not native mouse input.
foreach (bool reversed in new[] { false, true })
{
    var thumb = new Thumb { Width = 100, Height = 20 };
    var track = new Track
    {
        Thumb = thumb, Orientation = Orientation.Horizontal, IsDirectionReversed = reversed,
        ViewportSize = double.NaN, Minimum = 0, Maximum = 400, Value = 200
    };
    track.Measure(new Size(200, 20));
    track.Arrange(new Rect(0, 0, 200, 20));
    var initialX = thumb.Bounds.X;
    double sign = reversed ? -1 : 1;
    Check(initialX, 50, "initial thumb position");

    // With no intervening Arrange, Thumb vectors are relative to the same drag anchor.
    thumb.RaiseEvent(new VectorEventArgs { RoutedEvent = Thumb.DragStartedEvent, Vector = default });
    var values = new List<double>();
    foreach (var displacement in new[] { 10d, 20d, 20d })
    {
        thumb.RaiseEvent(new VectorEventArgs
        {
            RoutedEvent = Thumb.DragDeltaEvent, Vector = new Vector(displacement, 0)
        });
        values.Add(track.Value);
    }
    var expected = (old ? new[] { 40d, 120d, 200d } : new[] { 40d, 80d, 80d })
        .Select(delta => 200 + sign * delta).ToArray();
    for (int i = 0; i < expected.Length; i++)
        Check(values[i], expected[i], $"event {i + 1}");
    // Only now arrange; geometry will reflect the resulting values.
    track.Arrange(new Rect(0, 0, 200, 20));
    Check(thumb.Bounds.X - initialX, old ? 50 : 20, "arranged displacement");
    thumb.RaiseEvent(new VectorEventArgs { RoutedEvent = Thumb.DragCompletedEvent, Vector = default });
    Console.WriteLine($"reversed={reversed}; values={string.Join(",", values)}; moved={thumb.Bounds.X - initialX}");
}

static void Check(double got, double expected, string description)
{
    if (!double.IsFinite(got) || Math.Abs(got - expected) > 0.000001)
        throw new InvalidOperationException($"{description}: expected {expected}, got {got}");
}
