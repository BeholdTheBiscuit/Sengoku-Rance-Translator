namespace SengokuRanceTranslator;

public sealed partial class MainForm
{
    private bool _scrollBarsInstalled;
    private DarkScrollBar? _gridVerticalBar;
    private DarkScrollBar? _gridHorizontalBar;
    private DarkScrollBar? _originalBar;
    private DarkScrollBar? _translationBar;
    private DarkScrollBar.GridCornerFiller? _gridCorner;

    /// <summary>
    /// Replaces the native light scrollbars with the ACCT-style dark overlay.
    /// Called once the window is shown, when all child handles exist.
    /// Overlays are also synced synchronously on layout/resize/paint (like ACCT),
    /// so the native light bars are not exposed while the window is resized or scrolled.
    /// </summary>
    private void InstallScrollBars()
    {
        if (_scrollBarsInstalled) return;
        _scrollBarsInstalled = true;

        _gridVerticalBar = DarkScrollBar.AttachToGrid(_grid, horizontal: false);
        _gridHorizontalBar = DarkScrollBar.AttachToGrid(_grid, horizontal: true);
        _gridCorner = DarkScrollBar.AttachGridCorner(_grid);
        _originalBar = DarkScrollBar.AttachToTextBox(_txtOriginal);
        _translationBar = DarkScrollBar.AttachToTextBox(_txtTranslation);

        HookScrollSync(_grid);
        HookScrollSync(_leftPanel);
        HookScrollSync(_rightPanel);
        HookScrollSync(_txtOriginal);
        HookScrollSync(_txtTranslation);

        // ACCT-style: sync after the host paints (its WndProc WM_PAINT hook).
        // The grid also raises Scroll when its bars move; text boxes repaint on scroll.
        _grid.Paint += (_, _) => SyncScrollBars();
        _grid.Scroll += (_, _) => SyncScrollBars();
        _txtOriginal.Paint += (_, _) => SyncScrollBars();
        _txtTranslation.Paint += (_, _) => SyncScrollBars();

        Resize += (_, _) => SyncScrollBars();
        SyncScrollBars();
    }

    private void HookScrollSync(Control control)
    {
        control.Layout += (_, _) => SyncScrollBars();
        control.Resize += (_, _) => SyncScrollBars();
        control.VisibleChanged += (_, _) => SyncScrollBars();
    }

    private void SyncScrollBars()
    {
        _gridVerticalBar?.Sync();
        _gridHorizontalBar?.Sync();
        _gridCorner?.Sync();
        _originalBar?.Sync();
        _translationBar?.Sync();
    }
}
