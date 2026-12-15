using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SengokuRanceTranslator;

/// <summary>
/// Numeric page stepper modelled on ACCT's Game Progress counter
/// (<c>ProgressNumber</c>): a rounded outline box with the number centred and
/// up/down chevrons on the right. Clicking the chevrons steps the value; the
/// number can also be typed and committed with Enter.
/// </summary>
public sealed class PageCounter : Control
{
    private const int ArrowWidth = 12;
    private const int CornerDiameter = 10;

    private readonly TextBox _edit;
    private readonly ChevronStrip _arrows;

    private decimal _minimum = 1;
    private decimal _maximum = 1;
    private decimal _value = 1;

    public PageCounter()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Padding = new Padding(3, 2, 3, 2);
        Width = 72;
        Height = 24;

        _edit = new TextBox
        {
            BorderStyle = BorderStyle.None,
            TextAlign = HorizontalAlignment.Center,
            MaxLength = 10,
        };
        _edit.Leave += (_, _) => CommitPending();
        _edit.KeyDown += (_, args) =>
        {
            if (args.KeyCode == Keys.Enter) CommitPending();
            else if (args.KeyCode == Keys.Up) Step(1);
            else if (args.KeyCode == Keys.Down) Step(-1);
            else return;
            args.SuppressKeyPress = true;
        };
        Controls.Add(_edit);

        _arrows = new ChevronStrip();
        _arrows.MouseDown += (_, args) =>
        {
            if (args.Button != MouseButtons.Left) return;
            Step(args.Y < _arrows.Height / 2 ? 1 : -1);
        };
        Controls.Add(_arrows);
        _arrows.BringToFront();

        ApplyTheme();
        LayoutParts();
        RefreshText();
    }

    /// <summary>Raised after the page number changes.</summary>
    public event EventHandler? ValueChanged;

    [DefaultValue(typeof(decimal), "1")]
    public decimal Minimum
    {
        get => _minimum;
        set
        {
            _minimum = value;
            if (_maximum < _minimum) _maximum = _minimum;
            Value = _value;
        }
    }

    [DefaultValue(typeof(decimal), "1")]
    public decimal Maximum
    {
        get => _maximum;
        set
        {
            _maximum = Math.Max(_minimum, value);
            Value = _value;
        }
    }

    [DefaultValue(typeof(decimal), "1")]
    public decimal Value
    {
        get => _value;
        set
        {
            decimal clamped = Math.Clamp(value, _minimum, _maximum);
            if (_value == clamped)
            {
                RefreshText(); // discard invalid typed text
                return;
            }

            _value = clamped;
            RefreshText();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Applies the dark colours for this control (called by <see cref="Theme"/>).</summary>
    internal void ApplyTheme()
    {
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        _edit.BackColor = Theme.Surface;
        _edit.ForeColor = Theme.Text;
        _arrows.BackColor = Theme.Surface;
        _arrows.ForeColor = Theme.Muted;
        _arrows.Invalidate();
        Invalidate(true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        using var outline = new GraphicsPath();
        using var fill = new SolidBrush(BackColor);
        using var border = new Pen(Theme.Border);

        int right = ClientSize.Width - 1;
        int bottom = ClientSize.Height - 1;
        outline.AddArc(0, 0, CornerDiameter, CornerDiameter, 180, 90);
        outline.AddArc(right - CornerDiameter, 0, CornerDiameter, CornerDiameter, 270, 90);
        outline.AddArc(right - CornerDiameter, bottom - CornerDiameter, CornerDiameter, CornerDiameter, 0, 90);
        outline.AddArc(0, bottom - CornerDiameter, CornerDiameter, CornerDiameter, 90, 90);
        outline.CloseFigure();

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.FillPath(fill, outline);
        e.Graphics.DrawPath(border, outline);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutParts();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        LayoutParts();
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        _edit.Enabled = Enabled;
        _arrows.Enabled = Enabled;
        _arrows.Invalidate();
    }

    private void LayoutParts()
    {
        if (_edit is null || _arrows is null) return; // resized by the base ctor before children exist

        // Place the edit box inside the padding so it never covers the outline.
        int editHeight = _edit.PreferredHeight;
        int width = Math.Max(0, Width - Padding.Horizontal);
        _edit.SetBounds(Padding.Left, Math.Max(Padding.Top, (Height - editHeight) / 2), width, editHeight);

        _arrows.SetBounds(
            Math.Max(Padding.Left, Width - Padding.Right - ArrowWidth),
            Padding.Top,
            ArrowWidth,
            Math.Max(0, Height - Padding.Vertical));
    }

    private void CommitPending()
    {
        Value = TryReadText(out decimal parsed) ? parsed : _value;
        RefreshText();
    }

    private void Step(int delta)
    {
        long target = (long)_value + delta;
        Value = (decimal)Math.Clamp(target, (long)_minimum, (long)_maximum);
    }

    private bool TryReadText(out decimal parsed) =>
        decimal.TryParse(_edit.Text, out parsed) && parsed >= 0;

    private void RefreshText()
    {
        string text = ((long)_value).ToString();
        if (_edit.Text != text) _edit.Text = text;
    }

    /// <summary>
    /// The right-hand arrow column: a plain Control (not a Panel) so the form
    /// theme does not repaint it as a generic panel background.
    /// </summary>
    private sealed class ChevronStrip : Control
    {
        public ChevronStrip()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            using var fill = new SolidBrush(BackColor);
            e.Graphics.FillRectangle(fill, ClientRectangle);

            int x = ClientSize.Width / 2;
            int y = ClientSize.Height / 2;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var pen = new Pen(Enabled ? ForeColor : Theme.Border, 1.1f);
            e.Graphics.DrawLines(pen, new[]
            {
                new Point(x - 2, y - 2), new Point(x, y - 4), new Point(x + 2, y - 2),
            });
            e.Graphics.DrawLines(pen, new[]
            {
                new Point(x - 2, y + 2), new Point(x, y + 4), new Point(x + 2, y + 2),
            });
        }
    }
}
