using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace SengokuRanceTranslator;

/// <summary>A single choice shown in a <see cref="FilterDropdownButton"/>.</summary>
public sealed record FilterOption(string Value, string Display);

/// <summary>
/// Filter button with a drop-down list, modelled on ACCT's quick "Filter status"
/// and "Filter scope" menus.
///
/// The button paints its caption and a down arrow like ACCT's SingleClickButton;
/// the menu is a dark <see cref="ContextMenuStrip"/> with the same compact check
/// mark and hover highlight. One click opens the list and the next click closes
/// it, even when the main window is not active (the same message-filter pattern
/// used by <see cref="ColumnsButton"/>).
/// </summary>
public sealed class FilterDropdownButton : Button
{
    private const int WmMouseActivate = 0x0021;
    private const int MaActivate = 1;
    private const int CaptionInset = 8;
    private const int ArrowReserve = 18;

    private static readonly List<FilterDropdownButton> OpenButtons = new();

    private readonly ContextMenuStrip _menu;
    private readonly List<FilterOption> _options = new();
    private readonly System.Windows.Forms.Timer _focusMonitor;
    private readonly PopupMessageFilter _messageFilter;
    private readonly Bitmap _checkImage = CreateCheckImage(true);
    private readonly Bitmap _blankImage = CreateCheckImage(false);

    private string _selectedValue = "";
    private Rectangle _popupAnchor;

    public FilterDropdownButton()
    {
        FlatStyle = FlatStyle.Flat;
        UseMnemonic = false;
        TextAlign = ContentAlignment.MiddleLeft;
        Padding = new Padding(CaptionInset, 0, ArrowReserve, 0);

        _menu = new ContextMenuStrip
        {
            AutoClose = false,
            ShowCheckMargin = false,
            ShowImageMargin = true,
            BackColor = Theme.Surface,
            ForeColor = Theme.Text,
            Font = new Font("Segoe UI", 9.5f),
            ImageScalingSize = new Size(14, 14),
            Renderer = new PopupRenderer(),
        };
        _menu.Opening += (_, _) => UpdateChecks();
        _menu.Closed += (_, _) =>
        {
            StopFocusMonitor();
            OpenButtons.Remove(this);
        };

        _focusMonitor = new System.Windows.Forms.Timer { Interval = 150 };
        _focusMonitor.Tick += FocusMonitorTick;

        _messageFilter = new PopupMessageFilter(this);
        Application.AddMessageFilter(_messageFilter);

        // Mouse clicks are consumed by the message filter (so the list is not
        // auto-closed and reopened); this covers keyboard/accessibility invoke.
        Click += (_, _) => TogglePopup();
    }

    /// <summary>Raised after the user picks a different value.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>The value currently selected; empty when no options are available.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [Browsable(false)]
    public string SelectedValue
    {
        get => _selectedValue;
        set
        {
            if (_selectedValue == value) return;
            _selectedValue = value;
            UpdateCaption();
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>True while the drop-down list is displayed.</summary>
    public bool IsPopupOpen => _menu.Visible;

    /// <summary>Screen-space bounds of the open list.</summary>
    public Rectangle PopupScreenBounds => _menu.Visible ? _menu.Bounds : Rectangle.Empty;

    internal Rectangle OwnerScreenBounds => RectangleToScreen(ClientRectangle);

    /// <summary>Fills the drop-down with the available choices and selects the first one if needed.</summary>
    public void SetOptions(IEnumerable<FilterOption> options)
    {
        _options.Clear();
        _options.AddRange(options);
        _menu.Items.Clear();

        foreach (FilterOption option in _options)
        {
            var item = new ToolStripMenuItem(option.Display)
            {
                Tag = option.Value,
                ForeColor = Theme.Text,
                // Every row carries an image so the text column stays aligned.
                Image = _blankImage,
            };
            item.Click += (_, _) =>
            {
                ClosePopup();
                SelectOption(option.Value);
            };
            _menu.Items.Add(item);
        }

        bool stillValid = _options.Exists(option => option.Value == _selectedValue);
        if (!stillValid && _options.Count > 0)
        {
            // Default silently: no ValueChanged while the form is still being built.
            _selectedValue = _options[0].Value;
        }

        UpdateCaption();
    }

    /// <summary>Applies the dark colours for this control (called by <see cref="Theme"/>).</summary>
    internal void ApplyTheme()
    {
        FlatStyle = FlatStyle.Flat;
        UseVisualStyleBackColor = false;
        BackColor = Theme.Surface;
        ForeColor = Theme.Text;
        Font = new Font("Segoe UI", 9.5f);
        Cursor = Cursors.Hand;
        FlatAppearance.BorderSize = 1;
        FlatAppearance.BorderColor = Theme.Border;
        FlatAppearance.MouseOverBackColor = Theme.Surface2;
        FlatAppearance.MouseDownBackColor = Theme.Border;
    }

    private void SelectOption(string value)
    {
        if (_selectedValue == value) return;
        _selectedValue = value;
        UpdateCaption();
        ValueChanged?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateCaption()
    {
        FilterOption? selected = _options.Find(option => option.Value == _selectedValue);
        Text = selected?.Display ?? "";
        Invalidate();
    }

    private void UpdateChecks()
    {
        // Only the image is swapped: leaving Checked off avoids the professional
        // renderer painting the system (accent-blue) check background.
        foreach (ToolStripItem item in _menu.Items)
        {
            if (item is not ToolStripMenuItem menuItem) continue;
            bool isChecked = (string?)menuItem.Tag == _selectedValue;
            menuItem.Checked = false;
            menuItem.Image = isChecked ? _checkImage : _blankImage;
        }
    }

    private void TogglePopup()
    {
        if (IsPopupOpen)
        {
            ClosePopup();
            return;
        }

        if (_options.Count == 0) return;

        foreach (FilterDropdownButton other in OpenButtons.ToArray())
            if (!ReferenceEquals(other, this))
                other.ClosePopup();

        UpdateChecks();
        _menu.Show(this, new Point(0, Height));
        _popupAnchor = OwnerScreenBounds;
        if (!OpenButtons.Contains(this)) OpenButtons.Add(this);
        _focusMonitor.Start();
    }

    private void ClosePopup()
    {
        if (_menu.Visible) _menu.Close();
        StopFocusMonitor();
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

        // The list is a separate top-level window: close it rather than leave it
        // floating where the owner used to be when the app window moves/resizes.
        if (OwnerScreenBounds != _popupAnchor)
        {
            ClosePopup();
            return;
        }

        GetWindowThreadProcessId(foreground, out uint processId);
        if (processId != (uint)Environment.ProcessId)
            ClosePopup();
    }

    private void StopFocusMonitor() => _focusMonitor.Stop();

    protected override void OnPaint(PaintEventArgs e)
    {
        bool hovered = Enabled && ClientRectangle.Contains(PointToClient(MousePosition));
        bool pressed = hovered && Capture && (MouseButtons & MouseButtons.Left) != 0;
        Color background = pressed ? ControlPaint.Dark(BackColor, 0.06f)
            : hovered ? FlatAppearance.MouseOverBackColor : BackColor;

        using (var brush = new SolidBrush(background))
            e.Graphics.FillRectangle(brush, ClientRectangle);
        using (var outline = new Pen(FlatAppearance.BorderColor))
            e.Graphics.DrawRectangle(outline, 0, 0, Width - 1, Height - 1);

        Color ink = Enabled ? ForeColor : Theme.Muted;
        var textBounds = new Rectangle(CaptionInset, 1,
            Math.Max(0, Width - CaptionInset - ArrowReserve), Height - 2);
        TextRenderer.DrawText(e.Graphics, Text, Font, textBounds, ink,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

        DrawArrow(e.Graphics, ink);
    }

    private void DrawArrow(Graphics graphics, Color color)
    {
        int x = Width - 11;
        int y = Height / 2;
        using var brush = new SolidBrush(color);
        // Draw both endpoints of each row; a filled triangle clips the right edge.
        for (int halfWidth = 3; halfWidth >= 0; halfWidth--)
            graphics.FillRectangle(brush, x - halfWidth, y + 2 - halfWidth, 2 * halfWidth + 1, 1);
    }

    /// <summary>Builds the small check mark (or a transparent spacer) shown at the left of a row.</summary>
    private static Bitmap CreateCheckImage(bool drawCheck)
    {
        var image = new Bitmap(14, 14);
        if (!drawCheck) return image;

        using var graphics = Graphics.FromImage(image);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (var fill = new SolidBrush(Color.FromArgb(51, 70, 94)))
            graphics.FillRectangle(fill, 0, 0, 14, 14);

        using var ink = new Pen(Color.FromArgb(174, 215, 250), 1.8f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };
        graphics.DrawLines(ink, new[]
        {
            new PointF(14 * .23f, 14 * .51f),
            new PointF(14 * .42f, 14 * .70f),
            new PointF(14 * .77f, 14 * .31f),
        });
        return image;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Space or Keys.Enter)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            TogglePopup();
            return;
        }

        if (e.KeyCode == Keys.Escape && IsPopupOpen)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            ClosePopup();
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
            OpenButtons.Remove(this);
            _menu.Close();
            _menu.Dispose();
            _checkImage.Dispose();
            _blankImage.Dispose();
        }

        base.Dispose(disposing);
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    /// <summary>
    /// Handles the owner button click before WinForms auto-closes the menu (which
    /// would otherwise re-open it) and closes the list on outside clicks.
    /// </summary>
    private sealed class PopupMessageFilter : IMessageFilter
    {
        private const int WmMouseActivate = 0x0021;
        private const int WmLeftButtonDown = 0x0201;
        private const int WmLeftButtonDoubleClick = 0x0203;
        private const int WmRightButtonDown = 0x0204;
        private const int WmMiddleButtonDown = 0x0207;
        private const int WmMouseWheel = 0x020A;

        private readonly FilterDropdownButton _owner;

        public PopupMessageFilter(FilterDropdownButton owner) => _owner = owner;

        public bool PreFilterMessage(ref Message message)
        {
            if (!_owner.IsHandleCreated) return false;

            if ((message.Msg == WmLeftButtonDown || message.Msg == WmLeftButtonDoubleClick) &&
                message.HWnd == _owner.Handle)
            {
                if (!_owner.Enabled || !_owner.Visible) return false;

                // Consume the message so the list is not closed and re-opened by
                // the same click: this is the exact toggle requested.
                _owner.TogglePopup();
                return true;
            }

            if (!_owner.IsPopupOpen) return false;

            if (message.HWnd == _owner.Handle) return false;
            if (_owner.OwnerScreenBounds.Contains(Control.MousePosition)) return false;

            bool isMouseDown = message.Msg is WmLeftButtonDown or WmRightButtonDown or WmMiddleButtonDown;
            bool isPointerEvent = isMouseDown || message.Msg is WmMouseActivate or WmMouseWheel;
            if (!isPointerEvent) return false;

            if (_owner.PopupScreenBounds.Contains(Control.MousePosition))
                return false;

            _owner.ClosePopup();
            return false;
        }
    }

    private sealed class PopupRenderer : ToolStripProfessionalRenderer
    {
        private static readonly Color HoverSurface = Color.FromArgb(56, 61, 69);

        public PopupRenderer() : base(new PopupColorTable()) { }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using var pen = new Pen(Theme.Border);
            Rectangle bounds = e.ToolStrip.ClientRectangle;
            e.Graphics.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected && !e.Item.Pressed) return;
            using var fill = new SolidBrush(HoverSurface);
            e.Graphics.FillRectangle(fill, new Rectangle(Point.Empty, e.Item.Size));
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Theme.Text : Theme.Muted;
            base.OnRenderItemText(e);
        }
    }

    private sealed class PopupColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => Theme.Surface;
        public override Color ImageMarginGradientBegin => Theme.Surface;
        public override Color ImageMarginGradientMiddle => Theme.Surface;
        public override Color ImageMarginGradientEnd => Theme.Surface;
        public override Color MenuBorder => Theme.Border;
        public override Color MenuItemBorder => Theme.Border;
        public override Color MenuItemSelected => Theme.Surface2;
        public override Color MenuItemSelectedGradientBegin => Theme.Surface2;
        public override Color MenuItemSelectedGradientEnd => Theme.Surface2;
        public override Color MenuItemPressedGradientBegin => Theme.Surface2;
        public override Color MenuItemPressedGradientEnd => Theme.Surface2;
    }
}
