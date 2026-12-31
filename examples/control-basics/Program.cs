using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Themes.Fluent;

namespace ControlBasics;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) =>
        AppBuilder.Configure<SampleApp>().UsePlatformDetect()
            .StartWithClassicDesktopLifetime(args);
}

public sealed class SampleApp : Application
{
    public override void Initialize() => Styles.Add(new FluentTheme());

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = Array.Exists(desktop.Args ?? Array.Empty<string>(), arg => arg == "--native-menu")
                ? new NativePreviewWindow()
                : new Window
            {
                Title = "Avalonia Control Basics",
                Width = 580, Height = 350,
                Content = new TabControl
                {
                    ItemsSource = new TabItem[]
                    {
                        new() { Header = "Button", Content = new SaveView() },
                        new() { Header = "HyperlinkButton", Content = new HelpLinkView() },
                        new() { Header = "Binding", Content = new NameView() },
                        new() { Header = "Layout", Content = new LayoutView() },
                        new() { Header = "Property System", Content = new PropertiesView() },
                        new() { Header = "TemplatedControl", Content = new TemplateView() },
                        new() { Header = "Work Queue", Content = new WorkQueueView() },
                        new() { Header = "Threshold", Content = new ThresholdView() },
                        new() { Header = "Output Profile", Content = new ProfileSelectionView() },
                        new() { Header = "ToggleSwitch", Content = new PreviewSwitchView() },
                        new() { Header = "Display Name", Content = new DisplayNameView() },
                        new() { Header = "Slider", Content = new SliderPreviewView() },
                        new() { Header = "NumericUpDown", Content = new NumericDoseView() },
                        new() { Header = "TableView", Content = new ShippingTableView() },
                        new() { Header = "Row Action", Content = new RowActionView() },
                        new() { Header = "Undo Hide", Content = new UndoHideView() },
                        new() { Header = "Async Preview", Content = new AsyncPreviewView() },
                        new() { Header = "ProgressBar", Content = new ProgressView() },
                        new() { Header = "CheckBox", Content = new ReviewChoiceView() },
                        new() { Header = "RadioButton", Content = new RadioChoiceView() },
                        new() { Header = "Expander", Content = new DetailsView() },
                        new() { Header = "DatePicker", Content = new InspectionDateView() },
                        new() { Header = "CalendarDatePicker", Content = new CalendarInputView() },
                        new() { Header = "Calendar", Content = new BookingCalendarView() },
                        new() { Header = "RepeatButton", Content = new PreviewStepView() },
                        new() { Header = "TextBlock", Content = new TextWidthView() },
                        new() { Header = "SelectableTextBlock", Content = new DiagnosticTextView() },
                        new() { Header = "TimePicker", Content = new InspectionTimeView() },
                        new() { Header = "MaskedTextBox", Content = new InspectionCodeView() },
                        new() { Header = "TabControl", Content = new SettingsTabsView() },
                        new() { Header = "TreeView", Content = new TopicTreeView() },
                        new() { Header = "AutoCompleteBox", Content = new TopicSearchView() },
                        new() { Header = "SplitButton", Content = new ExportActionsView() },
                        new() { Header = "ToggleSplitButton", Content = new PreviewToggleView() },
                        new() { Header = "ScrollViewer", Content = new ScrollAreaView() },
                        new() { Header = "MenuItem", Content = new MenuPreviewView() },
                        new() { Header = "GridSplitter", Content = new SplitPaneView() },
                        new() { Header = "SplitView", Content = new ToolPaneView() },
                        new() { Header = "TabStrip", Content = new SectionStripView() },
                        new() { Header = "Viewbox", Content = new BadgeScaleView() },
                        new() { Header = "ContentControl", Content = new ContentChoiceView() },
                        new() { Header = "ItemsControl", Content = new NoticeListView() },
                        new() { Header = "Label", Content = new TicketFormView() },
                        new() { Header = "TextBox", Content = new TextEntryView() },
                        new() { Header = "ToggleButton", Content = new ToggleStatesView() },
                        new() { Header = "Border", Content = new BorderSpacingView() },
                        new() { Header = "DockPanel", Content = new DockLayoutView() },
                        new() { Header = "UniformGrid", Content = new UniformTilesView() },
                        new() { Header = "RelativePanel", Content = new RelativeStatusView() },
                        new() { Header = "WrapPanel", Content = new WrapCardsView() },
                        new() { Header = "StackPanel", Content = new StackCardsView() },
                        new() { Header = "Canvas", Content = new CanvasAnchorsView() },
                        new() { Header = "ContextMenu", Content = new ContextPreviewView() },
                        new() { Header = "ToolTip", Content = new PreviewTipView() },
                        new() { Header = "Image", Content = new ImageFitView() },
                        new() { Header = "PathIcon", Content = new PathIconPreviewView() },
                        new() { Header = "Popup", Content = new PreviewPopupView() },
                        new() { Header = "Flyout", Content = new PreviewFlyoutView() },
                        new() { Header = "MenuFlyout", Content = new PreviewMenuFlyoutView() }
                    }
                }
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
}
