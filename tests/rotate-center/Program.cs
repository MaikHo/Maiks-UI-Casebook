using Avalonia;
using Avalonia.Headless;
using Avalonia.Media;

AppBuilder.Configure<Application>().UseHeadless(new AvaloniaHeadlessPlatformOptions()).SetupWithoutStarting();
if (args.Length != 1 || args[0] is not ("old" or "new"))
    throw new ArgumentException("Pass old for 12.2.1 or new for 12.2.2.");
bool old = args[0] == "old";
var transform = new RotateTransform(90);
var point = new Point(10, 0);
int changes = 0;
Matrix observed = transform.Value;
transform.Changed += (_, _) => { changes++; observed = transform.Value; };

Check("initial", 0, 10, 0, 0, 10);
transform.CenterX = 10;
Check("center-x", 10, 0, old ? 0 : 1, old ? 0 : 10, old ? 10 : 0);
transform.CenterY = 5;
Check("center-y", 15, 5, old ? 0 : 2, old ? 0 : 15, old ? 10 : 5);
transform.CenterY = 5;
Check("same-center", 15, 5, old ? 0 : 2, old ? 0 : 15, old ? 10 : 5);
transform.Angle = 180;
Check("angle", 10, 10, old ? 1 : 3, 10, 10);

var matrix = new MatrixTransform();
int matrixEvents = 0;
matrix.Changed += (_, _) => matrixEvents++;
matrix.Matrix = Matrix.CreateTranslation(3, 4);
matrix.Matrix = Matrix.CreateTranslation(3, 4);
var translated = point.Transform(matrix.Value);
if (matrixEvents != 1 || !Near(translated.X, 13) || !Near(translated.Y, 4))
    throw new InvalidOperationException("MatrixTransform control case failed.");
Console.WriteLine("matrix-control: events=1, value=(13,4)");

void Check(string name, double x, double y, int count, double observedX, double observedY)
{
    var value = point.Transform(transform.Value);
    var cached = point.Transform(observed);
    if (!Near(value.X, x) || !Near(value.Y, y) || changes != count ||
        !Near(cached.X, observedX) || !Near(cached.Y, observedY))
        throw new InvalidOperationException($"{name}: value={value}, events={changes}, cached={cached}");
    Console.WriteLine(FormattableString.Invariant($"{name}: value=({x},{y}), events={changes}, cached=({observedX},{observedY})"));
}
static bool Near(double a, double b) => double.IsFinite(a) && Math.Abs(a - b) < 0.000001;
