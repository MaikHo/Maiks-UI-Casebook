using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Threading;

// Synthetic list, explicitly measured template and the public automation provider API.
AppBuilder.Configure<Application>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
var list = new ListBox { Width = 180, Height = 120, ItemsPanel = new FuncTemplate<Panel?>(() => new StackPanel()), Template = MakeTemplate() };
for (int i = 0; i < 16; ++i)
    list.Items.Add(new ListBoxItem { Height = 25, Content = $"Row {i + 1}" });
var peer = ControlAutomationPeer.CreatePeerForElement(list) ?? throw new InvalidOperationException("Peer unavailable");
var provider = peer.GetProvider<IScrollProvider>() ?? throw new InvalidOperationException("Scroll provider unavailable");
Check(!provider.VerticallyScrollable && provider.VerticalScrollPercent == ScrollPatternIdentifiers.NoScroll, "before template");
var window = new Window { Width = 220, Height = 180, Content = list };
window.Show();
try
{
    Layout();
    var first = list.Scroll as ScrollViewer ?? throw new InvalidOperationException("Missing registered template part");
    Check(Near(first.Extent.Height, 400) && Near(first.Viewport.Height, 120), "measured overflow");
    Check(ReferenceEquals(peer, ControlAutomationPeer.CreatePeerForElement(list)), "same peer after template");
    var scrollable = provider.VerticallyScrollable;
    var initial = provider.VerticalScrollPercent;
    provider.SetScrollPercent(ScrollPatternIdentifiers.NoScroll, 50);
    var firstOffset = first.Offset.Y;
    var reported = provider.VerticalScrollPercent;
    first.Offset = new Vector(0, 70);
    Check(Near(first.Offset.Y, 70), "direct offset positive control");
    var afterDirectOffset = provider.VerticalScrollPercent;
    first.Offset = new Vector(0, firstOffset);
    list.Template = MakeTemplate();
    Layout();
    var second = list.Scroll as ScrollViewer ?? throw new InvalidOperationException("Missing replacement template part");
    Check(!ReferenceEquals(first, second) && Near(second.Extent.Height, 400) && Near(second.Viewport.Height, 120), "new measured scroll viewer");
    provider.SetScrollPercent(ScrollPatternIdentifiers.NoScroll, 100);
#if CASE_1222
    Check(scrollable && Near(initial, 0) && Near(firstOffset, 140) && Near(reported, 50) && Near(afterDirectOffset, 25) && Near(second.Offset.Y, 280), "current provider and replacement");
#else
    Check(!scrollable && initial == ScrollPatternIdentifiers.NoScroll && Near(firstOffset, 0) && reported == ScrollPatternIdentifiers.NoScroll && afterDirectOffset == ScrollPatternIdentifiers.NoScroll && Near(second.Offset.Y, 0), "old provider fails to follow the real scroll host");
#endif
    Check(Near(first.Offset.Y, firstOffset), "replacement request does not alter previous host");
    Console.WriteLine($"extent={second.Extent.Height}; viewport={second.Viewport.Height}; firstScrollable={scrollable}; initialPercent={initial}; firstOffset={firstOffset}; reportedPercent={reported}; directOffset=70; percentAfterDirectOffset={afterDirectOffset}; replacementOffset={second.Offset.Y}");
}
finally { window.Close(); }

void Layout() { window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); }
static FuncControlTemplate<ListBox> MakeTemplate() => new((owner, names) =>
{
    var items = new ItemsPresenter { Name = "PART_ItemsPresenter", ItemsPanel = owner.ItemsPanel };
    names.Register(items.Name!, items);
    var scroll = new ScrollViewer
    {
        Name = "PART_ScrollViewer", Content = items,
        Template = new FuncControlTemplate<ScrollViewer>((_, scope) =>
        {
            var presenter = new ScrollContentPresenter { Name = "PART_ContentPresenter" };
            scope.Register(presenter.Name!, presenter);
            return presenter;
        })
    };
    names.Register(scroll.Name!, scroll);
    return scroll;
});
static bool Near(double a, double b) => Math.Abs(a - b) < 0.000001;
static void Check(bool condition, string description) { if (!condition) throw new InvalidOperationException(description); }
