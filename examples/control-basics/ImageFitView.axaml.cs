using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;

namespace ControlBasics;

public sealed partial class ImageFitView : UserControl
{
    // casebook:begin image-fit-source
    public ImageFitView()
    {
        AvaloniaXamlLoader.Load(this);
        var source = CreateSampleImage();
        this.FindControl<Image>("FitImage")!.Source = source;
        this.FindControl<Image>("FillImage")!.Source = source;
    }

    private static DrawingImage CreateSampleImage()
    {
        var drawing = new DrawingGroup();
        drawing.Children.Add(new GeometryDrawing
        {
            Brush = Brushes.SteelBlue,
            Geometry = new RectangleGeometry(new Rect(0, 0, 160, 80))
        });
        drawing.Children.Add(new GeometryDrawing
        {
            Brush = Brushes.Gold,
            Geometry = new RectangleGeometry(new Rect(0, 0, 40, 80))
        });
        drawing.Children.Add(new GeometryDrawing
        {
            Brush = Brushes.Coral,
            Geometry = new RectangleGeometry(new Rect(120, 0, 40, 80))
        });
        return new DrawingImage(drawing);
    }
    // casebook:end image-fit-source
}
