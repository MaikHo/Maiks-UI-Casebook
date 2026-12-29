using Avalonia.Media;

if (args.Length != 1 || args[0] is not ("old" or "new"))
    throw new ArgumentException("Pass old for Avalonia 12.2.1 or new for 12.2.2.");
bool old = args[0] == "old";
// A configuration string may parse even when its components exceed the intended range.
// Compare the ARGB value actually obtained through the brush object.
(string Input, string Old, string New)[] cases =
[
    ("#80FF0000", "80FF0000", "80FF0000"),
    ("rgb(255,0,0)", "FFFF0000", "FFFF0000"),
    ("rgba(255,0,0,0.5)", "80FF0000", "80FF0000"),
    ("rgba(0,0,0,2)", "FE000000", "FF000000"),
    ("rgba(255,0,0,255)", "01FF0000", "FFFF0000"),
    ("rgba(0,0,0,-0.5)", "80000000", "00000000"),
    ("rgba(0,0,0,200%)", "FE000000", "FF000000"),
    ("rgb(150%,0,0)", "FF7E0000", "FFFF0000"),
    ("rgb(-50%,0,0)", "FF800000", "FF000000"),
    ("rgb(256,0,0)", "invalid", "invalid")
];
foreach (var entry in cases)
{
    bool parsed = Color.TryParse(entry.Input, out Color color);
    string actual = parsed ? new SolidColorBrush(color).Color.ToUInt32().ToString("X8") : "invalid";
    if (actual != (old ? entry.Old : entry.New))
        throw new InvalidOperationException($"{entry.Input}: {actual}");
    Console.WriteLine($"{entry.Input}|{actual}");
}
