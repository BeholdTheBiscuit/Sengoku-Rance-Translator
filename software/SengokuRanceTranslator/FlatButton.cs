namespace SengokuRanceTranslator;

/// <summary>
/// Button with owner-drawn background, border and text (modelled on ACCT's
/// <c>SingleClickButton</c>). Drawing the caption ourselves guarantees it is
/// painted on the first paint even under Wine, where themed standard buttons
/// can show no text until focus/click. No focus rectangle is ever drawn.
/// </summary>
public sealed class FlatButton : Button
{
    protected override bool ShowFocusCues => false;
    protected override bool ShowKeyboardCues => false;

    protected override void WndProc(ref Message message)
    {
        const int WmLeftButtonDown = 0x0201;
        const int WmLeftButtonDoubleClick = 0x0203;

        if (message.Msg == WmLeftButtonDoubleClick)
            message.Msg = WmLeftButtonDown;

        base.WndProc(ref message);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        bool hovered = Enabled && ClientRectangle.Contains(PointToClient(MousePosition));
        bool pressed = hovered && Capture && (MouseButtons & MouseButtons.Left) != 0;
        Color background = pressed ? FlatAppearance.MouseDownBackColor
            : hovered ? FlatAppearance.MouseOverBackColor
            : BackColor;

        e.Graphics.FillRectangle(new SolidBrush(background), ClientRectangle);
        if (FlatAppearance.BorderSize > 0)
        {
            using var outline = new Pen(FlatAppearance.BorderColor, FlatAppearance.BorderSize);
            e.Graphics.DrawRectangle(outline, 0, 0, Math.Max(0, Width - 1), Math.Max(0, Height - 1));
        }

        Color ink = Enabled ? ForeColor : Theme.Muted;
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ink,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix |
            TextFormatFlags.PreserveGraphicsClipping);
    }
}
