namespace SengokuRanceTranslator;

/// <summary>DataGridView with double buffering and no row resizing (smoother scrolling).</summary>
public sealed class DoubleBufferedDataGridView : DataGridView
{
    public DoubleBufferedDataGridView()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        DoubleBuffered = true;
        AllowUserToResizeRows = false;
    }
}