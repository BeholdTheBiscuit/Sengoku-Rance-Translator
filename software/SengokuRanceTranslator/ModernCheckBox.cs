using System.Drawing.Drawing2D;

namespace SengokuRanceTranslator;

/// <summary>
/// Compact rounded checkbox matching ACCT's <c>ModernCheckBox</c>: a 14 px
/// rounded square with a green fill and a white tick when checked, painted by
/// the control itself so it stays readable on the dark theme.
/// </summary>
public sealed class ModernCheckBox : CheckBox
{
    private const int BoxSize = 14;
    private const int BoxLeft = 2;
    private const int TextInset = 22;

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

        int boxTop = Math.Max(1, (Math.Min(Height, 24) - BoxSize) / 2 - 1);
        var box = new Rectangle(BoxLeft, boxTop, BoxSize, BoxSize);

        Color background = Parent?.BackColor ?? Theme.Background;
        Color fillColor = !Enabled ? DisabledFill
            : Checked ? Indicator
            : _hovered ? Blend(background, Indicator, 0.18f)
            : background;
        Color outlineColor = !Enabled ? DisabledOutline
            : Checked ? Indicator
            : EmptyOutline;

        using (GraphicsPath path = CreateRoundedBox(box, 3))
        using (var fill = new SolidBrush(fillColor))
        using (var outline = new Pen(outlineColor, 1.5f))
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(outline, path);
        }

        if (Checked)
        {
            using var tick = new Pen(Color.White, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
            };
            e.Graphics.DrawLines(tick, new[]
            {
                new Point(box.Left + 3, box.Top + 7),
                new Point(box.Left + 6, box.Top + 10),
                new Point(box.Left + 11, box.Top + 4),
            });
        }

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
