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

## Avalonia.Labs.Notifications

**NuGet package · platform-specific system notifications · declared MIT**

The application configures a platform-specific manager with `WithAppNotifications`. The catalog sample binds XAML buttons to ViewModel methods: `NativeNotificationManager.Current` provides the manager, `CreateNotification` creates a notification, `Show` hands it to the platform, and `NotificationCompleted` reports distinct user actions (reply, action selection, activation or dismissal). Showing a notification does not prove delivery or task completion. On Apple platforms initialization requires a bundle ID; permissions and system behavior need separate verification.

**Version boundary (29 December 2026):** The official NuGet index lists 12.2.0; its manifest declares MIT, Avalonia 12.1.0 or later and Tmds.DBus.Protocol 0.94.1 or later for net8.0. It identifies release commit `6f7ec1eb12ff25a3ead5c7bfe3a3c8bfde52748b`. The reviewed main revision `22a3085a62caaa8d331ce79e5e57153c14a1e83d` contains 13 additional commits (13 ahead, 0 behind); the following corrections are **not present** in the compared release source files.

| Behavior | 12.2.0 release source | Later main source |
| --- | --- | --- |
| Several notifications while Apple permission is pending | Each Show call requests authorization separately. | Reuses the pending authorization task. |
| Dismissal | The default category is added on demand during CreateNotification. | Ensures the category before registration, sets CustomDismissAction and reports dismissal separately. |
| Closing / expiration | Removes pending Apple requests only. | Removes pending and already delivered notifications; Close also removes the local entry. |
| Unicode reply | CFString fallback uses UTF-16 length as the UTF-8 byte budget. | Copies UTF-16 code units directly. |
| Windows expiration | Expiration exists but is not passed to the toast. | Sets expiration; still shows the toast if setting it fails. |

The Apple implementation still starts adding the request without awaiting it; `ActiveNotifications` is the manager's local collection, not a confirmed delivery status. The [Apple system contract](https://developer.apple.com/documentation/UserNotifications/UNUserNotificationCenter) distinguishes pending and delivered notifications; [Microsoft's ExpirationTime](https://learn.microsoft.com/en-us/uwp/api/windows.ui.notifications.toastnotification.expirationtime) is an expiration time, not an acknowledgement mechanism.

[NuGet 12.2.0](https://www.nuget.org/packages/Avalonia.Labs.Notifications/12.2.0) · [Package manifest](https://api.nuget.org/v3-flatcontainer/avalonia.labs.notifications/12.2.0/avalonia.labs.notifications.nuspec) · [MIT source license](https://github.com/AvaloniaUI/Avalonia.Labs/blob/6f7ec1eb12ff25a3ead5c7bfe3a3c8bfde52748b/LICENSE) · [Release–main comparison](https://github.com/AvaloniaUI/Avalonia.Labs/compare/6f7ec1eb12ff25a3ead5c7bfe3a3c8bfde52748b...22a3085a62caaa8d331ce79e5e57153c14a1e83d) · [AppBuilder](https://github.com/AvaloniaUI/Avalonia.Labs/blob/22a3085a62caaa8d331ce79e5e57153c14a1e83d/src/Avalonia.Labs.Notifications/AppBuilderExtensions.cs) · [XAML view](https://github.com/AvaloniaUI/Avalonia.Labs/blob/22a3085a62caaa8d331ce79e5e57153c14a1e83d/samples/Avalonia.Labs.Catalog/Views/NativeNotifications.axaml) · [ViewModel](https://github.com/AvaloniaUI/Avalonia.Labs/blob/22a3085a62caaa8d331ce79e5e57153c14a1e83d/samples/Avalonia.Labs.Catalog/ViewModels/NativeNotificationsViewModel.cs)

**Verification limits:** Source and NuGet manifest reviewed; no package installed, no third-party source or assets adopted, no transitive distribution-license review or native run. Do not treat later main-source changes as verified capabilities of the published package.

## Avalonia.Controls.WebView

**NuGet package · platform dependent**

Embeds web content in an Avalonia window. `NativeWebView`, `NativeWebDialog`, and `WebAuthenticationBroker` are separate entry points. Check package and platform terms separately.

[Avalonia.Controls.WebView on NuGet](https://www.nuget.org/packages/Avalonia.Controls.WebView/12.1.2) · [Reviewed source](https://github.com/AvaloniaUI/Avalonia.Controls.WebView/blob/d5b824eb9cbf2bbc0737eee6555958303085e86d/Readme.md)

## NativeWebView

**NuGet package · platform-specific backends**

This community project by wieslawsoltes is separate from the `Avalonia.Controls.WebView` package above. Its guide distinguishes the control from the backend, such as `NativeWebView.Platform.Windows`. The platform matrix lists the native dialog for desktop; it does not establish feature parity across platforms. Package version 12.2.0.4 targets .NET 10. MIT source license. Link only: no package installed, runtime checked, or shipped dependencies audited.

[NativeWebView on NuGet](https://www.nuget.org/packages/NativeWebView/12.2.0.4) · [Reviewed platform matrix](https://github.com/wieslawsoltes/NativeWebView/blob/d732a11d13f1851a7e0a1066ffe19fe1a131af68/site/articles/reference/platform-support-matrix.md) · [MIT source license](https://github.com/wieslawsoltes/NativeWebView/blob/d732a11d13f1851a7e0a1066ffe19fe1a131af68/LICENSE)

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

## ProTest

**NuGet test tool · links only**

ProTest provides a headless platform for Avalonia. For example, it can simulate input and inspect the visual elements of a test without a native window. Separate adapters support xUnit 3 and 4. Both adapters declare a dependency named `xunit.v3.extensibility.core`; they accept different major versions.

The reviewed 12.2.2 packages target .NET 8 and .NET 10. The base package requires Avalonia, Avalonia.Fonts.Inter, and Avalonia.HarfBuzz at exactly 12.2.2. The Casebook uses 12.2.1, and ProTest has separate 12.2.1 packages for that version. ProTest replaces the official headless packages in a test project; it is not added alongside them. MIT according to the source license and package metadata. Not installed, shipped, or tested in the Casebook or in a native window.

[Headless](https://www.nuget.org/packages/ProTest.Avalonia.Headless/12.2.2) · [xUnit 3](https://www.nuget.org/packages/ProTest.Avalonia.Headless.XUnit.v3/12.2.2) · [xUnit 4](https://www.nuget.org/packages/ProTest.Avalonia.Headless.XUnit.v4/12.2.2) · [Release 12.2.2](https://github.com/wieslawsoltes/ProTest/releases/tag/v12.2.2) · [MIT source license](https://github.com/wieslawsoltes/ProTest/blob/b37f6f783538b46e8180e50c6d5618e98cad7a8c/licence.md)

## Avalonia.HtmlRenderer

**NuGet package · limited HTML rendering**

Displays supported HTML and CSS without a browser engine. It does not replace a modern web view. The upstream 12.1.0 release notes include a fix for CSS parsing under Thai regional settings. The main project is MIT-licensed; the package also includes modified HTML-Renderer code under BSD-3-Clause. Linked only, not distributed with the Casebook.

[Upstream release 12.1.0](https://github.com/AvaloniaUI/Avalonia.HtmlRenderer/releases/tag/12.1.0) · [NuGet package 12.0.0](https://www.nuget.org/packages/Avalonia.HtmlRenderer/12.0.0) · [Third-party notices](https://github.com/AvaloniaUI/Avalonia.HtmlRenderer/blob/f8f24758d480566859466f8fa4cf9dffe425c11d/THIRD-PARTY-NOTICES.txt)

## ControlCatalog.Avalonia.Standalone

**Example application · not a NuGet package**

Standalone control gallery. The project files target .NET 10 for Browser, Desktop, Android, and iOS. The deployment workflow targets the browser project; this catalog does not verify that the application runs on those platforms.

[Reviewed source or release](https://github.com/timunie/ControlCatalog.Avalonia.Standalone/tree/dd3ce1e18e3a68901b4a0485ed99585ef6ba8120)

## AdvancedTodoList

**Example application · demonstration project**

This repository deploys an Avalonia to-do list. Avalonia.Samples remains the learning source; this repository is neither a separate tutorial nor a NuGet package.

[Reviewed source or release](https://github.com/timunie/AdvancedTodoList/tree/43c22cf1c13b1f777704dbfd9bc69b33edfffe86)

## IconPacks.Avalonia

**NuGet package · icons**

Icon controls, markup extensions, and converters for Avalonia. Check each icon set's license before reuse rather than relying on the project license.

[NuGet package](https://www.nuget.org/packages/IconPacks.Avalonia/2.0.0) · [Reviewed source or release](https://github.com/MahApps/IconPacks.Avalonia/tree/44ee23acd22e33da887df383e9b2a53293b7cee6)

## FluentAvaloniaUI

**NuGet package · WinUI-inspired controls**

Package 3.1.0 targets .NET 10 and lists Avalonia 12.1.0 or later. The reviewed README describes an older version; use the chosen package metadata to check dependencies.

[NuGet package](https://www.nuget.org/packages/FluentAvaloniaUI/3.1.0) · [Reviewed source or release](https://github.com/amwx/FluentAvalonia/tree/e6def96e6281b79cb859e7984c7807e911e90878)

## LiveMarkdown.Avalonia

**NuGet package · link only, Apache-2.0**

Renders Markdown as it arrives incrementally. The Casebook does not include this library, its source, or assets.

[NuGet package](https://www.nuget.org/packages/LiveMarkdown.Avalonia/3.1.0) · [Reviewed source or release](https://github.com/DearVa/LiveMarkdown.Avalonia/tree/7e1af727ced7d5ee2623501432124b003965527e)

## AvaloniaGraphControl

**NuGet package · graph visualization**

Displays graphs via `GraphPanel` and bundles a modified version of MSAGL. Check the bundled components and fit for your target Avalonia version separately.

[NuGet package](https://www.nuget.org/packages/AvaloniaGraphControl/0.7.0) · [Reviewed source or release](https://github.com/Oaz/AvaloniaGraphControl/tree/8e076840dd332610580e1c6d68935cc7889bd724)

## CSharpEditor

**NuGet package · link only, GPL-3.0**

C# editor with code completion and compiler diagnostics. The Casebook does not bundle it or verify current Avalonia compatibility.

[NuGet package](https://www.nuget.org/packages/CSharpEditor/1.1.6) · [Reviewed source or release](https://github.com/arklumpus/CSharpEditor/tree/41c1941c8878d1b46f8ebd349fa285e7b3ecdfe3)

## NP.Ava.Visuals

**NuGet package · controls and helpers**

Visual controls and behaviors. NuGet lists .NET 10 and Avalonia 12.1.0 or later for package 1.0.55; the reviewed project file lists an older version.

[NuGet package](https://www.nuget.org/packages/NP.Ava.Visuals/1.0.55) · [Reviewed source or release](https://github.com/npolyak/NP.Ava.Visuals/tree/018fd5502f92abad95b3f78fe3bab53516aabe14)

## Deadpikle.AvaloniaProgressRing

**NuGet package · progress indicator**

Circular progress indicator. The reviewed stable package is 0.11.0. Do not equate prereleases on NuGet with GitHub release tags.

[NuGet package](https://www.nuget.org/packages/Deadpikle.AvaloniaProgressRing/0.11.0) · [Reviewed source or release](https://github.com/Deadpikle/AvaloniaProgressRing/tree/ee9704480d3e1d435a60534420bbe76dcd69341c)

## MayShow

**Software · link only, custom license**

Avalonia desktop app that combines images and PDFs into a PDF report. Its `MIT NON-AI License` adds restrictions and is not the standard MIT license.

[Reviewed source or release](https://github.com/Deadpikle/MayShow/releases/tag/1.5.2b) · [License terms](https://github.com/Deadpikle/MayShow/blob/7d1b11696b248ae727506e7e4a9c765d8082e7e9/LICENSE.md)

## DialogHost.Avalonia

**NuGet package · link only**

Hosts dialogs as an overlay within a window. This is not a native dialog window; keep ViewModel requests separate from presentation.

[NuGet package](https://www.nuget.org/packages/DialogHost.Avalonia/0.12.4) · [Reviewed source snapshot](https://github.com/AvaloniaUtils/DialogHost.Avalonia/tree/73462c71dc1072857955987ee10d6a7f7badfa0a)

## AsyncImageLoader.Avalonia

**NuGet package · link only**

Loads bitmaps asynchronously for the Image control. Verify networking, caching and cancellation for the chosen image source separately.

[NuGet package](https://www.nuget.org/packages/AsyncImageLoader.Avalonia/4.0.0) · [Reviewed source snapshot](https://github.com/AvaloniaUtils/AsyncImageLoader.Avalonia/tree/9e062ffccf294426b71566ae742e9b930e998ceb)

## ShowMeTheXaml.Avalonia

**NuGet package · link only**

Displays XAML for controls and styles using a generator. Apache-2.0, linked for comparison only; it does not replace the Casebook snippets.

[NuGet package](https://www.nuget.org/packages/ShowMeTheXaml.Avalonia/1.5.3) · [Reviewed source snapshot](https://github.com/AvaloniaUtils/ShowMeTheXaml.Avalonia/tree/f6dd7ac242aac688ea16679e93958f0c4ba11dc9)

## Material.Avalonia

**NuGet package · link only**

A Material Design theme with additional controls and demos. Both reviewed packages, **3.22.1** and **2.23.0**, target .NET 8 and require Avalonia 12.2.0 or later. GitHub release 2.23.0 came after 3.22.1 and lists changes to `ToggleSwitch` colors. The lower major version does not imply Avalonia 11 support. Check the package choice and appearance in your own app; neither package was installed in the Casebook.

[NuGet 3.22.1](https://www.nuget.org/packages/Material.Avalonia/3.22.1) · [NuGet 2.23.0](https://www.nuget.org/packages/Material.Avalonia/2.23.0) · [Compare the two source snapshots](https://github.com/AvaloniaCommunity/Material.Avalonia/compare/97dd8bb8834bd9976bd0e49568a9cb45f4d1a3df...5329ff8165b32c59d81fa1b5f0b4c00779b42b63)

## MessageBox.Avalonia

**NuGet package · link only**

Provides ready-made message dialogs; the source project is called MsBox.Avalonia. The package depends on DialogHost but is a separate package.

[NuGet package](https://www.nuget.org/packages/MessageBox.Avalonia/12.1.0) · [Reviewed source snapshot](https://github.com/AvaloniaCommunity/MessageBox.Avalonia/tree/12d48214a63f5ddc9446ccb36d7c197c341f0b05)

## Avalonia.Markup.Declarative

**NuGet package · link only**

Builds UI declaratively in C# rather than XAML. The library is separate from the repository’s generators and project templates.

[NuGet package](https://www.nuget.org/packages/Avalonia.Markup.Declarative/12.2.0) · [Reviewed source snapshot](https://github.com/AvaloniaCommunity/Avalonia.Markup.Declarative/tree/cbcf70e37f231ceace71e715f983516d376f1bc0)

## Notification.Avalonia

**NuGet package · link only**

In-app notifications. This package version points to AvaloniaCommunity, not the historical AvaloniaUtils repository with the same name.

[NuGet package](https://www.nuget.org/packages/Notification.Avalonia/2.2.0) · [Reviewed source snapshot](https://github.com/AvaloniaCommunity/Notification.Avalonia/tree/57e09730a315f1fa5b3c2a9cbdd6e82bb1ade6b3)

## HanumanInstitute.MvvmDialogs.Avalonia

**NuGet package · link only**

An Avalonia adapter for dialog requests from view models. In stable package 2.4.0, the calling view model passes itself as the owner and supplies the dialog's view model. `ShowDialogAsync` waits for the modal dialog result. The package targets .NET 8 and .NET 10. The navigation API introduced later as `ShowAsync` belongs to the version 3 preview and is not an example for this package version. Not installed or tested with the Casebook's Avalonia version.

[NuGet package 2.4.0](https://www.nuget.org/packages/HanumanInstitute.MvvmDialogs.Avalonia/2.4.0) · [Project file at the stable revision](https://github.com/mysteryx93/HanumanInstitute.MvvmDialogs/blob/f1fc2657534f8e171e7ef1b08876c0b5e4897cad/src/MvvmDialogs.Avalonia/MvvmDialogs.Avalonia.csproj) · [ShowDialogAsync contract](https://github.com/mysteryx93/HanumanInstitute.MvvmDialogs/blob/f1fc2657534f8e171e7ef1b08876c0b5e4897cad/src/MvvmDialogs/IDialogService.cs) · [Version 3 preview notes](https://github.com/mysteryx93/HanumanInstitute.MvvmDialogs/releases/tag/v3.0-preview2)

## MediaPlayer.Avalonia

**NuGet package · link only**

A general-purpose player interface. The [MPV module](https://www.nuget.org/packages/MediaPlayer.Avalonia.Mpv/2.1.2) is separate; its existence does not establish runtime compatibility.

[NuGet package](https://www.nuget.org/packages/MediaPlayer.Avalonia/2.1.2) · [Reviewed source snapshot](https://github.com/mysteryx93/MediaPlayerUI.NET/tree/818e71f1006ddc1ee55ed7a2d698cb78a011563f)

## HanumanInstitute.LibMpv.Avalonia

**NuGet package · link only**

Integrates libmpv with Avalonia. The NuGet ID is not the repository name; check native libraries and platform requirements separately.

[NuGet package](https://www.nuget.org/packages/HanumanInstitute.LibMpv.Avalonia/0.10.1) · [Reviewed source snapshot](https://github.com/mysteryx93/LibMpv-OpenGL/tree/61fd1120e5e5d9791bd637edb4374dcc3f6a3cbe)

## NP.Ava.UniDock

**NuGet package · link only**

Docking for tool windows. NuGet lists .NET 10 for this package; the older repository description does not establish compatibility.

[NuGet package](https://www.nuget.org/packages/NP.Ava.UniDock/1.0.20) · [Reviewed source snapshot](https://github.com/npolyak/NP.Ava.UniDock/tree/8833f66696f34615289d5d88c7bc4f14c9dbb7af)

## NP.Ava.Visuals.DG

**NuGet package · link only**

DataGrid helpers for filtering and column visibility. The published 1.0.2 package lists Avalonia.Controls.DataGrid 11.3.7 or later as a dependency for .NET 9. The later source snapshot references 12.0.0 instead. That does not verify the published package at runtime with Avalonia 12.

[NuGet package](https://www.nuget.org/packages/NP.Ava.Visuals.DG/1.0.2) · [Reviewed source snapshot](https://github.com/npolyak/NP.Ava.Visuals.DataGrid/tree/2c8d57a237dff2b6cc31064aba1bcc482d3d3598)

## Prism.Avalonia

**NuGet package · link only**

MVVM and navigation integration. Linked only: the wrapper does not establish the license of its dependency [Prism.Core 9](https://github.com/PrismLibrary/Prism#readme).

[NuGet package](https://www.nuget.org/packages/Prism.Avalonia/9.0.537.11321) · [Reviewed source snapshot](https://github.com/AvaloniaCommunity/Prism.Avalonia/tree/39e3c5482014f1d4b9a3f88f7a7c6fc2dc6f99e8)

## Dock.Avalonia

**NuGet package · link only**

Docking for documents and tool windows. The project shows how tabs can be arranged in a layout or moved into separate windows. NuGet lists MIT for the linked version; dependencies were not reviewed for redistribution.

[NuGet package 12.2.0](https://www.nuget.org/packages/Dock.Avalonia/12.2.0) · [Source snapshot reviewed, dated 23 November 2026](https://github.com/wieslawsoltes/Dock/tree/903b4b2d37a249f90846c694d72303c1217f130d)

## ThemeManager

**NuGet package · theme switching**

Wiesław Šoltés' package can load built-in light and dark themes or custom XAML theme files. The NuGet package is `ThemeManager`; the repository is `Avalonia.ThemeManager`. Version 11.3.0 declares MIT and lists Avalonia, Fluent, and Simple 11.3.0 or later. This does not establish compatibility with Avalonia 12.2.1. Reference only; no package or theme was adopted.

[ThemeManager 11.3.0 on NuGet](https://www.nuget.org/packages/ThemeManager/11.3.0) · [Guide at the package commit](https://github.com/wieslawsoltes/Avalonia.ThemeManager/blob/394000839c0c206de22cbc3c153e8a687c17f71e/README.md)

## Classic.Avalonia.Theme

**NuGet package · Windows 9x style**

An alternative theme for Avalonia. Add `ClassicTheme` to `Application.Styles`; the source documents separate add-ons for controls such as DataGrid and ColorPicker. The verified stable package 11.3.0.3 declares MIT and lists Avalonia 11.3.0 or later and `Classic.CommonControls.Avalonia` 11.3.0.3 or later. This does not establish compatibility with Avalonia 12.2.1. The link leads to the original project, not its namesake fork. No package or assets were adopted.

[Classic.Avalonia.Theme 11.3.0.3 on NuGet](https://www.nuget.org/packages/Classic.Avalonia.Theme/11.3.0.3) · [Guide at the package commit](https://github.com/BAndysc/Classic.Avalonia/blob/43142b75592728bd75e4ad74053f5711d9fbffa0/README.md)

## ThemeEditor.Controls.ColorPicker

**NuGet package · link only**

A separate Avalonia color picker control. Unlike Avalonia's own ColorPicker, this package has its own XAML namespace and styles. NuGet lists MIT and Avalonia 12.0.0 or later; those declarations are not runtime tests.

[NuGet package 12.0.0](https://www.nuget.org/packages/ThemeEditor.Controls.ColorPicker/12.0.0) · [Source snapshot reviewed, dated 10 April 2026](https://github.com/wieslawsoltes/ColorPicker/tree/04d9baf87b0b6fb81ecc04c1ae016b497bcd8631)

## ProDataGrid

**NuGet package · link only**

A separate data grid for Avalonia. The archived DataBox project points to ProDataGrid as its successor. Although its theme resources use `avares://Avalonia.Controls.DataGrid/`, the NuGet package is `ProDataGrid`. It is not the official `Avalonia.Controls.DataGrid` package and is outside the core inventory. Both license files in the reviewed source snapshot use MIT. Dependencies and runtime compatibility with Avalonia 12.2.1 have not been verified.

[NuGet 12.2.0.1](https://www.nuget.org/packages/ProDataGrid/12.2.0.1) · [Reviewed project file](https://github.com/wieslawsoltes/ProDataGrid/blob/7ea27e3493dfabeea942f698370c007d891a02d8/src/Avalonia.Controls.DataGrid/Avalonia.Controls.DataGrid.csproj) · [License](https://github.com/wieslawsoltes/ProDataGrid/blob/7ea27e3493dfabeea942f698370c007d891a02d8/licence.md) · [Avalonia license](https://github.com/wieslawsoltes/ProDataGrid/blob/7ea27e3493dfabeea942f698370c007d891a02d8/licence-avalonia.md) · [Historical DataBox reference](https://github.com/wieslawsoltes/DataBox/blob/59863a21fbe7b8ef4663d287693558f912543f79/README.md)

**Related package: ProCharts.Avalonia.** `ProChartView` displays ProCharts charts in Avalonia. This is a separate NuGet package from the same repository, not part of the grid control. Version 12.2.0.1 ships .NET 8 and .NET 10 builds, requires Avalonia and Avalonia.Skia 12.2.0 or later, and declares MIT. Package metadata was checked. No installation, runtime check, or transitive license audit was performed.

[ProCharts.Avalonia on NuGet](https://www.nuget.org/packages/ProCharts.Avalonia/12.2.0.1) · [ProChartView source](https://github.com/wieslawsoltes/ProDataGrid/blob/7ea27e3493dfabeea942f698370c007d891a02d8/src/ProCharts.Avalonia/ProChartView.cs)

## NP.Ava.Gidon

**NuGet package · historical framework reference**

Gidon connects the structure of a modular Avalonia application with docking. The `NP.Ava.Gidon` 0.99.2 package targets .NET 8 and lists `NP.Ava.UniDock` as a dependency. The older `NP.Avalonia.Gidon` 0.99.16 has a different package ID and lists `NP.Avalonia.UniDock` instead. This entry documents both names without implying compatibility with Avalonia 12.2.1 or interchangeability. NuGet lists MIT for the package; transitive licenses and runtime behavior have not been verified. The Casebook does not ship the package.

[NP.Ava.Gidon 0.99.2](https://www.nuget.org/packages/NP.Ava.Gidon/) · [Older package ID](https://www.nuget.org/packages/NP.Avalonia.Gidon/0.99.16)

## Xaml.Behaviors.Avalonia

**NuGet metapackage · 12.2.0**

Connects Avalonia events to reusable actions in XAML, for example to trigger an action without writing a dedicated click handler. The metapackage ships no framework assembly of its own. For .NET 8 and .NET 10, NuGet lists Avalonia 12.2.0 or later and separate modules for actions, events, and other interactions. The project references its source generator as an analyzer rather than a runtime assembly; the generator project marks itself as a development dependency. The separate scripting package does not appear in that direct dependency list and is not covered by this entry. The reviewed source snapshot uses MIT. Transitive licenses and runtime compatibility with Avalonia 12.2.1 have not been verified. The Casebook does not ship this package.

[NuGet 12.2.0](https://www.nuget.org/packages/Xaml.Behaviors.Avalonia/12.2.0) · [Reviewed project file](https://github.com/wieslawsoltes/Xaml.Behaviors/blob/a33fc48a28e8752b0903f784eb0d718eb63577e6/src/Xaml.Behaviors.Avalonia/Xaml.Behaviors.Avalonia.csproj) · [License](https://github.com/wieslawsoltes/Xaml.Behaviors/blob/a33fc48a28e8752b0903f784eb0d718eb63577e6/LICENSE.TXT)

## Material.Icons.Avalonia

**NuGet package · link only**

Icon controls for Avalonia. The former AvaloniaUtils fork is archived and points back to the independent project. The linked NuGet targets .NET 8; that does not verify Avalonia 12.2.1 compatibility. Check the rights for the individual icon assets before reuse.

[NuGet 3.0.2](https://www.nuget.org/packages/Material.Icons.Avalonia/3.0.2) · [Reviewed source](https://github.com/SKProCH/Material.Icons)

## HyperText.Avalonia

**NuGet package · link only**

Library for displaying text with links. The linked .NET Standard 2.0 package lists Avalonia and Avalonia.Desktop 11.0.5 or later. A historical reference, not a test with Avalonia 12.2.1.

[NuGet 2.0.0](https://www.nuget.org/packages/HyperText.Avalonia/2.0.0) · [Reviewed source](https://github.com/AvaloniaUtils/HyperText.Avalonia/blob/6de318a65a2192978d2b23358ad93f8b146bea6c/HyperText.Avalonia/HyperText.Avalonia.csproj)

## Paginator.Avalonia

**NuGet package · link only**

Control for moving between pages. The linked .NET Standard 2.0 package lists Avalonia and Avalonia.ReactiveUI 0.10.0 or later. This early version is not a recommendation for current projects.

[NuGet 1.0.0](https://www.nuget.org/packages/Paginator.Avalonia/1.0.0) · [Reviewed source](https://github.com/AvaloniaUtils/Paginator.Avalonia/blob/a14593388e8d77f8508777e9cfb6a79021fc5ec1/src/Paginator.Avalonia/Paginator.Avalonia.csproj)

## SynthMultiViewer

**Standalone application · link only**

An editor and viewer for VapourSynth and AviSynth scripts. Release 1.5 uses .NET 10 and Avalonia 12.1.6 and lists packages for Windows, macOS and Linux. The repository also contains ScriptAssist, but that does not make the desktop application a general-purpose ScriptAssist NuGet package. No installation, runtime testing or reuse of bundled assets or native dependencies.

[Release 1.5](https://github.com/mysteryx93/SynthMultiViewer/releases/tag/v1.5) · [Reviewed source](https://github.com/mysteryx93/SynthMultiViewer/tree/e43db26055f4307a09df032a5d51a5ba9cb7b4bb)

## Core2D

**Standalone application · link only**

A C# diagram editor for data-driven vector graphics. The reviewed source uses Avalonia 11.3.12. The GitHub release 11.0.0-rc1.1 from 2023 is not a binary release of the newer source. Root license: MIT; bundled dependencies and desktop compatibility were not verified.

[Reviewed source](https://github.com/wieslawsoltes/Core2D/tree/76f36a7c3522a781c24ce76ca71124bfc9d27f21) · [Avalonia](https://github.com/wieslawsoltes/Core2D/blob/76f36a7c3522a781c24ce76ca71124bfc9d27f21/Directory.Packages.props) · [Release 11.0.0-rc1.1](https://github.com/wieslawsoltes/Core2D/releases/tag/11.0.0-rc1.1)

## GroupBox.Avalonia

**NuGet package · labelled frame for form fields**

Groups related fields under one heading, for example the fields for a delivery address. The reviewed 12.0.0 package targets .NET 8 and uses Avalonia 12.0.0. The source is MIT licensed. Link only; runtime compatibility with the Casebook version and transitive dependencies were not tested.

[NuGet package 12.0.0](https://www.nuget.org/packages/GroupBox.Avalonia/12.0.0) · [Reviewed ControlTheme](https://github.com/wieslawsoltes/GroupBox.Avalonia/blob/9ba00e897ed87d956b794845fe175916e6f24ba7/GroupBox.Avalonia/GroupBox.axaml) · [MIT source license](https://github.com/wieslawsoltes/GroupBox.Avalonia/blob/9ba00e897ed87d956b794845fe175916e6f24ba7/LICENSE)

## ConnectedAnimation.Avalonia

**Historical NuGet package · link only**

Animates a transition between an element in the old view and an element in the new view. The archived sample notes that starting the animation before the page transition finishes may shift its destination. Stable NuGet package 1.0.0 lists Avalonia 0.10.18 as its minimum; the reviewed source uses Avalonia 11.0.0-preview4. Neither establishes compatibility with Avalonia 12. No package installed and no code or assets imported.

[Stable NuGet package 1.0.0](https://www.nuget.org/packages/ConnectedAnimation.Avalonia/1.0.0) · [Prerelease 1.1.0-preview2](https://www.nuget.org/packages/ConnectedAnimation.Avalonia/1.1.0-preview2) · [Reviewed sample code](https://github.com/yuto-trd/ConnectedAnimation.Avalonia/blob/355a91b880610388e3ae6b818b145c9a9d3de0e5/SampleApp/MainWindow.axaml.cs) · [MIT source license](https://github.com/yuto-trd/ConnectedAnimation.Avalonia/blob/355a91b880610388e3ae6b818b145c9a9d3de0e5/LICENSE.txt)

## Svg.Skia (Avalonia)

**Two NuGet packages · links only**

The project offers two ways to display SVG icons or illustrations in an Avalonia view. `Svg.Controls.Avalonia` uses the project's SVG scene graph; `Svg.Controls.Skia.Avalonia` uses the Skia renderer from `Svg.Skia` and also declares Linux native SkiaSharp assets. The reviewed source uses Avalonia 12.2.0, and both packages target .NET 8 and .NET 10. The Casebook uses Avalonia 12.2.1; this combination was not tested. MIT source license; no package, code, or asset was imported, and distribution dependencies were not fully audited.

[Svg.Controls.Avalonia 12.2.0.1](https://www.nuget.org/packages/Svg.Controls.Avalonia/12.2.0.1) · [Svg.Controls.Skia.Avalonia 12.2.0.1](https://www.nuget.org/packages/Svg.Controls.Skia.Avalonia/12.2.0.1) · [Reviewed source and usage](https://github.com/wieslawsoltes/Svg.Skia/blob/fae8a41cef7c5170eba753535b17672ade7d7f63/README.md) · [MIT source license](https://github.com/wieslawsoltes/Svg.Skia/blob/fae8a41cef7c5170eba753535b17672ade7d7f63/LICENSE.TXT)

## Numerge.MSBuild

**Historical build tool · deprecated NuGet package**

The package adds an MSBuild step that combines previously built NuGet packages. It is not an Avalonia control or a UI runtime library. Version 0.1.10, published on September 7, 2024, targets .NET Standard 2.0. NuGet marks it as no longer maintained. This entry records a former tool from the Avalonia ecosystem; the Casebook does not install or use it.

[NuGet package 0.1.10](https://www.nuget.org/packages/Numerge.MSBuild/0.1.10) · [Reviewed package definition](https://github.com/AvaloniaUtils/Numerge/blob/b5685a6ad711cdb37ed1ef11127d983be24aaca3/Numerge.MSBuild/Numerge.MSBuild.csproj) · [MIT source license](https://github.com/AvaloniaUtils/Numerge/blob/b5685a6ad711cdb37ed1ef11127d983be24aaca3/license.md)

## ScottPlot.Avalonia

**NuGet package · interactive plots**

The `AvaPlot` control displays measurements and other numerical data as lines, scatter plots, or heatmaps. The quickstart linked in the [package README](https://github.com/ScottPlot/ScottPlot/blob/bc63e28105ea69f08ded3c890aa236a9e73daf65/src/ScottPlot5/ScottPlot5%20Controls/ScottPlot.Avalonia/nuget-readme.md#avalonia-quickstart) shows where `AvaPlot` goes in XAML and how C# supplies the data. This is the Avalonia integration from ScottPlot, not a separate library maintained in the reviewed fork.

Version 5.1.59 ships builds for .NET 8 and .NET 10. The NuGet package lists Avalonia and Avalonia.Skia 12.0.0 or later. The project guide points to extra setup steps for Linux and macOS. Package metadata is not evidence that the control runs on every OS or against the exact Casebook version. Source license: MIT. Linked only; no package installation, dependency-chain review, or runtime testing.

[NuGet package 5.1.59](https://www.nuget.org/packages/ScottPlot.Avalonia/5.1.59) · [Reviewed project file](https://github.com/ScottPlot/ScottPlot/blob/bc63e28105ea69f08ded3c890aa236a9e73daf65/src/ScottPlot5/ScottPlot5%20Controls/ScottPlot.Avalonia/ScottPlot.Avalonia.csproj) · [MIT source license](https://github.com/ScottPlot/ScottPlot/blob/bc63e28105ea69f08ded3c890aa236a9e73daf65/LICENSE)

## RoslynPad

**Desktop application · C# editor built with Avalonia**

RoslynPad is a standalone C# editor that offers features such as code completion, signature help, and diagnostics. For Avalonia developers, it shows how a desktop app combines the Morgania editor with Roslyn's C# language services. If you want to embed an editor in your own app, the package overview lists the separate Morgania libraries. RoslynPad itself is not an Avalonia control.

Release 22.1 provides x64 and Arm64 downloads for Windows, macOS, and Linux. The project requires a supported .NET SDK to compile your own programs. MIT source license; link only. Installation, runtime behavior, and distribution dependencies were not tested.

[Release 22.1](https://github.com/roslynpad/roslynpad/releases/tag/22.1) · [Package overview at the reviewed revision](https://github.com/roslynpad/roslynpad/blob/b62fdd819d6d1dd647b9999b6f34b47e1205c2d8/docs/packages/README.md) · [Reviewed project file](https://github.com/roslynpad/roslynpad/blob/b62fdd819d6d1dd647b9999b6f34b47e1205c2d8/src/RoslynPad/RoslynPad.csproj) · [MIT source license](https://github.com/roslynpad/roslynpad/blob/b62fdd819d6d1dd647b9999b6f34b47e1205c2d8/LICENSE)

## AvaloniaUIRibbon

**Historical NuGet package · ribbon for Avalonia 0.10**

The sample organizes commands into tabs and groups. Keyboard shortcuts are defined next to each command in the window XAML; styles and language resources are included separately by the app. It is a reference for ribbon layout, not a current Avalonia control recommendation for new projects.

Prerelease 1.1.0-beta was published in March 2021. The package targets .NET Standard 2.0 and lists Avalonia, Avalonia.Desktop, and Avalonia.ReactiveUI 0.10.0 or later. The reviewed source references 0.10.0 for all three. A minimum dependency version is not evidence that the package runs on Avalonia 12. MIT source license; link only. No package installation, runtime testing, or review of shipped dependencies.

[NuGet package 1.1.0-beta](https://www.nuget.org/packages/AvaloniaUIRibbon/1.1.0-beta) · [Window sample](https://github.com/Splitwirez/ribbon-for-avalonia/blob/23df92b21b30947983721151c40022649eac228f/AvaloniaUI.Ribbon.Sample/Views/MainWindow.xaml) · [Package definition](https://github.com/Splitwirez/ribbon-for-avalonia/blob/23df92b21b30947983721151c40022649eac228f/AvaloniaUI.Ribbon/AvaloniaUI.Ribbon.csproj) · [MIT source license](https://github.com/Splitwirez/ribbon-for-avalonia/blob/23df92b21b30947983721151c40022649eac228f/LICENSE)

## StaticViewLocator

**NuGet package 0.8.0 · C# source generator for Avalonia**

The generator maps view models to views at compile time. The demo registers the locator as an Avalonia data template, so the matching view can be created from the view model without looking up its type name at runtime. Explicit mappings support names that do not follow the default convention.

The generator ships as an analyzer. The reviewed demo uses .NET 10 and Avalonia 12.1.5. It was not run against the Casebook's Avalonia 12.2.1. MIT source license; linked only, with no package or sample code imported.

[NuGet package 0.8.0](https://www.nuget.org/packages/StaticViewLocator/0.8.0) · [Demo ViewLocator](https://github.com/wieslawsoltes/StaticViewLocator/blob/9c51e21abe94d0ccccd1210cc15172650ff2e787/StaticViewLocatorDemo/ViewLocator.cs) · [Pinned package versions](https://github.com/wieslawsoltes/StaticViewLocator/blob/9c51e21abe94d0ccccd1210cc15172650ff2e787/Directory.Packages.props) · [MIT source license](https://github.com/wieslawsoltes/StaticViewLocator/blob/9c51e21abe94d0ccccd1210cc15172650ff2e787/LICENSE.TXT)

## PanAndZoom

**NuGet package · pan and zoom for existing content**

`ZoomBorder` wraps the content in XAML so that users can pan and zoom a plan, drawing, or similar surface. The linked sample distinguishes coordinates in the original content from coordinates in the control. That matters when a click needs to identify the same point on the plan after zooming.

NuGet version 12.2.0 ships builds for .NET 8 and .NET 10 and lists Avalonia 12.2.0 as its minimum. The reviewed source uses Avalonia 12.2.0; it was not tested with the Casebook's Avalonia 12.2.1. MIT source license; linked only. No package was installed and no distributed dependencies were audited.

[NuGet package 12.2.0](https://www.nuget.org/packages/PanAndZoom/12.2.0) · [Coordinate conversion sample](https://github.com/wieslawsoltes/PanAndZoom/blob/d96c57c4d87d89e5534a6c89acf2ae3abf846e27/samples/AvaloniaDemo.Base/Views/CoordinateConversionView.axaml) · [Reviewed package versions](https://github.com/wieslawsoltes/PanAndZoom/blob/d96c57c4d87d89e5534a6c89acf2ae3abf846e27/Directory.Packages.props) · [MIT source license](https://github.com/wieslawsoltes/PanAndZoom/blob/d96c57c4d87d89e5534a6c89acf2ae3abf846e27/LICENSE.TXT)

## RibbonControl

**NuGet packages · Ribbon for Avalonia desktop applications**

A ribbon organizes commands into tabs and groups instead of putting every action on one long toolbar. The hybrid sample shows how fixed XAML tabs and dynamic tabs supplied by a view model can appear in the same ribbon. An editor, for example, can keep its basic actions visible and add commands that apply to the current selection.

`RibbonControl.Core` 12.0.0 targets .NET 8 and .NET 10 and lists Avalonia 12.0.0 as its minimum dependency on NuGet. `RibbonControl.Persistence.Json` is a separate, optional package for saving ribbon state. This is not the historical [AvaloniaUIRibbon](#avaloniauiribbon). MIT source license; links only. No package installation, shipped-dependency audit, or runtime test with Avalonia 12.2.1 was performed.

[Core package 12.0.0](https://www.nuget.org/packages/RibbonControl.Core/12.0.0) · [Optional JSON persistence](https://www.nuget.org/packages/RibbonControl.Persistence.Json/12.0.0) · [Hybrid XAML sample](https://github.com/wieslawsoltes/RibbonControl/blob/d7f9835c303025e59bade33a574a033aadd57a32/src/RibbonControl.Samples.Hybrid/MainWindow.axaml) · [MIT source license](https://github.com/wieslawsoltes/RibbonControl/blob/d7f9835c303025e59bade33a574a033aadd57a32/LICENSE)

## ProMarkdown

**NuGet package · Render Markdown in an Avalonia view**

`MarkdownTextBlock` displays formatted Markdown inside an Avalonia view. The linked sample puts a separate AvaloniaEdit and TextMate editor on the left and a rendered ProMarkdown preview on the right. It shows which control edits the raw text and which displays the formatted result. AvaloniaEdit and TextMate belong to the sample application; the core package does not list them as direct dependencies.

The reviewed NuGet version 0.3.3 includes builds for .NET 10 and .NET 11 and lists Avalonia 12.2.2 and Markdig 1.6.0 as minimum dependencies. The Casebook uses Avalonia 12.2.1, below the package minimum. MIT source license; links only. No package installation, shipped-dependency audit, or runtime test was performed.

[NuGet package 0.3.3](https://www.nuget.org/packages/ProMarkdown/0.3.3) · [Editor and preview in the XAML sample](https://github.com/wieslawsoltes/ProMarkdown/blob/5ca5dfba8ccdc84b174b938299c55b17ce857081/src/ProMarkdown.Sample/Views/MainWindow.axaml#L40-L101) · [Core project file](https://github.com/wieslawsoltes/ProMarkdown/blob/5ca5dfba8ccdc84b174b938299c55b17ce857081/src/ProMarkdown/ProMarkdown.csproj) · [MIT source license](https://github.com/wieslawsoltes/ProMarkdown/blob/5ca5dfba8ccdc84b174b938299c55b17ce857081/LICENSE)

## XamlPlayground

**NuGet package · XAML editor and preview for Avalonia**

The editor separates two tasks: in Run mode, you try the interface with the mouse and keyboard. In Design mode, you select and move elements on the preview surface instead. This is useful when arranging a layout without inadvertently triggering a button's action as you select it. The linked XAML shows the toggle in the preview toolbar.

NuGet 0.1.0 (21 June 2026) targets .NET 10 and lists Avalonia 12.0.4 as its minimum dependency. Dock.Avalonia, ProDataGrid and Octokit are among the declared dependencies; the editor is not a standard Avalonia control. MIT source license; links only. No package installation, shipped-dependency audit, or runtime test was performed.

[NuGet package 0.1.0](https://www.nuget.org/packages/XamlPlayground/0.1.0) · [Release 0.1.0](https://github.com/wieslawsoltes/XamlPlayground/releases/tag/v0.1.0) · [Design mode toggle in XAML](https://github.com/wieslawsoltes/XamlPlayground/blob/05e58ce1fca525ebd701934385d1d4c811bf579a/src/XamlPlayground/Views/Docking/PreviewDockView.axaml#L12-L22) · [MIT source license](https://github.com/wieslawsoltes/XamlPlayground/blob/05e58ce1fca525ebd701934385d1d4c811bf579a/LICENSE.md)

## WpfToAvaloniaAnalyzers

**NuGet prerelease · historical migration tool**

Roslyn analyzers and code fixes for individual WPF patterns when moving to Avalonia, such as registering a `DependencyProperty`. The analyzer reports a specific pattern; the associated code fix offers a change. It is not a full WPF application converter or an Avalonia control. The sample at the published source revision is a .NET 8 WPF project for Windows and references Avalonia 11.3.7.

The 0.1.0-beta.2 bundle (4 November 2025) contains no DLL of its own. It references two .NET Standard 2.0 packages that place their DLLs under `lib/`. Automatic loading of the analyzers and code fixes in a current IDE after package installation was not tested. The repository is archived; the package metadata and source license specify MIT. Linked for reference only; nothing was installed, run, or adopted.

[NuGet 0.1.0-beta.2](https://www.nuget.org/packages/WpfToAvaloniaAnalyzers/0.1.0-beta.2) · [Analyzer at the release revision](https://github.com/wieslawsoltes/WpfToAvaloniaAnalyzer/blob/443376a30ad608c7b8b3fa27f452c00aaa64f170/src/WpfToAvaloniaAnalyzers/DependencyPropertyAnalyzer.cs#L9-L35) · [Code fix at the release revision](https://github.com/wieslawsoltes/WpfToAvaloniaAnalyzer/blob/443376a30ad608c7b8b3fa27f452c00aaa64f170/src/WpfToAvaloniaAnalyzers.CodeFixes/DependencyPropertyCodeFixProvider.cs#L14-L47) · [WPF sample project](https://github.com/wieslawsoltes/WpfToAvaloniaAnalyzer/blob/443376a30ad608c7b8b3fa27f452c00aaa64f170/samples/WpfToAvaloniaAnalyzers.Sample.Wpf/WpfToAvaloniaAnalyzers.Sample.Wpf.csproj) · [MIT source license](https://github.com/wieslawsoltes/WpfToAvaloniaAnalyzer/blob/443376a30ad608c7b8b3fa27f452c00aaa64f170/LICENSE)

## XamlToCSharpGenerator

**NuGet prerelease · alternative XAML compiler for Avalonia**

The source generator turns Avalonia XAML into C# at build time. The linked sample selects the backend with `AvaloniaXamlCompilerBackend=SourceGen` in the project file and calls `UseAvaloniaSourceGeneratedXaml()` at app startup. Without a backend selection, the packaged MSBuild props still default to `XamlIl`. The sample targets .NET 10 and uses Avalonia 11.3.12; it does not demonstrate compatibility with the Casebook's Avalonia 12.2.1.

Prerelease 0.1.0-alpha.28 (1 April 2026) ships an application package with analyzer, MSBuild and runtime assets, and a separate Roslyn backend called `XamlToCSharpGenerator.Generator`. The backend contains analyzer assemblies but not the application package's MSBuild and runtime assets. Both packages point to the same release commit. The source license is MIT; neither package archive declares its own license. Linked only, not installed or adopted. Shipped dependencies and runtime behavior were not verified.

[Application package on NuGet](https://www.nuget.org/packages/XamlToCSharpGenerator/0.1.0-alpha.28) · [Roslyn backend on NuGet](https://www.nuget.org/packages/XamlToCSharpGenerator.Generator/0.1.0-alpha.28) · [Release](https://github.com/wieslawsoltes/XamlToCSharpGenerator/releases/tag/v0.1.0-alpha.28) · [Sample project setting](https://github.com/wieslawsoltes/XamlToCSharpGenerator/blob/0ff89a4d1458bd6cebaced70ef93141da6238b99/samples/SourceGenXamlCatalogSample/SourceGenXamlCatalogSample.csproj#L3-L30) · [App startup](https://github.com/wieslawsoltes/XamlToCSharpGenerator/blob/0ff89a4d1458bd6cebaced70ef93141da6238b99/samples/SourceGenXamlCatalogSample/Program.cs#L17-L27) · [MIT source license](https://github.com/wieslawsoltes/XamlToCSharpGenerator/blob/0ff89a4d1458bd6cebaced70ef93141da6238b99/LICENSE)

## AvaloniaRider

**IDE plugin · Avalonia XAML preview in JetBrains Rider**

The plugin shows your UI next to its XAML in the editor. The preview needs a built, runnable project. For a control defined in a library, choose an executable project that uses the control in the preview panel. The preview helps with layout; it does not replace testing the running application.

The Marketplace lists stable version 1.15.1 for Rider 2026.3 and later. The reviewed release archive declares IDE build `263` as its lower bound and lists Rider, the JetBrains XAML previewer and JCEF as dependencies. This is an IDE requirement, not a minimum Avalonia version. MIT source license; linked only, not installed. Preview behavior, operating systems and shipped dependencies were not verified.

[Marketplace link in the release README](https://github.com/ForNeVeR/AvaloniaRider/blob/8f3d1f8d12360d5e9fd435c4ed8807c47e83ddbd/README.md#L7-L11) · [Release and download](https://github.com/ForNeVeR/AvaloniaRider/releases/tag/v1.15.1) · [Choosing a preview project](https://github.com/ForNeVeR/AvaloniaRider/blob/8f3d1f8d12360d5e9fd435c4ed8807c47e83ddbd/README.md#L50-L60) · [MIT source license](https://github.com/ForNeVeR/AvaloniaRider/blob/8f3d1f8d12360d5e9fd435c4ed8807c47e83ddbd/LICENSE.md)

## Simplecto.Avalonia.RichTextBox

**NuGet package · rich text editing for Avalonia**

The control edits formatted text in paragraphs and tables. A selection can span multiple paragraphs. If your UI only needs plain text input, the standard [TextBox](https://maikho.github.io/Maiks-UI-Casebook/en/controls/text-box/) is sufficient.

Package 1.11.6 targets .NET 10 and requires Avalonia and Avalonia Desktop 12.1.3 or later. The package declares MIT and includes a separate license notice for the incorporated RTF parser. It does not ship a separate parser DLL. Linked only; no package or source code adopted. The full dependency chain and runtime behavior on Avalonia 12.2.1 were not verified.

[Package 1.11.6 on NuGet](https://www.nuget.org/packages/Simplecto.Avalonia.RichTextBox/1.11.6) · [Source revision for the package](https://github.com/cuikp/AvRichTextBox/blob/7705247abc4eafa54f501d730412cd9bfeed1b6c/README.md) · [RTF parser license notice](https://github.com/cuikp/AvRichTextBox/blob/7705247abc4eafa54f501d730412cd9bfeed1b6c/AvRichTextBox/SaveAndLoadFormats/RtfConversions/RTFDomParserAv/_RTFDomParserAv_LICENSE.txt)

## XamlVisualEditor

**Desktop software · visual XAML editor for Avalonia**

The editor displays XAML source and a live preview in the same workspace, so you can see how a layout change affects the view as you edit. It is not a control or a substitute for testing the running application.

Stable release 0.4.0 provides ZIP archives for Windows, Linux, and macOS (x64 and Arm64). Its release instructions specify the .NET 10 runtime; the matching source targets Avalonia 12.1.3. MIT source license. Linked only: no installation, usability testing, or review of shipped dependencies.

[Release 0.4.0](https://github.com/wieslawsoltes/XamlVisualEditor/releases/tag/v0.4.0) · [Reviewed instructions](https://github.com/wieslawsoltes/XamlVisualEditor/blob/ca74e6ccd5ceda996bdc96379cba336a56d5feda/README.md) · [Avalonia version at this revision](https://github.com/wieslawsoltes/XamlVisualEditor/blob/ca74e6ccd5ceda996bdc96379cba336a56d5feda/Directory.Packages.props) · [MIT source license](https://github.com/wieslawsoltes/XamlVisualEditor/blob/ca74e6ccd5ceda996bdc96379cba336a56d5feda/LICENSE)

## AvaloniaInside.MonoGame

**NuGet package · MonoGame in an Avalonia desktop window**

Use `MonoGameControl` to embed an existing MonoGame `Game` instance in an Avalonia view, for example to show an interactive 2D preview next to ordinary Avalonia controls. This is not a standard Avalonia control.

Version 1.0.2 targets .NET 8 and .NET 10. The release project names Avalonia 11.3.9 and MonoGame.Framework.DesktopGL 3.8.4.1. That does not establish compatibility with Avalonia 12.2.1. MIT source license. Listed as a link only; no package or code adopted, no runtime or shipped dependency checks.

[NuGet package 1.0.2](https://www.nuget.org/packages/AvaloniaInside.MonoGame/1.0.2) · [Release project file](https://github.com/AvaloniaInside/AvaloniaInside.MonoGame/blob/34426011c513c3b7a4fb5028d3643c58d471f828/src/AvaloniaInside.MonoGame/AvaloniaInside.MonoGame.csproj) · [Control source](https://github.com/AvaloniaInside/AvaloniaInside.MonoGame/blob/34426011c513c3b7a4fb5028d3643c58d471f828/src/AvaloniaInside.MonoGame/MonoGameControl.cs) · [MIT source license](https://github.com/AvaloniaInside/AvaloniaInside.MonoGame/blob/34426011c513c3b7a4fb5028d3643c58d471f828/LICENSE)

## Avalonia Visual Basic 6

**Desktop software · historical IDE example**

The project recreates the Visual Basic 6 IDE and language in C# with Avalonia. The separately built editor and standalone runtime show how these components can be separated. The reviewed source uses Avalonia 11.2.1; it is not an Avalonia 12 example.

Release v0.0.1 offers archives for Linux x64, macOS Arm64 and Windows x64. The MIT source license does not establish licensing for every bundled asset. Linked only; no installation, usability or distribution audit.

[Release v0.0.1](https://github.com/BAndysc/AvaloniaVisualBasic6/releases/tag/v0.0.1) · [Reviewed guide](https://github.com/BAndysc/AvaloniaVisualBasic6/blob/750942e99bd688046432ce5fb0f845031459fadf/README.md) · [Source version settings](https://github.com/BAndysc/AvaloniaVisualBasic6/blob/750942e99bd688046432ce5fb0f845031459fadf/Directory.Build.props) · [MIT source license](https://github.com/BAndysc/AvaloniaVisualBasic6/blob/750942e99bd688046432ce5fb0f845031459fadf/LICENSE)

## Iciclecreek.Avalonia.SixelBuffer

**NuGet package · Avalonia interfaces in a terminal**

The package replaces the native windowing platform with terminal output. It converts rendered images into Sixel graphics, which the terminal must support. It is not a terminal control you embed in a conventional Avalonia window.

The reviewed package version 1.0.1 targets .NET 8. NuGet lists Avalonia 12.0.2 or newer, but the package documentation requires exactly 12.0.2 because it uses private Avalonia APIs. This does not establish compatibility with Avalonia 12.2.1. The 2.0.0 version in the newer project file does not establish a NuGet release. Linked only; no installation or runtime check.

[NuGet package 1.0.1](https://www.nuget.org/packages/Iciclecreek.Avalonia.SixelBuffer/1.0.1) · [Newer project file](https://github.com/tomlm/Iciclecreek.Avalonia.SixelBuffer/blob/d600615e3f0258f77a64b5b3ee012f99dd1e5120/src/Iciclecreek.Avalonia.SixelBuffer/Iciclecreek.Avalonia.SixelBuffer.csproj) · [MIT source license](https://github.com/tomlm/Iciclecreek.Avalonia.SixelBuffer/blob/d600615e3f0258f77a64b5b3ee012f99dd1e5120/LICENSE)

## BlazorBindings.AvaloniaBindings

**Source library · Razor components for native Avalonia controls**

Razor describes the interface. The library turns the components into actual Avalonia controls rather than displaying HTML in a WebView. The reviewed warappa revision targets .NET 11 and references Avalonia 12.2.1. Its guide points to locally built packages. The similarly named published package `BlazorBindingsAvalonia` 0.1.2 points to Epictek's repository instead and does not establish a release of this revision.

[Reviewed guide](https://github.com/warappa/BlazorBindings.AvaloniaBindings/blob/55038e83628aba8ce04f4bf91990bcaafbc4b4be/Readme.md) · [Target framework](https://github.com/warappa/BlazorBindings.AvaloniaBindings/blob/55038e83628aba8ce04f4bf91990bcaafbc4b4be/src/BlazorBindings.AvaloniaBindings/BlazorBindings.AvaloniaBindings.csproj) · [Package versions](https://github.com/warappa/BlazorBindings.AvaloniaBindings/blob/55038e83628aba8ce04f4bf91990bcaafbc4b4be/Directory.Packages.props) · [MIT source license](https://github.com/warappa/BlazorBindings.AvaloniaBindings/blob/55038e83628aba8ce04f4bf91990bcaafbc4b4be/LICENSE)

## SvgToXaml

**Development tool · convert SVG into XAML resources**

Converts SVG files into XAML, for example to create an icon resource dictionary. The reviewed source contains a .NET 10 sample on Avalonia 12.0.0 and a separate MSBuild task. The verified NuGet package `SvgToXaml.Converter` 11.2.0 is the conversion library, not the `SvgToXaml.Build` task. Publication of the latter was not confirmed in the public package feed. MIT source license; no dependency adoption or runtime test.

[Converter 11.2.0 on NuGet](https://www.nuget.org/packages/SvgToXaml.Converter/11.2.0) · [Reviewed guide](https://github.com/wieslawsoltes/SvgToXaml/blob/1beb52777c564c218f460ee0510f73cba21c6d69/README.md) · [Sample Avalonia references](https://github.com/wieslawsoltes/SvgToXaml/blob/1beb52777c564c218f460ee0510f73cba21c6d69/build/Avalonia.props)

## Direct2D1.Avalonia

**Source project · Windows rendering**

A standalone Direct2D and DirectWrite backend for Windows. The reviewed source targets .NET 10 on Windows and binds to Avalonia 12.0.1 because it uses private APIs. The Win32 setup defaults to software rendering with a redirection surface; the upstream documentation says composition-backed AngleEgl modes are not wired up yet. Not a cross-platform replacement and not tested with the Casebook's Avalonia 12.2.1.

[Reviewed platform limitations](https://github.com/wieslawsoltes/DirectWrite.Avalonia/blob/d0e283f9970f550316316bec9fa7e5438ada4c40/README.md) · [Backend project file](https://github.com/wieslawsoltes/DirectWrite.Avalonia/blob/d0e283f9970f550316316bec9fa7e5438ada4c40/src/Avalonia.Direct2D1/Direct2D1.Avalonia.csproj)

## HexView

**NuGet package · view and edit binary data**

An Avalonia control for viewing binary data in hexadecimal. Its documentation also shows side-by-side file comparison and editing features. Package 12.0.0 is available; the library targets .NET 8 and the reviewed source references Avalonia 12.0.0. The desktop and console samples are separate .NET 10 projects. Linked only; no large-file performance or Casebook 12.2.1 compatibility claim.

[HexView 12.0.0 on NuGet](https://www.nuget.org/packages/HexView/12.0.0) · [Reviewed feature guide](https://github.com/wieslawsoltes/HexView/blob/13f9e563e55dead02c2c5ba9342588b6880858ce/README.md) · [Project file](https://github.com/wieslawsoltes/HexView/blob/13f9e563e55dead02c2c5ba9342588b6880858ce/src/HexView/HexView.csproj)

## Inspector

**Development tool · inspect Avalonia element trees**

Inspector shows the visual and logical element trees and properties of individual controls. This can help when an element exists but is not displayed as expected. The project says live trees and properties in process mode require published snapshots; without them it returns process metadata only. The tool can also perform state-changing actions. The linked .NET 10 packages at 0.1.0 are available; the sample app uses Avalonia 11.3.11. Listed as a reference, not run on Avalonia 12.2.1.

[Inspector.Cli.Tool 0.1.0 on NuGet](https://www.nuget.org/packages/Inspector.Cli.Tool/0.1.0) · [Inspector.Host 0.1.0 on NuGet](https://www.nuget.org/packages/Inspector.Host/0.1.0) · [Reviewed documentation](https://github.com/wieslawsoltes/Inspector/blob/887ac581ae66fac355e3020b17dda283177af4d2/README.md)

## AvalonStudio.TerminalEmulator

**Historical source project · embedded terminal**

This AvalonStudio control embeds a terminal view in an Avalonia application. The reviewed project file targets .NET Core 2.2 and references an Avalonia 0.7.1 beta build. The community fork points to the same commit as the linked original. A historical reference, not an adoption recommendation or evidence of Avalonia 12 compatibility.

[Reviewed project file](https://github.com/VitalElement/AvalonStudio.TerminalEmulator/blob/c8ad965266185d6919cb0489b23401fcdd947ef7/src/AvalonStudio.TerminalEmulator/AvalonStudio.TerminalEmulator.csproj) · [Original project](https://github.com/VitalElement/AvalonStudio.TerminalEmulator)

## CompositorDemos

**Archived sample application · composition animations**

These desktop examples show animations at the composition layer. One page sets an element's opacity based on the ratio between its width and the window width. The project uses .NET 8 and Avalonia 11.0.10. No repository license was verified at the reviewed revision. Linked as a historical reference only; no code was copied or run with Avalonia 12.2.1.

[Project file](https://github.com/wieslawsoltes/CompositorDemos/blob/07ccdedbc06d981e243408a4770fbbf2bc5bc178/CompositorDemos/CompositorDemos.csproj) · [Expression animation example](https://github.com/wieslawsoltes/CompositorDemos/blob/07ccdedbc06d981e243408a4770fbbf2bc5bc178/CompositorDemos/Pages/ExpressionAnimationPage.axaml.cs)

## CustomControlDemo

**Archived sample application · custom templated control**

The sample shows a custom checkbox: its C# class declares the `IsChecked` styled property, while XAML defines the template separately. The sample toggles the property through `PointerPressed`; it does not demonstrate keyboard interaction or accessibility. Reviewed source: .NET 5, Avalonia 0.10.0, MIT source license. Linked for reference, not a current Casebook example.

[C# control](https://github.com/wieslawsoltes/CustomControlDemo/blob/f04a649c23bcc0a8b4adff54a9d3f0b973c64b9f/CustomControlDemo/CustomCheckBox.axaml.cs) · [XAML template](https://github.com/wieslawsoltes/CustomControlDemo/blob/f04a649c23bcc0a8b4adff54a9d3f0b973c64b9f/CustomControlDemo/CustomCheckBox.axaml) · [Project file](https://github.com/wieslawsoltes/CustomControlDemo/blob/f04a649c23bcc0a8b4adff54a9d3f0b973c64b9f/CustomControlDemo/CustomControlDemo.csproj) · [License](https://github.com/wieslawsoltes/CustomControlDemo/blob/f04a649c23bcc0a8b4adff54a9d3f0b973c64b9f/LICENSE)

## AvalonStudio.Shell

**Historical NuGet package · application shell with docking**

Reusable shell components from AvalonStudio. The original repository and the reviewed fork point to the same commit. NuGet package 0.9.9 targets .NET Standard 2.0 and declares Avalonia and Dock 0.9.9. The reviewed source instead lists both at 0.10.0. The source repository uses LGPL 2.1; the package metadata does not establish that the package was built from the reviewed commit. Linked as a historical reference only, not adopted into the MIT samples or tested with Avalonia 12.

[NuGet package 0.9.9](https://www.nuget.org/packages/AvalonStudio.Shell/0.9.9) · [Project file](https://github.com/VitalElement/AvalonStudio.Shell/blob/67ab35a4a2db88ca8e2dc8da2f2c9d709e4bff1e/src/AvalonStudio.Shell/AvalonStudio.Shell.csproj) · [Version file](https://github.com/VitalElement/AvalonStudio.Shell/blob/67ab35a4a2db88ca8e2dc8da2f2c9d709e4bff1e/src/Versions.props) · [Source license](https://github.com/VitalElement/AvalonStudio.Shell/blob/67ab35a4a2db88ca8e2dc8da2f2c9d709e4bff1e/LICENSE)

## KnobControlDemo

**Archived example application · Rotary knob**

This example exposes a numeric value as a styled property on a custom control. Pointer events on the circular surface and the plus/minus areas change the value. The reviewed source uses .NET 5 and Avalonia 0.10.7. No repository license was found for this revision, so the entry links to the source only. Keyboard operation and Avalonia 12 compatibility were not tested.

[Control in C#](https://github.com/wieslawsoltes/KnobControlDemo/blob/d701a11077defb00a12eb56830066df025e3f379/KnobControlDemo/Knob.axaml.cs) · [Project file](https://github.com/wieslawsoltes/KnobControlDemo/blob/d701a11077defb00a12eb56830066df025e3f379/KnobControlDemo/KnobControlDemo.csproj)

## ResizingControlDemo

**Archived example application · Move and resize elements in an editor**

A `TemplatedControl` adds handles over the selected element. One `Thumb` handles moving, and four corner handles let the user resize the element. The reviewed revision uses .NET 8 and Avalonia 11.1.4. The repository has an MIT license; the Casebook does not include the application, its assets, or its dependencies. Running it with Avalonia 12 has not been verified.

[Handles and events](https://github.com/wieslawsoltes/ResizingControlDemo/blob/68d1a79c84e2c9150c74968c1c0f3e7a39070ef4/ResizingControlDemo/Controls/ResizingAdornerControl.axaml.cs) · [Project file](https://github.com/wieslawsoltes/ResizingControlDemo/blob/68d1a79c84e2c9150c74968c1c0f3e7a39070ef4/ResizingControlDemo/ResizingControlDemo.csproj) · [License](https://github.com/wieslawsoltes/ResizingControlDemo/blob/68d1a79c84e2c9150c74968c1c0f3e7a39070ef4/LICENSE)

## TilePanelDemo

**Archived example application · Custom tile layout**

A custom panel lays out tiles of different sizes in rows. Both `MeasureOverride` and `ArrangeOverride` call the same layout routine. This source illustrates how measuring and arranging fit together; it does not describe a current standard control. Reviewed source: .NET 5, Avalonia 0.10.4, MIT license. Linked for reference, not run as a current Casebook example.

[Panel in C#](https://github.com/wieslawsoltes/TilePanelDemo/blob/03deb74cf6b34c70bf409dceb4a9706fdf0db402/TilePanelDemo/TilePanel.cs) · [Project file](https://github.com/wieslawsoltes/TilePanelDemo/blob/03deb74cf6b34c70bf409dceb4a9706fdf0db402/TilePanelDemo/TilePanelDemo.csproj) · [License](https://github.com/wieslawsoltes/TilePanelDemo/blob/03deb74cf6b34c70bf409dceb4a9706fdf0db402/LICENSE)


## ProItemsRepeater

**Community NuGet package · Columns in a repeater layout**

The reviewed example defines columns in `RepeaterDataGrid.Columns` with `BindingPath`. The XAML combines fixed, automatic and proportional widths. Package 12.0.0 identifies the same Git commit, targets .NET 8 and .NET 10, and requires Avalonia 12.0.0 or later. The source includes an MIT license for the Avalonia code; the package metadata reviewed does not declare a license. Reference only: the package was not adopted or tested with the Casebook's Avalonia version.

[ProItemsRepeater 12.0.0 on NuGet](https://www.nuget.org/packages/ProItemsRepeater/12.0.0) · [Columns in the example XAML](https://github.com/wieslawsoltes/ProItemsRepeater/blob/d6ac501ce738863fd3affe5bb4478eae1f3eb648/samples/Avalonia.Controls.ItemsRepeater.Samples/RepeaterDataGridPage.axaml) · [Source license](https://github.com/wieslawsoltes/ProItemsRepeater/blob/d6ac501ce738863fd3affe5bb4478eae1f3eb648/LICENSE-AVALONIA)

## TreeDataGridEx

**Archived community NuGet package · Tree grid columns in XAML**

This experiment builds on `Avalonia.Controls.TreeDataGrid`. The example defines columns directly on the control or through a style using `TreeDataGridColumnsTemplate`. The MIT-licensed package 11.1.1 targets .NET 6 and declares Avalonia 11.2.5 and TreeDataGrid 11.1.1 as minimum versions. The example link points to the package commit, not the final archived repository revision. No evidence for Avalonia 12, Native AOT or trimming. No dependency was adopted.

[TreeDataGridEx 11.1.1 on NuGet](https://www.nuget.org/packages/TreeDataGridEx/11.1.1) · [XAML at the package commit](https://github.com/wieslawsoltes/TreeDataGridEx/blob/e38ca9e7b6e087c59bd91e1585d2a9a43dceaefa/TreeDataGridExDemo/Views/MainWindow.axaml)

## TemplatedDataGrid

**Archived community NuGet package · Grid template with a ListBox**

The control's Fluent style separates column headers from the rows. A `TemplatedListBox` presents the rows and a separate presenter handles the headers. The MIT-licensed package 11.2.0 declares Avalonia 11.2.0 and System.Reactive 5.0.0 as minimum versions. The source link uses the commit declared by the package. A template-design reference, not a replacement for the standard DataGrid. No runtime test was performed.

[TemplatedDataGrid 11.2.0 on NuGet](https://www.nuget.org/packages/TemplatedDataGrid/11.2.0) · [Fluent template at the package commit](https://github.com/wieslawsoltes/TemplatedDataGrid/blob/c4d2ff3c6c9a06b1841690bc397efbd6a5b73bcd/src/TemplatedDataGrid/Themes/Fluent.axaml)


## Development Plugin for Avalonia

**Community plugin for Codex · Not a NuGet package**

The plugin groups specialist skills for C#, XAML, binding, styling and UI migration. The manifest declares version 0.1.0; general guidance targets Avalonia 11.3.12. There is a separate Avalonia 12 migration guide, but its generated API reference is based on 12.0.0-rc1, not a current stable 12.x release. The repository is MIT-licensed. Linked as an external reference only; not installed or run in Codex.

[Plugin manifest](https://github.com/wieslawsoltes/development-plugin-for-avalonia/blob/95cccf7118f42d9e7fbd479ccedeb3b012f4d421/.codex-plugin/plugin.json) · [Migration guide](https://github.com/wieslawsoltes/development-plugin-for-avalonia/blob/95cccf7118f42d9e7fbd479ccedeb3b012f4d421/references/68-avalonia-12-migration-guide.md) · [Source license](https://github.com/wieslawsoltes/development-plugin-for-avalonia/blob/95cccf7118f42d9e7fbd479ccedeb3b012f4d421/LICENSE)


## FastTreeDataGrid

**Archived NuGet prerelease · Tree grid with canvas rendering**

The `FastTreeDataGrid.Control` package draws hierarchical data on a canvas. A separate engine prepares the data for display; widgets and the engine are separate packages. The reviewed 0.1.0-alpha.1 prerelease targets .NET 8, requires Avalonia 11.3.4 or later and declares MIT. The archived project points to ProDataGrid, but that does not make the controls interchangeable. No performance comparison, dependency adoption or test on Avalonia 12.

[Control on NuGet](https://www.nuget.org/packages/FastTreeDataGrid.Control/0.1.0-alpha.1) · [Engine on NuGet](https://www.nuget.org/packages/FastTreeDataGrid.Engine/0.1.0-alpha.1) · [Project file at package commit](https://github.com/wieslawsoltes/FastTreeDataGrid/blob/cc7d746f225c64033c3f8a9a48e3d4ee7aff055e/src/FastTreeDataGrid.Control/FastTreeDataGrid.Control.csproj) · [Deprecation note](https://github.com/wieslawsoltes/FastTreeDataGrid/blob/328636f8578e6c75b92b5334091aed103ae4afc4/README.md)

## DiagnosticsTools

**Historical NuGet prerelease · Avalonia DevTools in separate packages**

The former community project describes tools for visual-tree inspection, property inspection and layout diagnostics. The reviewed package, 11.3.7-beta.4, declares MIT, targets .NET 6, .NET 8 and .NET Standard 2.0, and requires Avalonia 11.3.7 or later. Package metadata points to `AvaloniaUI/DiagnosticsTools`, but the stated package commit was not publicly accessible there. The linked archived guide is a separate source revision. Not adopted or tested on Avalonia 12.

[NuGet prerelease](https://www.nuget.org/packages/DiagnosticsTools/11.3.7-beta.4) · [Archived guide](https://github.com/wieslawsoltes/DiagnosticsTools/blob/8b2431ed61bebcae179b1e9fac762ef1d41faad2/README.md)

## DraggableControls

**Archived sample app · Moving elements on a canvas**

`CanvasDragBehavior` handles pointer events and moves elements by setting `Canvas.Left` and `Canvas.Top`. XAML styles attach the behavior to matching controls. The demo also shows a data-bound version. The reviewed source uses .NET 5 and Avalonia 0.10.0 and is MIT-licensed. Linked as a historical reference only; keyboard operation and current Avalonia compatibility were not verified.

[Behavior in C#](https://github.com/wieslawsoltes/DraggableControls/blob/b97258d73c94f0ff4cb7ea18740c3476c204c693/DraggableDemo/Behaviors/CanvasDragBehavior.cs) · [Style in XAML](https://github.com/wieslawsoltes/DraggableControls/blob/b97258d73c94f0ff4cb7ea18740c3476c204c693/DraggableDemo/Styles/DraggableStyles.axaml) · [Project file](https://github.com/wieslawsoltes/DraggableControls/blob/b97258d73c94f0ff4cb7ea18740c3476c204c693/DraggableDemo/DraggableDemo.csproj) · [Source license](https://github.com/wieslawsoltes/DraggableControls/blob/b97258d73c94f0ff4cb7ea18740c3476c204c693/LICENSE.TXT)


## NodeEditorAvalonia

**NuGet package · Visual editor for nodes and connections**

For applications in which users edit a graph, such as a signal path or workflow diagram. The project separates its Avalonia controls from the `NodeEditorAvalonia.Model` package. In the base sample, the XAML view binds the editor's `DrawingSource` to `Editor.Drawing` in the view model. Version 12.2.0 of the model package declares no direct NuGet dependencies; the separate MVVM package declares dependencies including ReactiveUI and CommunityToolkit.Mvvm. That makes this a starting point for the UI, not a guarantee that it executes the workflows it displays. The reviewed 12.2.0 package targets .NET 8 and .NET 10, requires Avalonia and Avalonia.Skia 12.2.0 or later, and declares MIT. No installation or runtime testing; licenses of a future application's distributed dependencies were not assessed.

[NuGet 12.2.0](https://www.nuget.org/packages/NodeEditorAvalonia/12.2.0) · [Project file](https://github.com/wieslawsoltes/NodeEditor/blob/20a96c9a6a1cc43a16a9cde995a9624a4c52e725/src/NodeEditorAvalonia/NodeEditorAvalonia.csproj) · [Sample view](https://github.com/wieslawsoltes/NodeEditor/blob/20a96c9a6a1cc43a16a9cde995a9624a4c52e725/samples/NodeEditor.Base/Views/MainView.axaml) · [Sample view model](https://github.com/wieslawsoltes/NodeEditor/blob/20a96c9a6a1cc43a16a9cde995a9624a4c52e725/samples/NodeEditor.Base/ViewModels/MainViewViewModel.cs) · [Source license](https://github.com/wieslawsoltes/NodeEditor/blob/20a96c9a6a1cc43a16a9cde995a9624a4c52e725/LICENSE.TXT)

## ProText

This library provides Avalonia controls for displaying and editing text. Its sample view shows ProTextBlock for display, ProTextPresenter for styled inline content, and ProTextBox for input. NuGet 0.1.0 targets .NET 10, declares Avalonia and Avalonia.Skia 12.0.2 or later, and lists MIT. Those metadata do not establish runtime compatibility with the Casebook version.

[NuGet 0.1.0](https://www.nuget.org/packages/ProText/0.1.0) · [Sample view at the release commit](https://github.com/wieslawsoltes/ProText/blob/88ecca4dcd915645cc174ab3cccd91ea565c4a4c/samples/ProText.Sample/MainWindow.axaml)

## SkiaCharts.Avalonia

Historical chart control: the guide binds `SkiaChartView.Chart` to a chart object in the view model. The archived project has a 0.1.0-alpha.1 NuGet package for .NET 9 with Avalonia, Avalonia.Skia, and Avalonia.ReactiveUI 11.3.8 or later. The package lists MIT, but no separate source license was found in the inspected release tree. No source code was adopted.

At the later archived default HEAD, the zoom/pan example creates 501 data points with a fixed random seed and binds `Chart` and `ViewportInfo`. The shown AXAML does not wire the `OnZoom`/`OnPan` methods, so actual viewport status synchronization or interaction performance is not established.

[NuGet 0.1.0-alpha.1](https://www.nuget.org/packages/SkiaCharts.Avalonia/0.1.0-alpha.1) · [Binding example at the release commit](https://github.com/wieslawsoltes/SkiaCharts/blob/0afe8953c6086e8852c02b6ce9db987509cac074/README.md) · [Zoom/pan view](https://github.com/wieslawsoltes/SkiaCharts/blob/dd34f5e2fe70a9c03f4dfac84ceb55707fdf036a/samples/SkiaCharts.Gallery/Views/InteractiveDemos/ZoomPanView.axaml) · [Zoom/pan view model](https://github.com/wieslawsoltes/SkiaCharts/blob/dd34f5e2fe70a9c03f4dfac84ceb55707fdf036a/samples/SkiaCharts.Gallery/ViewModels/InteractiveDemos/ZoomPanViewModel.cs)

## SkiaMarkdown.Avalonia

Historical Markdown control. In the playground, AvaloniaEdit edits the raw text and `MarkdownView` shows the preview. The archived project has a 0.1.0-alpha.1 NuGet package for .NET 9 with Avalonia 11.3.8 or later. The source includes an MIT license, but the inspected NuGet manifest does not declare a license. Treat package and source licensing separately; neither was adopted.

The later archived default HEAD cancels parsing on detach, disposes the document, and checks current CancellationTokenSource identity before applying the UI result. Take care with untrusted Markdown: `OpenLink` raises the link event and then invokes the system shell handler. The inspected files show neither a scheme allowlist nor a Handled option on the event; this is not a recommendation to open unvalidated links or a security approval.

[NuGet 0.1.0-alpha.1](https://www.nuget.org/packages/SkiaMarkdown.Avalonia/0.1.0-alpha.1) · [Playground view at the release commit](https://github.com/wieslawsoltes/SkiaMarkdown/blob/0edd305a866bc9b72f27b6fef7743e2b59a465c3/samples/SkiaMarkdown.AvaloniaPlayground/MainWindow.axaml) · [Parse and link lifecycle](https://github.com/wieslawsoltes/SkiaMarkdown/blob/10d39e505a46fce796bb755eb9174a6422095ac4/src/Avalonia/Controls/MarkdownView.cs) · [Link event arguments](https://github.com/wieslawsoltes/SkiaMarkdown/blob/10d39e505a46fce796bb755eb9174a6422095ac4/src/Avalonia/Controls/MarkdownLinkEventArgs.cs)

## ReactiveNavigation

Historical navigation control. In the sample view, `NavigationControl` binds its DataContext to the parent view model's `Control` property. NuGet lists 11.0.0 without a prerelease suffix, although GitHub Releases only lists the earlier 11-series preview. The .NET 6, .NET 8 and .NET Standard 2.0 package requires Avalonia 11.0.0 and declares MIT. The repository is archived; Avalonia 12 compatibility has not been established.

[NuGet 11.0.0](https://www.nuget.org/packages/ReactiveNavigation/11.0.0) · [Sample view at the package commit](https://github.com/wieslawsoltes/ReactiveNavigation/blob/3d697938b225972f86701d3597714f6bea2a647f/ReactiveNavigation.Sample/Views/MainWindow.axaml)

## NXUI

**NuGet package · Build Avalonia interfaces in C#**

The Counter sample builds a StackPanel directly in C#; a click increments the value bound to the display. NXUI 12.0.0 supplies the builders, while NXUI.Desktop 12.0.0 adds desktop startup. Both target .NET 8 and declare MIT. Their metadata list Avalonia or Avalonia.Desktop 12.0.0 or later, respectively. Not run against Avalonia 12.2.1.

[NXUI 12.0.0](https://www.nuget.org/packages/NXUI/12.0.0) · [NXUI.Desktop 12.0.0](https://www.nuget.org/packages/NXUI.Desktop/12.0.0) · [Counter sample at the package commit](https://github.com/wieslawsoltes/NXUI/blob/65607360bb27d36e85b9cd701060ff764808e792/samples/7GUIs/Counter/Program.cs)

## Effector

**NuGet package · Custom Skia effects that modify build and publish outputs**

Apps still set effects through `Visual.Effect`. According to its release documentation, the package modifies local copies of Avalonia.Base and Avalonia.Skia during build and publish. It is not just a styles or control package. NuGet 0.9.3 declares MIT, targets .NET 8, and depends on a SkiaSharp prerelease. The project identifies Avalonia 12.0.0 as its supported version. The minimum package version does not prove that the build steps work with Avalonia 12.2.1. Listed as a reference only; not built with Effector or adopted.

[NuGet 0.9.3](https://www.nuget.org/packages/Effector/0.9.3) · [Build behavior at the release commit](https://github.com/wieslawsoltes/Effector/blob/97a4338c00b2835daa1b5ca808c09d2eb2780815/README.md)

## RivePlayer

**Historical NuGet package · Display Rive animations**

The repository is RivePlayer; the package ID is `Rive`. The guide shows the StyleInclude for the player. The MIT package 11.0.0-preview8 targets .NET 6, .NET 7, and .NET Standard 2.0. It uses Avalonia and Avalonia.Skia 11.0.0-preview8 plus a separate Rive.RiveSharp alpha package. This does not establish support for modern Avalonia versions or the contents of native dependencies.

[NuGet 11.0.0-preview8](https://www.nuget.org/packages/Rive/11.0.0-preview8) · [Guide at the release tag commit](https://github.com/wieslawsoltes/RivePlayer/blob/1e6531c87ea10c7a38ea3ad1fa668939c8557f70/README.md)

## TimelineControl

**Archived source project · Timeline with layers and keyframes**

The demo binds layer and keyframe properties to view models in XAML, making it a reference for structuring a timeline UI. The inspected library targets .NET 10 and Avalonia 11.1.3 and has an MIT source license. No public NuGet entry was found under the package ID TimelineControl. Source reference only; no Avalonia 12 compatibility claim or example adoption.

[Demo view at the archived commit](https://github.com/wieslawsoltes/TimelineControl/blob/c83512373d0d922693559bc16b5265f8ea3718a7/src/TimelineControl.Demo/MainWindow.axaml) · [Library project](https://github.com/wieslawsoltes/TimelineControl/blob/c83512373d0d922693559bc16b5265f8ea3718a7/src/TimelineControl/TimelineControl.csproj)

## Minecraftonia

An archived C# voxel sandbox and a historical example of separating a custom rendering control from game and voxel logic. Both published packages, `Minecraftonia.Rendering.Avalonia` and `Minecraftonia.VoxelEngine`, are available as version 0.1.0 for .NET 9 with MIT package licensing. Only the rendering package depends on Avalonia, Avalonia.Desktop and Avalonia.Skia starting at 11.3.4. The README at the later archived revision also lists `Minecraftonia.Hosting.Avalonia`. The adapter exists in the source, but the public NuGet package index did not return an entry for that exact ID. Nothing was installed or tested for compatibility with the Casebook version.

[Archived project](https://github.com/wieslawsoltes/Minecraftonia) · [Rendering NuGet 0.1.0](https://www.nuget.org/packages/Minecraftonia.Rendering.Avalonia/0.1.0) · [VoxelEngine NuGet 0.1.0](https://www.nuget.org/packages/Minecraftonia.VoxelEngine/0.1.0) · [Rendering control at the package commit](https://github.com/wieslawsoltes/Minecraftonia/blob/c472ef9a02c29383a9c09806b8503b0935cc190b/src/Minecraftonia.Rendering.Avalonia/Controls/VoxelRenderControl.cs) · [Source license](https://github.com/wieslawsoltes/Minecraftonia/blob/c472ef9a02c29383a9c09806b8503b0935cc190b/LICENSE)

## Lottie

**NuGet package · vector animation in Avalonia**

Plays Lottie animations in an Avalonia control. `AnimationControl`, `CompositionAnimatedControl`, and `ShaderAnimatedControl` are separate building blocks for custom animations, not three names for the same player. All four 12.0.0 manifests list .NET 8, 9, and 10 and Avalonia 12.0.0. The player and both Skia-based building blocks still list a SkiaSharp prerelease (3.119.3-preview.1.1) even though their own packages are stable. The packages declare MIT; the full dependency graph, animation asset rights, and runtime compatibility have not been verified for use in the Casebook.

[Lottie](https://www.nuget.org/packages/Lottie/12.0.0) · [AnimationControl](https://www.nuget.org/packages/AnimationControl/12.0.0) · [CompositionAnimatedControl](https://www.nuget.org/packages/CompositionAnimatedControl/12.0.0) · [ShaderAnimatedControl](https://www.nuget.org/packages/ShaderAnimatedControl/12.0.0) · [Pinned source and examples](https://github.com/wieslawsoltes/Lottie/blob/94523554a96cbbc0a4282ef4564b32fe84c667e5/README.md)

## Spline

**NuGet geometry package · separate Avalonia demo**

Computes cubic B-splines and Bézier paths, among other curve operations. The MIT-licensed 0.2.0 package targets .NET 9 and declares no NuGet dependencies; it is not an Avalonia control library. The separate `DemoSpline` desktop app adds Avalonia and SkiaSharp and demonstrates interactive curve editing.

[Spline 0.2.0](https://www.nuget.org/packages/Spline/0.2.0) · [Pinned source](https://github.com/wieslawsoltes/Spline/blob/57f600435f83e7784aa619ff8f578808f45c3f69/README.md) · [Avalonia demo](https://github.com/wieslawsoltes/Spline/blob/57f600435f83e7784aa619ff8f578808f45c3f69/samples/DemoSpline/DemoSpline.csproj)

## ProCad

**CAD application · Avalonia controls published separately**

This C# project separates a DWG/DXF application from reusable viewer and editor controls. `ProCadSharp.Controls.Avalonia` 0.1.1 declares MIT, targets .NET 10, and lists Avalonia and Avalonia.Skia 12.0.5. Those are the published package's requirements, not proof it runs with the Casebook version. When building the desktop app from source, check its project references: the pinned desktop host expects `ProDiagnostics` in a neighboring checkout.

[Controls 0.1.1](https://www.nuget.org/packages/ProCadSharp.Controls.Avalonia/0.1.1) · [Application and architecture](https://github.com/wieslawsoltes/ProCad/blob/f8a862b3e7634e27664fee02ff5d68774b102985/README.md) · [Desktop project](https://github.com/wieslawsoltes/ProCad/blob/f8a862b3e7634e27664fee02ff5d68774b102985/ProCad.Desktop/ProCad.Desktop.csproj)

## SpiroNet

**Archived source project · separate GPL package**

A C# port of libspiro for converting Spiro control points into Bézier curves. The archived source includes an Avalonia editor sample. NuGet package 0.10.7 declares GPL-3.0-or-later and points to a different source commit from the archived branch snapshot. Linked only as historical reading; neither code nor the dependency is included.

[SpiroNet 0.10.7](https://www.nuget.org/packages/SpiroNet/0.10.7) · [Pinned archived source](https://github.com/wieslawsoltes/SpiroNet/blob/70ebd544a1d93d210cad1da2d8c942adb45cf1ea/README.md)

## StockPlot

**Historical Avalonia fork · no package under the checked ID**

A financial-chart example using ScottPlot 4.1.63 and Avalonia 11.0.0-preview6 on .NET 7. NuGet did not return a package under `StockPlot.Charts`; other IDs were not ruled out. No license was established in the inspected fork. Linked for reading only, not for reuse.

[Pinned chart project](https://github.com/wieslawsoltes/StockPlot/blob/39fcde4ebbd6eaf646b03a0914902388f98f621c/StockPlot.Charts/StockPlot.Charts.csproj)

## CodexGui

**Community desktop app · separate transport package**

An independent Avalonia interface for the Codex app-server protocol. At the pinned package commit, `CodexGui.App` 0.1.0 is a .NET 10 tool; `CodexGui.AppServer` 0.1.0 is the separate protocol and transport library. Both packages declare MIT and reference the same source commit. The project documents a local `codex app-server` as the default and also supports configuring a remote connection. The UI is not a model or a guarantee that data stays local. The Casebook did not launch the client or verify login, connections, or permissions.

[Desktop tool 0.1.0](https://www.nuget.org/packages/CodexGui.App/0.1.0) · [Transport library 0.1.0](https://www.nuget.org/packages/CodexGui.AppServer/0.1.0) · [Architecture at the package commit](https://github.com/wieslawsoltes/CodexGui/blob/9ee551775a8e72c9543e2bad49fc64c88e34fadb/README.md)

## TextEdit

**Archived source project · code editor control**

The Avalonia sandbox hosts a `CodeEditorControl`. The source separates the editor surface, text buffer, and rendering. The controls project uses .NET 8 and Avalonia 11.3.8. The public NuGet index did not return a package for the checked ID `TextEdit.Controls`. Historical source reference only; performance claims about very large documents were not measured.

[Sandbox XAML](https://github.com/wieslawsoltes/TextEdit/blob/50cbc71da626b29080f73b9472e9d6ebb9783062/samples/TextEdit.Sandbox/MainWindow.axaml) · [CodeEditorControl](https://github.com/wieslawsoltes/TextEdit/blob/50cbc71da626b29080f73b9472e9d6ebb9783062/src/TextEdit.Controls/CodeEditorControl.cs)

## Spreadsheet

**Archived NuGet package · experimental row and column grid**

The project demonstrates a virtualized grid built on ItemsRepeater and ListBox. `Spreadsheet` 11.0.0 declares MIT and lists Avalonia and Avalonia.Controls.ItemsRepeater 11.0.0 or later for .NET 6, .NET 7, and .NET Standard 2.0. It is not a full spreadsheet application or the official DataGrid. The linked example is pinned to the package commit; it was not run with Avalonia 12.

[Spreadsheet 11.0.0](https://www.nuget.org/packages/Spreadsheet/11.0.0) · [Example view at the package commit](https://github.com/wieslawsoltes/Spreadsheet/blob/998dfa760a12bbb9c35a433d95d0abb1cfdbf5b4/samples/SpreadsheetSample.Base/MainWindow.axaml)

## VisualEditor

**Archived XAML editor · source reference**

The .NET 8 and Avalonia 11.3.8 desktop project separates its design surface, document model, and preview into different projects. It is not **XamlVisualEditor**, which has its own catalog entry. The public package index did not return a package under `VisualEditor.Desktop`. The pinned repository contains an MIT license; submodules and the executable preview were not verified.

[Project structure](https://github.com/wieslawsoltes/VisualEditor/blob/0d9244bed883e998ce092941a5f99a9a7c52f393/README.md) · [Desktop project](https://github.com/wieslawsoltes/VisualEditor/blob/0d9244bed883e998ce092941a5f99a9a7c52f393/src/VisualEditor.Desktop/VisualEditor.Desktop.csproj)

## XamlToCSharp

**Archived compiler prototype · not XamlToCSharpGenerator**

The experiment explores generating C# instead of IL with XamlX for Avalonia. Its .NET 8 integration links compiler extensions from a bundled Avalonia checkout. This does not establish a standalone generator that runs on current Avalonia releases. No public NuGet was found under `XamlToCSharp.Avalonia`; the link is for reading the compiler design.

[Compiler design](https://github.com/wieslawsoltes/XamlToCSharp/blob/f078ed1bf08222a1bb2328f8c78f8ce1f1d0cb6b/README.md) · [Avalonia integration](https://github.com/wieslawsoltes/XamlToCSharp/blob/f078ed1bf08222a1bb2328f8c78f8ce1f1d0cb6b/src/XamlToCSharp.Avalonia/XamlToCSharp.Avalonia.csproj)

## XamlX

**Compiler source project · not a control or installation guide**

Avalonia uses XamlX as its XAML compiler. During a build, XAML documents are translated into instructions for creating and populating objects. XamlX is not tied to Avalonia: a host supplies language type mappings and compiler transformations as needed. The reviewed upstream source targets .NET 10, .NET 8 and .NET Standard 2.0; the separate Cecil backend references Mono.Cecil 0.11.5. MIT root license. No package was added and no compiler was run; integration with a specific Avalonia version requires separate verification.

[Compiler documentation](https://github.com/kekekeks/XamlX/blob/f28a1415b91e1161e78f3caeee4705ba38e4f730/README.md) · [Compiler project](https://github.com/kekekeks/XamlX/blob/f28a1415b91e1161e78f3caeee4705ba38e4f730/src/XamlX/XamlX.csproj) · [Cecil backend](https://github.com/kekekeks/XamlX/blob/f28a1415b91e1161e78f3caeee4705ba38e4f730/src/XamlX.IL.Cecil/XamlX.IL.Cecil.csproj)

## ProGPU

**NuGet preview · WebGPU rendering and desktop windowing**

`ProGPU.Avalonia.Rendering` provides the rendering platform. `ProGPU.Avalonia.SilkNet` handles desktop windows, input and presentation via Silk.NET. They are separate packages, not controls. Each package ID has one release line for Avalonia 11.3.20 and another for 12.1.1. The checked `11.3.20-preview.70` and `12.1.1-preview.70` builds target .NET 10 and declare MIT. Do not mix the release lines. The Casebook did not test GPUs, drivers or native package contents.

[Rendering for Avalonia 11](https://www.nuget.org/packages/ProGPU.Avalonia.Rendering/11.3.20-preview.70) · [Silk.NET for Avalonia 11](https://www.nuget.org/packages/ProGPU.Avalonia.SilkNet/11.3.20-preview.70) · [Rendering for Avalonia 12](https://www.nuget.org/packages/ProGPU.Avalonia.Rendering/12.1.1-preview.70) · [Silk.NET for Avalonia 12](https://www.nuget.org/packages/ProGPU.Avalonia.SilkNet/12.1.1-preview.70)


The separately checked current repository snapshot includes a .NET 10 smoke application using Avalonia 12.1.1 and the default integration package version `12.1.1-preview.68`; it is not source evidence for preview.70. [Smoke project](https://github.com/wieslawsoltes/ProGPU/blob/5054b4a4d57635571db0678a5d555e1cf9da7303/integration/ProGpuAvaloniaPackageSmoke/ProGpuAvaloniaPackageSmoke.csproj) · [Root MIT license](https://github.com/wieslawsoltes/ProGPU/blob/5054b4a4d57635571db0678a5d555e1cf9da7303/LICENSE)

## VelloSharp

**Archived project · historical NuGet alpha**

The integration package connects the VelloSharp renderer to Avalonia and has separate dependencies for shared Avalonia components and the Winit host. `VelloSharp.Avalonia.Vello` and `VelloSharp.Avalonia.Core` are published as `0.5.0-alpha.3` for .NET 8 and list Avalonia 11.3.6. The Core manifest declares MIT; the Vello adapter manifest has no license field. The repository license alone does not clear the package and its native distribution components for adoption. Historical reference, not tested with Avalonia 12.

[Vello adapter](https://www.nuget.org/packages/VelloSharp.Avalonia.Vello/0.5.0-alpha.3) · [Core package](https://www.nuget.org/packages/VelloSharp.Avalonia.Core/0.5.0-alpha.3) · [Archived repository](https://github.com/wieslawsoltes/VelloSharp) · [Adapter source](https://github.com/wieslawsoltes/VelloSharp/blob/c2df9faf8592b4032a0314bf362e58a0f9489c3c/bindings/VelloSharp.Avalonia.Vello/VelloSharp.Avalonia.Vello.csproj) · [Core source](https://github.com/wieslawsoltes/VelloSharp/blob/c2df9faf8592b4032a0314bf362e58a0f9489c3c/bindings/VelloSharp.Avalonia.Core/VelloSharp.Avalonia.Core.csproj)

## XamlG

**NuGet package · XAML compiler and Avalonia integration**

`XamlG.Avalonia` bundles the XAML-to-C# source generator and the Avalonia runtime integration. It is not a control. The checked release, `0.1.0`, targets .NET 10. The separate `XamlG.AvaloniaRuntime` package uses private APIs and requires exactly Avalonia **12.1.3**. That does not establish compatibility with the Casebook's Avalonia 12.2.1 reference version. Both package manifests declare MIT; the distributed contents and transitive dependencies were not cleared for adoption. Reference only: the Casebook did not install or run either package.

[XamlG.Avalonia 0.1.0](https://www.nuget.org/packages/XamlG.Avalonia/0.1.0) · [Runtime package 0.1.0](https://www.nuget.org/packages/XamlG.AvaloniaRuntime/0.1.0) · [Exact Avalonia dependency in source](https://github.com/wieslawsoltes/XamlG/blob/4fd0d7f6275e4add8bfe7b62c9adb648a04ffb32/src/XamlG.AvaloniaRuntime/XamlG.AvaloniaRuntime.csproj)

## ProTranslate

**NuGet package · Avalonia localization**

`ProTranslate.Avalonia` connects XAML views to ProTranslate's localization features. The adapter supports changing language and text direction at runtime. The checked `0.1.0` package targets .NET 10, declares MIT, and lists Avalonia 12.0.2 as a dependency. This does not establish compatibility with Avalonia 12.2.1. The Casebook links to the adapter but does not install it.

[NuGet package 0.1.0](https://www.nuget.org/packages/ProTranslate.Avalonia/0.1.0) · [Avalonia adapter at the package commit](https://github.com/wieslawsoltes/ProTranslate/blob/67459802956df98f2ef8d921de1ec2aaf3cfd387/src/ProTranslate.Avalonia/ProTranslate.Avalonia.csproj)

## Chrome.DevTools.Avalonia

**NuGet packages · Development diagnostics**

CDP provides diagnostics integration for Avalonia. The Avalonia 12 package, `Chrome.DevTools.Avalonia` version `0.1.0`, targets .NET 10 and lists Avalonia 12.0.5 in its manifest. The separate Avalonia 11 preview, `Chrome.DevTools.Avalonia.v11` version `0.1.0-preview.34`, also targets .NET 10 and requires Avalonia 11.0.13 or later, but below 12.0.0. Both manifests declare MIT. Catalog reference only: no installation, runtime testing, or recommendation to enable it in shipped applications.

[Avalonia 12 package](https://www.nuget.org/packages/Chrome.DevTools.Avalonia/0.1.0) · [Avalonia 11 preview](https://www.nuget.org/packages/Chrome.DevTools.Avalonia.v11/0.1.0-preview.34) · [Repository](https://github.com/wieslawsoltes/CDP) · [Avalonia 12 source](https://github.com/wieslawsoltes/CDP/blob/8c2f5837787a366e41fe0ebfce8bd794c0deb779/src/Avalonia.Diagnostics.Cdp/Avalonia.Diagnostics.Cdp.csproj) · [Avalonia 11 source](https://github.com/wieslawsoltes/CDP/blob/72a7515e468304391b578946b98cc2b98d175903/src/Avalonia.Diagnostics.Cdp.v11/Avalonia.Diagnostics.Cdp.v11.csproj)

## CatML

**Historical NuGet package · Alternative XAML building blocks**

CatML is an archived experiment with alternative XAML building blocks for Avalonia. The only version found in the package index is `11.0.0-preview8`. Its manifest declares MIT and lists the matching Avalonia 11 preview as a dependency. Historical reference, not an example for current projects and not tested with Avalonia 12.

[NuGet preview](https://www.nuget.org/packages/CatML/11.0.0-preview8) · [Archived repository](https://github.com/wieslawsoltes/CatML)

## MediaPlayer.Controls

**NuGet package 12.2.0 · .NET 10 · Avalonia 12 · MIT per package manifest**

This control embeds audio and video playback in an Avalonia interface. The package manifest lists Avalonia 12.2.0 and LibVLCSharp 3.9.6; native playback depends on the selected backend and platform. This is separate from [MediaPlayer.Avalonia](#mediaplayer-avalonia). Playback and native dependencies were not tested.

[NuGet package](https://www.nuget.org/packages/MediaPlayer.Controls/12.2.0) · [Reviewed project file](https://github.com/wieslawsoltes/MediaPlayer/blob/ada66ae8b6fa416f02a036526f384c052493f604/src/MediaPlayer.Controls/MediaPlayer.Controls.csproj)

## ChatGPT.UI

**Historical NuGet package 1.0.0-preview.21 · .NET 7 · Avalonia 11 · MIT per package manifest**

A community-developed Avalonia interface for an OpenAI client, not an official OpenAI package. The published preview uses .NET 7 and Avalonia 11.0.0. The later project snapshot already targets .NET 9 and does not establish what shipped in the preview. The current API integration was not tested.

[NuGet package](https://www.nuget.org/packages/ChatGPT.UI/1.0.0-preview.21) · [Later project file](https://github.com/wieslawsoltes/ChatGPT/blob/2fbff988695f514378b269dff082e895eead0a03/src/ChatGPT.UI/ChatGPT.UI.csproj)

## VirtualPanel

**Historical NuGet package 11.2.0 · virtualizing scroll panel · MIT per package manifest**

A panel for scrollable lists that renders items in the visible area. The 11.2.0 package manifest requires Avalonia 11.2.0 or later and points to a commit in DataBox. The separately archived `VirtualPanel` repository shows the older Avalonia 0.10.11 line; it is not the source revision of this package. Catalog reference only. Runtime behavior, scrolling and Avalonia 12 were not tested.

[NuGet package](https://www.nuget.org/packages/VirtualPanel/11.2.0) · [Project file at package commit](https://github.com/wieslawsoltes/DataBox/blob/f0ae8fda7aecea3ba4c71814ee33feb2ac9d9575/src/VirtualPanel/VirtualPanel.csproj) · [Older archived project](https://github.com/wieslawsoltes/VirtualPanel/blob/e4c65d3ec7d94ffa7a37f5779cccb4b01d2ab245/src/VirtualPanel/VirtualPanel.csproj)

## DiskAnalyzer

**Archived desktop application · .NET 10 · Avalonia 11.2.0**

A disk-usage explorer. Its main view combines a radial chart with breadcrumbs for navigating folders. The view and scanning service are separate source files, which makes the project useful for studying how scan results reach an Avalonia UI. The repository has an MIT license. This is a historical reference; the application and its dependencies were not tested or adopted.

[Repository](https://github.com/wieslawsoltes/DiskAnalyzer) · [Main view](https://github.com/wieslawsoltes/DiskAnalyzer/blob/d97ec091d01117b6a66d0ed864409fdc68c12760/src/DiskAnalyzer/Views/MainView.axaml) · [Scanning service](https://github.com/wieslawsoltes/DiskAnalyzer/blob/d97ec091d01117b6a66d0ed864409fdc68c12760/src/DiskAnalyzer/Services/DiskScanService.cs) · [Project file](https://github.com/wieslawsoltes/DiskAnalyzer/blob/d97ec091d01117b6a66d0ed864409fdc68c12760/src/DiskAnalyzer/DiskAnalyzer.csproj)

## Differ

**Archived desktop application · .NET 10 · Avalonia 11.3.11**

A Git desktop client with separate diff and merge views. The diff view uses AvaloniaEdit and exposes comparison and display modes; the app references Dock.Avalonia 11.3.9. The source is useful for studying an editor inside a dockable workspace. The repository has an MIT license. This is a historical reference, not a verified build or a dependency shipped with the Casebook.

[Repository](https://github.com/wieslawsoltes/Differ) · [Diff view](https://github.com/wieslawsoltes/Differ/blob/befa860e7c1077eb6d7dad15532ee09859532f95/src/Differ.App/Views/Documents/DiffDocumentView.axaml) · [Project file](https://github.com/wieslawsoltes/Differ/blob/befa860e7c1077eb6d7dad15532ee09859532f95/src/Differ.App/Differ.App.csproj)

## Animator

**Archived desktop application · .NET 6 · Avalonia 11 preview**

Animator is an early animation editor. Its XAML view uses a tree to display styles, animations and keyframes from the view models. The source targets Avalonia 11.0.0-preview3, so use it to study the separation of the editor tree and its data, not as a current Avalonia example. MIT source license; the application and its dependencies were not tested or adopted.

[Main view](https://github.com/wieslawsoltes/Animator/blob/5fa77a99393268bee3c1766db3698ce666e50b83/Animator/Views/MainView.axaml) · [Animation view model](https://github.com/wieslawsoltes/Animator/blob/5fa77a99393268bee3c1766db3698ce666e50b83/Animator/ViewModels/Animation/AnimationViewModel.cs) · [Project file](https://github.com/wieslawsoltes/Animator/blob/5fa77a99393268bee3c1766db3698ce666e50b83/Animator/Animator.csproj) · [License](https://github.com/wieslawsoltes/Animator/blob/5fa77a99393268bee3c1766db3698ce666e50b83/LICENSE)

## Draw2D

**Archived desktop application · .NET 7 · Avalonia 11.0.6**

Draw2D is a 2D editor. Its main window hosts the editor view, while a separate canvas model holds the shapes. The shared build settings select Avalonia 11.0.6 and SkiaSharp 2.88.6. Historical source reference under MIT; no build, runtime or dependency adoption was verified.

[Main window](https://github.com/wieslawsoltes/Draw2D/blob/e8b1c7e0b806a69e8e37b8b08247d92a706bd3b7/src/Draw2D/Views/MainWindow.axaml) · [Canvas model](https://github.com/wieslawsoltes/Draw2D/blob/e8b1c7e0b806a69e8e37b8b08247d92a706bd3b7/src/Draw2D/ViewModels/Containers/CanvasContainer.cs) · [Build versions](https://github.com/wieslawsoltes/Draw2D/blob/e8b1c7e0b806a69e8e37b8b08247d92a706bd3b7/Directory.Build.props) · [License](https://github.com/wieslawsoltes/Draw2D/blob/e8b1c7e0b806a69e8e37b8b08247d92a706bd3b7/LICENSE.txt)

## ProDesigner

**Alpha software · .NET 10 · Avalonia 12.1.3**

A visual authoring tool for Avalonia. The alpha distinguishes a browser preview restricted to a set of built-in controls from desktop project evaluation and C# refactoring. The published GitHub release includes desktop and web archives as well as separate library packages. An attached package is not evidence that it is available on NuGet.org. MIT source license; no build or runtime behavior was checked.

[GitHub release](https://github.com/wieslawsoltes/ProDesigner/releases/tag/v0.4.0-alpha.1) · [Build versions](https://github.com/wieslawsoltes/ProDesigner/blob/44e6fdbd361f67249754c0ea85d5648ebedf093a/Directory.Build.props) · [Capability limits](https://github.com/wieslawsoltes/ProDesigner/blob/44e6fdbd361f67249754c0ea85d5648ebedf093a/docs/capabilities.md)

## TimelineAnimations Studio

**Archived desktop application · .NET 9 · Avalonia 11.3.12**

A timeline-based animation editor. Its main window shows how commands for focusing the stage, timeline and inspector are bound to a view model, alongside a dockable workspace. This is a historical source reference under MIT, not a current Avalonia example or a tested application.

[Main window](https://github.com/wieslawsoltes/TimelineAnimations/blob/f32d6f6bcfb88e162e2a78f0c8b62699ad2b96bb/src/TimelineAnimations.App/Views/MainWindow.axaml) · [Project file](https://github.com/wieslawsoltes/TimelineAnimations/blob/f32d6f6bcfb88e162e2a78f0c8b62699ad2b96bb/src/TimelineAnimations.App/TimelineAnimations.App.csproj) · [License](https://github.com/wieslawsoltes/TimelineAnimations/blob/f32d6f6bcfb88e162e2a78f0c8b62699ad2b96bb/LICENSE)

## XamlPlayground

**NuGet packages 0.1.0 · .NET 10 · Avalonia 12**

An interactive XAML editor with a preview. Its documented design mode edits the layout; run mode lets you interact with the controls normally. NuGet lists Avalonia 12.0.4 or newer for the editor library and lists the AvaloniaEdit minimap as a separate package. The browser project is a separate entry point. These are catalog references, not a compatibility test against the Casebook's Avalonia version.

[Editor library on NuGet](https://www.nuget.org/packages/XamlPlayground/0.1.0) · [Minimap on NuGet](https://www.nuget.org/packages/XamlPlayground.AvaloniaEdit.Minimap/0.1.0) · [Source package versions](https://github.com/wieslawsoltes/XamlPlayground/blob/c3e9739a226e7ec5dfc2e34a6df55822f4a186dc/Directory.Packages.props) · [Browser project](https://github.com/wieslawsoltes/XamlPlayground/blob/c3e9739a226e7ec5dfc2e34a6df55822f4a186dc/src/XamlPlayground.Browser/XamlPlayground.Browser.csproj)

## Consolonia

**NuGet metapackage 12.1.4.21 · .NET 8 · terminal text UI**

Consolonia uses Avalonia layout, XAML and data binding for terminal text interfaces rather than native desktop windows. The Gallery entry point uses `StartWithConsoleLifetime`; the metapackage bundles several Consolonia components. Terminals do not provide every desktop rendering or input capability. The community fork is not a second package publisher. MIT source license; catalog reference only, not installed or run in the Casebook.

[NuGet metapackage](https://www.nuget.org/packages/Consolonia/12.1.4.21) · [Gallery C# entry point](https://github.com/Consolonia/Consolonia/blob/b47a39d1a857e72b121c5a0e4b294ece6963d094/src/Consolonia.Gallery/Program.cs) · [Package definition](https://github.com/Consolonia/Consolonia/blob/b47a39d1a857e72b121c5a0e4b294ece6963d094/src/Consolonia/Consolonia.csproj) · [Terminal limitations](https://github.com/Consolonia/Consolonia/wiki/Errors) · [MIT source license](https://github.com/Consolonia/Consolonia/blob/b47a39d1a857e72b121c5a0e4b294ece6963d094/LICENSE)

## DesktopNotifications.Avalonia

**Historical NuGet package 1.3.1 · June 2023 · native desktop notifications**

The library sends system notifications outside the application's own window. The published package declares MIT and lists Avalonia 0.10.11 or later alongside separate Windows and FreeDesktop adapters. The later profile fork reviewed here references Avalonia 11.0.1 instead. The package manifest has no source commit; the fork does not establish what was used to build package 1.3.1. The original is archived. Historical catalog reference only: not installed or run, and compatibility with Avalonia 11 or 12 has not been verified.

[NuGet package and dependencies](https://www.nuget.org/packages/DesktopNotifications.Avalonia/1.3.1#dependencies-body-tab) · [Archived original](https://github.com/pr8x/DesktopNotifications) · [Project file from the later fork](https://github.com/wieslawsoltes/DesktopNotifications/blob/87210913337abfa25b790e75a9f2560e7c438a42/DesktopNotifications.Avalonia/DesktopNotifications.Avalonia.csproj)

## TreeDataGrid.Controls.Avalonia

**NuGet 12.2.0, 23 November 2026 · .NET 8 · Avalonia 12.2.0**

This separate community package family displays hierarchical data with columns or flat tables. `TreeDataGrid.Core` separates data sources, columns, sorting and selection from the Avalonia UI. The UI package `TreeDataGrid.Controls.Avalonia` uses the `TreeDataGrid.Avalonia` assembly; the older compatibility package `TreeDataGrid` uses the `Avalonia.Controls.TreeDataGrid` assembly. Both expose the same UI types and the project documentation advises against referencing them together. When moving from the compatibility package, the theme URI becomes `avares://TreeDataGrid.Avalonia/Themes/Fluent.axaml` instead of `avares://Avalonia.Controls.TreeDataGrid/Themes/Fluent.axaml`; the C# namespaces and XAML control names remain the same according to the project documentation. Do not confuse these packages with `Avalonia.Controls.TreeDataGrid`, published by AvaloniaUI.

All three NuGet manifests for 12.2.0 identify the same source commit. Both UI packages declare Avalonia 12.2.0, System.Reactive 5.0.0 and TreeDataGrid.Core 12.2.0; the core package lists no package dependencies. The project's and original upstream's source licenses are MIT; the manifests have no `license` element. No complete delivery-dependency license review, package adoption or independent runtime test.

[UI package 12.2.0](https://www.nuget.org/packages/TreeDataGrid.Controls.Avalonia/12.2.0) · [Core package 12.2.0](https://www.nuget.org/packages/TreeDataGrid.Core/12.2.0) · [Compatibility package 12.2.0](https://www.nuget.org/packages/TreeDataGrid/12.2.0) · [Package and assembly identities](https://github.com/wieslawsoltes/TreeDataGrid/blob/7bc51164fb13f496b6f17f44d4400773960c4932/docs/avalonia-package.md) · [MIT source license](https://github.com/wieslawsoltes/TreeDataGrid/blob/7bc51164fb13f496b6f17f44d4400773960c4932/licence.md) · [MIT upstream license](https://github.com/wieslawsoltes/TreeDataGrid/blob/7bc51164fb13f496b6f17f44d4400773960c4932/LICENSE-AVALONIA)


## ACDParser

**Archived source project · .NET 7 · Avalonia 11.0.0-preview5**

An older C# application for displaying ACD animation data. Its MainView uses typed `TreeDataTemplate` definitions for animations, frames and states. A custom `TemplatedControl` named `Player` accepts animation data through a styled property; the control template references bitmap rendering via `PART_BitmapControl`. A historical reference for hierarchical data and control templates. Note that the Player source accesses index 0 after checking `Count >= 0`; an empty frame list is not guarded. The later ACSParser repository also contains a .NET 8 ACDParser application. The source is MIT-licensed; rights to animation data and delivered dependencies were not assessed. No current release, package or Avalonia 12 compatibility was established.

[Project file](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/ACDParser/ACDParser.csproj) · [MainView](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/ACDParser/Views/MainView.axaml) · [Player template](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/ACDParser/Controls/Player.axaml) · [Player C#](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/ACDParser/Controls/Player.axaml.cs) · [MIT license](https://github.com/wieslawsoltes/ACDParser/blob/2a252a5ea81261cf822baf1b6737fb461b385a86/LICENSE.txt)

## ACSParser / AcsEditor

**Archived source project · .NET 8 · Avalonia 11.0.11**

The repository separates a UI-independent parser library, a console application and the ACDParser and AcsEditor Avalonia applications. The editor binds its navigation tree to typed animations and frames and loads the AnimationPlayer template as a style. The parser library project defines package `ACSParser` with version prefix 1.0.0 and suffix beta.0; an actual NuGet publication could not be established. The editor project also references a historical MCP SDK preview, which was not tested here. MIT source license; no application, data format or package was run, and no assets were adopted.

[Parser project file](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/ACSParser/ACSParser.csproj) · [Editor project file](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/AcsEditor/AcsEditor.csproj) · [Editor MainView](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/AcsEditor/Views/MainView.axaml) · [App styles](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/AcsEditor/App.axaml) · [MIT license](https://github.com/wieslawsoltes/ACSParser/blob/592583ec03ed060cc7bdf513d8c6276f54dc420b/LICENSE.TXT)

## AnimeNet

**Archived source project · .NET 8 · Avalonia 11.0.***

The porting guide describes this as a C# port of anime.js 4.1.3. The repository separates the animation library, Avalonia sample application and headless tests. The AnimatableFollowCursor sample view uses a Canvas; its code-behind creates shapes and handles pointer movement and size changes. The TimelineBasicView C# code also illustrates sequential animations and shared label-based start positions. The project files use a floating Avalonia version (`11.0.*`), so the resolved package version is not established. MIT source license; neither completeness of the port nor NuGet publication was established. No runtime test, code or asset adoption.

[Porting guide](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/PORTING_GUIDE.md) · [Library project file](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/src/AnimeNet/AnimeNet.csproj) · [Sample view](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/samples/AnimeNet.Sample/AnimatableFollowCursorView.axaml) · [Code-behind](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/samples/AnimeNet.Sample/AnimatableFollowCursorView.axaml.cs) · [MIT license](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/LICENSE) · [Timeline C#](https://github.com/wieslawsoltes/animeNet/blob/1fbc607a676d5f3885286d8d0d4c3f3aa3cdbed1/samples/AnimeNet.Sample/TimelineBasicView.axaml.cs)

## Avalonia Basic (BasicDemo)

**Archived example application · AGPL-3.0 · link only**

A historical WYSIWYG editor application with a property grid and resizing adorners. Its shared build configuration specifies Avalonia 11.0.9 and its main project targets .NET 8. Its `MainView` instantiates its own `MainViewModel` and arranges the toolbox on the left, the design surface in the center, and the logical tree and property grid on the right. The tree and property view receive the same bound tree state. Separate .NET 8 projects implement PropertyGrid and ResizingAdorner, illustrating designer structure rather than a verified framework control. The project explicitly uses the AGPL-3.0 license. It is an external software reference only, not material for the MIT example collection. No code, assets or packages were adopted, and current runtime compatibility was not established.

[Project description](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/README.md) · [Version configuration](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/Directory.Build.props) · [Main project](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/AvaloniaBasicDemo/AvaloniaBasicDemo.csproj) · [AGPL license](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/LICENSE) · [Main view (XAML)](https://github.com/wieslawsoltes/BasicDemo/blob/eb32b2acf8ef0c2d24ef8d886d43496aa584e7f5/AvaloniaBasicDemo/Views/MainView.axaml)

## Diagnostics Visualizer

**Source version 0.1.0-alpha.17 · .NET 8 / .NET 10 · Avalonia 11.3.22**

A diagnostic tool for Avalonia applications: the source separates recording, transport, analysis, and visualization. The Avalonia agent references the runtime and transport libraries, while the desktop entry point uses .NET 10. According to the project documentation, instrumentation modifies application output copies; it is not a read-only viewer. The README describes the browser view as starting with synthetic example data rather than a live application. The official NuGet index did not confirm a package for `DiagnosticsVisualizer.Agent.Avalonia`; the version comes from the source, and the GitHub release list was empty. MIT source license; no instrumentation was run and no dependencies were installed or adopted. On supported desktop OpenGL rendering paths, the documented GPU timing adapter measures the difference between two device timestamps, not GPU utilization or presentation latency. CPU timestamps remain separate; query management is bounded and distinguishes pending or unavailable results. This is a source review, not a GPU measurement.

[Project description](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/README.md) · [Version configuration](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/Directory.Build.props) · [Avalonia agent](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/src/DiagnosticsVisualizer.Agent.Avalonia/DiagnosticsVisualizer.Agent.Avalonia.csproj) · [Desktop project](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/src/DiagnosticsVisualizer.Desktop/DiagnosticsVisualizer.Desktop.csproj) · [MIT license](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/LICENSE) · [GPU measurement boundaries](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/docs/gpu-timing.md) · [Result model](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/src/DiagnosticsVisualizer.Core/GpuTimingEvent.cs) · [Query management](https://github.com/wieslawsoltes/DisgnosticsVisualizer/blob/3d40de6dc74828ddbb5efd3ff9e00307629340cb/src/DiagnosticsVisualizer.Runtime/GpuTimestampArena.cs)

## DevToolsBannerRemover

**Archived and deprecated NuGet package 11.3.6-beta.1 · .NET 8**

A historical reference to an extension that uses Fody to modify the Avalonia diagnostics interface at build time and hide a promotional banner. The published NuGet manifest declares MIT, Avalonia 11.3.6, Fody 6.9.3, and source commit `29f939e`; the later archived repository marks the project as deprecated. Build modifications and the license terms of the affected components require separate review. Not a recommendation for use; no installation, execution, or code adoption. The later source separates the packable runtime project (.NET 8) from the non-packable weaver project (netstandard2.0); the build configuration confirms 11.3.6-beta.1.

[NuGet package](https://www.nuget.org/packages/DevToolsBannerRemover/11.3.6-beta.1) · [Historical GitHub release](https://github.com/wieslawsoltes/DevToolsBannerRemover/releases/tag/v11.3.6-beta.1) · [Later project description](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/README.md) · [MIT source license](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/LICENSE) · [Runtime project](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/DevToolsBannerRemover.Runtime/DevToolsBannerRemover.Runtime.csproj) · [Version configuration](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/Directory.Build.props) · [Weaver project](https://github.com/wieslawsoltes/DevToolsBannerRemover/blob/4835add30325c19a39f1a0c4954bd92376371fb2/DevToolsBannerRemover.Fody/DevToolsBannerRemover.Fody.csproj)

## Draw

**Archived source project · .NET 7 · Avalonia 11.0.0-preview4**

A small drawing prototype with a shared Avalonia UI for desktop and Android entry points. `MainView` constructs a `CanvasShape` and delegates pointer events and the `DrawingContext` to it. The drawing surface owns a shape list and an active `LineTool`. A tangible reference for custom control rendering and input handling without pretending to use MVVM. No root license file at the reviewed revision; source link only, no adoption. Current releases, runtime behavior and platform compatibility have not been established.

[Desktop project](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Draw.Desktop/Draw.Desktop.csproj) · [Android project](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Draw.Android/Draw.Android.csproj) · [Main view](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Draw.Base/Views/MainView.axaml.cs) · [CanvasShape](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Draw.Base/Shapes/CanvasShape.cs) · [Version configuration](https://github.com/wieslawsoltes/Draw/blob/135a915f3e5b13f3110a8f99e757b0cf76072e2a/Directory.Build.props)

## DxfMatrixSaver

**Archived source project · .NET 9 · Avalonia 11.2.3**

A desktop prototype for animated bitmap rendering. `MainWindow` hosts `MatrixEffectControl`, which creates a `DispatcherTimer` and a `WriteableBitmap` when attached to the visual tree. The Skia animation supplies pixels; the control copies them into the bitmap and calls `InvalidateVisual()`. Detaching and resizing stop or recreate the resources. The unsafe `Buffer.MemoryCopy` assumes contiguous pixel layout; different `RowBytes` values and native runtime behavior have not been tested. No root license file, so this is a source reference only; no code, assets or packages adopted.

[Desktop project](https://github.com/wieslawsoltes/DxfMatrixSaver/blob/5c8dad393160a876dd4aef044be46e38f49cb31f/DxfMatrixSaver/DxfMatrixSaver.csproj) · [Main window](https://github.com/wieslawsoltes/DxfMatrixSaver/blob/5c8dad393160a876dd4aef044be46e38f49cb31f/DxfMatrixSaver/MainWindow.axaml) · [Bitmap control](https://github.com/wieslawsoltes/DxfMatrixSaver/blob/5c8dad393160a876dd4aef044be46e38f49cb31f/DxfMatrixSaver/MatrixEffectControl.cs) · [Animation model](https://github.com/wieslawsoltes/DxfMatrixSaver/blob/5c8dad393160a876dd4aef044be46e38f49cb31f/DxfMatrixSaver/MatrixEffect.cs)

## ExpressionCalc

**Archived source project · .NET 8 · Avalonia 11.0.10**

A calculator with an XAML button grid, separate expression and result displays, and button and keyboard events in code-behind. Window state keeps expression history in a stack; evaluation calls `Parser.Parse(...).Eval(...)` from `SimpleExpressionEngine`. The engine is wired as a Git submodule and `ProjectReference`, not as a verified NuGet package shipped by this project. A reference for layout, events and formatted output, not an MVVM example. No root license file, package release or runtime proof; source link only, no adoption.

[Desktop project](https://github.com/wieslawsoltes/ExpressionCalc/blob/73256eccca1e57308c7f4d6612420cc817b48942/src/ExpressionCalc/ExpressionCalc.csproj) · [Window layout](https://github.com/wieslawsoltes/ExpressionCalc/blob/73256eccca1e57308c7f4d6612420cc817b48942/src/ExpressionCalc/MainWindow.axaml) · [Input handling](https://github.com/wieslawsoltes/ExpressionCalc/blob/73256eccca1e57308c7f4d6612420cc817b48942/src/ExpressionCalc/MainWindow.axaml.cs) · [Submodule reference](https://github.com/wieslawsoltes/ExpressionCalc/blob/73256eccca1e57308c7f4d6612420cc817b48942/.gitmodules)

## FastDraw2D

**Archived source project · .NET 9 · Avalonia 11.3.1**

A small desktop application for exploring custom 2D drawing operations. The main window hosts a `CachedDrawControl`; the control handles pointer movement and zoom and delegates drawing to a separate rendering library. Its `ICustomDrawOperation` uses a Skia lease supplied by Avalonia. `HitTest` checks the enclosing bounds rather than the drawn shape; `Equals` always returns `false`. This does not establish that render-cache reuse occurs. This is a useful starting point for custom rendering, coordinate transforms and visual invalidation. The reviewed source is archived, with no GitHub releases; current compatibility, NuGet publication and performance improvements have not been established. MIT source license; no code, assets, packages or submodules adopted.

[Desktop project](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/FastDraw2D/FastDraw2D.csproj) · [Main window](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/FastDraw2D/Views/MainWindow.axaml) · [Control](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/FastDraw2D.Rendering/CachedDrawControl.cs) · [Drawing operation](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/FastDraw2D.Rendering/CachedDrawDrawOperation.cs) · [MIT license](https://github.com/wieslawsoltes/FastDraw2D/blob/45a22c6a169719ce2c9937ba76070b8f5d0642b2/LICENSE)

## FastSkiaSharp

**Benchmark source project · .NET 10 · Avalonia 11.3.8 · SkiaSharp 3.116.0**

A sample application for exploring rendering of an animated CPU scene. The Avalonia view connects a complexity slider, frame time and frame rate indicators, and different rendering paths to the ViewModel. One control uses SkiaSharp through Avalonia's Skia lease; the other calls native Skia APIs directly. The native path still obtains `SkCanvas` from the Avalonia lease, checks the handle and accounts for `RenderScaling`; it is not an Avalonia-independent renderer. The project file pins package versions; the application is not a verified standalone NuGet package. The repository's release list was empty. Its name is not a performance result: runtime, FPS and native interop compatibility have not been measured. The MIT source license alone does not establish licensing for distributed native components. No software, packages, assets or submodules adopted.

[Avalonia project](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/samples/MotionMark.SkiaSharp.Avalonia/MotionMark.SkiaSharp.Avalonia.csproj) · [View](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/samples/MotionMark.SkiaSharp.Avalonia/MainView.axaml) · [SkiaSharp control](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/samples/MotionMark.SkiaSharp.Avalonia/Controls/MotionMarkSurface.cs) · [Native control](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/samples/MotionMark.SkiaSharp.Avalonia/Controls/MotionMarkNativeSurface.cs) · [MIT license](https://github.com/wieslawsoltes/FastSkiaSharp/blob/c2971a0c3ae6f7b3a8c0f9ca78335f6170ffe3be/LICENSE)


## Glass (Glass.Avalonia)

**Archived source project · .NET 10 · Avalonia 11.3.12**

A library for glass-like window materials. Its sample window sets the `WindowGlass` attached properties in AXAML. A controller handles settings and selects native backends on Windows and macOS; other systems retain Avalonia transparency configuration without a native backend. The controller checks `PlatformImpl`, updates the native backend when the window opens and when `ActualThemeVariant` changes, and removes its event handlers before resetting the backend on close. The macOS 26 transparency hint requires both `LiquidGlass` and the matching OS version. On other platforms the backend is a no-op: transparency hints do not guarantee native glass or equivalent rendering on Linux. A useful reference for attached properties, the window lifecycle and platform-specific rendering. The archived source includes an MIT license; the GitHub release list was empty on 25 December 2026; an earlier NuGet index check for `Glass.Avalonia` returned HTTP 404. Native rendering and dependency redistribution licenses have not been verified. No library, software or assets were adopted.

[Library project](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/src/Glass.Avalonia/Glass.Avalonia.csproj) · [Sample window](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/samples/Glass.Sample/MainWindow.axaml) · [Attached properties](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/src/Glass.Avalonia/WindowGlass.cs) · [Window controller](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/src/Glass.Avalonia/WindowGlassController.cs) · [Backend selection](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/src/Glass.Avalonia/WindowGlassBackends.cs) · [MIT license](https://github.com/wieslawsoltes/Glass/blob/a553aa1a4e4c505d3c7caf75fce18d6dea3c8bc9/LICENSE)

## GridWeb

**Source project · JavaScript core 0.8.0 · .NET adapter 0.1.0-preview.1 · Avalonia 12.0.0**

GridWeb combines a browser-based spreadsheet engine with native WebView hosts. Its Avalonia adapter, `GridWebControl`, wraps a `NativeWebView` and exposes styled properties for the workbook, selection and display, along with an asynchronous C# client. The client becomes available after initialization. The sample application creates the control in C#, places it in a window and populates the spreadsheet after the Ready event. The .NET project files reference .NET 8, Avalonia 12.0.0 and Avalonia.Controls.WebView 12.1.0. JavaScript and .NET adapter versions come from different manifests; the NuGet index for `WieslawSoltes.GridWeb.Avalonia` returned HTTP 404. This is not evidence of a published native package or a purely native spreadsheet engine. MIT source license; WebView runtime, platform prerequisites, transitive redistribution licenses and security have not been verified. No code, packages or assets were adopted. Loaded is not the same as browser readiness: adapter creation, navigation and the JavaScript handshake are awaited separately. HostSession polls events and stops polling on disposal; the local embedded host page receives a CSP, and the control blocks other navigation and new windows. These measures are not an independent security audit.

[JavaScript manifest](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/package.json) · [.NET version configuration](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/Directory.Build.props) · [Avalonia adapter project](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/GridWeb.Avalonia/GridWeb.Avalonia.csproj) · [Control](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/GridWeb.Avalonia/GridWebControl.cs) · [Sample app](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/Samples.Avalonia/Program.cs) · [MIT license](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/LICENSE) · [Host lifecycle](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/GridWeb.Client/HostSession.cs) · [Local host page](https://github.com/wieslawsoltes/GridWeb/blob/d60034b52b92ea6364d5b7650ea8c387571a6a43/dotnet/GridWeb.Client/LocalHostDocument.cs)

## Jailbreak

**Experimental source project · JavaScript manifest 0.1.0**

An independent compiler and browser IDE project aiming to translate C#, Avalonia-compatible XAML and managed IL into JavaScript. The Counter example separates its AXAML interface from C# methods; its .NET 8 project file has no Avalonia NuGet reference. Execution targets the project's own runtime. Useful for comparing compiler, view and runtime architectures, but not an official Avalonia distribution. Its status report explicitly does not claim acceptance of the complete unchanged upstream ControlCatalog. The JavaScript manifest marks the project private; the GitHub release list was empty and the checked NuGet index for `Jailbreak` returned HTTP 404. MIT source license; compilation, debugger functionality, compatibility, security and native execution were not independently verified. No software or assets were adopted. The status report ties its evidence to audit input 92cfb4dd. The last successful workflow at that time was an older revision, with five implementation or gate paths changed since then. The stated target must not be presented as demonstrated completeness of the current source revision.

[Project description](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/README.md) · [Implementation status](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/docs/current-status.md) · [JavaScript manifest](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/package.json) · [Counter project](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/examples/Counter/Counter.csproj) · [Counter view](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/examples/Counter/MainWindow.axaml) · [MIT license](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/LICENSE) · [Build and evidence limits](https://github.com/wieslawsoltes/Jailbreak/blob/96b9f3967a96614b7c1c85dc2da4ceaf1bd31cb7/docs/build-and-verification.md)

## JavaScriptSharp (Playground)

**Archived source project · .NET 10 · Avalonia 12.0.3**

An experiment in translating JavaScript into C#. The Avalonia playground view displays JavaScript input, generated C# and a ProGPU preview. Compiler, runtime and playground are separate projects. Central package management specifies Avalonia 12.0.3, Acornima 1.6.2 and Roslyn 4.11.0; the playground project file also references a neighboring ProGPU checkout. This is not a verified standalone library or proof of compiler completeness. The GitHub release list was empty. The NuGet indexes for `JavaScriptSharp.Compiler` and `JavaScriptSharp.Playground` returned HTTP 404. Note the name collision: the published NuGet package `JavaScriptSharp` 1.1.0 points to a different repository (jchristn/JavaScriptSharp), not this playground. MIT source license; compatibility and runtime behavior have not been tested and no third-party software was adopted. The preview compiles the emitted C# with Roslyn, loads the assembly in the running process and invokes Run or Main via reflection. If execution fails, the preview can generate heuristic drawing operations. A visible preview is therefore neither proof of correctness nor a sandbox; do not run untrusted input.

[Version configuration](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/Directory.Packages.props) · [Compiler project](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Compiler/JavaScriptSharp.Compiler.csproj) · [Playground project](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Playground/JavaScriptSharp.Playground.csproj) · [Playground view](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Playground/MainWindow.axaml) · [MIT license](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/LICENSE) · [Different, same-named NuGet package](https://www.nuget.org/packages/JavaScriptSharp/1.1.0) · [Preview execution](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Playground/MainWindow.axaml.cs) · [Compiler entry point](https://github.com/wieslawsoltes/JavaScriptSharp/blob/ddce13b5c170c40e4e0d5adcbbf29d0ea4098315/src/JavaScriptSharp.Compiler/Compiler.cs)

## Mario (Desktop & Editor)

**Archived source project · .NET 8 · Avalonia 11.2.2**

A historical game and level-editor project. The desktop application combines an Avalonia window with a SkiaSharp drawing surface, separates updates, physics, and rendering, and posts visual updates through the UI dispatcher. The editor constructs its interface in C# with menus, a drawing surface, palettes, and a properties panel. Useful as a source reference for window lifecycle and custom drawing, not as a template for a new application. The repository has an MIT source license; the GitHub release list was empty. Rights to game names, levels, graphics, other assets, and the licenses of shipped dependencies were not established. No runtime check, installation, or adoption of code or assets. The game loop uses a DispatcherTimer that starts when the window opens and stops at close, when the renderer is also disposed. Each render creates an SKBitmap, encodes it to a PNG stream, and creates an Avalonia bitmap that is not explicitly disposed at that point. This does not demonstrate a performant rendering path. The editor test action also writes a fixed temporary filename; do not adopt the storage or rendering lifecycle as a recommended pattern.

[Desktop project](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/Mario.Desktop/Mario.Desktop.csproj) · [Game window](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/Mario.Desktop/GameWindow.cs) · [Editor project](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/Mario.Editor/Mario.Editor.csproj) · [Editor window](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/Mario.Editor/MainWindow.cs) · [MIT source license](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/LICENSE) · [Rendering project](https://github.com/wieslawsoltes/Mario/blob/0843692063bb71a4d1aef86d4f92b290d257b931/src/GameEngine/GameEngine.Rendering/GameEngine.Rendering.csproj)


## Metriclonia

**Archived source project · .NET 9 · Avalonia 11.3.6**

Two Avalonia applications for visualizing diagnostic metrics: a producer collects measurements through `MeterListener`, while the monitor receives them over UDP and presents time series. The AXAML view binds the series, visible duration, and trigger configuration to a custom `TimelinePlotControl` using styled properties and SkiaSharp rendering. A useful source reference for data binding, timeline visualization, and separation of data collection from presentation. The receiver binds to `IPAddress.Any` and uses a bounded channel in `DropWrite` mode; this establishes neither exclusively local transport nor complete collection. Not a recommendation to run on a publicly reachable machine. MIT source license; the GitHub release list was empty. No network, performance, security, runtime, or transitive license audit, and no third-party software adopted. The drop counter increments only when TryWrite returns false. In .NET 9, a full DropWrite channel instead reports true while discarding the incoming item. The counter therefore cannot establish how many measurements were lost; this is source-based evidence, not a load test.

[Description](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/README.md) · [Monitor project](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Monitor/Metriclonia.Monitor.csproj) · [Timeline view](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Monitor/Controls/TimelineView.axaml) · [Drawing control](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Monitor/Visualization/TimelinePlotControl.cs) · [UDP receiver](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Monitor/Metrics/UdpMetricsListener.cs) · [Producer](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/Metriclonia.Diagnostics/Monitoring/AvaloniaMetricsPublisher.cs) · [MIT source license](https://github.com/wieslawsoltes/Metriclonia/blob/45216c000c3dd425d92e10a1ebf8e683f3962fee/LICENSE) · [DropWrite in .NET 9](https://github.com/dotnet/runtime/blob/v9.0.0/src/libraries/System.Threading.Channels/src/System/Threading/Channels/BoundedChannel.cs#L421-L428)

## MigrateToWinUI

**Source project · migration tool · .NET 10**

A C#/XAML migration tool for moving Avalonia or WPF code toward WinUI 3 or Uno. The CLI separates analysis, planning, preview, and actual file changes. Roslyn diagnostics identify manual decisions needed for `DirectProperty`, binding, templates, and rendering, among other areas. The Avalonia input sample references version 11.3.12; the CLI targets .NET 10 and the analyzer targets .NET Standard 2.0 with Roslyn 5.3.0. A source reference for evaluating framework differences, not a recommendation to switch frameworks or a guarantee of complete migration. MIT source license; the GitHub release list was empty. No conversion, runtime check, or shipped dependency license audit was performed.

[Description](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/README.md) · [CLI project](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/src/MigrateToWinUI.Cli/MigrateToWinUI.Cli.csproj) · [CLI commands](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/src/MigrateToWinUI.Cli/Program.cs) · [Avalonia diagnostics](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/src/MigrateToWinUI.Analyzers/Rules/AvaloniaMigrationDescriptors.cs) · [Input project](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/samples/AvaloniaInput/AvaloniaInput.csproj) · [MIT license](https://github.com/wieslawsoltes/MigrateToWinUI/blob/f9d87412aa2d845860b5e4dba75679c7ec7d59a5/LICENSE)

## Paint (Avalonia)

**Archived source project · .NET 5 · Avalonia 0.10.0**

A historical image-editor prototype with AXAML menus, key bindings, ReactiveUI commands, and a custom `ImagePanel` that draws a bitmap from its DataContext. The project also references PanAndZoom and ImageSharp. Beware: several visible menu actions are only placeholders in the view model, including Save and Undo; the menu is not evidence that these work. MIT source license; the GitHub release list was empty. Historical reference, not an example of current dialog APIs. No libraries, icons, or assets adopted and no runtime or transitive license audit. On invalidation ImageViewModel disposes the previous bitmap, serializes the image through a BMP stream, and updates the drawing bounds. Dispose releases the ImageSharp image and current bitmap. This establishes only these method-level actions, not the full window lifecycle.

[Project file](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/Paint.csproj) · [Window](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/Views/MainWindow.axaml) · [View model](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/ViewModels/MainWindowViewModel.cs) · [ImagePanel](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/Controls/ImagePanel.cs) · [MIT license](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/LICENSE.TXT) · [Bitmap lifecycle](https://github.com/wieslawsoltes/Paint/blob/b850c31aad3f30d0e8993517b85c27223decbb90/Paint/ViewModels/ImageViewModel.cs)

## Painter

**Archived source project · .NET 5 · Avalonia 0.10.0**

A separate small drawing experiment, not the Paint image editor above. `PaintView` forwards pointer events to a painter object. That object manages drawing operations, combines two Skia bitmaps, and presents the result via a historical `ICustomDrawOperation` implementation. A source reference for separating input, drawing operations, and rendering, not a current tutorial: the Skia drawing context API belongs to Avalonia 0.10.0. MIT source license; the GitHub release list was empty. Runtime, resource cleanup, and transitive/native dependencies were not verified; no code or assets adopted. The painter owns two SKBitmaps; the custom draw operation references the working bitmap and has an empty Dispose method. The painter itself has no explicit Dispose method at this revision. This establishes neither safe resource cleanup nor a measured memory leak.

[Project file](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/Paint/Paint.csproj) · [PaintView](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/Paint/Views/PaintView.axaml.cs) · [Painter](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/Paint/ViewModels/Drawing/Painter.cs) · [Drawing operation](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/Paint/ViewModels/Drawing/SkiaBitmapCustomDrawOperation.cs) · [MIT license](https://github.com/wieslawsoltes/Painter/blob/bf5d9683042f538d301f136aa4f6bf99138ec7b0/LICENSE.TXT) · [Complete source revision](https://github.com/wieslawsoltes/Painter/tree/bf5d9683042f538d301f136aa4f6bf99138ec7b0)


## PhotosSharp

**Archived source project · .NET 8 · Avalonia 11.3.9**

A desktop photo application with a separate Core project, CommunityToolkit.Mvvm and SQLite metadata. Its entry point is particularly useful for Avalonia developers: `App` builds the DI container, assigns the `MainViewModel` to the main window's DataContext, and the window binds its ContentControl to `Navigation.CurrentViewModel`. The constructor starts navigation with the sign-in view model; the Settings command switches to the settings view. `NavigationService.Navigate` updates the CommunityToolkit.Mvvm-generated observable property `CurrentViewModel`; data templates in `App.axaml` select views for their corresponding view-model types. The service and main view model are registered as singletons, while the album, photo and detail view models are transient. Apple authentication, photo and local storage services are registered separately. MIT source license; the GitHub release list was empty. Historical architecture reference, not evidence of working sign-in, secure credential storage or current API compatibility. No sign-in, network request, software, dependencies or assets adopted.

[Avalonia project](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/PhotosSharp.Avalonia.csproj) · [Shared target framework](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/Directory.Build.props) · [DI and DataContext](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/App.axaml.cs) · [Window](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/MainWindow.axaml) · [MainViewModel](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/ViewModels/MainViewModel.cs) · [NavigationService](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/Services/NavigationService.cs) · [Data templates](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/src/PhotosSharp.Avalonia/App.axaml) · [MIT license](https://github.com/wieslawsoltes/PhotosSharp/blob/3704b3fb4bf74c1f55f72a3ae6106f4020f81218/LICENSE)

## ProPDF

**Source project · development preview 0.1.0-alpha.8 · .NET 8 · Avalonia 12.1.3**

A shared .NET PDF core with UI adapters including Avalonia. Its Avalonia adapter contains `PdfEditor`: a styled property for the editor context triggers creation of a `PdfWorkspace`, used as the view's DataContext. Detaching from the visual tree disconnects the context bindings and workspace. The project file references the shared presentation layer; the desktop sample application references the adapter. `PdfView` binds its controller through a styled property; attachment subscribes to invalidation and scaling events, detachment unsubscribes and cancels interaction. The custom draw operation draws the captured `PdfScene` using a Skia lease and disposes the scene in `Dispose`. Useful for composite controls, lifecycle handling and separating PDF processing from presentation. The package version comes from the source manifest; the GitHub release list was empty and the specific NuGet gallery page for `ProPDF.Avalonia/0.1.0-alpha.8` returned HTTP 404. Project-authored source is MIT, but the optional `ProPDF.Engine.PdfPig` declares `MIT AND Apache-2.0` and includes pinned Apache-2.0 compatibility sources. This is not MIT-only delivery evidence; no packages adopted. No proof of a published package at that version, secure redaction, signature validation, PDF conformance or native runtime behavior. No software, dependencies or assets adopted.

[Version manifest](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/Directory.Build.props) · [Package versions](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/Directory.Packages.props) · [Avalonia adapter](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/src/ProPDF.Avalonia/ProPDF.Avalonia.csproj) · [PdfEditor](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/src/ProPDF.Avalonia/PdfEditor.axaml.cs) · [Desktop sample project](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/samples/ProPDF.Avalonia.Sample/ProPDF.Avalonia.Sample.csproj) · [PdfView](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/src/ProPDF.Avalonia/PdfView.cs) · [Optional adapter and package license](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/src/ProPDF.Engine.PdfPig/ProPDF.Engine.PdfPig.csproj) · [MIT root license](https://github.com/wieslawsoltes/ProPDF/blob/9e923f301f7df7dff016ae6327bf553bb7a6bf6a/LICENSE)


## RichTextWeb

**Source project · 0.5.0 · .NET 8 · Avalonia 11.3.9 / WebView 11.4.0**

A JavaScript rich-text editor with a C# adapter for `NativeWebView`. The desktop sample creates a WebView in a window and starts a loopback asset server on `Opened`. `AvaloniaRichTextHost.Connect` connects the editor URL and document client; both the client and server are disposed on `Closed`. The transport subscribes to message and navigation events, serializes outgoing messages as JSON strings and removes handlers on disposal. Navigation compares scheme/server and path/query with the configured editor address. The message callback has no independent source URL, however: the current WebView address is not independent sender evidence. This does not establish a secure sandbox. Version values come from the manifest; GitHub lists release v0.5.0. The MIT root license does not cover every delivered component: NOTICE identifies the bundled PDF.js worker and assets as Apache-2.0, for example. No MIT-only distribution or native runtime verification. The RichTextWeb.Avalonia NuGet index was unreachable on 25 December 2026, so package availability remains unconfirmed. No software or assets adopted.

[Package manifest](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/package.json) · [Adapter versions](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Directory.Build.props) · [Avalonia project](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Avalonia/RichTextWeb.Avalonia.csproj) · [Transport and host](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Avalonia/AvaloniaRichTextHost.cs) · [Desktop sample](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Samples/AvaloniaSmoke/Program.cs) · [MIT license](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/LICENSE) · [Local asset server](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/adapters/dotnet/Shared/LocalAssetServer.cs) · [Third-party licenses](https://github.com/wieslawsoltes/RichTextWeb/blob/d184d0d68bf3917cb2d6f9079ace106502ecd54a/NOTICE)

## Scratch (Avalonia)

**Archived source project · 0.6.0 · .NET 10 · Avalonia 11.3.12**

An experiment in a Scratch-compatible visual programming environment. The actual app creates a serializer, runtime and community service in `App`, passes them to `MainWindowViewModel` and assigns the view model as the window's DataContext. Its AXAML uses typed DataTemplates and CompiledBinding for editor areas. Separate projects contain the block model, serialization and rendering, among other components. This makes the repository a useful source reference for separating UI and application logic, not proof of complete Scratch compatibility. MIT source license, empty GitHub release list. Historical snapshot; native behavior, foreign-format compatibility, assets and transitive licenses were not verified or adopted.

The window code stops the UI loop and removes view-model subscriptions on `Closed`, and binds the new recipient when DataContext changes. A headless test project exists but was not run.

[App project](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/src/Scratch.App/Scratch.App.csproj) · [Package versions](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/Directory.Packages.props) · [DataContext construction](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/src/Scratch.App/App.axaml.cs) · [Window with DataTemplates](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/src/Scratch.App/MainWindow.axaml) · [Architecture plan](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/docs/scratch-avalonia-implementation-plan.md) · [MIT license](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/LICENSE) · [Window lifecycle](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/src/Scratch.App/MainWindow.axaml.cs) · [Headless test project](https://github.com/wieslawsoltes/Scratch/blob/7527a41108f1c22c8f61786405f19c39c066726f/tests/Scratch.HeadlessTests/Scratch.HeadlessTests.csproj)

## SimpleCad

**Archived source project · .NET 9 · Avalonia 11.2.5**

CAD interface experiment with three columns: document tree, drawing surface and layer panel. `App` creates the `MainWindowViewModel` and assigns it to the window; the side panels bind to their own parts of the view model. This illustrates how one window view model can coordinate multiple bound views. The inspected tree has no root license file; no source is adopted and no claim is made about CAD completeness or runtime.

[project](https://github.com/wieslawsoltes/SimpleCad/blob/25aed3503a1f22f9ebde48a6cef68eda79651392/SimpleCad/SimpleCad.csproj) · [DataContext](https://github.com/wieslawsoltes/SimpleCad/blob/25aed3503a1f22f9ebde48a6cef68eda79651392/SimpleCad/App.axaml.cs) · [Layout](https://github.com/wieslawsoltes/SimpleCad/blob/25aed3503a1f22f9ebde48a6cef68eda79651392/SimpleCad/Views/MainWindow.axaml)


## SimpleDraw

**Archived source project · Avalonia 11.0.0-preview1 · .NET Standard 2.0**

Drawing application with separate Avalonia and Skia renderers. The Avalonia renderer maps its own color, point and brush models to Avalonia types and immutable gradient stops. Useful for separating the drawing model from framework rendering, not a recommendation to use the old preview packages. MIT source license; no adoption or execution.

[Manifest](https://github.com/wieslawsoltes/SimpleDraw/blob/6023d90d70169748ae75fb38eeaa5b72ce9db91e/SimpleDraw/SimpleDraw.csproj) · [AvaloniaRenderer](https://github.com/wieslawsoltes/SimpleDraw/blob/6023d90d70169748ae75fb38eeaa5b72ce9db91e/SimpleDraw/Renderer/AvaloniaRenderer.cs) · [SkiaRenderer](https://github.com/wieslawsoltes/SimpleDraw/blob/6023d90d70169748ae75fb38eeaa5b72ce9db91e/SimpleDraw/Skia/SkiaRenderer.cs) · [license](https://github.com/wieslawsoltes/SimpleDraw/blob/6023d90d70169748ae75fb38eeaa5b72ce9db91e/LICENSE.TXT)


## Sketchpad

**Archived source project · .NET 8 · Avalonia 11.3.10**

Historically inspired drawing experiment with a separate Sketchpad.Core. The window creates a demo scene, builds its display file and passes it to `SketchpadViewport`. Code-behind wires controls and pointer events; a `DispatcherTimer` advances frame indices. The AXAML explicitly labels part of the controls as stubs. A reference for graphics state and UI wiring, not a complete CAD or MVVM example. MIT source license; runtime not verified.

[app project](https://github.com/wieslawsoltes/Sketchpad/blob/f4025f04b634ec6facf3a41b628e7bfaea393856/src/Sketchpad.App/Sketchpad.App.csproj) · [window](https://github.com/wieslawsoltes/Sketchpad/blob/f4025f04b634ec6facf3a41b628e7bfaea393856/src/Sketchpad.App/MainWindow.axaml) · [events](https://github.com/wieslawsoltes/Sketchpad/blob/f4025f04b634ec6facf3a41b628e7bfaea393856/src/Sketchpad.App/MainWindow.axaml.cs) · [license](https://github.com/wieslawsoltes/Sketchpad/blob/f4025f04b634ec6facf3a41b628e7bfaea393856/LICENSE)


## Skia3D

**Archived source project · .NET 8 · Avalonia 11.3.11**

SkiaSharp-based 3D-oriented renderer with separate geometry, scene, rendering and an Avalonia editor sample. `EditorViewportControl` finds the `SkiaView`, detaches the old viewport service when changing services and attaches the new one. Useful for separating rendering services from UI controls. The sample references Dock.Avalonia and a preview of ProDataGrid, among other packages. MIT source license; no claims about 3D performance, native compatibility or transitive distribution licenses.

[README](https://github.com/wieslawsoltes/Skia3D/blob/a8332ccddb4c775934ba12f021938422f16005cd/README.md) · [sample project](https://github.com/wieslawsoltes/Skia3D/blob/a8332ccddb4c775934ba12f021938422f16005cd/samples/Skia3D.Sample/Skia3D.Sample.csproj) · [Viewport-Control](https://github.com/wieslawsoltes/Skia3D/blob/a8332ccddb4c775934ba12f021938422f16005cd/samples/Skia3D.Sample/Controls/EditorViewportControl.axaml.cs) · [license](https://github.com/wieslawsoltes/Skia3D/blob/a8332ccddb4c775934ba12f021938422f16005cd/LICENSE)


## SkiaNative.Avalonia

**Experimental source snapshot · .NET 10 · Avalonia version value 12.0.999**

Experimental rendering backend connecting native C++ Skia. The MeshParticles sample registers `UseSkiaNative` on its app builder and configures CPU fallback and a GPU resource budget. The project manifest enables private Avalonia APIs and conditionally packages native macOS artifacts. This snapshot focuses on macOS; the manifest version value is not proof of a stable released Avalonia version or a usable package. GitHub release list empty. MIT source license; not recommended as a replacement for Avalonia.Skia, no native or performance tests.

The project file packs macOS arm64/x64 dylibs only when they exist in the artifact directory and pins Avalonia dependencies to the exact version value. The render-test project can optionally include Avalonia source and test assets. The public NuGet package index for SkiaNative.Avalonia returned HTTP 404 on 25 December 2026; this does not establish anything about historical or private packages.

[README](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/README.md) · [Version manifest](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/Directory.Build.props) · [package project](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/src/SkiaNative.Avalonia/SkiaNative.Avalonia.csproj) · [AppBuilder](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/samples/MeshParticles.SkiaNative.Avalonia/Program.cs) · [license](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/LICENSE) · [Render test project](https://github.com/wieslawsoltes/SkiaNative/blob/f092731a820c80eb53bc05211552070eb15519e5/tests/SkiaNative.Avalonia.RenderTests/SkiaNative.Avalonia.RenderTests.csproj)

## SliverWidgets

**Source project · .NET 10 · Avalonia 11.3.12**

Cross-framework layout library with a framework-neutral core and Avalonia adapter. `SliverItemsControl` implements `ILogicalScrollable`, forwards scroll offset, viewport and navigation to the logical items panel, and disconnects on leaving the visual tree. The gallery demonstrates native Avalonia controls and bindings. Useful for virtualized lists, grids and persistent headers. MIT source license; GitHub release list empty, no proof of a published NuGet version, performance or accessibility. No dependency adopted.

The version manifest declares prefix 0.1.0. In `MeasureOverride`, `SliverVirtualizingGridPanel` computes the layout slots currently needed, removes unnecessary containers and creates missing ones using ItemContainerGenerator. This distinguishes virtualized items from a panel with already-present direct children. A headless test project exists but was not run; the public NuGet index for SliverWidgets.Avalonia returned HTTP 404 on 25 December 2026.

[README](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/README.md) · [Avalonia project](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/src/SliverWidgets.Avalonia/SliverWidgets.Avalonia.csproj) · [SliverItemsControl](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/src/SliverWidgets.Avalonia/SliverItemsControl.cs) · [Gallery](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/samples/AvaloniaGallery/MainWindow.axaml) · [license](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/LICENSE) · [Version manifest](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/Directory.Build.props) · [Virtualized grid panel](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/src/SliverWidgets.Avalonia/SliverVirtualizingGridPanel.cs) · [Grid documentation](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/docs/controls/sliver-grid.md) · [Headless test project](https://github.com/wieslawsoltes/SliverWidgets/blob/d14bc480a0453d5409a2843884a8f5ca680902d6/tests/SliverWidgets.Avalonia.Tests/SliverWidgets.Avalonia.Tests.csproj)

## SpringAnimator

**Archived source project · .NET 7 · Avalonia 11.0.0**

Spring animation visualization: `SpringEasing` derives from `Easing` and delegates progress calculation to a Spring object. `SpringGraph` uses styled properties for mass, stiffness, damping and initial velocity; changes regenerate the graph points. The inspected tree does not contain a root license file. Historical source reference only, no code adoption or claim of physical accuracy.

The AXAML view separates the graph, style animation and compositor. The graph derives 1001 points from 1000 partitions. `MainWindow` copies changed parameters into the easing resource and starts an offset keyframe animation when the border attaches. The examined code-behind has no visible stop/detach handler. This does not establish a complete lifecycle or native animation qualification; the GitHub release list is empty.

[project](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/SpringDemo.csproj) · [SpringEasing](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/Animation/SpringEasing.cs) · [SpringGraph](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/SpringGraph.cs) · [SpringDemo/MainWindow.axaml](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/MainWindow.axaml) · [SpringDemo/MainWindow.axaml.cs](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/MainWindow.axaml.cs) · [SpringDemo/Animation/SpringSolver.cs](https://github.com/wieslawsoltes/SpringAnimator/blob/9f612c5758e8fdf91088a202c6f3ea9cda7b96e5/SpringDemo/Animation/SpringSolver.cs)

## SqlExtensions

**Archived desktop app · .NET 7 · Avalonia 11.0.0**

Small SQLite bookmarking application using Microsoft.Data.Sqlite 7.0.13. Framework initialization creates the main window directly; its code-behind calls InitializeComponent. A historical reference for local persistence, not evidence of production readiness. MIT source license; not executed.

The three buttons bind static commands through `x:Static` and pass fixed SQL text as command parameters. `GetBookmarkProgram` opens SQLite, assigns the passed text directly as CommandText and reads the results. This is a historical structural observation, not a recommendation to pass arbitrary SQL input or evidence for the README's production-readiness claim. The GitHub release list is empty.

[README.md](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/README.md) · [SqlExtensions.csproj](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/SqlExtensions.csproj) · [App.axaml.cs](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/App.axaml.cs) · [LICENSE](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/LICENSE) · [SqlExtensions/MainWindow.axaml](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/MainWindow.axaml) · [SqlExtensions/MainWindow.axaml.cs](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/MainWindow.axaml.cs) · [SqlExtensions/Sql/GetBookmarkProgram.cs](https://github.com/wieslawsoltes/SqlExtensions/blob/7da52a7af72187cce16b7d0e37411f08f84cf5a6/SqlExtensions/Sql/GetBookmarkProgram.cs)

## SvgML

**Archived source project · Avalonia 11.3.6**

SVG elements as XAML controls with styles and keyframe animations. The library declares 11.3.6-alpha.9, while the demo references 11.0.0-alpha.9; this does not establish a shared published package version. The README points to Svg.Skia as successor. MIT source license; historical reference only, no package adoption.

In the pinned netstandard2.0 library, `svg.Control.cs` separates measure/arrange, Skia custom drawing and inverse point/rectangle transforms. The .NET 8 demo package version must be read separately from the library declaration: the public NuGet index on 25 December 2026 lists only 11.0.0-alpha.1 through alpha.8; the eight GitHub prereleases match those versions. Neither alpha.9 is established there. No rendering, hit-test or compatibility qualification.

[README.md](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/README.md) · [SvgML.csproj](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/SvgML/SvgML.csproj) · [Demo.csproj](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/Demo/Demo.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/Demo/MainWindow.axaml) · [LICENSE.md](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/LICENSE.md) · [SvgML/Avalonia/Document Structure/svg.Control.cs](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/SvgML/Avalonia/Document%20Structure/svg.Control.cs) · [CodeGenerator/CodeGenerator.csproj](https://github.com/wieslawsoltes/SvgML/blob/cd416940d76db7ba9103a80b702b75e4935aa3d8/CodeGenerator/CodeGenerator.csproj) · [NuGet package 11.0.0-alpha.8](https://www.nuget.org/packages/SvgML/11.0.0-alpha.8)

## Tessera

**Desktop source project · .NET 10 · Avalonia 12.1.1 · 0.2.0-preview.1**

Terminal workspace with docking, multiple windows and RoyalTerminal 0.5.2. MainWindow creates ShellController and DockHost, places the latter in DockSurface and binds commands to menus. Source reference for UI architecture; no root license file in the examined tree. No operational recommendation or verification of SSH, SFTP, keys or security features.

The main window coordinates asynchronous closing and subsequent closed-event cleanup (menu binding, DockHost, windows and shell). A headless test project and a desktop smoke project exist in the tree but were not run here. The separate MIT notice for RoyalTerminal compatibility files is not a root project license. The GitHub release list is empty; installation and operation are unverified.

[README.md](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/README.md) · [Directory.Build.props](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/Directory.Build.props) · [Tessera.App.csproj](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/src/Tessera.App/Tessera.App.csproj) · [MainWindow.axaml.cs](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/src/Tessera.App/Views/MainWindow.axaml.cs) · [src/Tessera.App/Services/Compatibility/README.md](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/src/Tessera.App/Services/Compatibility/README.md) · [src/Tessera.App/Services/Compatibility/LICENSE-RoyalTerminal](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/src/Tessera.App/Services/Compatibility/LICENSE-RoyalTerminal) · [tests/Tessera.App.Tests/Tessera.App.Tests.csproj](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/tests/Tessera.App.Tests/Tessera.App.Tests.csproj) · [tests/Tessera.Desktop.Smoke/Tessera.Desktop.Smoke.csproj](https://github.com/wieslawsoltes/Tessera/blob/7db8e65b17321ed83ea991a44c86dd5fe1a764c9/tests/Tessera.Desktop.Smoke/Tessera.Desktop.Smoke.csproj)

## TestCustomDrawing

**Archived rendering experiment · .NET 6 · Avalonia 0.10.999 CI beta**

Overrides Control.Render and submits a custom ICustomDrawOperation to the historical DrawingContext. The render path checks for a Skia context and draws a layer with a blur filter; HitTest always returns false. This is not an interactive drawing surface. Historical private or version-dependent rendering APIs; no root license file or claim of current control compatibility.

[TestCustomDrawing.csproj](https://github.com/wieslawsoltes/TestCustomDrawing/blob/cc8e325b52b7999299f87073fd20de13503c9d57/TestCustomDrawing/TestCustomDrawing.csproj) · [CustomControl.cs](https://github.com/wieslawsoltes/TestCustomDrawing/blob/cc8e325b52b7999299f87073fd20de13503c9d57/TestCustomDrawing/Custom/CustomControl.cs) · [CustomDrawOp.cs](https://github.com/wieslawsoltes/TestCustomDrawing/blob/cc8e325b52b7999299f87073fd20de13503c9d57/TestCustomDrawing/Custom/CustomDrawOp.cs)


## TextFlow

**Archived source project · .NET 9 · Avalonia 11.3.6**

FlowDocument model, renderer and RichTextBox editor. The sample view model creates a document through a factory and mutates it via ICommand; the editor connects Document through TemplateBinding to the RichTextPresenter inside a ScrollViewer. The document project enables unstable private Avalonia APIs; EnableAvaloniaPublicInlineHost defaults to false. IgnoresAccessChecksToGenerator is marked as a non-transitive build dependency (PrivateAssets=All). No root license file is present in the inspected tree. Historical source reference only, no adoption.

[README.md](https://github.com/wieslawsoltes/TextFlow/blob/ffb3fdd587b17d6ab7836e6b17ed95591f49d251/README.md) · [TextFlow.Document.csproj](https://github.com/wieslawsoltes/TextFlow/blob/ffb3fdd587b17d6ab7836e6b17ed95591f49d251/TextFlow.Document/TextFlow.Document.csproj) · [MainWindowViewModel.cs](https://github.com/wieslawsoltes/TextFlow/blob/ffb3fdd587b17d6ab7836e6b17ed95591f49d251/TextFlow.Document.Sample/ViewModels/MainWindowViewModel.cs) · [Generic.axaml](https://github.com/wieslawsoltes/TextFlow/blob/ffb3fdd587b17d6ab7836e6b17ed95591f49d251/TextFlow.Editor/Themes/Generic.axaml)

## TypedJint

**Archived source project · .NET 10 · Avalonia 12.0.5 in the playground**

The playground builds its UI directly in C# and displays JavaScript source, generated C# code, diagnostics and results in separate text boxes. The library declares MIT in its package manifest; no root license file was found. After building its UI, the playground explicitly starts a background download of external libraries and type definitions. No offline, security or compatibility verification, execution, or adoption.

[README.md](https://github.com/wieslawsoltes/TypedJint/blob/80f24616eb638d161cbd8f8e2a8471a227e16390/README.md) · [TypedJint.csproj](https://github.com/wieslawsoltes/TypedJint/blob/80f24616eb638d161cbd8f8e2a8471a227e16390/src/TypedJint/TypedJint.csproj) · [TypedJint.Playground.csproj](https://github.com/wieslawsoltes/TypedJint/blob/80f24616eb638d161cbd8f8e2a8471a227e16390/samples/TypedJint.Playground/TypedJint.Playground.csproj) · [MainWindow.cs](https://github.com/wieslawsoltes/TypedJint/blob/80f24616eb638d161cbd8f8e2a8471a227e16390/samples/TypedJint.Playground/MainWindow.cs)


## VectorPaint

**Archived drawing application · .NET 6 · Avalonia 11.0.6**

Drawing editor with ReactiveUI and separate Drawing, DrawingEditor and MainWindowViewModel. App creates the DataContext for the desktop or single-view lifetime. MainView binds Drawing, Tools and CurrentTool to VectorCanvas; toolbar commands bind to the editor. A useful source reference for view models, DataContext and custom drawing controls. MIT source license; no adoption or runtime verification.

[VectorPaint.csproj](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/VectorPaint/VectorPaint.csproj) · [App.axaml.cs](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/VectorPaint/App.axaml.cs) · [MainView.axaml](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/VectorPaint/Views/MainView.axaml) · [MainWindowViewModel.cs](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/VectorPaint/ViewModels/MainWindowViewModel.cs) · [LICENSE](https://github.com/wieslawsoltes/VectorPaint/blob/43b73764663bd7837da65092710d29abb8f55d85/LICENSE)

## VibeGit (Ledger.App)

**Archived source project · .NET 10 · Avalonia 11.3.11**

The Ledger.App project connects an Avalonia desktop application to separate Git, GitHub, plugin, AI and other projects. Its main window uses typed bindings and custom plugin hosts. It is a historical source reference for an extensible UI, not evidence that GitHub or model access is safe. MIT source license; no adoption or execution.

[Ledger.App.csproj](https://github.com/wieslawsoltes/VibeGit/blob/5046b68b3f19dcfc4aa8aed400be541ba84b640d/ledger-avalonia/src/Ledger.App/Ledger.App.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/VibeGit/blob/5046b68b3f19dcfc4aa8aed400be541ba84b640d/ledger-avalonia/src/Ledger.App/Views/MainWindow.axaml) · [LICENSE](https://github.com/wieslawsoltes/VibeGit/blob/5046b68b3f19dcfc4aa8aed400be541ba84b640d/LICENSE)

## VibeMemory

**Archived diagnostics tool · .NET 10 · Avalonia 11.3.11**

The memory diagnostics library has a dedicated IDE UI using AvaloniaEdit and Dock.Avalonia 11.3.9. The main window binds build, test, debugger and profiler commands. This is a source reference for connecting a tool to a complex UI; heap snapshots, debugging, profiling and the claimed API compatibility were not verified. MIT source license; no adoption.

[README.md](https://github.com/wieslawsoltes/VibeMemory/blob/2bb937bb57e67f476e62732e2473de8d16318688/README.md) · [MemoryDiagnostics.Ide.csproj](https://github.com/wieslawsoltes/VibeMemory/blob/2bb937bb57e67f476e62732e2473de8d16318688/src/MemoryDiagnostics.Ide/MemoryDiagnostics.Ide.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/VibeMemory/blob/2bb937bb57e67f476e62732e2473de8d16318688/src/MemoryDiagnostics.Ide/MainWindow.axaml) · [LICENSE](https://github.com/wieslawsoltes/VibeMemory/blob/2bb937bb57e67f476e62732e2473de8d16318688/LICENSE)

## VirtualAutomation

**Example source project · .NET 8 · Avalonia 11.0.10**

The main window combines named standard controls with a DiagramViewer. The custom control overrides OnCreateAutomationPeer, and DiagramAutomationPeer exposes fixed diagram entities as virtual AutomationPeer children. It illustrates the automation tree API, but does not prove working screen reader navigation, comprehensive accessibility or Avalonia 12 compatibility. MIT source license; no adoption.

[VirtualAutomation.csproj](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/VirtualAutomation/VirtualAutomation.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/VirtualAutomation/MainWindow.axaml) · [DiagramViewer.cs](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/VirtualAutomation/Automation/Controls/DiagramViewer.cs) · [DiagramAutomationPeer.cs](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/VirtualAutomation/Automation/Peers/DiagramAutomationPeer.cs) · [LICENSE](https://github.com/wieslawsoltes/VirtualAutomation/blob/415fd2231db33c8f484e527ff8b0f3fc85e7aa2d/LICENSE)

## XCommander

**Archived file manager · .NET 10 · Avalonia 11.3.11**

Dual file panels, tabs, keyboard-oriented navigation and docking. The project requires .NET 10, although its README says .NET 8 or later. The main window uses typed DataTemplates for panel view models, KeyBindings and session-state behaviors. This is a source reference for complex desktop navigation; file operations, network access and security were not tested. MIT source license; no adoption or execution.

[README.md](https://github.com/wieslawsoltes/XCommander/blob/c401db562065458985dda2e4fb07d9a65c282ae7/README.md) · [XCommander.csproj](https://github.com/wieslawsoltes/XCommander/blob/c401db562065458985dda2e4fb07d9a65c282ae7/src/XCommander/XCommander.csproj) · [MainWindow.axaml](https://github.com/wieslawsoltes/XCommander/blob/c401db562065458985dda2e4fb07d9a65c282ae7/src/XCommander/Views/MainWindow.axaml) · [LICENSE](https://github.com/wieslawsoltes/XCommander/blob/c401db562065458985dda2e4fb07d9a65c282ae7/LICENSE)

## x11-wm-probe

**Linux diagnostic tool · .NET 8 · Avalonia 12.2.0**

This source project examines how an X11 window manager behaves during typical window operations of an Avalonia application. It separates protocol observation from an Avalonia test application; its project file allows a different Avalonia version. The tool can deliberately stress the window manager and logs process information. Suitable only for an isolated test session; no conclusion about desktop stability, Wayland compatibility or suitability for production sessions. No root license file identified; no adoption or execution.

[Documentation](https://github.com/kekekeks/x11-wm-probe/blob/cdfb11e6faf82b514963c8de4793018ed10d30d9/README.md) · [Project file](https://github.com/kekekeks/x11-wm-probe/blob/cdfb11e6faf82b514963c8de4793018ed10d30d9/X11WmProbe.csproj)

## Ribbon (2025)

**Historical control project · .NET 8 · Avalonia 11.3.8**

This separate ribbon project groups tabs, commands and themes. The gallery references the control library directly within the same solution. `RibbonControl` illustrates the template part lifecycle: when `OnApplyTemplate` runs again, handlers are removed from old backstage, header and customization elements and new template parts are connected through the name scope. `SelectedContent` and its template are derived from the selected RibbonTab or item. Source-level Headless tests cover KeyTips, selection and automation peers, among other features; they were not run here. The central build file selects Avalonia 11.3.8 and several .NET 8 targets; mobile targets are optional. Do not confuse it with [RibbonControl](#ribboncontrol) or [AvaloniaUIRibbon](#avaloniauiribbon). The repository is archived with no GitHub releases; the Ribbon.Controls NuGet index returned HTTP 404 on 25 December 2026. MIT source license; no package adoption, runtime or accessibility acceptance.

[Build version](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/Directory.Build.props) · [Control project](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/src/Ribbon.Controls/Ribbon.Controls.csproj) · [Gallery project](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/samples/Ribbon.Gallery/Ribbon.Gallery.csproj) · [MIT license](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/LICENSE) · [Control lifecycle](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/src/Ribbon.Controls/RibbonControl.cs) · [ControlTheme](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/src/Ribbon.Controls/Styles/RibbonControl.axaml) · [Headless source tests](https://github.com/wieslawsoltes/Ribbon/blob/a03426688b8992b3334d26900981313035ec3d98/tests/Ribbon.Headless.Tests/RibbonControlTests.cs)

## SparseStrips (Vello.Avalonia)

**Historical rendering source project · .NET 9 · Avalonia 11.3.8**

The Avalonia adapter integrates the Vello CPU renderer through separate .NET and Rust components. The desktop sample references the shared Avalonia sample; the adapter project targets .NET 9 despite the README mentioning .NET 8. The checked central package version is 0.0.4-alpha.3, declaring `Apache-2.0 OR MIT`. A corresponding GitHub release exists; the NuGet V3 index for `Vello.Avalonia` returned HTTP 404 on December 23, 2026. Do not assume a currently available NuGet package. This is distinct from [VelloSharp](#vellosharp). No root license file confirmed and native delivered components not checked; source reference only, no adoption or execution.

[Adapter project](https://github.com/wieslawsoltes/SparseStrips/blob/922a9abd206ccb8ab680bbb19d5efbc842ab2912/dotnet/src/Vello.Avalonia/Vello.Avalonia.csproj) · [Desktop project](https://github.com/wieslawsoltes/SparseStrips/blob/922a9abd206ccb8ab680bbb19d5efbc842ab2912/dotnet/samples/Vello.Samples/Avalonia.Desktop/Vello.Samples.Avalonia.Desktop.csproj) · [Package metadata](https://github.com/wieslawsoltes/SparseStrips/blob/922a9abd206ccb8ab680bbb19d5efbc842ab2912/dotnet/Directory.Build.props) · [GitHub release 0.0.4-alpha.3](https://github.com/wieslawsoltes/SparseStrips/releases/tag/v0.0.4-alpha.3)

## GummyCat

**.NET diagnostic tool (NuGet tool) · .NET 8 · Avalonia 11.0.8**

Visualizes .NET garbage collector activity in an Avalonia interface using DataGrid. The `GummyCat` 0.3.0 package is a DotnetTool, not a control library. Its package manifest references the reviewed commit in the original repository; the project file still lists 0.2.4, so that file alone does not establish the published version. MIT source license, no license field in the reviewed package manifest. Source and package reference only; no process inspected, software installed, delivery components or assets adopted.

[NuGet tool 0.3.0](https://www.nuget.org/packages/GummyCat/0.3.0) · [Project file at package commit](https://github.com/kevingosse/GummyCat/blob/472265d1c555c621a2b44519187e6b64a5716120/src/GummyCat/GummyCat.csproj) · [MIT license](https://github.com/kevingosse/GummyCat/blob/472265d1c555c621a2b44519187e6b64a5716120/LICENSE)

## Wasabi Wallet

**Desktop application · Avalonia architecture source reference**

The separate Fluent Desktop and Fluent projects contain the desktop host, UI, ReactiveUI integration, XAML behaviors and a separate generator. The reviewed current source snapshot centrally uses .NET 11 and Avalonia 11.3.23; the TreeDataGrid dependency is versioned separately. The latest GitHub release found, v2.8.5, predates this commit, so the source is not proof of the exact release contents. The original repository has an MIT license; native and other delivered components were not reviewed. Technical architecture reference only, not a financial-use recommendation or security assessment. No execution or adoption.

[Desktop host](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/WalletWasabi.Fluent.Desktop/WalletWasabi.Fluent.Desktop.csproj) · [UI project](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/WalletWasabi.Fluent/WalletWasabi.Fluent.csproj) · [Central packages](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/Directory.Packages.props) · [Target framework](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/Directory.Build.props) · [MIT license](https://github.com/WalletWasabi/WalletWasabi/blob/b7840895ef1e001dacbba9f8adf5b21cbf12b7b7/LICENSE.md) · [Release v2.8.5](https://github.com/WalletWasabi/WalletWasabi/releases/tag/v2.8.5)

## AvalonStudio

**Historical desktop IDE · .NET 5 · LGPL-3.0 source project**

AvalonStudio separates its desktop host, editor, shell, debugging and extensions. The reviewed studio module targets .NET Standard 2.0 with Avalonia, ReactiveUI and Dock; the desktop host uses .NET 5. The inspected fork points to the same commit as the original from February 21, 2022. Its LGPL-3.0 license makes it a reading reference only for this MIT Casebook. Distinguish it from the separate [AvalonStudio.Shell](#avalonstudio-shell) package. Neither installation nor Avalonia 12 compatibility was verified.

[Desktop host](https://github.com/VitalElement/AvalonStudio/blob/2ee2adbf1772c54531f0d5b0bc96a4789d6b826f/AvalonStudio/AvalonStudio/AvalonStudio.csproj) · [Studio module](https://github.com/VitalElement/AvalonStudio/blob/2ee2adbf1772c54531f0d5b0bc96a4789d6b826f/AvalonStudio/AvalonStudio.Studio/AvalonStudio.Studio.csproj) · [Source license](https://github.com/VitalElement/AvalonStudio/blob/2ee2adbf1772c54531f0d5b0bc96a4789d6b826f/LICENSE.md)

## CefNet.Avalonia

**Historical NuGet package · Chromium integration**

An Avalonia control for the Chromium Embedded Framework (CEF). The reviewed fork project targets Avalonia 0.10.0; the much later package 105.3.22248.142 from September 2022 instead declares Avalonia 0.10.17 or newer and CefNet with the same minimum package version. The fork commit is not established as the package source. Chromium binaries are a separate deliverable; an MIT package label does not establish their complete licensing or security requirements. Historical reference only, not an installation recommendation or evidence of Avalonia 12 compatibility or current browser security.

[NuGet 105.3.22248.142](https://www.nuget.org/packages/CefNet.Avalonia/105.3.22248.142) · [Historical control project](https://github.com/kekekeks/CefNet/blob/6aec26c6e95ad8d9a97a686e0e74163936650948/CefNet.Avalonia/CefNet.Avalonia.csproj) · [Historical demo](https://github.com/kekekeks/CefNet/blob/6aec26c6e95ad8d9a97a686e0e74163936650948/AvaloniaApp/AvaloniaApp.csproj)

## MicroCom

**NuGet package family · Native interop and build tooling · 0.11.7**

MicroCom generates C# interop and C++ headers from interface descriptions (IDL). It is not a visual control. Avalonia 12.2.1 includes an IDL file and the Roslyn generator in its Native project; the central version 0.11.7 also applies to the runtime package. The build import marks the generator reference with `PrivateAssets="all"`, separately from the runtime. This explains part of the platform-facing framework architecture, not an additional dependency that ordinary Avalonia apps should add. Source and package links only; no installation, native runtime or supply-chain verification.

[Runtime 0.11.7](https://www.nuget.org/packages/MicroCom.Runtime/0.11.7) · [Roslyn generator 0.11.7](https://www.nuget.org/packages/MicroCom.CodeGenerator.Roslyn/0.11.7) · [MicroCom source](https://github.com/kekekeks/MicroCom/blob/cd2fa3c89525fbe7b46bd13f9ec8c77bd829e815/README.md) · [Avalonia Native](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/src/Avalonia.Native/Avalonia.Native.csproj) · [Build import](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/build/MicroCOM.props) · [Package versions](https://github.com/AvaloniaUI/Avalonia/blob/f82550b9cd828c89a362de308cf57e433b6f147f/Directory.Packages.props)

## ModelFlow.NET

**NuGet library · version 1.0.2 · data virtualization**

Framework-independent paging library for models and view models. Its separate Avalonia demo includes a TreeDataGrid, ListBox and ComboBox bound to data and loading states. The demo targets .NET 9 and Avalonia 11.1.5 (TreeDataGrid 11.0.2); the NuGet package declares .NET Standard 2.0 and System.Reactive 5.0.0 or later. The reviewed fork matches the original commit, but the 2024 package publication predates it. MIT source license; package contents and Avalonia 12 runtime compatibility have not been verified.

[NuGet 1.0.2](https://www.nuget.org/packages/ModelFlow.NET/1.0.2) · [Library project](https://github.com/ModelFlow-NET/ModelFlow/blob/b58550e859c78204b05e8f836e40726ef4f80ba9/ModelFlow/ModelFlow.csproj) · [Avalonia demo](https://github.com/ModelFlow-NET/ModelFlow/blob/b58550e859c78204b05e8f836e40726ef4f80ba9/ModelFlowDemo/ModelFlowDemo.csproj) · [View](https://github.com/ModelFlow-NET/ModelFlow/blob/b58550e859c78204b05e8f836e40726ef4f80ba9/ModelFlowDemo/Views/MainWindow.axaml)

## PaletteGenerator

**Archived desktop application · .NET 6 · Avalonia 0.10.18**

Extracts colour palettes from images using K-means clustering. Its view combines a file picker, a NumericUpDown for the cluster count, and coloured rectangles for the results. It references Material.Avalonia 2.5.1. MIT source license, historical snapshot; no evidence of Avalonia 12 compatibility or current delivery dependencies. Source reference only.

[Project](https://github.com/wieslawsoltes/PaletteGenerator/blob/501dd42b7a56a5016f4f77a3e65fe592e131d25a/PaletteGenerator/PaletteGenerator.csproj) · [View](https://github.com/wieslawsoltes/PaletteGenerator/blob/501dd42b7a56a5016f4f77a3e65fe592e131d25a/PaletteGenerator/MainView.axaml)

## PackageReferenceEditor

**Archived application · .NET 6 · Avalonia 11.0.0-preview1**

Tool for MSBuild package references in csproj and props files. Its older Avalonia view connects the search path, grouped results, selection and update commands; the base, desktop and web hosts are separate. The framework import is a preview, not a current Avalonia version. MIT source license; no package files, source projects or updates were executed.

[Desktop project](https://github.com/wieslawsoltes/PackageReferenceEditor/blob/32822e8f0a4d0c03df877b21930fc3e5cac20cac/src/PackageReferenceEditor.Desktop/PackageReferenceEditor.Desktop.csproj) · [Avalonia version](https://github.com/wieslawsoltes/PackageReferenceEditor/blob/32822e8f0a4d0c03df877b21930fc3e5cac20cac/build/Avalonia.props) · [View](https://github.com/wieslawsoltes/PackageReferenceEditor/blob/32822e8f0a4d0c03df877b21930fc3e5cac20cac/src/PackageReferenceEditor.Base/Views/MainView.axaml)

## SimpleWavSplitter

**Archived application · .NET 6 · Avalonia 11.0.0-preview1**

Splits multichannel WAV files into individual channels. The shared view exposes file operations, progress and cancellation; event handlers reside in code-behind, not a complete MVVM example. Desktop, console and web entry points are separate. MIT source license, historical reference; no audio was processed and current compatibility was not verified.

[Avalonia version](https://github.com/wieslawsoltes/SimpleWavSplitter/blob/9215ddd2c22fa390871cffb0e5ad9e31b97c5086/build/Avalonia.props) · [View](https://github.com/wieslawsoltes/SimpleWavSplitter/blob/9215ddd2c22fa390871cffb0e5ad9e31b97c5086/src/SimpleWavSplitter.Base/MainView.axaml) · [Code-behind](https://github.com/wieslawsoltes/SimpleWavSplitter/blob/9215ddd2c22fa390871cffb0e5ad9e31b97c5086/src/SimpleWavSplitter.Base/MainView.axaml.cs)

## Svg.Skia SourceGenerators

**Archived build tool · Avalonia 0.10.0-preview5**

Historical Roslyn generator for C# code from SVG. Its .NET Core 3.1 Avalonia demo supplies SVG as AdditionalFiles and references the generator as an analyzer. The XAML view uses a statically generated SKPicture through an image object. The old NuGet demo references 0.1.0-preview6; current package availability and asset licenses are unverified. MIT repository source license, no adoption.

[Avalonia demo](https://github.com/wieslawsoltes/SourceGenerators/blob/dc5e4129624da4dafb425ec18b28b9a54c94c2ac/samples/AvaloniaSample/AvaloniaSample.csproj) · [XAML view](https://github.com/wieslawsoltes/SourceGenerators/blob/dc5e4129624da4dafb425ec18b28b9a54c94c2ac/samples/AvaloniaSample/MainWindow.axaml) · [Generator](https://github.com/wieslawsoltes/SourceGenerators/blob/dc5e4129624da4dafb425ec18b28b9a54c94c2ac/src/Svg.Skia.SourceGenerator/Svg.Skia.SourceGenerator.csproj)

## Artemis RGB

**External application · .NET 10 · Avalonia 11.3.10**

Configurable RGB lighting for supported peripherals. The old community fork uses WPF on .NET 5; the current upstream separates platform-specific hosts from shared Avalonia UI and ReactiveUI. The upstream source pins package versions centrally. PolyForm Noncommercial 1.0.0, not MIT: external architecture reference only, no code or asset adoption. Hardware, plugin behaviour and runtime were not tested.

[Upstream project](https://github.com/Artemis-RGB/Artemis) · [UI project](https://github.com/Artemis-RGB/Artemis/blob/30eb23f302765cf643c886f7c95de9c15307f164/src/Artemis.UI/Artemis.UI.csproj) · [Package versions](https://github.com/Artemis-RGB/Artemis/blob/30eb23f302765cf643c886f7c95de9c15307f164/src/Directory.Packages.props) · [License](https://github.com/Artemis-RGB/Artemis/blob/30eb23f302765cf643c886f7c95de9c15307f164/LICENSE)

## Calc (PBoleander)

**Historical example application · .NET 6 · Avalonia 0.10.18**

A calculator with XAML key bindings and commands for entering numbers. The source project also uses a historical nightly version of Material.Avalonia. No current release or license file was found in the reviewed upstream tree; external source reference only, with no adoption. No execution or current compatibility was tested.

[Project file](https://github.com/PBoleander/Calc/blob/5787104bb53a5da1a356923bba4d7cace84e3341/Calc.csproj) · [View](https://github.com/PBoleander/Calc/blob/5787104bb53a5da1a356923bba4d7cace84e3341/Views/MainWindow.axaml)

## Caly PDF Reader

**Desktop application · Alpha · Release 0.5.1.0 · Avalonia 12.2.1 (source revision)**

A PDF reader whose current upstream combines .NET 10, Avalonia 12.2.1, SkiaSharp and CommunityToolkit.Mvvm. The 3D view lives in a separate Avalonia control project. The older 2024 community fork was GPL-3.0 licensed and used Avalonia 11.1.0-beta1; the MIT license applies to the newer upstream source revision linked here. The release and later source commit are distinct. No PDF processing, rendering, plugin or security testing, and no third-party deliverables adopted.

[Release 0.5.1.0](https://github.com/CalyPdf/CalyPdf/releases/tag/0.5.1.0) · [Core project](https://github.com/CalyPdf/CalyPdf/blob/8b33709a84bc737593e376eba34f64c47933a88a/Caly.Core/Caly.Core.csproj) · [3D control](https://github.com/CalyPdf/CalyPdf/blob/8b33709a84bc737593e376eba34f64c47933a88a/Caly.3d/Caly.Scene3D.Avalonia/Caly.Scene3D.Avalonia.csproj) · [License](https://github.com/CalyPdf/CalyPdf/blob/8b33709a84bc737593e376eba34f64c47933a88a/LICENSE)

## dotnet-counters-ui

**Historical diagnostics tool · Alpha · .NET 6 · Avalonia 0.10.17**

A graphical interface for observing .NET counters. The example combines an OxyPlot PlotView with a bound DataGrid and GridSplitter. The original alpha release dates from 2022; the upstream commit reviewed from 2023 still uses the older Avalonia version. MIT source license. No process monitoring, installation or Avalonia 12 compatibility was tested.

[Alpha release](https://github.com/kkokosa/dotnet-counters-ui/releases/tag/v0.1.0-alpha) · [Project](https://github.com/kkokosa/dotnet-counters-ui/blob/16fca237a21c9b7e0fbf00f098350c7d5ed561cd/src/dotnet-counters-ui/dotnet-counters-ui/dotnet-counters-ui.csproj) · [Graph view](https://github.com/kkokosa/dotnet-counters-ui/blob/16fca237a21c9b7e0fbf00f098350c7d5ed561cd/src/dotnet-counters-ui/dotnet-counters-ui/Views/CounterGraph.axaml)

## dotnet-heapview

**.NET tool · NuGet 1.1.111 · Desktop heap analysis**

The desktop viewer displays managed heap dumps using a shared data model. Published tool 1.1.111 identifies a .NET 10/Avalonia 12.1.2 source revision; the newer upstream commit uses .NET 11 and Avalonia 12.2.1. The old community fork uses .NET 7/Avalonia 11.0.2. Desktop, web viewer and separately packaged MCP server are distinct entry points upstream. MIT source license; no tool installation, heap dumps, actual data flows or MCP permissions tested.

[NuGet 1.1.111](https://www.nuget.org/packages/dotnet-heapview/1.1.111) · [Package source revision](https://github.com/1hub/dotnet-heapview/blob/06d803c2472e8285a50da4701ca9a6681e59852c/src/OneHub.Tools.HeapView/OneHub.Tools.HeapView.csproj) · [Newer desktop source](https://github.com/1hub/dotnet-heapview/blob/c0fd228adb83e0a95d91e48970fc6b6c28fd56fa/src/OneHub.Tools.HeapView/OneHub.Tools.HeapView.csproj) · [Shared architecture](https://github.com/1hub/dotnet-heapview/blob/c0fd228adb83e0a95d91e48970fc6b6c28fd56fa/README.md)

## FITS-Rating-Tool

**Historical desktop application · Prerelease 0.1.0 · .NET 6 / Avalonia 0.10.11**

A viewer for astronomical FITS files with automated grading and export. The original and older community fork use Avalonia, DataGrid and ReactiveUI; the reviewed original source lists Windows runtime identifiers. GPL-3.0: external reference only, no code or assets adopted. FITS processing and Avalonia 12 compatibility were not tested.

[Original release](https://github.com/TheCyberBrick/FITS-Rating-Tool/releases/tag/v0.1.0) · [GUI project](https://github.com/TheCyberBrick/FITS-Rating-Tool/blob/f456d2a66f648d09de8b2a45e2bb36386331cc50/GuiApp/GuiApp.csproj) · [License](https://github.com/TheCyberBrick/FITS-Rating-Tool/blob/f456d2a66f648d09de8b2a45e2bb36386331cc50/COPYING)

## GPU Reshape

**Diagnostics application · Release v0.9.0-beta2 · .NET 8 / Avalonia 11.1.1 (source)**

The studio of a GPU instrumentation project uses TreeDataGrid, AvaloniaEdit, Dock and GraphControl, among other components. The older fork used .NET 5/Avalonia 0.10.22; the reviewed original uses .NET 8/Avalonia 11.1.1. The root license contains MIT text, but GitHub classifies the overall project as NOASSERTION; delivered dependencies were not assessed. Source reference only, no instrumentation or execution.

[Original release](https://github.com/GPUOpen-Tools/GPU-Reshape/releases/tag/v0.9.0-beta2) · [Studio project](https://github.com/GPUOpen-Tools/GPU-Reshape/blob/e1d747a5660d38dfbcad5f987c68fe2da8db2733/Source/UIX/Studio/Studio.csproj) · [Root license](https://github.com/GPUOpen-Tools/GPU-Reshape/blob/e1d747a5660d38dfbcad5f987c68fe2da8db2733/License.md)

## ILSpy

**Desktop development tool · Release 11.3 · .NET 10 / Avalonia 12.2.1**

The cross-platform .NET decompiler has an Avalonia interface with an assembly tree, search view and text editor. Both release 11.3 and the newer central package list specify Avalonia 12.2.1. MIT source license. Reference only; no decompiler installed, assemblies analyzed, plugins or delivered components adopted.

[Release 11.3](https://github.com/icsharpcode/ILSpy/releases/tag/v11.3) · [Release package versions](https://github.com/icsharpcode/ILSpy/blob/v11.3/Directory.Packages.props) · [Desktop project](https://github.com/icsharpcode/ILSpy/blob/822183c2b55bc54a191725de212b3435653175ca/ILSpy/ILSpy.csproj) · [MIT license](https://github.com/icsharpcode/ILSpy/blob/822183c2b55bc54a191725de212b3435653175ca/LICENSE)

## LightBulb

**Windows desktop application · Release 2.7.3 · Avalonia 12.1.4**

Adjusts screen gamma according to the time of day. The Avalonia interface includes settings, hotkeys and a dashboard; platform integration is separate. Release 2.7.3 targets .NET 10 for Windows/Avalonia 12.1.4; the newer original source targets .NET 11 for Windows/Avalonia 12.2.1. The older community fork uses Avalonia 11.0.9. MIT source license. No screen control, installation or distribution assessment.

[Release 2.7.3](https://github.com/Tyrrrz/LightBulb/releases/tag/2.7.3) · [Release package list](https://github.com/Tyrrrz/LightBulb/blob/2.7.3/Directory.Packages.props) · [Newer source](https://github.com/Tyrrrz/LightBulb/blob/b75b866d37103c66e3ac9c59bc47cc7ba964b2ed/Directory.Packages.props) · [MIT license](https://github.com/Tyrrrz/LightBulb/blob/b75b866d37103c66e3ac9c59bc47cc7ba964b2ed/License.txt)

## QuestPDF Previewer

**Historical .NET tool · source version 2022.6.0 · .NET 6 / Avalonia 0.10.10**

The former QuestPDF preview tool provides an Avalonia desktop interface for PDF previews. Its project file defines a standalone .NET tool (`questpdf-previewer`), not an embeddable PDF control. That historical source declares MIT; the newer QuestPDF 2026.9.2 PDF library uses its own Community/Professional/Enterprise license terms. Historical source reference, not an installation recommendation. No package adopted, delivered dependencies audited or runtime tested.

[Historical Previewer project](https://github.com/wieslawsoltes/QuestPDF/blob/b87e8d5d4e47325d7843931ef00a394c368e810f/QuestPDF.Previewer/QuestPDF.Previewer.csproj) · [Historical MIT declaration](https://github.com/wieslawsoltes/QuestPDF/blob/b87e8d5d4e47325d7843931ef00a394c368e810f/LICENSE) · [Newer license terms](https://github.com/QuestPDF/QuestPDF/blob/051e96ce8660c966476e49d04a540dec1218035b/LICENSE.md)

## AvaloniaInside.Shell

**Historical NuGet package · 1.3.3 · .NET 8/9/10 · Avalonia 11.3.12 (discontinued)**

The library organizes pages using `ShellView`, `Host`, `Route` and a URI-based `INavigator` interface. Its example shows grouped tabs, modal routes and a size-dependent side menu in XAML. The older community fork 1.0.0 used .NET 6/Avalonia 11.0.0. The published MIT package 1.3.3 declares Avalonia, Avalonia.Diagnostics and FluentTheme 11.3.12 dependencies; the associated source explicitly uses unstable private Avalonia APIs. The maintainers discontinued development and recommend the native Avalonia 12 navigation controls, including `ContentPage`, `NavigationPage`, `TabbedPage` and `DrawerPage`. For existing applications this is a historical migration and architecture reference, not a recommendation for new installations. No runtime, Avalonia 12 compatibility or delivered-license testing, and no adoption.

[NuGet 1.3.3](https://www.nuget.org/packages/AvaloniaInside.Shell/1.3.3) · [Package source project](https://github.com/AvaloniaInside/Shell/blob/cbcd48cddb2fc16ff13b00ee2db01296fcc14c33/src/AvaloniaInside.Shell/AvaloniaInside.Shell.csproj) · [Example view](https://github.com/AvaloniaInside/Shell/blob/e8556b030e981bef47533ecf66b9b3b9cdd7559d/src/Example/ShellExample/ShellExample/Views/MainView.axaml) · [Discontinuation and migration](https://github.com/AvaloniaInside/Shell/blob/e8556b030e981bef47533ecf66b9b3b9cdd7559d/README.md) · [Native navigation in Avalonia](https://github.com/AvaloniaUI/Avalonia/pull/20794)

## SourceGit

**Standalone desktop software · release 2026.26 · .NET 10 / Avalonia 11.3.22**

Git client for Windows, macOS and Linux. The reviewed release-commit `CommitDetail.axaml` demonstrates typed bindings, separation of commit information and changes, and a bounded change list. The older community fork 8.4 uses .NET 8 and Avalonia 11.0.10. The upstream source repository declares MIT and the release references additional components including AvaloniaEdit and provider SDKs. No third-party software was run; delivered dependencies, assets, network traffic and Avalonia 12 compatibility were not audited. Not a NuGet control and no adoption.

[Release 2026.26](https://github.com/sourcegit-org/sourcegit/releases/tag/v2026.26) · [Reviewed project file](https://github.com/sourcegit-org/sourcegit/blob/50d7101d461be04c6871f8fbe9a2ed53c7633689/src/SourceGit.csproj) · [Commit detail view](https://github.com/sourcegit-org/sourcegit/blob/50d7101d461be04c6871f8fbe9a2ed53c7633689/src/Views/CommitDetail.axaml) · [MIT license](https://github.com/sourcegit-org/sourcegit/blob/50d7101d461be04c6871f8fbe9a2ed53c7633689/LICENSE)

## Syndiesis

**Standalone desktop software · release 1.2.3 (2025) · .NET 9 / Avalonia 11.3.0**

Visualizes C# and Visual Basic syntax and semantic information through Roslyn 4.14.0 and an AvaloniaEdit-based code editor. The main view shows how CodeEditor, GridSplitter and analysis views are connected. The older fork 1.1.0 used .NET 8/Avalonia 11.0.10 and Roslyn 4.9.2. Both reviewed source revisions contain an MIT license. Historical architecture and UI source reference, not an embeddable NuGet control; current maintenance, Avalonia 12 compatibility, runtime and delivered-license compliance are not verified. No adoption.

[Release 1.2.3](https://github.com/Rekkonnect/Syndiesis/releases/tag/v1.2.3) · [Reviewed project file](https://github.com/Rekkonnect/Syndiesis/blob/41236a7bef017a3a464d87a5fa16f060083b87a1/Syndiesis/Syndiesis.csproj) · [Main view](https://github.com/Rekkonnect/Syndiesis/blob/41236a7bef017a3a464d87a5fa16f060083b87a1/Syndiesis/Views/MainView.axaml) · [MIT license](https://github.com/Rekkonnect/Syndiesis/blob/41236a7bef017a3a464d87a5fa16f060083b87a1/LICENSE)

## PrintingTools

**NuGet packages · 0.1.0-alpha.1 (prerelease) · .NET 10 / Avalonia 11.3.6**

Separates print preview and pagination from platform print services: `PrintingTools` registers platform adapters, while `PrintingTools.UI` supplies page setup and preview windows. The reviewed XAML separates page navigation, printer selection, PDF export and print. The release includes additional Windows, macOS and Linux packages; the source repository declares MIT. Both NuGet IDs were confirmed at the stated version. No print job, native platform, Avalonia 12 compatibility or delivered-license test; no adoption.

[NuGet PrintingTools](https://www.nuget.org/packages/PrintingTools/0.1.0-alpha.1) · [NuGet UI](https://www.nuget.org/packages/PrintingTools.UI/0.1.0-alpha.1) · [Release](https://github.com/wieslawsoltes/PrintingTools/releases/tag/v0.1.0-alpha.1) · [Preview window](https://github.com/wieslawsoltes/PrintingTools/blob/c96de6e424974d65a8c0037d71137f31582dbd56/src/PrintingTools.UI/Controls/PrintPreviewWindow.axaml) · [Versions](https://github.com/wieslawsoltes/PrintingTools/blob/c96de6e424974d65a8c0037d71137f31582dbd56/Directory.Packages.props) · [MIT license](https://github.com/wieslawsoltes/PrintingTools/blob/c96de6e424974d65a8c0037d71137f31582dbd56/LICENSE)

## NativeMessageBox

**NuGet package · 12.0.0 · .NET 8 wrapper / Avalonia 12.0.0 sample (.NET 10)**

Managed .NET wrapper for native message dialogs, rather than a pure Avalonia control library. The reviewed sample binds a button to `ShowNativeDialogCommand`; native implementation and host integration are separate layers. The release asset and official NuGet version index confirm 12.0.0; the source declares MIT. The package uses platform-specific native libraries. Runtime behavior, delivered components and platform support were not audited; no adoption.

[NuGet 12.0.0](https://www.nuget.org/packages/NativeMessageBox/12.0.0) · [Release](https://github.com/wieslawsoltes/NativeMessageBox/releases/tag/v12.0.0) · [Wrapper project](https://github.com/wieslawsoltes/NativeMessageBox/blob/9dad4fa659b8a11b39bcc2c5f33fb94f98a790ee/src/dotnet/NativeMessageBox/NativeMessageBox.csproj) · [Sample view](https://github.com/wieslawsoltes/NativeMessageBox/blob/9dad4fa659b8a11b39bcc2c5f33fb94f98a790ee/samples/CrossPlatformSample/NativeMessageBox.CrossPlatformSample/Views/MainView.axaml) · [MIT license](https://github.com/wieslawsoltes/NativeMessageBox/blob/9dad4fa659b8a11b39bcc2c5f33fb94f98a790ee/LICENSE)

## ProEdit

**NuGet packages · 0.1.0 · .NET 10 / Avalonia 12.0.5**

Modular document editing with separate layout/rendering and Avalonia controls. The reviewed sample shows `ProEditDocumentViewer` and `ProEditDocumentEditor`, document and zoom bindings, and read-only state. `FlowDocumentView` includes styled properties for its document and zoom. Two specific Avalonia NuGets are confirmed; the release source differs from the later main commit. MIT is declared in the source repository; external subprojects and delivered transitives were not audited. No runtime, format compatibility, collaboration, printing or security claim; no adoption.

[NuGet viewer/editor](https://www.nuget.org/packages/ProEdit.Controls.Skia.Avalonia/0.1.0) · [NuGet FlowDocument](https://www.nuget.org/packages/ProEdit.FlowDocument.Avalonia/0.1.0) · [Release](https://github.com/wieslawsoltes/ProEdit/releases/tag/v0.1.0) · [Sample view](https://github.com/wieslawsoltes/ProEdit/blob/3cc576fe8f33eb60866a341f4f10cf8cd754332e/samples/ProEdit.Controls.Skia.Avalonia.Sample/MainWindow.axaml) · [FlowDocumentView](https://github.com/wieslawsoltes/ProEdit/blob/3cc576fe8f33eb60866a341f4f10cf8cd754332e/src/ProEdit.FlowDocument.Avalonia/FlowDocumentView.cs) · [Versions](https://github.com/wieslawsoltes/ProEdit/blob/3cc576fe8f33eb60866a341f4f10cf8cd754332e/Directory.Packages.props) · [MIT license](https://github.com/wieslawsoltes/ProEdit/blob/3cc576fe8f33eb60866a341f4f10cf8cd754332e/LICENSE)

## LineEditor

**Historical standalone sample software · archived, 2021 · .NET 5 / Avalonia 0.10.0**

Source project for a simple line editor with separate WPF and Avalonia hosts and a shared CanvasViewModel. The historical XAML binds a shape list and properties of the selection, including coordinates and stroke thickness. MIT at the source revision; no NuGet version index found under the project identifier `LineEditor.Avalonia`, no GitHub releases. Not a current control or installation recommendation; no runtime or delivered-license verification and no adoption.

[Project file](https://github.com/wieslawsoltes/LineEditor/blob/41eab87a4a35e90fad760f8c4074d1d8f09b2893/LineEditor.Avalonia/LineEditor.Avalonia.csproj) · [View](https://github.com/wieslawsoltes/LineEditor/blob/41eab87a4a35e90fad760f8c4074d1d8f09b2893/LineEditor.Avalonia/MainWindow.xaml) · [CanvasViewModel](https://github.com/wieslawsoltes/LineEditor/blob/41eab87a4a35e90fad760f8c4074d1d8f09b2893/LineEditor/ViewModels/CanvasViewModel.cs) · [MIT license](https://github.com/wieslawsoltes/LineEditor/blob/41eab87a4a35e90fad760f8c4074d1d8f09b2893/LICENSE.TXT)

## SomeCharts

**Historical library source project · 2022 · .NET 6 / Avalonia 0.10.12**

Older chart renderer with an Avalonia adapter; `AvaloniaGlChartsCanvas` connects its canvas to an OpenGL backend and UI controller. The source README warns that the deferred renderer is broken. The project uses historical prerelease dependencies; MIT is declared in the source, no GitHub releases and no NuGet version index found under `SomeChartsUiAvalonia`. No current maintenance guarantee, runtime or delivered-license validation, and no adoption.

[Source project](https://github.com/wieslawsoltes/SomeCharts/blob/f4f9cc61500a46418875f6b6f0107f079083d383/SomeChartsUiAvalonia/SomeChartsUiAvalonia.csproj) · [OpenGL canvas](https://github.com/wieslawsoltes/SomeCharts/blob/f4f9cc61500a46418875f6b6f0107f079083d383/SomeChartsUiAvalonia/src/controls/opengl/AvaloniaGlChartsCanvas.cs) · [README](https://github.com/wieslawsoltes/SomeCharts/blob/f4f9cc61500a46418875f6b6f0107f079083d383/README.md) · [MIT license](https://github.com/wieslawsoltes/SomeCharts/blob/f4f9cc61500a46418875f6b6f0107f079083d383/LICENSE)


## ColorBlender

**Historical NuGet package · 0.2.0 · archived**

Build palettes and combine colors: the historical Avalonia sample uses its own `ColorBlender` control. Published package `Avalonia.Controls.ColorBlender` 0.2.0 declares Avalonia 0.7.0, while the much later archived source uses 11.0.0-preview1. MIT source license; the examined package manifest has no SPDX license expression. Treat the package and later source as separate references, not as evidence of Avalonia 12 compatibility. No adoption or runtime test.

[NuGet 0.2.0](https://www.nuget.org/packages/Avalonia.Controls.ColorBlender/0.2.0) · [Sample XAML](https://github.com/wieslawsoltes/ColorBlender/blob/b96ca46caa7c4888bcc5be983ccdd45e352eab5e/samples/ColorBlenderAvalonia/MainWindow.axaml) · [Source dependency](https://github.com/wieslawsoltes/ColorBlender/blob/b96ca46caa7c4888bcc5be983ccdd45e352eab5e/build/Avalonia.props) · [MIT source license](https://github.com/wieslawsoltes/ColorBlender/blob/b96ca46caa7c4888bcc5be983ccdd45e352eab5e/LICENSE.TXT)


## ReactiveGenerator

**NuGet developer tool · 0.12.0 · Avalonia sample 11.2.2/.NET 9**

A Roslyn source generator for property-change notifications using INotifyPropertyChanged or ReactiveUI, not a UI control. The Avalonia sample binds generated properties. Release 0.12.0 matches the inspected original source, and the package declares MIT. Check C# language version and generator/IDE compatibility before use. No installation or delivered-license audit.

[NuGet 0.12.0](https://www.nuget.org/packages/ReactiveGenerator/0.12.0) · [Release](https://github.com/wieslawsoltes/ReactiveGenerator/releases/tag/0.12.0) · [Sample project](https://github.com/wieslawsoltes/ReactiveGenerator/blob/201aa265166865f94d410f6af2e67029ce57ef2d/ReactiveGeneratorDemo/ReactiveGeneratorDemo.csproj) · [Sample XAML](https://github.com/wieslawsoltes/ReactiveGenerator/blob/201aa265166865f94d410f6af2e67029ce57ef2d/ReactiveGeneratorDemo/MainWindow.axaml) · [MIT license](https://github.com/wieslawsoltes/ReactiveGenerator/blob/201aa265166865f94d410f6af2e67029ce57ef2d/LICENSE.TXT)


## ReactiveHistory

**Historical NuGet package · 0.10.7 · archived**

Reactive undo/redo history for .NET. Release 0.10.7 (2021) declares System.Reactive 5.0.0, and the original UI sample used Avalonia 0.10.7. The later archived branch contains a .NET 6 sample targeting Avalonia 11.0.0-preview1. Source and package declare MIT; this is a state library, not an Avalonia control. Historical architecture reference, no current compatibility guarantee.

[NuGet 0.10.7](https://www.nuget.org/packages/ReactiveHistory/0.10.7) · [Release](https://github.com/wieslawsoltes/ReactiveHistory/releases/tag/0.10.7) · [Release Avalonia version](https://github.com/wieslawsoltes/ReactiveHistory/blob/7414905f13684cca76bbc619e605c2ba6c3b279f/build/Avalonia.props) · [Later sample view](https://github.com/wieslawsoltes/ReactiveHistory/blob/5328d70aff0ca332a88803d37be4efb381082074/samples/ReactiveHistorySample.Base/Views/MainView.axaml) · [MIT license](https://github.com/wieslawsoltes/ReactiveHistory/blob/5328d70aff0ca332a88803d37be4efb381082074/LICENSE.TXT)


## TypefaceUtil

**Typeface tools · release 11.2.0 · .NET 8 / Avalonia 11.2.0**

Inspect OpenType typefaces through an Avalonia desktop UI using Skia. `TypefaceUtil.OpenType` 11.2.0 is a separate MIT library; the GitHub release also supplies standalone desktop archives. The later default branch and release are distinct commits, both inspected UI project versions use Avalonia 11.2.0. No execution, package adoption or font/asset license audit.

[NuGet OpenType 11.2.0](https://www.nuget.org/packages/TypefaceUtil.OpenType/11.2.0) · [Release and desktop archives](https://github.com/wieslawsoltes/TypefaceUtil/releases/tag/11.2.0) · [Release UI project](https://github.com/wieslawsoltes/TypefaceUtil/blob/57afe38aa262dd7e348a7f17113e0fd158fc620b/src/TypefaceUtilAvalonia.Base/TypefaceUtilAvalonia.Base.csproj) · [Later sample view](https://github.com/wieslawsoltes/TypefaceUtil/blob/10b646285e7d26e55e63e6f33d4de1fac870c36d/src/TypefaceUtilAvalonia.Base/Views/MainView.axaml) · [MIT license](https://github.com/wieslawsoltes/TypefaceUtil/blob/10b646285e7d26e55e63e6f33d4de1fac870c36d/LICENSE.TXT)


## dxfinspect

**Archived desktop application · release 0.1.0 · .NET 9 / Avalonia 11.2.3**

Inspect DXF files using a tree and document view. The release and later archived branch use Avalonia 11.2.3 and TreeDataGrid 11.1.0; the release provides standalone desktop archives, not evidence of a NuGet control. MIT source license. No DXF execution, delivered-dependency audit or code adoption.

[Release 0.1.0](https://github.com/wieslawsoltes/dxfinspect/releases/tag/0.1.0) · [Release dependency list](https://github.com/wieslawsoltes/dxfinspect/blob/0dd36cf2408d36f8e138539527e5553af6b93f13/Directory.Packages.props) · [UI source](https://github.com/wieslawsoltes/dxfinspect/blob/116ac8b534fe977d38563e8bf4b6be6ab9a0cbe0/src/dxfInspect/Views/DxfMainView.axaml) · [MIT license](https://github.com/wieslawsoltes/dxfinspect/blob/116ac8b534fe977d38563e8bf4b6be6ab9a0cbe0/LICENSE.TXT)


## Trace

**External desktop application · GPL-3.0 · source .NET 8/Avalonia 11.2.0**

Converts bitmaps to vector graphics using `BitmapToVector`, with Avalonia settings and result views. The newer inspected source is not the historical desktop release 0.2.0. **GPL-3.0**, external source reference only; no example code, assets or delivered components adopted into the MIT Casebook. No installation or runtime check.

[Historical release](https://github.com/wieslawsoltes/Trace/releases/tag/0.2.0) · [UI source project](https://github.com/wieslawsoltes/Trace/blob/95ce581af25349b2b6e434cc51d9eea3cabf3ee3/src/TraceGui.Base/TraceGui.Base.csproj) · [Avalonia version](https://github.com/wieslawsoltes/Trace/blob/95ce581af25349b2b6e434cc51d9eea3cabf3ee3/Directory.Build.props) · [GPL-3.0 license](https://github.com/wieslawsoltes/Trace/blob/95ce581af25349b2b6e434cc51d9eea3cabf3ee3/LICENSE)


## InpcFieldGenerator

**NuGet developer tool · 1.0.0-alpha.2 · Avalonia sample 11.1.3**

Incremental source generator for INotifyPropertyChanged in ReactiveUI view models. The .NET 10 example uses C# 14 `field` and Avalonia 11.1.3. The generator and abstractions are separate MIT NuGet packages; the release tag matches the inspected source. Alpha version; check generator/compiler compatibility separately. No adoption, execution, or delivered-license audit.

[Generator on NuGet](https://www.nuget.org/packages/InpcFieldGenerator/1.0.0-alpha.2) · [Abstractions on NuGet](https://www.nuget.org/packages/InpcFieldGenerator.Abstractions/1.0.0-alpha.2) · [Release](https://github.com/wieslawsoltes/InpcFieldGenerator/releases/tag/v1.0.0-alpha.2) · [Avalonia sample](https://github.com/wieslawsoltes/InpcFieldGenerator/blob/849dece30341223ab549e1feb2fcbbc22def1b0d/samples/ReactiveUiSample/ReactiveUiSample.csproj) · [Sample XAML](https://github.com/wieslawsoltes/InpcFieldGenerator/blob/849dece30341223ab549e1feb2fcbbc22def1b0d/samples/ReactiveUiSample/Views/MainWindow.axaml) · [MIT license](https://github.com/wieslawsoltes/InpcFieldGenerator/blob/849dece30341223ab549e1feb2fcbbc22def1b0d/LICENSE)


## Functional CRM

**Archived example application · C# 14 / .NET 10 / Avalonia 11.1.3**

Beyond its console examples, Csharp14Demos includes a CRM interface with a DataGrid, search filter, and commands for editing, importing, and undoing changes. The sample combines the `FunctionalExtensions` library with Avalonia and ReactiveUI. Its project manifest specifies `FunctionalExtensions.TypeClasses` 0.1.0, but no published NuGet version was found in the official package index. MIT source license; external source reference only, no adoption or execution.

[Reviewed CRM project](https://github.com/wieslawsoltes/Csharp14Demos/blob/bc173f7eb46b1d800e23f675aee3c80b41c7d018/FunctionalExtensions.CrmSample/FunctionalExtensions.CrmSample.csproj) · [View with bindings](https://github.com/wieslawsoltes/Csharp14Demos/blob/bc173f7eb46b1d800e23f675aee3c80b41c7d018/FunctionalExtensions.CrmSample/Views/MainWindow.axaml) · [MIT license](https://github.com/wieslawsoltes/Csharp14Demos/blob/bc173f7eb46b1d800e23f675aee3c80b41c7d018/LICENSE)


## DisposableGenerator

**NuGet development tool · 1.0.0 · Avalonia 12.1.0 / ReactiveUI 24**

An incremental C# source generator for explicit resource ownership: owned and borrowed `IDisposable`/`IAsyncDisposable` resources are annotated separately. The .NET 10 sample illustrates inheritance across ReactiveUI view models and ownership of child view models. The MIT package targets netstandard2.0; the verified release's nuspec declares no package dependencies. The generator is not an Avalonia control. No package adoption, execution, or shipped-license verification.

[NuGet 1.0.0](https://www.nuget.org/packages/DisposableGenerator/1.0.0) · [Release](https://github.com/wieslawsoltes/DisposableGenerator/releases/tag/v1.0.0) · [Avalonia/ReactiveUI sample](https://github.com/wieslawsoltes/DisposableGenerator/blob/db8fa2bc01b0d1f31168ca05f4340c7e7a237536/samples/DisposableGenerator.AvaloniaReactiveUI.Sample/README.md) · [MIT license](https://github.com/wieslawsoltes/DisposableGenerator/blob/db8fa2bc01b0d1f31168ca05f4340c7e7a237536/LICENSE)


## DxfToCSharp

**Desktop tool and NuGet packages · 1.0.0-beta.9 · .NET 9 / Avalonia 11.3.4**

Converts DXF into C# and provides DXF/code editors and configuration options in an Avalonia desktop window. Core, Compilation, and a CLI tool are published separately. All three beta.9 packages declare MIT and the same release revision; the later default branch is a different revision. The interface also explicitly offers “Compile & Run”; do not execute unreviewed external code. Not a control package; no execution, package adoption, or complete shipped-license verification.

[Core on NuGet](https://www.nuget.org/packages/DxfToCSharp.Core/1.0.0-beta.9) · [Compilation on NuGet](https://www.nuget.org/packages/DxfToCSharp.Compilation/1.0.0-beta.9) · [Tool on NuGet](https://www.nuget.org/packages/DxfToCSharp.Tool/1.0.0-beta.9) · [Beta.9 release](https://github.com/wieslawsoltes/DxfToCSharp/releases/tag/v1.0.0-beta.9) · [Release package list](https://github.com/wieslawsoltes/DxfToCSharp/blob/17b2cd25c599b51c040b1900538a39034dcea17d/Directory.Packages.props) · [Later desktop view](https://github.com/wieslawsoltes/DxfToCSharp/blob/6322f2c62c45852c6a1fa4b4218aa9a1eef9bf55/src/DxfToCSharp/MainWindow.axaml) · [MIT license](https://github.com/wieslawsoltes/DxfToCSharp/blob/6322f2c62c45852c6a1fa4b4218aa9a1eef9bf55/LICENSE)


## HackerNews

**External example application · source revision .NET 8 / Avalonia 11.2.0**

A Hacker News reader with shared Avalonia views and separate desktop, browser, Android, and iOS entry points. The main view connects `SplitView`, navigation, and bound view models; project files declare CommunityToolkit.Mvvm and different Avalonia platform packages. No GitHub release was found at the reviewed revision. MIT source license; distinct from the author's SwiftUI watch reader. No installation or platform/asset license verification.

[Shared UI project](https://github.com/wieslawsoltes/HackerNews/blob/bf52e14dcdb999f7164af299a7e0ff5c8486d9c9/HackerNews/HackerNews.csproj) · [Main view](https://github.com/wieslawsoltes/HackerNews/blob/bf52e14dcdb999f7164af299a7e0ff5c8486d9c9/HackerNews/Views/MainView.axaml) · [Version properties](https://github.com/wieslawsoltes/HackerNews/blob/bf52e14dcdb999f7164af299a7e0ff5c8486d9c9/Directory.Build.props) · [MIT license](https://github.com/wieslawsoltes/HackerNews/blob/bf52e14dcdb999f7164af299a7e0ff5c8486d9c9/LICENSE.md)


## PackagingTools

**Desktop tool and NuGet packages · 12.0.0 · .NET 10 / Avalonia 12.0.0**

A cross-platform packaging workspace with a setup wizard, project configuration and dashboard. Its desktop project is not itself a NuGet package; separate Core, platform engines, CLI, SDK and Plugins packages are published. All seven package manifests declare MIT and the same release commit. The older 11.x badge in the README is not the actual app dependency. Installer signing and distribution are outside the Casebook's tested scope; no package adoption, execution, or shipped-license audit.

[Release v12.0.0](https://github.com/wieslawsoltes/PackingingTools/releases/tag/v12.0.0) · [Core](https://www.nuget.org/packages/PackagingTools.Core/12.0.0) · [Windows engine](https://www.nuget.org/packages/PackagingTools.Core.Windows/12.0.0) · [macOS engine](https://www.nuget.org/packages/PackagingTools.Core.Mac/12.0.0) · [Linux engine](https://www.nuget.org/packages/PackagingTools.Core.Linux/12.0.0) · [CLI](https://www.nuget.org/packages/PackagingTools.Cli/12.0.0) · [SDK](https://www.nuget.org/packages/PackagingTools.Sdk/12.0.0) · [Plugins](https://www.nuget.org/packages/PackagingTools.Plugins/12.0.0) · [App manifest](https://github.com/wieslawsoltes/PackingingTools/blob/a93df191dbabfce7cc97e8c5f037d09e2408eb34/src/PackagingTools.App/PackagingTools.App.csproj) · [MIT license](https://github.com/wieslawsoltes/PackingingTools/blob/a93df191dbabfce7cc97e8c5f037d09e2408eb34/LICENSE)


## wrpc

**Archived external application and beta NuGet packages · .NET 8 / Avalonia 11.0.10**

A graphical interface for an existing Wasabi Wallet RPC endpoint, with shared compiled XAML bindings and separate desktop, browser, Android and iOS hosts. The two NuGet packages are 1.0.0-beta1; their repository commit differs from both the release tag and the later archived source (manifest beta2). The source is MIT, but the inspected nuspec files lack a license declaration. This is a historical UI architecture reference, not wallet setup or transaction advice; no package installation, network access, or security/runtime verification.

[Core on NuGet](https://www.nuget.org/packages/wrpc.core/1.0.0-beta1) · [UI on NuGet](https://www.nuget.org/packages/wrpc.ui/1.0.0-beta1) · [Historical release](https://github.com/wieslawsoltes/wrpc/releases/tag/1.0.0-beta1) · [Later shared UI project](https://github.com/wieslawsoltes/wrpc/blob/1d590eab35300c1aefa6ab9bafdab7ddb7ed51f2/wrpc.ui/wrpc.ui.csproj) · [Source version properties](https://github.com/wieslawsoltes/wrpc/blob/1d590eab35300c1aefa6ab9bafdab7ddb7ed51f2/Directory.Build.props) · [MIT source license](https://github.com/wieslawsoltes/wrpc/blob/1d590eab35300c1aefa6ab9bafdab7ddb7ed51f2/LICENSE.txt)


## XmlParser Diagnostics

**Archived example application · .NET 5 / Avalonia 0.10.0**

The experimental XML-parser repository contains a separate diagnostic window with a bound TreeView, a GridSplitter and inspection of selected-node attributes. It uses old Avalonia APIs; review the current control and binding references before adapting the idea. No GitHub release found. The identically named XMLParser NuGet entry could not be tied to this repository; it is not presented as this application's package. MIT source license; no code or font assets adopted.

[Diagnostics project](https://github.com/wieslawsoltes/XmlParser/blob/cc27a3cf8857d6fe86ae9179d0971140403bcb1b/XmlParser.Diagnostics/XmlParser.Diagnostics.csproj) · [Window XAML](https://github.com/wieslawsoltes/XmlParser/blob/cc27a3cf8857d6fe86ae9179d0971140403bcb1b/XmlParser.Diagnostics/MainWindow.axaml) · [MIT license](https://github.com/wieslawsoltes/XmlParser/blob/cc27a3cf8857d6fe86ae9179d0971140403bcb1b/LICENSE.TXT)

## netcoredbg-mcp

**External development and testing tool · 0.23.17 · Python 3.10+ / Windows UI Automation**

An MCP server combining the .NET debugger `netcoredbg`, the Debug Adapter Protocol and Windows UI Automation. The included C# fixture is particularly relevant to Avalonia developers: it uses .NET 8, Avalonia 11.2.7 and distinct `AutomationProperties.AutomationId` values for locating UI elements. The reviewed release is available on GitHub and PyPI. The newer repository revision contains further changes. This is not an Avalonia control or evidence of native GUI automation on Linux or macOS. Debugging and UI automation can observe and change processes, so use only an explicitly authorized isolated test environment. The release source license is MIT; the newer source also lists the PSF license for CPython data. No installation, runtime, permission or shipped-license verification.

[GitHub release v0.23.17](https://github.com/thebtf/netcoredbg-mcp/releases/tag/v0.23.17) · [PyPI 0.23.17](https://pypi.org/project/netcoredbg-mcp/0.23.17/) · [Avalonia smoke fixture](https://github.com/thebtf/netcoredbg-mcp/blob/0532ba3b77daf7b1604d86d54c91b7a05a0d7e50/tests/fixtures/AvaloniaSmokeApp/AvaloniaSmokeApp.csproj) · [Release manifest](https://github.com/thebtf/netcoredbg-mcp/blob/0532ba3b77daf7b1604d86d54c91b7a05a0d7e50/pyproject.toml) · [Release license](https://github.com/thebtf/netcoredbg-mcp/blob/0532ba3b77daf7b1604d86d54c91b7a05a0d7e50/LICENSE) · [Newer license file](https://github.com/thebtf/netcoredbg-mcp/blob/1ac94ab49f6ac08d39f6f5ab78813aa76387c733/LICENSE)

## unofficial.mesa.softwarerenderer

**Unofficial native rendering package · 25.3.6.29 · not an Avalonia control**

Software rendering with Mesa for OpenGL/EGL (llvmpipe) and Vulkan (lavapipe). The NuGet meta-package references four separate native RID packages: Linux x64, Windows x64, macOS x64 and macOS ARM64. All five nuspec manifests declare the same verified repository commit. This is a source reference for investigating rendering backends and missing GPU acceleration; installing the package alone does not switch Avalonia to this renderer. The manifests lack a license declaration. The pinned build tree includes Mesa as a submodule; the native binaries, actual runtime compatibility and complete license chain have not been verified. No package adoption, execution or MIT distribution evidence.

[Meta-package on NuGet](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer/25.3.6.29) · [Linux x64](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer.linux-x64/25.3.6.29) · [Windows x64](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer.win-x64/25.3.6.29) · [macOS x64](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer.osx-x64/25.3.6.29) · [macOS ARM64](https://www.nuget.org/packages/unofficial.mesa.softwarerenderer.osx-arm64/25.3.6.29) · [Package source revision](https://github.com/kekekeks/mesa-software-only-builds/blob/e0232f2f3ac2e2f82f7ee717b060c6d3b27a43da/README.md) · [Packaging script](https://github.com/kekekeks/mesa-software-only-builds/blob/e0232f2f3ac2e2f82f7ee717b060c6d3b27a43da/build/pack-nuget.sh)

## changelog-generator

**Historical development tool · .NET 6 · source revision 24 March 2023**

This small console tool by grokys targets AvaloniaUI/Avalonia by default. It compares two Git references through the GitHub API, identifies pull requests through merge messages and groups their titles by labels such as new APIs, bug fixes and platforms. It can help trace older Avalonia changes, but is not a comprehensive change or compatibility audit. The reviewed source uses Octokit 5.0.2 and an older System.CommandLine beta; no releases were found. The license file contains MIT text with unfilled year and copyright holder placeholders. Source reference only: no NuGet publication evidence, installation, execution, code adoption or distribution-license verification. No credentials were used.

[Project](https://github.com/grokys/changelog-generator) · [Reviewed program](https://github.com/grokys/changelog-generator/blob/a27a78f4184a95cf8875c5b989b55d764031521c/changelog-generator.cs) · [Project manifest](https://github.com/grokys/changelog-generator/blob/a27a78f4184a95cf8875c5b989b55d764031521c/changelog-generator.csproj) · [License file](https://github.com/grokys/changelog-generator/blob/a27a78f4184a95cf8875c5b989b55d764031521c/LICENSE.txt)


## HackerNewsReader

**Historical desktop example application · .NET 9 · Avalonia 11.2.4**

The archived application constructs a ListBox with a typed FuncDataTemplate for HNItem directly in code-behind. A ScrollViewer triggers further API requests; an ObservableCollection and UI dispatcher add the data. The detail view reuses the saved feed view on return. The batch size of 20 is not a global concurrency limit because individual loading tasks are started without awaiting completion. A historical reference for dynamic controls, not an MVVM or resilience template. Unlike the separately listed HackerNews project, this repository has no root license file. Source link only; no HTTP request, installation, execution or adoption.

[HackerNewsReader/HackerNewsReader.csproj](https://github.com/wieslawsoltes/HackerNewsReader/blob/687e19fa7937247652dc35529c3a01e1380f3b00/HackerNewsReader/HackerNewsReader.csproj) · [HackerNewsReader/MainWindow.axaml](https://github.com/wieslawsoltes/HackerNewsReader/blob/687e19fa7937247652dc35529c3a01e1380f3b00/HackerNewsReader/MainWindow.axaml) · [HackerNewsReader/MainWindow.axaml.cs](https://github.com/wieslawsoltes/HackerNewsReader/blob/687e19fa7937247652dc35529c3a01e1380f3b00/HackerNewsReader/MainWindow.axaml.cs) · [HackerNewsReader/HNItem.cs](https://github.com/wieslawsoltes/HackerNewsReader/blob/687e19fa7937247652dc35529c3a01e1380f3b00/HackerNewsReader/HNItem.cs)


## ImplicitCanvasAnimations

**Historical composition demo · .NET 7 · Avalonia 11.0.0**

A Canvas demo for implicit composition animations. MainView builds an animation collection in which offset changes start grouped offset and rotation animations. CanvasItem changes its position through the UI dispatcher; its timer subscription is disposed when detached from the visual tree. A separate button-controlled benchmark timer repeatedly adds items and is disposed by the stop action. No claim about frame times or complete lifecycle protection. Separate desktop, browser and Android projects; no root license file. Source reference only, no adoption or execution.

[Directory.Build.props](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/Directory.Build.props) · [ImplicitCanvasAnimations/ImplicitCanvasAnimations.csproj](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/ImplicitCanvasAnimations/ImplicitCanvasAnimations.csproj) · [ImplicitCanvasAnimations/Views/MainView.axaml.cs](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/ImplicitCanvasAnimations/Views/MainView.axaml.cs) · [ImplicitCanvasAnimations/Views/CanvasItem.axaml.cs](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/ImplicitCanvasAnimations/Views/CanvasItem.axaml.cs) · [ImplicitCanvasAnimations.Desktop/ImplicitCanvasAnimations.Desktop.csproj](https://github.com/wieslawsoltes/ImplicitCanvasAnimations/blob/309f0cb39aa682e7b02bb8ea03bfae6518623909/ImplicitCanvasAnimations.Desktop/ImplicitCanvasAnimations.Desktop.csproj)
