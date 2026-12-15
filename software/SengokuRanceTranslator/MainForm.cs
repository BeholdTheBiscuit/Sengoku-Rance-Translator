namespace SengokuRanceTranslator;

/// <summary>
/// Main window: path configuration, text catalog and AIN pipeline.
/// </summary>
public sealed partial class MainForm : Form
{
    private readonly ProjectPaths _paths = ProjectPaths.Detect();
    private CatalogDb? _db;
    private List<CatalogRow> _rows = new();

    private int _page;
    private const int PageSize = 200;
    private bool _settingPage;
    private readonly SearchFocusFilter _searchFocusFilter;

    /// <summary>Creates the window and auto-loads the catalog if present.</summary>
    public MainForm()
    {
        // Registered before the controls: their message filters (the dropdowns)
        // consume mouse clicks, so this one must run first to see them.
        _searchFocusFilter = new SearchFocusFilter(this);

        InitializeComponent();
        if (DesignMode) return;

        Application.AddMessageFilter(_searchFocusFilter);
        _searchFocusFilter.SearchBox = _txtSearch;
        ConfigureGrid();
        _rightPanel.Resize += (_, _) => LayoutSidePanel();
        _txtOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _txtTranslation.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        LoadPathsToUi();
        Log("Ready. Project folder: " + _paths.Root);
        AutoLoadCatalog();
        UpdateInstallButtonLabel();
        Theme.Apply(this);
    }

    private const int WmMouseActivate = 0x0021;
    private const int MaActivate = 1;

    protected override void WndProc(ref Message message)
    {
        // Like ACCT ActivationAwareMenuStrip: activate on inactive-window click
        // without eating the mouse message, so one click opens the menu.
        if (message.Msg == WmMouseActivate)
        {
            message.Result = (IntPtr)MaActivate;
            return;
        }
        base.WndProc(ref message);
    }

    private void AutoLoadCatalog()
    {
        ReadPathsFromUi();
        if (!File.Exists(_paths.CatalogDb))
        {
            Log("No catalog found: click 'Create/Update catalog'.");
            return;
        }

        try
        {
            OpenDb();
            RefreshGrid();
            Log($"Catalog loaded automatically: {_db!.CountAll()} entries.");
        }
        catch (Exception ex)
        {
            Log("ERROR loading catalog: " + ex.Message);
        }
    }

    private enum Picker { FileExe, FileAin, Folder }

    private void Browse(TextBox box, Picker mode)
    {
        if (mode == Picker.Folder)
        {
            using var d = new FolderBrowserDialog { Description = "Select folder", ShowNewFolderButton = true };
            if (d.ShowDialog(this) == DialogResult.OK) box.Text = d.SelectedPath;
            return;
        }

        using var ofd = new OpenFileDialog
        {
            Title = "Select file",
            CheckFileExists = true,
            Filter = mode == Picker.FileExe
                ? "Executables (*.exe)|*.exe|All files (*.*)|*.*"
                : "File AIN (*.ain)|*.ain|All files (*.*)|*.*",
        };
        if (ofd.ShowDialog(this) == DialogResult.OK) box.Text = ofd.FileName;
        if (box == _txtProbe) UpdateInstallButtonLabel();
    }

    private void BtnBrowseAlice_Click(object? sender, EventArgs e) => Browse(_txtAlice, Picker.FileExe);
    private void BtnBrowseBase_Click(object? sender, EventArgs e) => Browse(_txtBase, Picker.FileAin);
    private void BtnBrowseProbe_Click(object? sender, EventArgs e) => Browse(_txtProbe, Picker.FileAin);
    private void BtnBrowseExtract_Click(object? sender, EventArgs e) => Browse(_txtExtract, Picker.Folder);
    private void BtnBrowseCatalog_Click(object? sender, EventArgs e) => Browse(_txtCatalogDir, Picker.Folder);
    private void BtnBrowseBuild_Click(object? sender, EventArgs e) => Browse(_txtBuild, Picker.Folder);

    private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        _page = 0;
        RefreshGrid();
    }

    private void Filter_Changed(object? sender, EventArgs e)
    {
        _page = 0;
        RefreshGrid();
    }

    private void NumPage_ValueChanged(object? sender, EventArgs e)
    {
        if (_settingPage || _db is null) return;
        _page = (int)_numPage.Value - 1;
        RefreshGrid();
    }

    private void BtnShow_Click(object? sender, EventArgs e)
    {
        _page = 0;
        RefreshGrid();
    }

    private void BtnApproved_Click(object? sender, EventArgs e) => BulkStatus("approved");
    private void BtnSkip_Click(object? sender, EventArgs e) => BulkStatus("skip");
    private void BtnTranslated_Click(object? sender, EventArgs e) => BulkStatus("translated");
    private void BtnTodo_Click(object? sender, EventArgs e) => BulkStatus("todo");
    private void BtnClear_Click(object? sender, EventArgs e) => BulkClear();
    private void BtnReclassify_Click(object? sender, EventArgs e) => BulkReclassify();
    private void BtnPrev_Click(object? sender, EventArgs e) => ChangePage(-1);
    private void BtnNext_Click(object? sender, EventArgs e) => ChangePage(1);

    private void UpdateInstallButtonLabel()
    {
        var folder = "";
        try { folder = Path.GetFileName(Path.GetDirectoryName(_txtProbe.Text.Trim()) ?? ""); }
        catch { /* invalid path: keep the default text */ }

        if (string.IsNullOrEmpty(folder))
        {
            _btnInstall.Text = "Install to test copy";
            _tips.SetToolTip(_btnInstall, _txtProbe.Text.Trim());
            return;
        }

        const int max = 22;
        var display = folder.Length <= max ? folder : folder[..(max - 1)] + "â€¦";
        _btnInstall.Text = $"Install to {display}";
        _tips.SetToolTip(_btnInstall, _txtProbe.Text.Trim());
    }

    // ---- Path handling ----

    private void LoadPathsToUi()
    {
        _txtAlice.Text = _paths.AliceExe;
        _txtBase.Text = _paths.BaseAin;
        _txtProbe.Text = _paths.ProbeAin;
        _txtExtract.Text = _paths.ExtractDir;
        _txtCatalogDir.Text = _paths.CatalogDir;
        _txtBuild.Text = _paths.BuildDir;
    }

    private void ReadPathsFromUi()
    {
        _paths.AliceExe = _txtAlice.Text.Trim();
        _paths.BaseAin = _txtBase.Text.Trim();
        _paths.ProbeAin = _txtProbe.Text.Trim();
        _paths.ExtractDir = _txtExtract.Text.Trim();
        _paths.CatalogDir = _txtCatalogDir.Text.Trim();
        _paths.BuildDir = _txtBuild.Text.Trim();
        _paths.DumpFile = Path.Combine(_paths.ExtractDir, ProjectPaths.DumpFileName);
        _paths.CatalogFile = Path.Combine(_paths.CatalogDir, ProjectPaths.CatalogFileName);
        _paths.CatalogDb = Path.Combine(_paths.CatalogDir, ProjectPaths.CatalogDbName);
        _paths.BuildAin = Path.Combine(_paths.BuildDir, ProjectPaths.BuildAinName);
    }

    private void Log(string msg)
    {
        _statusLabel.Text = msg;
    }

    private void EnsurePaths()
    {
        ReadPathsFromUi();
        if (!File.Exists(_paths.AliceExe)) throw new FileNotFoundException("alice.exe not found:", _paths.AliceExe);
        if (!File.Exists(_paths.BaseAin)) throw new FileNotFoundException("base AIN not found:", _paths.BaseAin);
        Directory.CreateDirectory(_paths.ExtractDir);
        Directory.CreateDirectory(_paths.CatalogDir);
        Directory.CreateDirectory(_paths.BuildDir);
    }

    private CatalogDb OpenDb()
    {
        ReadPathsFromUi();
        Directory.CreateDirectory(_paths.CatalogDir);
        _db ??= new CatalogDb(_paths.CatalogDb);
        return _db;
    }

    private async Task RunAliceAsync(IEnumerable<string> args, string what)
    {
        Log($"{what}â€¦");
        var (code, output) = await AliceRunner.RunAsync(_paths.AliceExe, args);
        if (!string.IsNullOrWhiteSpace(output)) Log(output.Trim());
        Log($"{what}: exit {code}");
        if (code != 0) throw new InvalidOperationException($"{what} failed (code {code}).");
    }

    // ---- Catalog and AIN actions ----

    private async void BtnExtract_Click(object? sender, EventArgs e)
    {
        try
        {
            EnsurePaths();
            await RunAliceAsync(new[] { "ain", "dump", "-t", "-o", _paths.DumpFile, _paths.BaseAin }, "Extracting text");
            Log($"Dump created: {_paths.DumpFile}");
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
    }

    private void BtnBuildCatalog_Click(object? sender, EventArgs e)
    {
        try
        {
            EnsurePaths();
            if (!File.Exists(_paths.DumpFile)) { Log("ERROR: dump not found. Run extraction first."); return; }

            var db = OpenDb();
            Log("Merging dump into catalogâ€¦");
            var (added, updated, obsolete) = db.MergeDump(File.ReadAllText(_paths.DumpFile));
            Log($"Catalog updated: {added} added, {updated} existing, {obsolete} no longer in dump. Total: {db.CountAll()}.");
            RefreshGrid();
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
    }

    private async void BtnImport_Click(object? sender, EventArgs e)
    {
        try
        {
            EnsurePaths();
            var db = OpenDb();
            var entries = db.ExportEntries();
            if (entries.Count == 0) { Log("ERROR: no entries with status 'approved' and a non-empty translation."); return; }

            int warn = 0;
            foreach (var en in entries)
            {
                if (DumpCatalog.CountPlaceholders(en.Original) != DumpCatalog.CountPlaceholders(en.Translation))
                {
                    warn++;
                    Log($"PLACEHOLDER WARNING: {en.Type}[{en.Id}] original={DumpCatalog.CountPlaceholders(en.Original)} translation={DumpCatalog.CountPlaceholders(en.Translation)}");
                }
            }

            File.WriteAllText(_paths.CatalogFile, DumpCatalog.Write(entries));
            Log($"Import file: {_paths.CatalogFile} ({entries.Count} entries, {warn} warnings).");

            await RunAliceAsync(new[] { "ain", "edit", "-t", _paths.CatalogFile, "-o", _paths.BuildAin, _paths.BaseAin }, "Compiling AIN");
            Log($"AIN created: {_paths.BuildAin}");
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
    }

    private async void BtnCompare_Click(object? sender, EventArgs e)
    {
        try
        {
            EnsurePaths();
            if (!File.Exists(_paths.BuildAin)) { Log("ERROR: no AIN in build. Run compilation first."); return; }

            Log("Validating AIN…");
            var (code, output) = await AliceRunner.RunAsync(
                _paths.AliceExe,
                new[] { "ain", "compare", _paths.BaseAin, _paths.BuildAin });
            if (!string.IsNullOrWhiteSpace(output)) Log(output.Trim());

            // alice ain compare: 0 = identical, 1 = files differ. A difference is
            // expected whenever translations have been applied, so code 1 is a
            // report (check the differing strings above), not a failure.
            if (code == 0)
                Log("Validation: AIN files match (no differences).");
            else if (code == 1)
                Log("Validation: AIN files differ. This is expected when translations are applied; check the differing strings above.");
            else
                Log($"ERROR: Validating AIN failed (code {code}).");
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
    }

    private void BtnInstall_Click(object? sender, EventArgs e)
    {
        try
        {
            ReadPathsFromUi();
            if (!File.Exists(_paths.BuildAin)) { Log("ERROR: no AIN in build. Run compilation first."); return; }

            Directory.CreateDirectory(Path.GetDirectoryName(_paths.ProbeAin)!);
            if (File.Exists(_paths.ProbeAin))
            {
                var backup = Path.Combine(_paths.BuildDir, "Rance7.ain.bak");
                File.Copy(_paths.ProbeAin, backup, true);
                Log($"Backup: {backup}");
            }

            File.Copy(_paths.BuildAin, _paths.ProbeAin, true);
            Log($"Installed to test copy: {_paths.ProbeAin}");
            Log("Launch game-test/System40.exe and verify in game.");
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
    }

    // ---- Lifecycle ----

    /// <summary>
    /// Lays out the Original/Translation side panel explicitly. The designer
    /// positions were absolute with mixed anchoring, which under Wine could
    /// leave Translation a few pixels high until the window was resized.
    /// </summary>
    private void LayoutSidePanel()
    {
        int width = _rightPanel.ClientSize.Width;
        int height = _rightPanel.ClientSize.Height;
        if (width < 40 || height < 80) return;

        const int margin = 8;
        const int gap = 6;
        int labelHeight = Math.Max(_lblOriginal.Height, _lblTranslation.Height);
        int boxWidth = width - margin * 2;
        int boxesHeight = height - margin * 2 - labelHeight * 2 - gap * 3;
        if (boxesHeight < 40) return;

        int originalHeight = Math.Max(40, boxesHeight * 42 / 100);
        int translationHeight = Math.Max(40, boxesHeight - originalHeight);

        _lblOriginal.Location = new Point(margin, margin);
        _txtOriginal.Location = new Point(margin, margin + labelHeight + gap);
        _txtOriginal.Size = new Size(boxWidth, originalHeight);

        int translationLabelTop = _txtOriginal.Bottom + gap;
        _lblTranslation.Location = new Point(margin, translationLabelTop);
        _txtTranslation.Location = new Point(margin, translationLabelTop + labelHeight + gap);
        _txtTranslation.Size = new Size(boxWidth, translationHeight);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        LayoutSidePanel();
        InstallScrollBars();
        // Do not focus the first button on startup: focus the search box.
        ActiveControl = _txtSearch;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        Application.RemoveMessageFilter(_searchFocusFilter);
        _db?.Dispose();
        base.OnFormClosed(e);
    }

    private void _txtSearch_TextChanged(object? sender, EventArgs e)
    {

    }

    private void _lblPage_Click(object? sender, EventArgs e)
    {

    }

    /// <summary>
    /// Drops focus from the search box when a click lands outside it and the
    /// clicked control does not take focus on its own (panels, empty tab space,
    /// grid scrollbars, ...). Clicking another focusable control is left alone.
    /// </summary>
    private sealed class SearchFocusFilter : IMessageFilter
    {
        private const int WmLeftButtonDown = 0x0201;
        private const int WmRightButtonDown = 0x0204;

        private readonly MainForm _form;
        private TextBox? _search;

        public SearchFocusFilter(MainForm form) => _form = form;

        public TextBox? SearchBox
        {
            get => _search;
            set => _search = value;
        }

        public bool PreFilterMessage(ref Message message)
        {
            if (message.Msg is not (WmLeftButtonDown or WmRightButtonDown)) return false;
            TextBox? search = _search;
            if (search is null || !search.Focused) return false;
            if (message.HWnd == search.Handle) return false;

            // Run after the click has been dispatched: focusable controls take
            // focus by themselves, and in that case the box is no longer focused.
            _form.BeginInvoke(new Action(() =>
            {
                if (_form.IsDisposed || !_form.IsHandleCreated) return;
                if (search.Focused) _form.ActiveControl = null;
            }));
            return false;
        }
    }
}
