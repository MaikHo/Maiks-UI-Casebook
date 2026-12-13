# NuGet packages and software

This directory lists packages and example applications for AvaloniaUI with C#. The entries are references to explore, not recommendations to adopt dependencies without review.

## Avalonia

**NuGet package · Avalonia 12.2.1**

This UI framework connects C# with XAML. The Casebook's control references use this version. If you want to reproduce a snippet, check the version in the complete example project first.

[Avalonia 12.2.1 on NuGet](https://www.nuget.org/packages/Avalonia/12.2.1) · [Framework source code](https://github.com/AvaloniaUI/Avalonia)

## Solitaire

**Example application · not a NuGet entry**

This Avalonia application shows how desktop, browser, and mobile entry points can share an interface. The source link is there to explore the project structure; the Casebook does not distribute code or assets from the app.

[Solitaire on GitHub](https://github.com/AvaloniaUI/Solitaire) · [Reviewed README revision](https://github.com/AvaloniaUI/Solitaire/blob/82fa813c35ac120931b1568ce24d1bb1cc68043c/README.md)

## Avalonia.Labs

**Source project · experimental**

Avalonia uses this repository to explore new layouts and controls. APIs may change; a Labs control is not necessarily part of a stable Avalonia release.

[Reviewed source](https://github.com/AvaloniaUI/Avalonia.Labs/blob/8707493da327e8dccd57bddee2478be66cfc7edb/README.md)

## Avalonia.Controls.WebView

**NuGet package · platform dependent**

Embeds web content in an Avalonia window. `NativeWebView`, `NativeWebDialog`, and `WebAuthenticationBroker` are separate entry points. Check package and platform terms separately.

[Avalonia.Controls.WebView on NuGet](https://www.nuget.org/packages/Avalonia.Controls.WebView/12.1.2) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.Controls.WebView/blob/d5b824eb9cbf2bbc0737eee6555958303085e86d/Readme.md)

## Avalonia.Templates

**NuGet template package · development tool**

Project templates for `dotnet new`. The reviewed README lists .NET 11 as the default and .NET 10 as an option. The package is not an application runtime library.

[Avalonia.Templates on NuGet](https://www.nuget.org/packages/Avalonia.Templates/) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.Templates/blob/8ca601628057e0b5fa45af11b97091c3d4a9e741/README.md)

## Avalonia.ContributionBot

**Development tool · GitHub Actions**

Helps the Avalonia project manage contributions and acceptance of its Contributor License Agreement. This is not a UI control or a Casebook installation guide.

[Reviewed source](https://github.com/AvaloniaUI/Avalonia.ContributionBot/blob/342e8e379de1b9c6789dd5f22a610744885ab943/README.md)

## Avalonia.BuildServices

**NuGet package · build time**

Package for build services, including build telemetry as described upstream. This entry describes the project, not measured network behavior for a particular build.

[Avalonia.BuildServices on NuGet](https://www.nuget.org/packages/Avalonia.BuildServices/12.0.0) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.BuildServices/blob/fe6497bf58496241fa06aa73a120ecb7fb8cb2ae/README.md)

## AvaloniaEdit

**NuGet packages · editor and separate TextMate integration**

Text editor control with line numbers, syntax highlighting, and code folding. `AvaloniaEdit.TextMate` is separate; check the licenses of the actual grammars and themes before adopting it.

[Avalonia.AvaloniaEdit on NuGet](https://www.nuget.org/packages/Avalonia.AvaloniaEdit/12.0.0) · [AvaloniaEdit.TextMate on NuGet](https://www.nuget.org/packages/AvaloniaEdit.TextMate/12.0.0) · [Reviewed source](https://github.com/AvaloniaUI/AvaloniaEdit/blob/9eeba9bd10ebfc96d1a20ec95f42789debf99e51/README.md)

## Avalonia.Controls.DataGrid

**NuGet package · deprecated**

Table control for existing applications. Upstream describes bug fixes despite deprecation and points to `TableView` for read-only tables. That is not evidence that a specific migration works.

[Avalonia.Controls.DataGrid on NuGet](https://www.nuget.org/packages/Avalonia.Controls.DataGrid/12.1.2) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.Controls.DataGrid/blob/ce88ee161f3cddb58bdeccabec0a4a9198bb2482/readme.md)

## Avalonia.Controls.ItemsRepeater

**NuGet package · historical, repository archived**

Repeats item visuals without supplying a complete list view. The project was discontinued; the package link is a reference for older code.

[Avalonia.Controls.ItemsRepeater on NuGet](https://www.nuget.org/packages/Avalonia.Controls.ItemsRepeater/) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.Controls.ItemsRepeater/blob/ab77648f78ceb715138642d01546bc1710229a00/readme.md)

## Avalonia.Controls.TreeDataGrid

**NuGet package · legacy public repository archived**

Combines tree and table views. Upstream names Avalonia Accelerate as the supported successor. The old package link does not establish the successor’s license or maintenance status.

[Avalonia.Controls.TreeDataGrid on NuGet](https://www.nuget.org/packages/Avalonia.Controls.TreeDataGrid/) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.Controls.TreeDataGrid/blob/914572f49ac4b51a2e1ea037a86ff3a494385a5f/readme.md)

## Avalonia.Headless.Integrations

**NuGet packages · test tools**

Connects Avalonia’s headless platform to xUnit and NUnit. The platform itself remains in the main Avalonia repository. Headless tests do not replace testing a native window.

[Avalonia.Headless.XUnit on NuGet](https://www.nuget.org/packages/Avalonia.Headless.XUnit/12.2.1) · [Avalonia.Headless.NUnit on NuGet](https://www.nuget.org/packages/Avalonia.Headless.NUnit/12.2.1) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.Headless.Integrations/blob/1e773a49d57e439439e7e51613c639ebc7cfad4f/README.md)

## Avalonia.HtmlRenderer

**NuGet package · limited HTML rendering**

Renders supported HTML content but does not replace a modern web view. The README identifies included BSD-3-Clause code; this directory links to the package only.

[Avalonia.HtmlRenderer on NuGet](https://www.nuget.org/packages/Avalonia.HtmlRenderer/12.0.0) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.HtmlRenderer/blob/f8f24758d480566859466f8fa4cf9dffe425c11d/README.md)
