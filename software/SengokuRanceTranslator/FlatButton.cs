namespace SengokuRanceTranslator;

/// <summary>Standard button without a focus rectangle (no thick border or inner outline).</summary>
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
}