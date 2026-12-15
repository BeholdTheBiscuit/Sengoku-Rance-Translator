using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace SengokuRanceTranslator;

/// <summary>
/// "Columns" drop-down button, modelled on ACCT's "All Routes" filter popup.
///
/// One click on the button opens the menu and the next click closes it, even
/// when the main window is not active. Three pieces cooperate:
/// <list type="bullet">
/// <item>The form answers WM_MOUSEACTIVATE with MA_ACTIVATE, so the click that
/// activates an inactive window is not swallowed.</item>
/// <item>An application message filter handles the click on the owner button
/// before WinForms can auto-close the dropdown and deliver a second click that
/// would immediately reopen it. The filter consumes that mouse message.</item>
/// <item>The dropdown has AutoClose = false and is closed explicitly by the
/// filter (outside click) or by a foreground-process monitor.</item>
/// </list>
/// </summary>
public sealed class ColumnsButton : Button
{
    private const int WmMouseActivate = 0x0021;
    private const int MaActivate = 1;

    private const int PopupRowHeight = 26;
    private const int PopupMaxVisibleRows = 12;
    private const int PopupMinWidth = 190;
    private const int PopupMaxWidth = 340;

    private readonly ToolStripDropDown _popup;
    private readonly ToolStripControlHost _host;
    private readonly Panel _panel;
    private readonly ListBox _list;
    private readonly List<bool> _checkedColumns = new();
    private readonly System.Windows.Forms.Timer _focusMonitor;
    private readonly ColumnsPopupMessageFilter _messageFilter;

    private DataGridView? _grid;
    private bool _rebuildingItems;
    private int _hoverIndex = -1;

    /// <summary>Attaches the grid whose column visibility is controlled by this button.</summary>
    public void AttachGrid(DataGridView grid)
    {
        if (ReferenceEquals(_grid, grid)) return;
        _grid = grid;
        if (IsPopupOpen) ClosePopup();
    }

    public ColumnsButton()
    {
        _list = new ListBox
        {
            DrawMode = DrawMode.OwnerDrawVariable,
            IntegralHeight = false,
            BorderStyle = BorderStyle.None,
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            SelectionMode = SelectionMode.One,
            TabIndex = 0,
        };
        _list.MeasureItem += (_, e) => e.ItemHeight = PopupRowHeight;
        _list.DrawItem += DrawColumnItem;
        _list.MouseClick += ListMouseClick;
        _list.MouseMove += (_, e) => UpdateHover(_list.IndexFromPoint(e.Location));
        _list.MouseLeave += (_, _) => UpdateHover(-1);
        _list.KeyDown += ListKeyDown;

        _panel = new Panel
        {
            BackColor = Theme.Surface,
            Padding = Padding.Empty,
            Margin = Padding.Empty,
        };
        _panel.Controls.Add(_list);

        _host = new ToolStripControlHost(_panel)
        {
            AutoSize = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
        };

        _popup = new ToolStripDropDown
        {
            Padding = new Padding(1),
            AutoClose = false,
            AutoSize = false,
            Renderer = new PopupRenderer(),
        };
        _popup.Items.Add(_host);
        _popup.Closed += (_, _) => StopFocusMonitor();

        _focusMonitor = new System.Windows.Forms.Timer { Interval = 150 };
        _focusMonitor.Tick += FocusMonitorTick;

        _messageFilter = new ColumnsPopupMessageFilter(this);
        Application.AddMessageFilter(_messageFilter);
    }

    /// <summary>True while the column menu is displayed.</summary>
    public bool IsPopupOpen => _popup.Visible;

    /// <summary>Screen-space bounds of the open menu.</summary>
    public Rectangle PopupScreenBounds => _popup.Visible ? _popup.Bounds : Rectangle.Empty;

    internal Rectangle OwnerScreenBounds => RectangleToScreen(ClientRectangle);

    private void TogglePopup()
    {
        if (IsPopupOpen)
        {
            ClosePopup();
            return;
        }

        if (_grid is null) return;

        RebuildItems();
        ShowPopup();
    }

    private void ClosePopup()
    {
        if (_popup.Visible) _popup.Close();
        StopFocusMonitor();
    }

    private void RebuildItems()
    {
        if (_grid is null) return;

        _rebuildingItems = true;
        try
        {
            _list.Items.Clear();
            _checkedColumns.Clear();
            foreach (DataGridViewColumn column in _grid.Columns)
            {
                _list.Items.Add(string.IsNullOrEmpty(column.HeaderText) ? column.Name : column.HeaderText);
                _checkedColumns.Add(column.Visible);
            }
        }
        finally
        {
            _rebuildingItems = false;
        }

        _hoverIndex = -1;
        ResizePopup();
    }

    private void ResizePopup()
    {
        int rows = Math.Min(Math.Max(_list.Items.Count, 1), PopupMaxVisibleRows);
        int width = PopupMinWidth;
        foreach (object? item in _list.Items)
        {
            int measured = TextRenderer.MeasureText(item?.ToString() ?? string.Empty, _list.Font, Size.Empty,
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width + 48;
            width = Math.Max(width, measured);
        }
        width = Math.Min(width, PopupMaxWidth);

        int listHeight = rows * PopupRowHeight;
        _list.Location = Point.Empty;
        _list.Size = new Size(width, listHeight);
        _panel.Size = _list.Size;
        _host.Size = _panel.Size;

        // Size the drop-down to the content exactly: no leftover strip under the
        // last row (AutoSize would add padding and leave blank space).
        _popup.Size = new Size(_panel.Width + _popup.Padding.Horizontal,
            _panel.Height + _popup.Padding.Vertical);
    }

    private void ShowPopup()
    {
        _popup.PerformLayout();
        Size size = _popup.Size;

        Point anchor = PointToScreen(new Point(0, Height));
        Rectangle workArea = Screen.FromControl(this).WorkingArea;
        int x = Math.Max(workArea.Left, Math.Min(anchor.X, workArea.Right - size.Width));
        int y = anchor.Y;
        if (y + size.Height > workArea.Bottom)
            y = PointToScreen(Point.Empty).Y - size.Height;
        y = Math.Max(workArea.Top, Math.Min(y, workArea.Bottom - size.Height));

        _popup.Show(this, PointToClient(new Point(x, y)));
        _focusMonitor.Start();
    }

    private void ToggleColumn(int index)
    {
        if (_rebuildingItems || _grid is null) return;
        if (index < 0 || index >= _grid.Columns.Count || index >= _checkedColumns.Count) return;

        bool visible = !_checkedColumns[index];
        _checkedColumns[index] = visible;
        _grid.Columns[index].Visible = visible;
        if (index < _list.Items.Count) _list.Invalidate(_list.GetItemRectangle(index));
    }

    private void ListMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        int index = _list.IndexFromPoint(e.Location);
        if (index >= 0) ToggleColumn(index);
    }

    private void DrawColumnItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _list.Items.Count) return;

        Graphics graphics = e.Graphics;
        bool hovered = e.Index == _hoverIndex;
        using (var background = new SolidBrush(hovered ? Theme.Surface2 : Theme.Surface))
            graphics.FillRectangle(background, e.Bounds);

        const int boxSize = 14;
        var box = new Rectangle(e.Bounds.X + 8, e.Bounds.Y + (e.Bounds.Height - boxSize) / 2, boxSize, boxSize);
        bool isChecked = e.Index < _checkedColumns.Count && _checkedColumns[e.Index];

        using (var fill = new SolidBrush(isChecked ? Theme.Accent : Theme.Surface2))
        using (var outline = new Pen(isChecked ? Theme.Accent : Theme.Border))
        {
            graphics.FillRectangle(fill, box);
            graphics.DrawRectangle(outline, box.X, box.Y, box.Width - 1, box.Height - 1);
        }

        if (isChecked)
        {
            using var tick = new Pen(Color.White, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
            };
            graphics.DrawLines(tick, new[]
            {
                new Point(box.Left + 3, box.Top + 7),
                new Point(box.Left + 6, box.Top + 10),
                new Point(box.Left + 11, box.Top + 4),
            });
        }

        int textLeft = box.Right + 8;
        var textBounds = new Rectangle(textLeft, e.Bounds.Y,
            Math.Max(0, e.Bounds.Right - textLeft - 8), e.Bounds.Height);
        TextRenderer.DrawText(graphics, _list.Items[e.Index]?.ToString() ?? string.Empty, _list.Font, textBounds,
            Theme.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                        TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private void UpdateHover(int index)
    {
        if (index == _hoverIndex) return;
        int previous = _hoverIndex;
        _hoverIndex = index;
        if (previous >= 0 && previous < _list.Items.Count)
            _list.Invalidate(_list.GetItemRectangle(previous));
        if (_hoverIndex >= 0)
            _list.Invalidate(_list.GetItemRectangle(_hoverIndex));
    }

    private void ListKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            ClosePopup();
            return;
        }

        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            ToggleColumn(_list.SelectedIndex);
        }
    }

    private void FocusMonitorTick(object? sender, EventArgs e)
    {
        if (!IsPopupOpen)
        {
            StopFocusMonitor();
            return;
        }

        IntPtr foreground = GetForegroundWindow();
        if (foreground == IntPtr.Zero) return;

        GetWindowThreadProcessId(foreground, out uint processId);
        if (processId != (uint)Environment.ProcessId)
            ClosePopup();
    }

    private void StopFocusMonitor() => _focusMonitor.Stop();

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            TogglePopup();
            return;
        }

        base.OnKeyDown(e);
    }

    protected override void WndProc(ref Message message)
    {
        // A click on the button must reach our message filter instead of being
        // consumed by the activation of an inactive window.
        if (message.Msg == WmMouseActivate)
        {
            message.Result = (IntPtr)MaActivate;
            return;
        }

        base.WndProc(ref message);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Application.RemoveMessageFilter(_messageFilter);
            _focusMonitor.Stop();
            _focusMonitor.Dispose();
            _popup.Close();
            _popup.Dispose();
        }

        base.Dispose(disposing);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    /// <summary>
    /// Handles the owner button click before WinForms auto-closes the dropdown
    /// (which would otherwise re-open it) and closes the menu on outside clicks.
    /// </summary>
    private sealed class ColumnsPopupMessageFilter : IMessageFilter
    {
        private const int WmMouseActivate = 0x0021;
        private const int WmLeftButtonDown = 0x0201;
        private const int WmLeftButtonDoubleClick = 0x0203;
        private const int WmRightButtonDown = 0x0204;
        private const int WmMiddleButtonDown = 0x0207;
        private const int WmMouseWheel = 0x020A;

        private readonly ColumnsButton _owner;

        public ColumnsPopupMessageFilter(ColumnsButton owner) => _owner = owner;

        public bool PreFilterMessage(ref Message message)
        {
            if (!_owner.IsHandleCreated) return false;

            if ((message.Msg == WmLeftButtonDown || message.Msg == WmLeftButtonDoubleClick) &&
                message.HWnd == _owner.Handle)
            {
                if (!_owner.Enabled || !_owner.Visible) return false;

                // Consume the message so the dropdown is not closed and re-opened
                // by the same click: this is the exact toggle requested.
                _owner.TogglePopup();
                return true;
            }

            if (!_owner.IsPopupOpen) return false;

            // A click on the owner is handled above (or during activation by the
            // following left-button-down); do not consume it here as an outside
            // click, or the same click would close and immediately reopen the menu.
            if (message.HWnd == _owner.Handle) return false;
            if (_owner.OwnerScreenBounds.Contains(Control.MousePosition)) return false;

            bool isMouseDown = message.Msg == WmLeftButtonDown ||
                               message.Msg == WmRightButtonDown ||
                               message.Msg == WmMiddleButtonDown;
            bool isPointerEvent = isMouseDown || message.Msg == WmMouseActivate || message.Msg == WmMouseWheel;
            if (!isPointerEvent) return false;

            if (_owner.PopupScreenBounds.Contains(Control.MousePosition))
                return false;

            _owner.ClosePopup();
            return false;
        }
    }

    private sealed class PopupRenderer : ToolStripProfessionalRenderer
    {
        public PopupRenderer() : base(new PopupColorTable()) { }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using var pen = new Pen(Theme.Border);
            Rectangle bounds = e.ToolStrip.ClientRectangle;
            e.Graphics.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
        }
    }

    private sealed class PopupColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => Theme.Surface;
        public override Color ImageMarginGradientBegin => Theme.Surface;
        public override Color ImageMarginGradientMiddle => Theme.Surface;
        public override Color ImageMarginGradientEnd => Theme.Surface;
        public override Color MenuBorder => Theme.Border;
        public override Color MenuItemSelected => Theme.Surface2;
        public override Color MenuItemSelectedGradientBegin => Theme.Surface2;
        public override Color MenuItemSelectedGradientEnd => Theme.Surface2;
    }
}
