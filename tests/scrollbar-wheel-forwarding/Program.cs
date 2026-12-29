using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
#if CASE_1222
using Avalonia.Input.Raw;
#endif

// Controlled public routed-event exercise, not a native input/device test.
AppBuilder.Configure<Application>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
var bar = new ScrollBar { Orientation = Orientation.Vertical, Visibility = ScrollBarVisibility.Visible, AllowAutoHide = false, Width = 12 };
var presenter = new ProbePresenter { Name = "PART_ContentPresenter", Content = new Border { Height = 500 } };
var viewer = new ScrollViewer
{
    Width = 200, Height = 100,
    Template = new FuncControlTemplate<ScrollViewer>((_, scope) =>
    {
        scope.Register(presenter.Name!, presenter);
        var panel = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") };
        panel.Children.Add(presenter);
        Grid.SetColumn(bar, 1);
        panel.Children.Add(bar);
        return panel;
    })
};
var window = new Window { Width = 220, Height = 140, Content = viewer };
window.Show();
try
{
    window.UpdateLayout();
    Check(Math.Abs(presenter.Extent.Height - 500) < 0.000001 &&
        Math.Abs(presenter.Viewport.Height - 100) < 0.000001, "overflow fixture");
    Check(bar.TemplatedParent == viewer, "scrollbar template owner");
    using var pointer = new Pointer(42, PointerType.Mouse, true);
    var original = MakeEvent(bar, pointer, window);
    bar.RaiseEvent(original);
    var forwarded = presenter.Last ?? throw new InvalidOperationException("no presenter event");
    Check(original.Handled && !ReferenceEquals(forwarded, original), "handled original, new event");
    Check(forwarded.Delta == original.Delta && forwarded.Pointer == pointer && forwarded.Timestamp == original.Timestamp &&
        forwarded.GetPosition(window) == original.GetPosition(window) && forwarded.KeyModifiers == original.KeyModifiers,
        "normalized delta, pointer, position, modifiers and timestamp");
#if CASE_1222
    Check(forwarded.IsInertial && forwarded.PlatformDeltaInfo == original.PlatformDeltaInfo, "forwarded metadata");
#endif
    Check(Math.Abs(presenter.Offset.Y - 50) < 0.000001, "physical scroll offset");
    var alreadyHandled = MakeEvent(bar, pointer, window);
    alreadyHandled.Handled = true;
    bar.RaiseEvent(alreadyHandled);
    Check(presenter.Count == 1 && Math.Abs(presenter.Offset.Y - 50) < 0.000001, "handled event not forwarded again");
    Console.WriteLine($"originalHandled={original.Handled}; sameObject={ReferenceEquals(original, forwarded)}; deltaY={forwarded.Delta.Y}; offsetY={presenter.Offset.Y}; calls={presenter.Count}");
#if CASE_1222
    Console.WriteLine($"format={forwarded.PlatformDeltaInfo.Format}; unit={forwarded.PlatformDeltaInfo.Unit}; rawY={forwarded.PlatformDeltaInfo.Value.Y}; inertial={forwarded.IsInertial}");
#else
    Console.WriteLine("platform metadata not in the 12.2.1 event API");
#endif
}
finally { window.Close(); }

static PointerWheelEventArgs MakeEvent(ScrollBar source, Pointer pointer, Window root) =>
    new PointerWheelEventArgs(source, pointer, root, new Point(5, 5), 17,
        PointerPointProperties.None, KeyModifiers.None, new Vector(0, -1))
#if CASE_1222
        { IsInertial = true, PlatformDeltaInfo = new(KnownPointerWheelPlatformDeltaFormats.MacOS, new Vector(0, -8), PointerWheelPlatformDeltaUnit.Pixels) }
#endif
        ;

static void Check(bool condition, string description)
{
    if (!condition) throw new InvalidOperationException(description);
}

sealed class ProbePresenter : ScrollContentPresenter
{
    public PointerWheelEventArgs? Last { get; private set; }
    public int Count { get; private set; }
    protected override void OnPointerWheelChanged(PointerWheelEventArgs e)
    {
        Last = e;
        Count++;
        base.OnPointerWheelChanged(e);
    }
}
