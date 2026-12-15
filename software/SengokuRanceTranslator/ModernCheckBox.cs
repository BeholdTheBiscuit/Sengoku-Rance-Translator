using System.Drawing.Drawing2D;

namespace SengokuRanceTranslator;

/// <summary>
/// Compact rounded checkbox matching ACCT's <c>ModernCheckBox</c>: an 18 px
/// rounded square with a green fill and a white tick when checked, painted by
/// the control itself (box supersampled 4x so edges stay smooth under Wine).
/// </summary>
public sealed class ModernCheckBox : CheckBox
{
    // Sizes are defined at 96 DPI and scaled with the control's DPI so the
    // box stays crisp on Ciuppa displays (and under Wine/upscaling on Linux).
    private int BoxSize => Theme.IsWine ? Scale(20) : Scale(18);
    private int BoxLeft => Scale(2);
    private int TextInset => Theme.IsWine ? Scale(28) : Scale(26);

    private int Scale(int value) => Math.Max(1, (int)Math.Round(value * DeviceDpi / 96.0));

    private static readonly Color Indicator = Color.FromArgb(57, 151, 105);
    private static readonly Color EmptyOutline = Color.FromArgb(132, 143, 151);
    private static readonly Color DisabledFill = Color.FromArgb(40, 47, 57);
    private static readonly Color DisabledOutline = Color.FromArgb(74, 84, 98);

    private bool _hovered;

    public ModernCheckBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        MouseEnter += (_, _) => { _hovered = true; Invalidate(); };
        MouseLeave += (_, _) => { _hovered = false; Invalidate(); };
    }

    protected override void WndProc(ref Message message)
    {
        // Checkboxes should toggle on a double click, not cycle twice.
        if (Text.Length == 0 && message.Msg == 0x0203) message.Msg = 0x0201;
        base.WndProc(ref message);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        OnPaintBackground(e);

        int boxTop = Math.Max(1, (Math.Min(Height, Scale(24)) - BoxSize) / 2 - 1);
        var box = new Rectangle(BoxLeft, boxTop, BoxSize, BoxSize);

        Color background = Parent?.BackColor ?? Theme.Background;
        Color fillColor = !Enabled ? DisabledFill
            : Checked ? Indicator
            : _hovered ? Blend(background, Indicator, 0.18f)
            : background;
        Color outlineColor = !Enabled ? DisabledOutline
            : Checked ? Indicator
            : EmptyOutline;

        if (Theme.IsWine)
            DrawBoxSquare(e.Graphics, box, fillColor, outlineColor);
        else
            DrawBoxSupersampled(e.Graphics, box, fillColor, outlineColor);

        int textTop = Math.Max(0, (Height - Font.Height) / 2);
        var textBounds = new Rectangle(TextInset, textTop, Math.Max(0, Width - TextInset - 2), Font.Height);
        TextRenderer.DrawText(e.Graphics, Text, Font, textBounds,
            Enabled ? ForeColor : Theme.Muted,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
            TextFormatFlags.EndEllipsis);

        if (Focused && ShowFocusCues)
            ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(textBounds, -1, 0));
    }

    /// <summary>
    /// Wine draws a scaled-down bitmap with nearest-neighbour blitting, so the
    /// supersampled rounded box looked chunky there. A square box drawn
    /// directly on whole pixels (2 px pen, no curves) is crisp at 18 px.
    /// </summary>
    private void DrawBoxSquare(Graphics graphics, Rectangle box, Color fillColor, Color outlineColor)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.None;

        using (var fill = new SolidBrush(fillColor))
            graphics.FillRectangle(fill, box);
        using (var outline = new Pen(outlineColor, 2f))
            graphics.DrawRectangle(outline, box.X + 1, box.Y + 1, box.Width - 2, box.Height - 2);

        if (Checked)
        {
            // Filled check silhouette (Material's 24x24 check path) rather
            // than a stroked polyline: filled diagonals anti-alias smoothly,
            // a hand-plotted stroke looks jagged at this size under Wine.
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            using var tick = new GraphicsPath();
            PointF[] outline =
            {
                new PointF(box.Left + 9f / 24f * box.Width, box.Top + 16.17f / 24f * box.Height),
                new PointF(box.Left + 4.83f / 24f * box.Width, box.Top + 12f / 24f * box.Height),
                new PointF(box.Left + 3.41f / 24f * box.Width, box.Top + 13.41f / 24f * box.Height),
                new PointF(box.Left + 9f / 24f * box.Width, box.Top + 19f / 24f * box.Height),
                new PointF(box.Left + 21f / 24f * box.Width, box.Top + 7f / 24f * box.Height),
                new PointF(box.Left + 19.59f / 24f * box.Width, box.Top + 5.59f / 24f * box.Height),
            };
            tick.AddPolygon(outline);
            using var tickBrush = new SolidBrush(Color.White);
            graphics.FillPath(tickBrush, tick);
            graphics.PixelOffsetMode = PixelOffsetMode.None;
        }
    }

    /// <summary>
    /// Draws only the box (and tick) supersampled 4x, then shrinks it into place.
    /// Text is intentionally not drawn through the scaled graphics: Wine's
    /// TextRenderer ignores ScaleTransform, which made the caption vanish.
    /// </summary>
    private void DrawBoxSupersampled(Graphics target, Rectangle box, Color fillColor, Color outlineColor)
    {
        const int supersample = 4;
        var pixelSize = new Size(
            Math.Max(1, box.Width * supersample),
            Math.Max(1, box.Height * supersample));
        using var bitmap = new Bitmap(pixelSize.Width, pixelSize.Height);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.ScaleTransform(supersample, supersample);

            var localBox = new Rectangle(0, 0, box.Width, box.Height);
            using (GraphicsPath path = CreateRoundedBox(localBox, Scale(4)))
            using (var fill = new SolidBrush(fillColor))
            using (var outline = new Pen(outlineColor, Math.Max(1f, 2f * DeviceDpi / 96f)))
            {
                graphics.FillPath(fill, path);
                graphics.DrawPath(outline, path);
            }

            if (Checked)
            {
                using var tick = new Pen(Color.White, Math.Max(1f, 2.5f * DeviceDpi / 96f))
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                };
                graphics.DrawLines(tick, new[]
                {
                    new Point(Scale(4), Scale(9)),
                    new Point(Scale(8), Scale(13)),
                    new Point(Scale(14), Scale(5)),
                });
            }
        }

        target.SmoothingMode = SmoothingMode.AntiAlias;
        target.PixelOffsetMode = PixelOffsetMode.HighQuality;
        target.InterpolationMode = InterpolationMode.HighQualityBicubic;
        target.DrawImage(bitmap, box);
    }

    private static Color Blend(Color from, Color to, float amount)
    {
        amount = Math.Clamp(amount, 0f, 1f);
        return Color.FromArgb(
            (int)(from.R + (to.R - from.R) * amount),
            (int)(from.G + (to.G - from.G) * amount),
            (int)(from.B + (to.B - from.B) * amount));
    }

    private static GraphicsPath CreateRoundedBox(Rectangle rect, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
