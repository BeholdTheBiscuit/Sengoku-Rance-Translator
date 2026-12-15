using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace SengokuRanceTranslator;

/// <summary>
/// ACCT-style scrollbar overlay (ported from ACCT's <c>ProgressScrollBar</c>):
/// a dark track, thin chevrons at the ends and a rounded thumb. It covers the
/// native scrollbar and drives the host through its public API, so wheel,
/// keyboard and selection scrolling keep working underneath.
/// </summary>
public sealed class DarkScrollBar : Control
{
    private enum Part { None, Up, Down, Before, After, Thumb }

    private readonly record struct ScrollState(int Value, int Maximum, int Page);

    private interface IScrollSource
    {
        Rectangle? GetBounds(Control overlayParent);
        bool TryGetState(out ScrollState state);
        void MoveTo(int value);
        int SmallStep { get; }
        int LargeStep { get; }
        int WheelStep { get; }
    }

    private const int GwlStyle = -16;
    private const int WsClipSiblings = 0x04000000;
    private const int SbVert = 1;
    private const int EmLinesScroll = 0x00B6;

    [StructLayout(LayoutKind.Sequential)]
    private struct ScrollInfo
    {
        public uint Size;
        public uint Mask;
        public int Minimum;
        public int Maximum;
        public uint Page;
        public int Position;
        public int TrackPosition;
    }

    [DllImport("user32.dll")]
    private static extern bool GetScrollInfo(IntPtr window, int bar, ref ScrollInfo info);

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern IntPtr SendMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", EntryPoint = "SendMessageW")]
    private static extern IntPtr SendScrollMessage(IntPtr window, int message, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr window, int index);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr window, int index, int value);

    private readonly IScrollSource _source;
    private readonly bool _horizontal;
    private readonly System.Windows.Forms.Timer _repeat = new();

    private Part _hover;
    private Part _pressed;
    private int _grabOffset;
    private Rectangle _thumb;
    private ScrollState _state;

    private DarkScrollBar(IScrollSource source, bool horizontal)
    {
        _source = source;
        _horizontal = horizontal;
        Visible = false;
        TabStop = false;
        AccessibleRole = AccessibleRole.ScrollBar;
        AccessibleName = horizontal ? "Horizontal scroll" : "Vertical scroll";
        BackColor = Color.FromArgb(25, 30, 38);
        SetStyle(ControlStyles.Selectable, false);
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

        _repeat.Tick += (_, _) =>
        {
            _repeat.Interval = 55;
            if (HitTest(PointToClient(MousePosition)) == _pressed) Step(_pressed);
        };
    }

    /// <summary>Overlays the native vertical or horizontal bar of a grid.</summary>
    public static DarkScrollBar? AttachToGrid(DataGridView grid, bool horizontal)
    {
        if (grid.Parent is null) return null;
        var native = grid.Controls.OfType<ScrollBar>()
            .FirstOrDefault(bar => horizontal ? bar is HScrollBar : bar is VScrollBar);
        if (native is null) return null;

        ClipSiblings(grid);
        var overlay = new DarkScrollBar(new GridSource(grid, native, horizontal), horizontal);
        grid.Parent.Controls.Add(overlay);
        overlay.BringToFront();
        return overlay;
    }

    /// <summary>Overlays the native vertical bar of a multiline text box.</summary>
    public static DarkScrollBar? AttachToTextBox(TextBoxBase box)
    {
        if (box.Parent is null) return null;

        ClipSiblings(box);
        var overlay = new DarkScrollBar(new TextSource(box), horizontal: false);
        box.Parent.Controls.Add(overlay);
        overlay.BringToFront();
        return overlay;
    }

    /// <summary>Adds a dark filler over the corner where a grid's two native bars meet.</summary>
    public static GridCornerFiller AttachGridCorner(DataGridView grid)
    {
        var filler = new GridCornerFiller(grid);
        grid.Parent?.Controls.Add(filler);
        filler.BringToFront();
        filler.Sync();
        return filler;
    }

    /// <summary>Dark square covering the grid scrollbar corner (no native white cell).</summary>
    public sealed class GridCornerFiller : Panel
    {
        private readonly DataGridView _grid;

        public GridCornerFiller(DataGridView grid)
        {
            _grid = grid;
            // Match the overlay track color exactly (ACCT: corner BackColor = verticalBar.BackColor).
            BackColor = Color.FromArgb(25, 30, 38);
            Visible = false;
            TabStop = false;
            SetStyle(ControlStyles.Selectable, false);
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        /// <summary>Repositions the filler over the native bars' corner.</summary>
        public void Sync()
        {
            if (IsDisposed || Parent is null || !_grid.Visible) { Visible = false; return; }

            var vertical = _grid.Controls.OfType<VScrollBar>().FirstOrDefault(bar => bar.Visible && bar.Width > 0 && bar.Height > 0);
            var horizontal = _grid.Controls.OfType<HScrollBar>().FirstOrDefault(bar => bar.Visible && bar.Width > 0 && bar.Height > 0);
            if (vertical is null || horizontal is null) { Visible = false; return; }

            var verticalBounds = Parent.RectangleToClient(vertical.RectangleToScreen(vertical.ClientRectangle));
            var horizontalBounds = Parent.RectangleToClient(horizontal.RectangleToScreen(horizontal.ClientRectangle));
            var corner = new Rectangle(
                verticalBounds.Right - verticalBounds.Width,
                horizontalBounds.Bottom - horizontalBounds.Height,
                verticalBounds.Width,
                horizontalBounds.Height);
            if (Bounds != corner) Bounds = corner;
            if (!Visible) Visible = true;
            BringToFront();
        }
    }

    /// <summary>Stops the window from painting over higher-z-order siblings.</summary>
    private static void ClipSiblings(Control control)
    {
        if (!control.IsHandleCreated) return;
        int style = GetWindowLong(control.Handle, GwlStyle);
        if ((style & WsClipSiblings) != 0) return;
        SetWindowLong(control.Handle, GwlStyle, style | WsClipSiblings);
    }

    /// <summary>Repositions the overlay and refreshes the thumb.</summary>
    public void Sync()
    {
        if (IsDisposed) return;
        if (Parent is null)
        {
            Visible = false;
            return;
        }

        var bounds = _source.GetBounds(Parent);
        if (bounds is null)
        {
            Visible = false;
            return;
        }

        if (Bounds != bounds.Value) Bounds = bounds.Value;
        if (!_source.TryGetState(out _state))
        {
            Visible = false;
            return;
        }

        if (!Visible) Visible = true;
        UpdateThumb();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _repeat.Dispose();
        }
        base.Dispose(disposing);
    }

    // Geometry and painting use vertical coordinates; horizontal bars swap axes.
    private int Length => _horizontal ? Width : Height;
    private int Thickness => _horizontal ? Height : Width;
    private int ButtonHeight => Math.Min(Thickness + 2, Length / 3);
    private int TrackHeight => Math.Max(0, Length - 2 * ButtonHeight);
    private int Travel => TrackHeight - _thumb.Height;

    private Point Axis(Point point) => _horizontal ? new Point(point.Y, point.X) : point;
    private Rectangle Axis(Rectangle rectangle) => _horizontal
        ? new Rectangle(rectangle.Y, rectangle.X, rectangle.Height, rectangle.Width)
        : rectangle;

    private void UpdateThumb()
    {
        if (_state.Maximum <= 0 || TrackHeight <= 0)
        {
            if (_thumb.IsEmpty) return;
            _thumb = Rectangle.Empty;
            Invalidate();
            return;
        }

        int viewport = Math.Max(1, _state.Page);
        int length = Math.Min(TrackHeight, Math.Max(2 * Thickness,
            (int)Math.Round(TrackHeight * (double)viewport / (viewport + _state.Maximum))));
        int offset = Math.Clamp(_state.Value, 0, _state.Maximum);
        int top = ButtonHeight + (int)Math.Round((TrackHeight - length) * (double)offset / _state.Maximum);
        var next = new Rectangle(0, top, Thickness, length);
        if (next == _thumb) return;
        _thumb = next;
        Invalidate();
    }

    private Part HitTest(Point point)
    {
        if (!ClientRectangle.Contains(point)) return Part.None;
        point = Axis(point);
        if (point.Y < ButtonHeight) return Part.Up;
        if (point.Y >= Length - ButtonHeight) return Part.Down;
        if (_thumb.Contains(point)) return Part.Thumb;
        return point.Y < _thumb.Top ? Part.Before : Part.After;
    }

    private void MoveTo(int value)
    {
        _source.MoveTo(Math.Clamp(value, 0, _state.Maximum));
        Sync();
    }

    private void Step(Part part)
    {
        bool arrow = part is Part.Up or Part.Down;
        int distance = arrow ? _source.SmallStep : _source.LargeStep;
        int direction = part is Part.Up or Part.Before ? -1 : 1;
        MoveTo(_state.Value + direction * distance);
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        int lines = SystemInformation.MouseWheelScrollLines;
        if (lines < 0) lines = Math.Max(1, _source.LargeStep / Math.Max(1, _source.WheelStep));
        MoveTo(_state.Value - (e.Delta / 120) * lines * Math.Max(1, _source.WheelStep));
        if (e is HandledMouseEventArgs handled) handled.Handled = true;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;

        _pressed = HitTest(e.Location);
        Capture = true;
        if (_pressed == Part.Thumb)
        {
            _grabOffset = Axis(e.Location).Y - _thumb.Top;
        }
        else if (_pressed != Part.None)
        {
            Step(_pressed);
            _repeat.Interval = 375;
            _repeat.Start();
        }
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_pressed == Part.Thumb && Travel > 0)
        {
            int pixels = Math.Max(0, Math.Min(Travel,
                Axis(e.Location).Y - _grabOffset - ButtonHeight));
            MoveTo((int)Math.Round(_state.Maximum * (double)pixels / Travel));
        }

        Part next = HitTest(e.Location);
        if (next == _hover) return;
        _hover = next;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hover = Part.None;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) Capture = false;
        base.OnMouseUp(e);
    }

    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (Visible) return;
        _repeat.Stop();
        _pressed = _hover = Part.None;
        if (Capture) Capture = false;
    }

    protected override void OnMouseCaptureChanged(EventArgs e)
    {
        base.OnMouseCaptureChanged(e);
        if (Capture) return;
        _repeat.Stop();
        _pressed = Part.None;
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        using (var background = new SolidBrush(BackColor))
            graphics.FillRectangle(background, e.ClipRectangle);

        var clip = Axis(e.ClipRectangle);
        if (_horizontal)
        {
            using var swap = new Matrix(0, 1, 1, 0, 0, 0);
            graphics.Transform = swap;
        }

        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        if (clip.Top < ButtonHeight)
            DrawArrow(graphics, Part.Up, ButtonHeight / 2, -1);
        if (clip.Bottom > Length - ButtonHeight)
            DrawArrow(graphics, Part.Down, Length - ButtonHeight / 2, 1);

        if (_thumb.Height < 2 || !_thumb.IntersectsWith(clip)) return;
        int diameter = Math.Min(_thumb.Height, Math.Max(3, Thickness / 2));
        int left = (Thickness - diameter) / 2;
        Color color = _pressed == Part.Thumb ? Color.FromArgb(110, 175, 237)
            : _hover == Part.Thumb ? Color.FromArgb(155, 175, 198)
            : Color.FromArgb(103, 122, 145);
        using var brush = new SolidBrush(color);
        graphics.FillEllipse(brush, left, _thumb.Top, diameter, diameter);
        graphics.FillEllipse(brush, left, _thumb.Bottom - diameter, diameter, diameter);
        graphics.FillRectangle(brush, left, _thumb.Top + diameter / 2, diameter, _thumb.Height - diameter);
    }

    private void DrawArrow(Graphics graphics, Part part, int y, int direction)
    {
        int x = Thickness / 2;
        int radius = Math.Max(3, Thickness / 5);
        Color color = _pressed == part ? Color.FromArgb(110, 175, 237)
            : _hover == part ? Color.White
            : Color.FromArgb(165, 183, 204);
        using var pen = new Pen(color, Math.Max(1.5f, Thickness / 10f));
        graphics.DrawLines(pen, new[]
        {
            new Point(x - radius, y - direction),
            new Point(x, y + direction * 2),
            new Point(x + radius, y - direction),
        });
    }

    /// <summary>Covers the native bar of a <see cref="DataGridView"/>.</summary>
    private sealed class GridSource : IScrollSource
    {
        private readonly DataGridView _grid;
        private readonly ScrollBar _bar;
        private readonly bool _horizontal;

        public GridSource(DataGridView grid, ScrollBar bar, bool horizontal)
        {
            _grid = grid;
            _bar = bar;
            _horizontal = horizontal;
        }

        private int RowHeight
        {
            get
            {
                int height = _grid.Rows.Count > 0 ? _grid.Rows[0].Height : _grid.RowTemplate.Height;
                return Math.Max(1, height);
            }
        }

        public Rectangle? GetBounds(Control overlayParent)
        {
            if (!_grid.Visible || !_bar.Visible || _bar.Width <= 0 || _bar.Height <= 0) return null;
            var screen = _bar.RectangleToScreen(_bar.ClientRectangle);
            return new Rectangle(overlayParent.PointToClient(screen.Location), _bar.Size);
        }

        public bool TryGetState(out ScrollState state)
        {
            if (!_bar.Visible)
            {
                state = default;
                return false;
            }

            if (_horizontal)
            {
                int maximum = Math.Max(0, _bar.Maximum - _bar.LargeChange + 1);
                int page = Math.Max(1, _bar.LargeChange);
                int value = Math.Clamp(_grid.HorizontalScrollingOffset, 0, maximum);
                state = new ScrollState(value, maximum, page);
            }
            else
            {
                int rowHeight = RowHeight;
                int rows = _grid.Rows.Count;
                int displayed = Math.Max(1, _grid.DisplayedRowCount(false));
                int maximum = Math.Max(0, (rows - displayed) * rowHeight);
                int value = Math.Clamp(_grid.VerticalScrollingOffset, 0, maximum);
                state = new ScrollState(value, maximum, Math.Max(rowHeight, displayed * rowHeight));
            }
            return true;
        }

        public void MoveTo(int value)
        {
            // Drive the native bar like a user drag (WM_*SCROLL / SB_THUMBTRACK):
            // setting ScrollBar.Value alone does not scroll the grid, it only
            // moves the hidden native thumb and the overlay would snap back.
            const int WmHScroll = 0x0114;
            const int WmVScroll = 0x0115;
            const int SbThumbTrack = 5;

            int maxValue = Math.Max(_bar.Minimum, _bar.Maximum - _bar.LargeChange + 1);
            int clamped = Math.Clamp(value, _bar.Minimum, maxValue);
            _bar.Value = clamped;
            int message = _horizontal ? WmHScroll : WmVScroll;
            IntPtr wParam = (IntPtr)((SbThumbTrack << 16) | (clamped & 0xFFFF));
            SendScrollMessage(_bar.Handle, message, wParam, _bar.Handle);
        }

        public int SmallStep => _horizontal
            ? Math.Max(16, (int)(_bar.LargeChange / 10.0))
            : RowHeight;

        public int LargeStep => Math.Max(1, _bar.LargeChange);

        public int WheelStep => _horizontal
            ? Math.Max(16, (int)(_bar.LargeChange / 8.0))
            : RowHeight;
    }

    /// <summary>Covers the native vertical bar of a multiline text box.</summary>
    private sealed class TextSource : IScrollSource
    {
        private readonly TextBoxBase _box;
        private int _page = 1;

        public TextSource(TextBoxBase box) => _box = box;

        public Rectangle? GetBounds(Control overlayParent)
        {
            if (!_box.Visible || !_box.IsHandleCreated) return null;

            var clientTopLeft = overlayParent.PointToClient(_box.PointToScreen(Point.Empty));
            var clientRight = overlayParent.PointToClient(
                _box.PointToScreen(new Point(_box.ClientSize.Width, 0)));
            var windowRight = overlayParent.PointToClient(
                _box.PointToScreen(new Point(_box.Width, 0)));

            int gutter = windowRight.X - clientRight.X;
            if (gutter <= 2) return null;
            return new Rectangle(clientRight.X, clientTopLeft.Y, gutter, _box.ClientSize.Height);
        }

        public bool TryGetState(out ScrollState state)
        {
            if (!_box.IsHandleCreated || !TryRead(out var info))
            {
                state = default;
                return false;
            }

            _page = Math.Max(1, (int)info.Page);
            int maximum = Math.Max(0, info.Maximum - info.Minimum - _page + 1);
            int value = Math.Clamp(info.Position - info.Minimum, 0, maximum);
            state = new ScrollState(value, maximum, _page);
            return true;
        }

        public void MoveTo(int value)
        {
            if (!_box.IsHandleCreated || !TryRead(out var info)) return;
            int page = Math.Max(1, (int)info.Page);
            int maximum = Math.Max(0, info.Maximum - info.Minimum - page + 1);
            int current = Math.Clamp(info.Position - info.Minimum, 0, maximum);
            int delta = Math.Clamp(value, 0, maximum) - current;
            if (delta != 0) SendMessage(_box.Handle, EmLinesScroll, IntPtr.Zero, (IntPtr)delta);
        }

        private bool TryRead(out ScrollInfo info)
        {
            info = new ScrollInfo
            {
                Size = (uint)Marshal.SizeOf<ScrollInfo>(),
                Mask = 7, // SIF_RANGE | SIF_PAGE | SIF_POS
            };
            return GetScrollInfo(_box.Handle, SbVert, ref info);
        }

        public int SmallStep => 1;
        public int LargeStep => _page;
        public int WheelStep => 1;
    }
}
