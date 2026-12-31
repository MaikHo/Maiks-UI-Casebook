using System.Reflection;
using Avalonia.Platform.Storage;

if (args.Length != 1 || args[0] is not ("old" or "new"))
    throw new ArgumentException("Pass old for Avalonia 12.2.1 or new for 12.2.2.");
bool old = args[0] == "old";

// Reflection is only for comparing the installed framework's internal implementation.
// Application code should use IStorageProvider/IStorageItem, not this helper.
var helpers = typeof(StorageProviderExtensions).Assembly.GetType(
    "Avalonia.Platform.Storage.FileIO.StorageProviderHelpers", throwOnError: true)!;
var fromPath = helpers.GetMethod("UriFromFilePath", BindingFlags.Public | BindingFlags.Static)!;
var toPath = helpers.GetMethod("TryGetPathFromFileUri", BindingFlags.Public | BindingFlags.Static)!;

// casebook:begin uri-cases
var paths = new (string Name, string Path, bool Directory, string OldUri, string NewUri)[]
{
    ("unc-file", @"\\?\UNC\server\share\demo.txt", false, "file://unc/server/share/demo.txt", "file://server/share/demo.txt"),
    ("unc-folder", @"\\?\UNC\server\share\folder\", true, "file://unc/server/share/folder//", "file://server/share/folder/"),
    ("drive-folder", @"C:\Demo\", true, "file:///C:/Demo//", "file:///C:/Demo/"),
    ("unix-folder", "/demo/", true, "file:///demo/", "file:///demo/"),
    ("escaped-file", "/demo/%51#note.txt", false, "file:///demo/%2551%23note.txt", "file:///demo/%2551%23note.txt")
};
foreach (var entry in paths)
{
    var uri = (Uri)fromPath.Invoke(null, new object[] { entry.Path, entry.Directory })!;
    Console.WriteLine($"{entry.Name}: {uri.AbsoluteUri}");
    Equal(uri.AbsoluteUri, old ? entry.OldUri : entry.NewUri);
}
// casebook:end uri-cases

// Non-file URIs are not local paths. Conversion alone never opens either URI.
foreach (var uri in new[] { new Uri("content://demo/item"), new Uri("relative.txt", UriKind.Relative) })
{
    Equal((string?)toPath.Invoke(null, new object[] { uri }), null);
}
Console.WriteLine("content-and-relative: null");

// A real local synthetic file is a different check from the string-only cases.
var scratch = Directory.CreateTempSubdirectory("casebook-storage-");
try
{
    var file = Path.Combine(scratch.FullName, "note%51.txt");
    await File.WriteAllTextAsync(file, "sample");
    // Fixture creation only; normal UI obtains the item from the storage provider.
    using var item = (IStorageFile)helpers.GetMethod("TryCreateBclStorageItem")!
        .Invoke(null, new object[] { file })!;
    Equal(item.TryGetLocalPath(), file);
    Equal(await ReadTextAsync(item), "sample");
    Console.WriteLine("local-file: local path and stream verified");
    File.Delete(file);
    // The string still describes a path; it cannot prove the file still exists.
    Equal(item.TryGetLocalPath(), file);
    bool failed = false;
    try { await ReadTextAsync(item); }
    catch (FileNotFoundException) { failed = true; }
    if (!failed) throw new InvalidOperationException("Expected missing file.");
    Console.WriteLine("deleted-file: same local path, stream fails");
}
finally
{
    // Only the generated fixture and its private temporary directory.
    var file = Path.Combine(scratch.FullName, "note%51.txt");
    if (File.Exists(file)) File.Delete(file);
    scratch.Delete();
}

// casebook:begin read-stream
static async Task<string> ReadTextAsync(IStorageFile file)
{
    await using var stream = await file.OpenReadAsync();
    using var reader = new StreamReader(stream);
    return await reader.ReadToEndAsync();
}
// casebook:end read-stream

static void Equal(string? value, string? expected)
{
    if (!string.Equals(value, expected, StringComparison.Ordinal))
        throw new InvalidOperationException($"Expected {expected}, got {value}.");
}
