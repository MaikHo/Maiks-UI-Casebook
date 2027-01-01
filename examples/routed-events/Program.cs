using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Interactivity;

AppBuilder.Configure<Application>()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions())
    .SetupWithoutStarting();

// casebook:begin setup
var combined = RoutedEvent.Register<Border, RoutedEventArgs>(
    "DemoRoute", RoutingStrategies.Tunnel | RoutingStrategies.Bubble);
var direct = RoutedEvent.Register<Border, RoutedEventArgs>(
    "DemoDirect", RoutingStrategies.Direct);

static (StackPanel Root, Border Middle, Button Leaf) CreateTree()
{
    var leaf = new Button { Name = "leaf" };
    var middle = new Border { Name = "middle", Child = leaf };
    var root = new StackPanel { Name = "root" };
    root.Children.Add(middle);
    return (root, middle, leaf);
}
// casebook:end setup

var tree = CreateTree();
var observed = new List<string>();
const RoutingStrategies both = RoutingStrategies.Tunnel | RoutingStrategies.Bubble;

// casebook:begin handlers
void Record(object? sender, RoutedEventArgs e)
{
    if (!ReferenceEquals(e.Source, tree.Leaf))
        throw new InvalidOperationException("The event source changed.");
    var handler = (Control)sender!;
    observed.Add($"{handler.Name}:{e.Route}:{e.Handled}");
}

foreach (var element in new Control[] { tree.Root, tree.Middle, tree.Leaf })
    element.AddHandler(combined, Record, both);
tree.Leaf.RaiseEvent(new RoutedEventArgs(combined));
// casebook:end handlers

Expect("combined", observed,
    "root:Tunnel:False", "middle:Tunnel:False", "leaf:Tunnel:False",
    "leaf:Bubble:False", "middle:Bubble:False", "root:Bubble:False");

// New tree so earlier subscriptions cannot influence the handled case.
tree = CreateTree();
observed.Clear();
// casebook:begin handled
tree.Root.AddHandler(combined, Record, RoutingStrategies.Tunnel);
tree.Middle.AddHandler(combined, (sender, e) =>
{
    Record(sender, e);
    e.Handled = true;
}, RoutingStrategies.Tunnel);
tree.Leaf.AddHandler(combined, Record, both);
tree.Middle.AddHandler(combined, Record, RoutingStrategies.Bubble);
tree.Root.AddHandler(combined, Record, RoutingStrategies.Bubble);
tree.Root.AddHandler(combined, (sender, e) =>
{
    observed.Add("observer");
    Record(sender, e);
}, RoutingStrategies.Bubble, handledEventsToo: true);
var handledArgs = new RoutedEventArgs(combined);
tree.Leaf.RaiseEvent(handledArgs);
// casebook:end handled
Expect("handled", observed, "root:Tunnel:False", "middle:Tunnel:False",
    "observer", "root:Bubble:True");
if (!handledArgs.Handled)
    throw new InvalidOperationException("Handled was reset.");

tree = CreateTree();
observed.Clear();
// casebook:begin direct-default
tree.Root.AddHandler(combined, Record);
tree.Leaf.RaiseEvent(new RoutedEventArgs(combined));
Expect("default-routes", observed, "root:Bubble:False");

observed.Clear();
foreach (var element in new Control[] { tree.Root, tree.Middle, tree.Leaf })
    element.AddHandler(direct, Record, RoutingStrategies.Direct);
tree.Leaf.RaiseEvent(new RoutedEventArgs(direct));
Expect("direct", observed, "leaf:Direct:False");
// casebook:end direct-default

// casebook:begin subscription-snapshot
tree = CreateTree();
observed.Clear();
EventHandler<RoutedEventArgs> oldHandler = (_, e) => observed.Add($"old:{e.Route}");
EventHandler<RoutedEventArgs> newHandler = (_, e) => observed.Add($"new:{e.Route}");
tree.Middle.AddHandler(combined, oldHandler, RoutingStrategies.Bubble);
tree.Middle.AddHandler(combined, oldHandler, RoutingStrategies.Bubble);
bool changed = false;
tree.Root.AddHandler(combined, (_, _) =>
{
    observed.Add("root:Tunnel");
    if (changed) return;
    changed = true;
    tree.Middle.RemoveHandler(combined, oldHandler);
    tree.Middle.AddHandler(combined, newHandler, RoutingStrategies.Bubble);
}, RoutingStrategies.Tunnel);

tree.Leaf.RaiseEvent(new RoutedEventArgs(combined));
Expect("current-route", observed, "root:Tunnel", "old:Bubble", "old:Bubble");
observed.Clear();
tree.Leaf.RaiseEvent(new RoutedEventArgs(combined));
Expect("next-route", observed, "root:Tunnel", "new:Bubble");
// casebook:end subscription-snapshot

// casebook:begin handler-lifetime
tree = CreateTree();
observed.Clear();
bool active = true;
EventHandler<RoutedEventArgs> guarded = (_, _) =>
{
    observed.Add(active ? "effect" : "guarded:inactive");
};
tree.Middle.AddHandler(combined, guarded, RoutingStrategies.Bubble);
tree.Root.AddHandler(combined, (_, _) =>
{
    active = false;
    tree.Middle.RemoveHandler(combined, guarded);
    observed.Add("deactivated");
}, RoutingStrategies.Tunnel);
tree.Leaf.RaiseEvent(new RoutedEventArgs(combined));
Expect("guarded-current-route", observed, "deactivated", "guarded:inactive");
observed.Clear();
tree.Leaf.RaiseEvent(new RoutedEventArgs(combined));
Expect("guarded-next-route", observed, "deactivated");
// casebook:end handler-lifetime

static void Expect(string label, List<string> actual, params string[] expected)
{
    if (!actual.SequenceEqual(expected))
        throw new InvalidOperationException($"{label}: expected {string.Join(", ", expected)}, got {string.Join(", ", actual)}");
    Console.WriteLine($"{label}: {string.Join(", ", actual)}");
}
