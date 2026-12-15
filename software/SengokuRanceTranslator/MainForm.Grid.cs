namespace SengokuRanceTranslator;

public sealed partial class MainForm
{
    private void ConfigureGrid()
    {
        _grid.AutoGenerateColumns = false;
        _grid.MultiSelect = true;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
        _grid.Columns.Clear();

        _grid.Columns.Add(TextColumn("Key", "Key", 90, true));
        _grid.Columns.Add(TextColumn("Type", "Type", 50, true));
        _grid.Columns.Add(TextColumn("Id", "ID", 80, true));
        _grid.Columns.Add(TextColumn("Section", "Section", 220, true));
        _grid.Columns.Add(TextColumn("Original", "Original", 360, true));
        _grid.Columns.Add(TextColumn("Translation", "Translation", 360, false));
        _grid.Columns.Add(TextColumn("Status", "Status", 80, true));

        _grid.Columns.Add(new DataGridViewCheckBoxColumn
        {
            Name = "Translatable",
            DataPropertyName = "Translatable",
            HeaderText = "Translatable",
            Width = 90,
            ReadOnly = false,
        });

        var purpose = new DataGridViewComboBoxColumn
        {
            Name = "Purpose",
            DataPropertyName = "Purpose",
            HeaderText = "Purpose",
            Width = 110,
            ReadOnly = false,
            DataSource = PurposeLabels.Editable,
            DisplayMember = nameof(PurposeOption.Display),
            ValueMember = nameof(PurposeOption.Value),
        };
        _grid.Columns.Add(purpose);

        _grid.Columns.Add(TextColumn("Notes", "Notes", 220, false));

        _btnColumns.AttachGrid(_grid);
    }

    private static DataGridViewTextBoxColumn TextColumn(string name, string header, int width, bool readOnly)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = name,
            DataPropertyName = name,
            HeaderText = header,
            Width = width,
            ReadOnly = readOnly,
        };
    }

    private void RefreshGrid(string? topRowKey = null, int fallbackTopIndex = 0)
    {
        if (_db is null) { _grid.DataSource = null; return; }

        var type = _cboType.SelectedValue;
        var status = _cboStatus.SelectedValue;
        var purpose = _cboPurpose.SelectedValue;
        var filter = new CatalogFilter
        {
            Search = _txtSearch.Text.Trim(),
            Type = type == "All" ? "all" : type,
            Status = status == "All" ? "all" : status,
            Purpose = purpose == "All" ? "all" : purpose,
            OnlyTranslatable = _chkTranslatable.Checked,
        };

        var total = _db.CountFiltered(filter);
        var pages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        _page = Math.Clamp(_page, 0, pages - 1);

        _rows = _db.QueryPaged(filter, _page, PageSize);
        _grid.DataSource = _rows;
        if (topRowKey is not null && _grid.Rows.Count > 0)
        {
            int topIndex = _rows.FindIndex(row => row.Key == topRowKey);
            if (topIndex < 0) topIndex = Math.Clamp(fallbackTopIndex, 0, _grid.Rows.Count - 1);
            _grid.FirstDisplayedScrollingRowIndex = topIndex;
        }

        _settingPage = true;
        try
        {
            _numPage.Maximum = pages;
            _numPage.Value = _page + 1;
        }
        finally
        {
            _settingPage = false;
        }

        _lblPage.Text = $"of {pages}  ({total} entries)";
        _statusLabel.Text = $"{_rows.Count} entries shown (catalog: {_db.CountAll()}).";
    }

    private void ChangePage(int delta)
    {
        _page += delta;
        RefreshGrid();
    }

    // ---- Grid events ----

    private void Grid_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (e.Control is ComboBox cb)
        {
            cb.FlatStyle = FlatStyle.Flat;
            cb.BackColor = Theme.Surface;
            cb.ForeColor = Theme.Text;
        }
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (_grid.Columns[e.ColumnIndex] is not DataGridViewComboBoxColumn) return;

        _grid.CurrentCell = _grid[e.ColumnIndex, e.RowIndex];
        _grid.BeginEdit(true);
        if (_grid.EditingControl is DataGridViewComboBoxEditingControl combo)
            combo.DroppedDown = true;
    }

    private void Grid_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (_grid.Columns[e.ColumnIndex].Name != "Translation") return;
        if (e.RowIndex < 0 || e.RowIndex >= _rows.Count) return;

        var row = _rows[e.RowIndex];
        if (row.Status == "skip")
        {
            e.Cancel = true;
            _statusLabel.Text = "Row is 'skip': check 'Translatable' to edit it.";
        }
    }

    private void Grid_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _rows.Count) return;
        var row = _rows[e.RowIndex];
        if (_grid.Columns[e.ColumnIndex].Name == "Translation")
        {
            _db?.UpdateTranslation(row.Key, row.Translation);
            if (!string.IsNullOrEmpty(row.Translation) && row.Status == "todo") row.Status = "translated";
            else if (string.IsNullOrEmpty(row.Translation) && row.Status == "translated") row.Status = "todo";
            _grid.InvalidateRow(e.RowIndex);
            Log($"Translation updated: {row.Key}");
        }
        else if (_grid.Columns[e.ColumnIndex].Name == "Translatable")
        {
            var newStatus = row.Status;
            if (row.Translatable && row.Status == "skip") newStatus = "todo";
            else if (!row.Translatable && (row.Status == "todo" || row.Status == "translated")) newStatus = "skip";

            _db?.SetTranslatable(row.Key, row.Translatable, newStatus);
            row.Status = newStatus;
            _grid.InvalidateRow(e.RowIndex);
            Log($"Translatable={row.Translatable} → status '{newStatus}': {row.Key}");
        }
        else if (_grid.Columns[e.ColumnIndex].Name == "Purpose")
        {
            _db?.UpdatePurpose(row.Key, row.Purpose);
            Log($"Purpose '{row.Purpose}': {row.Key}");
        }
        else if (_grid.Columns[e.ColumnIndex].Name == "Notes")
        {
            _db?.UpdateNotes(row.Key, row.Notes);
        }
    }

    private List<string> SelectedKeys()
    {
        var keys = new List<string>();
        foreach (DataGridViewRow r in _grid.SelectedRows)
            if (r.DataBoundItem is CatalogRow row) keys.Add(row.Key);
        return keys;
    }

    private sealed record SelectionSnapshot(HashSet<string> Keys, string? CurrentKey, int CurrentIndex, int CurrentColumnIndex);

    private SelectionSnapshot CaptureSelection()
    {
        var keys = new HashSet<string>(SelectedKeys(), StringComparer.Ordinal);
        int currentIndex = _grid.CurrentCell?.RowIndex ?? -1;
        int currentColumnIndex = _grid.CurrentCell?.ColumnIndex ?? 0;
        string? currentKey = null;
        if (currentIndex >= 0 && currentIndex < _rows.Count) currentKey = _rows[currentIndex].Key;
        else if (_grid.CurrentRow?.DataBoundItem is CatalogRow current) currentKey = current.Key;
        return new SelectionSnapshot(keys, currentKey, currentIndex, currentColumnIndex);
    }

    private void RestoreSelection(SelectionSnapshot snapshot)
    {
        if (_grid.Rows.Count == 0) return;

        int restoreIndex = -1;
        int firstSelectedIndex = -1;
        for (int i = 0; i < _rows.Count && i < _grid.Rows.Count; i++)
        {
            if (!snapshot.Keys.Contains(_rows[i].Key)) continue;
            _grid.Rows[i].Selected = true;
            if (firstSelectedIndex < 0) firstSelectedIndex = i;
            if (_rows[i].Key == snapshot.CurrentKey) restoreIndex = i;
        }

        if (restoreIndex < 0)
        {
            restoreIndex = firstSelectedIndex >= 0
                ? firstSelectedIndex
                : Math.Clamp(snapshot.CurrentIndex, 0, _grid.Rows.Count - 1);
        }

        int columnIndex = snapshot.CurrentColumnIndex;
        if (columnIndex < 0 || columnIndex >= _grid.Columns.Count || !_grid.Columns[columnIndex].Visible)
        {
            columnIndex = -1;
            for (int c = 0; c < _grid.Columns.Count; c++)
            {
                if (_grid.Columns[c].Visible) { columnIndex = c; break; }
            }
            if (columnIndex < 0) columnIndex = 0;
        }

        _grid.CurrentCell = _grid[columnIndex, restoreIndex];
        UpdateTranslationPanel();
    }

    private void BulkStatus(string status)
    {
        try
        {
            var keys = SelectedKeys();
            if (keys.Count == 0) { Log("No rows selected."); return; }
            var selection = CaptureSelection();
            int topIndex = _grid.Rows.Count == 0 ? 0 : Math.Max(0, _grid.FirstDisplayedScrollingRowIndex);
            string? topRowKey = topIndex < _rows.Count ? _rows[topIndex].Key : null;
            var n = _db?.BulkSetStatus(keys, status) ?? 0;
            Log($"Status '{status}' set on {n} entries.");
            RefreshGrid(topRowKey, topIndex);
            // Deferred: the grid's pending layout after DataSource replacement
            // would otherwise reset the restored selection to the first row.
            BeginInvoke(new Action(() => RestoreSelection(selection)));
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
    }

    private void BulkClear()
    {
        try
        {
            var keys = SelectedKeys();
            if (keys.Count == 0) { Log("No rows selected."); return; }
            var selection = CaptureSelection();
            int topIndex = _grid.Rows.Count == 0 ? 0 : Math.Max(0, _grid.FirstDisplayedScrollingRowIndex);
            string? topRowKey = topIndex < _rows.Count ? _rows[topIndex].Key : null;
            var n = _db?.BulkClearTranslation(keys) ?? 0;
            Log($"Translation cleared on {n} entries.");
            RefreshGrid(topRowKey, topIndex);
            // Deferred: the grid's pending layout after DataSource replacement
            // would otherwise reset the restored selection to the first row.
            BeginInvoke(new Action(() => RestoreSelection(selection)));
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
    }

    private void BulkReclassify()
    {
        try
        {
            if (_db is null) { Log("ERROR: no catalog open."); return; }
            var selection = CaptureSelection();
            int topIndex = _grid.Rows.Count == 0 ? 0 : Math.Max(0, _grid.FirstDisplayedScrollingRowIndex);
            string? topRowKey = topIndex < _rows.Count ? _rows[topIndex].Key : null;
            var n = _db.ReclassifyAll();
            Log($"Reclassified {n} non-manual entries.");
            RefreshGrid(topRowKey, topIndex);
            // Deferred: the grid's pending layout after DataSource replacement
            // would otherwise reset the restored selection to the first row.
            BeginInvoke(new Action(() => RestoreSelection(selection)));
        }
        catch (Exception ex) { Log("ERROR: " + ex.Message); }
    }

    private void Grid_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateTranslationPanel();
    }

    private void UpdateTranslationPanel()
    {
        if (_grid.CurrentRow is not DataGridViewRow row || row.Index < 0 || row.Index >= _rows.Count)
        {
            _txtOriginal.Text = "";
            _txtTranslation.Text = "";
            return;
        }

        var data = _rows[row.Index];
        _txtOriginal.Text = data.Original ?? "";
        _txtTranslation.Text = data.Translation ?? "";
    }

    private void TxtTranslation_TextChanged(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow is not DataGridViewRow row || row.Index < 0 || row.Index >= _rows.Count) return;

        var data = _rows[row.Index];
        var newText = _txtTranslation.Text;

        if (data.Translation == newText) return;

        data.Translation = newText;
        _db?.UpdateTranslation(data.Key, newText);
        if (!string.IsNullOrEmpty(newText) && data.Status == "todo") data.Status = "translated";
        else if (string.IsNullOrEmpty(newText) && data.Status == "translated") data.Status = "todo";
        _grid.InvalidateRow(row.Index);
        Log($"Translation updated via panel: {data.Key}");
    }

}
