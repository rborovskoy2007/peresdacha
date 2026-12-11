using System.Drawing.Drawing2D;

namespace StudyTimer.WinForms;

public class ProgressRingControl : Control
{
    private double _progress;
    private string _time = "";
    public ProgressRingControl() { DoubleBuffered = true; Size = new Size(300, 300); }
    public void Show(double progress, string time) { _progress = progress; _time = time; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(15, 15, Width - 30, Height - 30);
        using var back = new Pen(Color.FromArgb(60, 60, 80), 16);
        using var front = new Pen(Color.MediumSeaGreen, 16);
        g.DrawEllipse(back, r);
        g.DrawArc(front, r, -90, (float)(360 * _progress));
        using var font = new Font("Segoe UI", 40, FontStyle.Bold);
        TextRenderer.DrawText(g, _time, font, r, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}
