# StorageProvider: a file URI is not proof of access

An Avalonia file picker returns an `IStorageFile`, not a guaranteed local path string. Distinguish the selection result, its URI, a possibly available local path, and actual access. This matters for cross-platform editors, imports, and export dialogs.

## From dialog to stream <!-- casebook:storage-item -->

A window or control provides the `StorageProvider` through its `TopLevel`. The result list from `OpenFilePickerAsync` may be empty; work only with items actually returned. `IStorageItem.Path` is a URI object; Android may use the `content:` scheme, and browsers and iOS may return relative URIs. `TryGetLocalPath()` obtains the file system info path for a BCL storage object; otherwise it returns a local path only for absolute file URIs. A null result does not necessarily mean that the user selected nothing.

If the application only needs the content, use the public stream API on the selected `IStorageFile`. Separate cancellation and errors from successful file access. The owning UI or an application service can pass the file; a ViewModel does not necessarily need a native picker or custom path conversion. Dispose the storage item and its streams when no longer needed. Do not automatically extend permissions or overwrite files.

## Path strings across versions <!-- casebook:uri-conversion -->

The string extensions `TryGetFileFromPathAsync` and `TryGetFolderFromPathAsync` take a direct file system route for the BCL provider. For other providers, the path is first converted to a file URI and then passed to the provider. The internal conversion in 12.2.1 only handles the generic Windows long-path prefix. From 12.2.2, a separate UNC branch exists, and a trailing backslash is recognized as an existing directory separator.

| Synthetic case | 12.2.1 | 12.2.2 |
| --- | --- | --- |
| Long UNC file | file://unc/server/share/demo.txt | file://server/share/demo.txt |
| Long UNC directory with trailing backslash | file://unc/server/share/folder// | file://server/share/folder/ |
| Drive directory with trailing backslash | file:///C:/Demo// | file:///C:/Demo/ |
| Unix directory with slash | file:///demo/ | file:///demo/ |
| File name containing percent and hash | file:///demo/%2551%23note.txt | file:///demo/%2551%23note.txt |

These are observed URI strings from the two actual package versions on Linux, not successful file opens on a UNC host. Do not compensate with blanket backslash or percent normalization: URI syntax and actual file names are separate contracts; a syntactically represented path proves neither existence nor permission.

## Try it <!-- casebook:expected-result -->

Run the two locked projects in the linked example. The five different path cases print the URI strings above; two non-file URIs return no local path. A local file created solely for the test initially provides its content and path. After controlled deletion, its previously obtained path remains the same, but opening another read stream fails. A selection or string result therefore does not guarantee later access.

## Files and code <!-- casebook:example -->

The diagnostic in `Program.cs` uses reflection only to compare the internal conversion of the installed Avalonia versions. Its values come from the five fully synthetic strings; it opens none of the files named in them.

{{code path="Program.cs" region="uri-cases"}}

This method uses only the public storage API. In the example it receives the synthetic local file; in a UI it receives the actual `IStorageFile` returned by the picker. The method owns the stream, not the supplied item. It is intended for small text files; stream larger content in chunks and enforce suitable size limits.

{{code path="Program.cs" region="read-stream"}}

[Complete example project](../../../examples/storage-uri/README.md)

## Verification and limits <!-- casebook:verification -->

.NET 10 console, Linux x64; both existing package graphs are unchanged, each probe using its respective version with locked restore. Verified: five string cases, non-file URIs, real stream from a private temporary file, and failed stream after deletion. 17 package/version pairs from the existing locks; all 17 local NuSpec license declarations are MIT; no new delivered third-party files. No native picker, UNC, SMB or platform test; no claims about general access permission, path security, exclusivity or durability. Reflection is limited to diagnostics.

## Sources <!-- casebook:sources -->

- [Avalonia 12.2.1: internal path conversion](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Base/Platform/Storage/FileIO/StorageProviderHelpers.cs#L32-L70)
- [Avalonia 12.2.2: UNC branch and directory separators](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/FileIO/StorageProviderHelpers.cs#L32-L76)
- [Public storage extensions 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/StorageProviderExtensions.cs)
- [IStorageItem 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/IStorageItem.cs)
- [IStorageFile 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/src/Avalonia.Base/Platform/Storage/IStorageFile.cs)
- [Original URI regression tests 12.2.2](https://github.com/AvaloniaUI/Avalonia/blob/544998eebf83ef4682b3201b40118a5554f9a69d/tests/Avalonia.Base.UnitTests/Utilities/UriExtensionsTests.cs)
