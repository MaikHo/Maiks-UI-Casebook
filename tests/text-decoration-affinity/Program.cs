using Avalonia.Controls;
using Avalonia.Media;

if (args.Length != 1 || args[0] is not ("old" or "new"))
    throw new ArgumentException("Pass old for Avalonia 12.2.1 or new for 12.2.2.");
bool old = args[0] == "old";

var first = TextDecorations.Underline;
var own = new TextDecoration { Location = TextDecorationLocation.Underline };
Require(ReferenceEquals(first, TextDecorations.Underline), "same thread reuses preset");
Require(first[0].CheckAccess() && own.CheckAccess(), "main owns both objects");
Console.WriteLine("main|preset-reused=true|access=true");

bool same = false, foreign = false, presetRead = false, ownRead = false, isolated = false;
Exception? failure = null;
var worker = new Thread(() =>
{
    try
    {
        var local = TextDecorations.Underline;
        same = ReferenceEquals(first, local);
        foreign = first[0].CheckAccess();
        presetRead = CanRead(local[0]);
        var privateDecoration = new TextDecoration { Location = TextDecorationLocation.Underline };
        ownRead = CanRead(privateDecoration);
        isolated = !CanRead(own);
        Require(ReferenceEquals(local, TextDecorations.Underline), "worker reuses preset");
        Require(same == old && !foreign && presetRead != old && ownRead && isolated,
            "unexpected version-specific affinity");
    }
    catch (Exception ex) { failure = ex; }
});
worker.Start();
Require(worker.Join(TimeSpan.FromSeconds(10)), "worker terminated");
if (failure is not null) throw new InvalidOperationException("worker check failed", failure);
Console.WriteLine($"worker|same-preset={same}|main-access={foreign}|preset-readable={presetRead}|private-readable={ownRead}|foreign-read-rejected={isolated}");

// Presets are still cached mutable objects on the owning thread in both versions.
double before = first[0].StrokeThickness;
try
{
    first[0].StrokeThickness = 2;
    Require(TextDecorations.Underline[0].StrokeThickness == 2, "preset change is shared");
    Require(own.StrokeThickness == before, "private object is independent");
    Console.WriteLine("main|shared-mutation=true|private-unchanged=true");
}
finally { first[0].StrokeThickness = before; }

// A separate collection is independent of the shared preset; no window is created.
var text = new TextBlock { Text = "Status" };
text.TextDecorations = new TextDecorationCollection
{
    new TextDecoration { Location = TextDecorationLocation.Underline, StrokeThickness = 2 }
};
Require(text.TextDecorations[0].StrokeThickness == 2 &&
    TextDecorations.Underline[0].StrokeThickness == before, "private control decoration");
Console.WriteLine("main|private-control-decoration=true");

static bool CanRead(TextDecoration decoration)
{
    try { return decoration.Location == TextDecorationLocation.Underline; }
    catch (InvalidOperationException) { return false; }
}

static void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}
