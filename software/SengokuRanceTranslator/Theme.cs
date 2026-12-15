using System.Drawing.Drawing2D;

namespace SengokuRanceTranslator;

/// <summary>Modern dark theme (no external dependencies).</summary>
public static class Theme
{
    public static readonly Color Background = Color.FromArgb(18, 20, 23);
    public static readonly Color Surface = Color.FromArgb(27, 31, 36);
    public static readonly Color Surface2 = Color.FromArgb(38, 43, 51);
    public static readonly Color Accent = Color.FromArgb(91, 101, 115);
    public static readonly Color AccentHover = Color.FromArgb(107, 117, 131);
    public static readonly Color Text = Color.FromArgb(215, 220, 226);
    public static readonly Color Muted = Color.FromArgb(138, 146, 158);
    public static readonly Color Border = Color.FromArgb(52, 58, 67);

    /// <summary>Applies the dark theme to the form and all child controls.</summary>
    public static void Apply(Form form)
    {
        form.BackColor = Background;
        form.ForeColor = Text;
        form.Font = new Font("Segoe UI", 9.5f);
        ApplyControl(form);
    }

    private static void ApplyControl(Control root)
    {
        foreach (Control c in root.Controls)
        {
            switch (c)
            {
                case FilterDropdownButton fdb:
                    fdb.ApplyTheme();
                    break;
                case ModernCheckBox mcb:
                    mcb.BackColor = Color.Transparent;
                    mcb.ForeColor = Text;
                    break;
                case PageCounter pc:
                    pc.ApplyTheme();
                    break;
                case Button b:
                    StyleButton(b, (b.Tag as string) == "primary");
                    break;
                case TextBox tb:
                    tb.BackColor = Surface;
                    tb.ForeColor = Text;
                    tb.BorderStyle = BorderStyle.None;
                    tb.Padding = new Padding(4, 2, 4, 2);
                    break;
                case ComboBox cb:
                    cb.FlatStyle = FlatStyle.Flat;
                    cb.BackColor = Surface;
                    cb.ForeColor = Text;
                    break;
                case DataGridView dg:
                    StyleGrid(dg);
                    break;
                case GroupBox gb:
                    gb.BackColor = Background;
                    gb.ForeColor = Text;
                    break;
                case Label l:
                    l.ForeColor = Text;
                    break;
                case StatusStrip ss:
                    ss.BackColor = Surface;
                    ss.ForeColor = Text;
                    ss.SizingGrip = false;
                    ss.Renderer = new ToolStripProfessionalRenderer(new DarkColorTable());
                    break;
                case ToolStrip ts:
                    ts.BackColor = Background;
                    ts.ForeColor = Text;
                    ts.GripStyle = ToolStripGripStyle.Hidden;
                    ts.Renderer = new FlatToolStripRenderer();
                    break;
                case Panel p:
                    p.BackColor = Background;
                    break;
                default:
                    // ToolStripDropDownButton inherits from ToolStripItem, not Control
                    if (c.GetType().Name == "ToolStripDropDownButton")
                    {
                        // Use reflection to avoid compile-time type check issues
                        var btn = c;
                        btn.GetType().GetProperty("BackColor")?.SetValue(btn, Background);
                        btn.GetType().GetProperty("ForeColor")?.SetValue(btn, Text);
                    }
                    break;
            }

            ApplyControl(c);
        }
    }

    private static void StyleButton(Button b, bool primary)
    {
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 1;
        b.FlatAppearance.BorderColor = Border;
        b.FlatAppearance.MouseOverBackColor = primary ? AccentHover : Surface2;
        b.FlatAppearance.MouseDownBackColor = primary ? AccentHover : Border;
        b.BackColor = primary ? Accent : Surface2;
        b.ForeColor = Text;
        b.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        b.Cursor = Cursors.Hand;
    }

    public static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        var path = new GraphicsPath();
        int d = radius * 2;
        if (d > r.Width) d = r.Width;
        if (d > r.Height) d = r.Height;
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void StyleGrid(DataGridView dg)
    {
        dg.EnableHeadersVisualStyles = false;
        dg.RowHeadersVisible = false;
        dg.BackgroundColor = Background;
        dg.BorderStyle = BorderStyle.None;
        dg.GridColor = Color.FromArgb(72, 80, 92);
        dg.CellBorderStyle = DataGridViewCellBorderStyle.None;
        dg.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dg.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(48, 54, 65);
        dg.ColumnHeadersDefaultCellStyle.ForeColor = Text;
        dg.ColumnHeadersDefaultCellStyle.SelectionBackColor = Accent;
        dg.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        dg.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        dg.RowsDefaultCellStyle.BackColor = Surface;
        dg.RowsDefaultCellStyle.ForeColor = Text;
        dg.RowsDefaultCellStyle.SelectionBackColor = Accent;
        dg.RowsDefaultCellStyle.SelectionForeColor = Color.White;
        dg.AlternatingRowsDefaultCellStyle.BackColor = Background;
        dg.AlternatingRowsDefaultCellStyle.ForeColor = Text;
        dg.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
    }

    private sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Accent;
        public override Color MenuItemSelectedGradientBegin => Accent;
        public override Color MenuItemSelectedGradientEnd => Accent;
        public override Color MenuStripGradientBegin => Surface;
        public override Color MenuStripGradientEnd => Surface;
        public override Color ToolStripDropDownBackground => Surface;
        public override Color ImageMarginGradientBegin => Surface;
        public override Color ImageMarginGradientMiddle => Surface;
        public override Color ImageMarginGradientEnd => Surface;
        public override Color SeparatorDark => Border;
        public override Color SeparatorLight => Border;
        public override Color ButtonSelectedHighlight => Accent;
        public override Color ButtonSelectedGradientBegin => Surface2;
        public override Color ButtonSelectedGradientEnd => Surface2;
        public override Color ButtonPressedGradientBegin => Border;
        public override Color ButtonPressedGradientEnd => Border;
    }

    /// <summary>ToolStrip renderer matching FlatButton style for ToolStripDropDownButton.</summary>
    public sealed class FlatToolStripRenderer : ToolStripProfessionalRenderer
    {
        public FlatToolStripRenderer() : base(new DarkColorTable()) { }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            // No border on ToolStrip itself
        }

        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
        {
            var btn = e.Item as ToolStripDropDownButton;
            if (btn != null)
            {
                // Match FlatButton secondary style:
                // BackColor = Surface2, no hover change, MouseDown = Border
                Color backColor;
                if (btn.Pressed)
                    backColor = Theme.Border;           // click = Border
                else if (btn.Selected)
                    backColor = Theme.Surface2;         // hover = same as normal (no flash)
                else
                    backColor = Theme.Surface2;         // normal = Surface2

                using var brush = new SolidBrush(backColor);
                e.Graphics.FillRectangle(brush, e.Item.ContentRectangle);

                // Draw border like FlatButton (1px Border color)
                using var pen = new Pen(Theme.Border);
                var rect = e.Item.ContentRectangle;
                rect.Width -= 1;
                rect.Height -= 1;
                e.Graphics.DrawRectangle(pen, rect);
            }
            else
            {
                base.OnRenderButtonBackground(e);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            // Match FlatButton text color
            e.TextColor = Theme.Text;
            base.OnRenderItemText(e);
        }
    }
}
