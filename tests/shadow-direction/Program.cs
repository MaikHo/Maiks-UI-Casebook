using System.Globalization;
using Avalonia.Media;

if (args.Length != 1 || args[0] is not ("old" or "new"))
    throw new ArgumentException("Pass old for Avalonia 12.2.1 or new for 12.2.2.");
bool old = args[0] == "old";

// Test public effect objects only, not a renderer or a native window.
Console.WriteLine($"profile={args[0]}");
var directionEffect = new DropShadowDirectionEffect
{
    ShadowDepth = 8,
    BlurRadius = 4,
    Opacity = 0.75,
    Color = Colors.Blue
};

foreach (double angle in new[] { 0.0, 30.0, 120.0, 300.0 })
{
    directionEffect.Direction = angle;
    var x = 8 * Math.Cos(angle * Math.PI / 180);
    var y = (old ? 1 : -1) * 8 * Math.Sin(angle * Math.PI / 180);
    Near(directionEffect.OffsetX, x);
    Near(directionEffect.OffsetY, y);

    var frozen = (ImmutableDropShadowDirectionEffect)directionEffect.ToImmutable();
    Near(frozen.Direction, old ? x : angle);
    Near(frozen.ShadowDepth, old ? y : 8);
    Near(frozen.OffsetX, Math.Cos(frozen.Direction * Math.PI / 180) * frozen.ShadowDepth);
    Near(frozen.OffsetY, (old ? 1 : -1) * Math.Sin(frozen.Direction * Math.PI / 180) * frozen.ShadowDepth);
    Near(frozen.BlurRadius, 4);
    Near(frozen.Opacity, 0.75);
    if (frozen.Color != Colors.Blue) throw new InvalidOperationException("Color changed");
    bool offsetsEqual = Close(frozen.OffsetX, x) && Close(frozen.OffsetY, y);
    if (offsetsEqual != !old) throw new InvalidOperationException("Unexpected offset equality");
    Console.WriteLine(FormattableString.Invariant(
        $"angle={angle:F0}: mutable=({Clean(x):F3},{Clean(y):F3}), immutable-input=({Clean(frozen.Direction):F3},{Clean(frozen.ShadowDepth):F3}), immutable-offset=({Clean(frozen.OffsetX):F3},{Clean(frozen.OffsetY):F3}), equal={offsetsEqual}"));
}

// Explicit X/Y is a different API: no angle conversion, no sign convention.
var axisEffect = new DropShadowEffect { OffsetX = -2.5, OffsetY = 6, BlurRadius = 4, Color = Colors.Blue, Opacity = 0.75 };
var axisSnapshot = (ImmutableDropShadowEffect)axisEffect.ToImmutable();
Near(axisSnapshot.OffsetX, -2.5);
Near(axisSnapshot.OffsetY, 6);
axisEffect.OffsetY = -7;
Near(axisSnapshot.OffsetY, 6);
Near(axisEffect.OffsetY, -7);
Console.WriteLine("xy-control: snapshot=(-2.5,6), modified-source=(-2.5,-7)");

// Direct immutable construction exposes the direction convention independent of ToImmutable.
var direct = new ImmutableDropShadowDirectionEffect(45, 8, 4, Colors.Blue, 0.75);
Near(direct.OffsetX, Math.Sqrt(32));
Near(direct.OffsetY, (old ? 1 : -1) * Math.Sqrt(32));
Console.WriteLine(FormattableString.Invariant($"direct-45: offset=({direct.OffsetX:F3},{direct.OffsetY:F3})"));
static double Clean(double x) => Math.Abs(x) < 0.000001 ? 0 : x;
static bool Close(double a, double b) => double.IsFinite(a) && Math.Abs(a - b) < 0.000001;
static void Near(double a, double b)
{
    if (!Close(a, b)) throw new InvalidOperationException(FormattableString.Invariant($"expected {b}, got {a}"));
}
