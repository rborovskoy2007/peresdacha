using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace StudyTimer.WPF;

public class ProgressRingControl : FrameworkElement
{
    private double _progress;
    private string _time = "";
    public void Show(double progress, string time) { _progress = progress; _time = time; InvalidateVisual(); }

    protected override void OnRender(DrawingContext dc)
    {
        var c = new Point(ActualWidth / 2, ActualHeight / 2);
        var r = Math.Min(c.X, c.Y) - 15;
        dc.DrawEllipse(null, new Pen(Brushes.DimGray, 16), c, r, r);
        // дуга рисуется отрезками
        var pen = new Pen(Brushes.MediumSeaGreen, 16) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
        Point At(int i) => new(c.X + r * Math.Sin(i * Math.PI / 180), c.Y - r * Math.Cos(i * Math.PI / 180));
        for (var i = 0; i < (int)(360 * _progress); i++) dc.DrawLine(pen, At(i), At(i + 1));
        var text = new FormattedText(_time, CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
            new Typeface("Segoe UI"), 52, Brushes.White, VisualTreeHelper.GetDpi(this).PixelsPerDip);
        dc.DrawText(text, new Point(c.X - text.Width / 2, c.Y - text.Height / 2));
    }
}
