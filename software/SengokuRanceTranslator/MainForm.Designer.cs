#nullable enable
using System.ComponentModel;
using System.Drawing;

namespace SengokuRanceTranslator;

partial class MainForm
{
    private IContainer? components = null;

    private TableLayoutPanel _root = null!;
    private FlowLayoutPanel _toolbar = null!;
    private FlatButton _btnExtract = null!;
    private FlatButton _btnBuildCatalog = null!;
    private FlatButton _btnImport = null!;
    private FlatButton _btnCompare = null!;
    private FlatButton _btnInstall = null!;

    private GroupBox _grpPaths = null!;
    private TableLayoutPanel _pathsTable = null!;
    private Label _lblAlice = null!;
    private TextBox _txtAlice = null!;
    private FlatButton _btnBrowseAlice = null!;
    private Label _lblBase = null!;
    private TextBox _txtBase = null!;
    private FlatButton _btnBrowseBase = null!;
    private Label _lblProbe = null!;
    private TextBox _txtProbe = null!;
    private FlatButton _btnBrowseProbe = null!;
    private Label _lblExtract = null!;
    private TextBox _txtExtract = null!;
    private FlatButton _btnBrowseExtract = null!;
    private Label _lblCatalog = null!;
    private TextBox _txtCatalogDir = null!;
    private FlatButton _btnBrowseCatalog = null!;
    private Label _lblBuild = null!;
    private TextBox _txtBuild = null!;
    private FlatButton _btnBrowseBuild = null!;
    private ToolTip _tips = null!;

    private Panel _catalogPage = null!;

    private SplitContainer _splitCatalog = null!;
    private Panel _leftPanel = null!;
    private Panel _rightPanel = null!;
    private Label _lblOriginal = null!;
    private TextBox _txtOriginal = null!;
    private Label _lblTranslation = null!;
    private TextBox _txtTranslation = null!;

    private Panel _filters = null!;
    private Label _lblSearch = null!;
    private TextBox _txtSearch = null!;
    private Label _lblType = null!;
    private FilterDropdownButton _cboType = null!;
    private Label _lblStatus = null!;
    private FilterDropdownButton _cboStatus = null!;
    private Label _lblPurpose = null!;
    private FilterDropdownButton _cboPurpose = null!;
    private ModernCheckBox _chkTranslatable = null!;
    private FlatButton _btnShow = null!;

    private FlowLayoutPanel _bulk = null!;
    private Label _lblBulkSelection = null!;
    private FlatButton _btnApproved = null!;
    private FlatButton _btnSkip = null!;
    private FlatButton _btnTranslated = null!;
    private FlatButton _btnTodo = null!;
    private FlatButton _btnClear = null!;
    private FlatButton _btnReclassify = null!;

    private FlowLayoutPanel _pageBar = null!;
    private FlatButton _btnPrev = null!;
    private PageCounter _numPage = null!;
    private Label _lblPage = null!;
    private FlatButton _btnNext = null!;
    private ColumnsButton _btnColumns = null!;

    private DoubleBufferedDataGridView _grid = null!;

    private StatusStrip _status = null!;
    private ToolStripStatusLabel _statusLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        _root = new TableLayoutPanel();
        _toolbar = new FlowLayoutPanel();
        _btnExtract = new FlatButton();
        _btnBuildCatalog = new FlatButton();
        _btnImport = new FlatButton();
        _btnCompare = new FlatButton();
        _btnInstall = new FlatButton();
        _grpPaths = new GroupBox();
        _pathsTable = new TableLayoutPanel();
        _lblAlice = new Label();
        _txtAlice = new TextBox();
        _btnBrowseAlice = new FlatButton();
        _lblBase = new Label();
        _txtBase = new TextBox();
        _btnBrowseBase = new FlatButton();
        _lblProbe = new Label();
        _txtProbe = new TextBox();
        _btnBrowseProbe = new FlatButton();
        _lblExtract = new Label();
        _txtExtract = new TextBox();
        _btnBrowseExtract = new FlatButton();
        _lblCatalog = new Label();
        _txtCatalogDir = new TextBox();
        _btnBrowseCatalog = new FlatButton();
        _lblBuild = new Label();
        _txtBuild = new TextBox();
        _btnBrowseBuild = new FlatButton();
        _catalogPage = new Panel();
        _splitCatalog = new SplitContainer();
        _leftPanel = new Panel();
        _rightPanel = new Panel();
        _grid = new DoubleBufferedDataGridView();
        _bulk = new FlowLayoutPanel();
        _lblBulkSelection = new Label();
        _btnApproved = new FlatButton();
        _btnSkip = new FlatButton();
        _btnTranslated = new FlatButton();
        _btnTodo = new FlatButton();
        _btnClear = new FlatButton();
        _btnReclassify = new FlatButton();
        _pageBar = new FlowLayoutPanel();
        _btnPrev = new FlatButton();
        _numPage = new PageCounter();
        _lblPage = new Label();
        _btnNext = new FlatButton();
        _btnColumns = new ColumnsButton();
        _filters = new Panel();
        _lblSearch = new Label();
        _txtSearch = new TextBox();
        _lblType = new Label();
        _cboType = new FilterDropdownButton();
        _lblStatus = new Label();
        _cboStatus = new FilterDropdownButton();
        _lblPurpose = new Label();
        _cboPurpose = new FilterDropdownButton();
        _chkTranslatable = new ModernCheckBox();
        _btnShow = new FlatButton();
        _lblOriginal = new Label();
        _txtOriginal = new TextBox();
        _lblTranslation = new Label();
        _txtTranslation = new TextBox();
        _status = new StatusStrip();
        _statusLabel = new ToolStripStatusLabel();
        _tips = new ToolTip(components);
        _root.SuspendLayout();
        _toolbar.SuspendLayout();
        _grpPaths.SuspendLayout();
        _pathsTable.SuspendLayout();
        _catalogPage.SuspendLayout();
        _splitCatalog.SuspendLayout();
        _leftPanel.SuspendLayout();
        _rightPanel.SuspendLayout();
        ((ISupportInitialize)_grid).BeginInit();
        _bulk.SuspendLayout();
        _pageBar.SuspendLayout();
        _filters.SuspendLayout();
        _status.SuspendLayout();
        SuspendLayout();
        // 
        // _root
        // 
        _root.ColumnCount = 1;
        _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _root.Controls.Add(_toolbar, 0, 0);
        _root.Controls.Add(_grpPaths, 0, 1);
        _root.Controls.Add(_catalogPage, 0, 2);
        _root.Controls.Add(_status, 0, 3);
        _root.Dock = DockStyle.Fill;
        _root.Location = new Point(0, 0);
        _root.Name = "_root";
        _root.RowCount = 4;
        _root.RowStyles.Add(new RowStyle());
        _root.RowStyles.Add(new RowStyle());
        _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _root.RowStyles.Add(new RowStyle());
        _root.Size = new Size(1164, 721);
        _root.TabIndex = 0;
        // 
        // _toolbar
        // 
        _toolbar.Controls.Add(_btnExtract);
        _toolbar.Controls.Add(_btnBuildCatalog);
        _toolbar.Controls.Add(_btnImport);
        _toolbar.Controls.Add(_btnCompare);
        _toolbar.Controls.Add(_btnInstall);
        _toolbar.Dock = DockStyle.Fill;
        _toolbar.FlowDirection = FlowDirection.LeftToRight;
        _toolbar.Location = new Point(3, 3);
        _toolbar.Name = "_toolbar";
        _toolbar.Padding = new Padding(9, 2, 0, 2);
        _toolbar.Size = new Size(1158, 39);
        _toolbar.TabIndex = 0;
        _toolbar.WrapContents = false;
        // 
        // _btnExtract
        // 
        _btnExtract.AutoSize = true;
_btnExtract.Location = new Point(9, 2);
_btnExtract.Margin = new Padding(0, 0, 6, 0);
        _btnExtract.Name = "_btnExtract";
        _btnExtract.Padding = new Padding(6, 2, 6, 2);
_btnExtract.Size = new Size(100, 35);
        _btnExtract.TabIndex = 0;
        _btnExtract.Tag = "primary";
        _btnExtract.Text = "Extract text";
        _btnExtract.Click += BtnExtract_Click;
        // 
        // _btnBuildCatalog
        // 
        _btnBuildCatalog.AutoSize = true;
_btnBuildCatalog.Location = new Point(115, 2);
_btnBuildCatalog.Margin = new Padding(0, 0, 6, 0);
        _btnBuildCatalog.Name = "_btnBuildCatalog";
        _btnBuildCatalog.Padding = new Padding(6, 2, 6, 2);
_btnBuildCatalog.Size = new Size(168, 35);
        _btnBuildCatalog.TabIndex = 1;
        _btnBuildCatalog.Tag = "primary";
        _btnBuildCatalog.Text = "Create/Update catalog";
        _btnBuildCatalog.Click += BtnBuildCatalog_Click;
        // 
        // _btnImport
        // 
        _btnImport.AutoSize = true;
_btnImport.Location = new Point(289, 2);
_btnImport.Margin = new Padding(0, 0, 6, 0);
        _btnImport.Name = "_btnImport";
        _btnImport.Padding = new Padding(6, 2, 6, 2);
_btnImport.Size = new Size(107, 35);
        _btnImport.TabIndex = 2;
        _btnImport.Tag = "primary";
        _btnImport.Text = "Compile AIN";
        _btnImport.Click += BtnImport_Click;
        // 
        // _btnCompare
        // 
        _btnCompare.AutoSize = true;
_btnCompare.Location = new Point(402, 2);
_btnCompare.Margin = new Padding(0, 0, 6, 0);
        _btnCompare.Name = "_btnCompare";
        _btnCompare.Padding = new Padding(6, 2, 6, 2);
_btnCompare.Size = new Size(106, 35);
        _btnCompare.TabIndex = 3;
        _btnCompare.Tag = "primary";
        _btnCompare.Text = "Validate AIN";
        _btnCompare.Click += BtnCompare_Click;
        // 
        // _btnInstall
        // 
        _btnInstall.AutoSize = true;
_btnInstall.Location = new Point(514, 2);
_btnInstall.Margin = new Padding(0, 0, 0, 0);
        _btnInstall.Name = "_btnInstall";
        _btnInstall.Padding = new Padding(6, 2, 6, 2);
_btnInstall.Size = new Size(149, 35);
        _btnInstall.TabIndex = 4;
        _btnInstall.Tag = "primary";
        _btnInstall.Text = "Install to test copy";
        _btnInstall.Click += BtnInstall_Click;
        // 
        // _grpPaths
        // 
        _grpPaths.AutoSize = true;
        _grpPaths.Controls.Add(_pathsTable);
        _grpPaths.Dock = DockStyle.Fill;
        _grpPaths.Location = new Point(3, 48);
        _grpPaths.Name = "_grpPaths";
        _grpPaths.Padding = new Padding(8);
        _grpPaths.Size = new Size(1158, 119);
        _grpPaths.TabIndex = 1;
        _grpPaths.TabStop = false;
        _grpPaths.Text = "Paths (detected automatically; editable)";
        // 
        // _pathsTable
        // 
        _pathsTable.AutoSize = true;
        _pathsTable.ColumnCount = 6;
        _pathsTable.ColumnStyles.Add(new ColumnStyle());
        _pathsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _pathsTable.ColumnStyles.Add(new ColumnStyle());
        _pathsTable.ColumnStyles.Add(new ColumnStyle());
        _pathsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        _pathsTable.ColumnStyles.Add(new ColumnStyle());
        _pathsTable.Controls.Add(_lblAlice, 0, 0);
        _pathsTable.Controls.Add(_txtAlice, 1, 0);
        _pathsTable.Controls.Add(_btnBrowseAlice, 2, 0);
        _pathsTable.Controls.Add(_lblBase, 3, 0);
        _pathsTable.Controls.Add(_txtBase, 4, 0);
        _pathsTable.Controls.Add(_btnBrowseBase, 5, 0);
        _pathsTable.Controls.Add(_lblProbe, 0, 1);
        _pathsTable.Controls.Add(_txtProbe, 1, 1);
        _pathsTable.Controls.Add(_btnBrowseProbe, 2, 1);
        _pathsTable.Controls.Add(_lblExtract, 3, 1);
        _pathsTable.Controls.Add(_txtExtract, 4, 1);
        _pathsTable.Controls.Add(_btnBrowseExtract, 5, 1);
        _pathsTable.Controls.Add(_lblCatalog, 0, 2);
        _pathsTable.Controls.Add(_txtCatalogDir, 1, 2);
        _pathsTable.Controls.Add(_btnBrowseCatalog, 2, 2);
        _pathsTable.Controls.Add(_lblBuild, 3, 2);
        _pathsTable.Controls.Add(_txtBuild, 4, 2);
        _pathsTable.Controls.Add(_btnBrowseBuild, 5, 2);
        _pathsTable.Dock = DockStyle.Fill;
        _pathsTable.Location = new Point(8, 24);
        _pathsTable.Name = "_pathsTable";
        _pathsTable.RowCount = 3;
        _pathsTable.RowStyles.Add(new RowStyle());
        _pathsTable.RowStyles.Add(new RowStyle());
        _pathsTable.RowStyles.Add(new RowStyle());
        _pathsTable.Size = new Size(1142, 87);
        _pathsTable.TabIndex = 0;
        // 
        // _lblAlice
        // 
        _lblAlice.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _lblAlice.AutoSize = false;
        _lblAlice.Location = new Point(3, 0);
        _lblAlice.Margin = new Padding(3, 0, 3, 3);
        _lblAlice.Name = "_lblAlice";
        _lblAlice.Padding = new Padding(0, 0, 6, 0);
        _lblAlice.Size = new Size(92, 23);
        _lblAlice.TextAlign = ContentAlignment.MiddleLeft;
        _lblAlice.TabIndex = 0;
        _lblAlice.Text = "alice.exe:";
        // 
        // _txtAlice
        // 
        _txtAlice.Dock = DockStyle.Fill;
        _txtAlice.Location = new Point(100, 3);
        _txtAlice.Name = "_txtAlice";
        _txtAlice.ReadOnly = true;
        _txtAlice.Size = new Size(430, 23);
        _txtAlice.TabIndex = 1;
        // 
        // _btnBrowseAlice
        // 
        _btnBrowseAlice.Location = new Point(536, 1);
        _btnBrowseAlice.Margin = new Padding(3, 1, 3, 1);
        _btnBrowseAlice.Name = "_btnBrowseAlice";
        _btnBrowseAlice.Size = new Size(32, 23);
        _btnBrowseAlice.TabIndex = 2;
        _btnBrowseAlice.Tag = "secondary";
        _btnBrowseAlice.Text = "...";
        _btnBrowseAlice.Click += BtnBrowseAlice_Click;
        // 
        // _lblBase
        // 
        _lblBase.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _lblBase.AutoSize = false;
        _lblBase.Location = new Point(574, 0);
        _lblBase.Margin = new Padding(3, 0, 3, 3);
        _lblBase.Name = "_lblBase";
        _lblBase.Padding = new Padding(0, 0, 6, 0);
        _lblBase.Size = new Size(104, 23);
        _lblBase.TextAlign = ContentAlignment.MiddleLeft;
        _lblBase.TabIndex = 3;
        _lblBase.Text = "Base AIN:";
        // 
        // _txtBase
        // 
        _txtBase.Dock = DockStyle.Fill;
        _txtBase.Location = new Point(671, 3);
        _txtBase.Name = "_txtBase";
        _txtBase.ReadOnly = true;
        _txtBase.Size = new Size(430, 23);
        _txtBase.TabIndex = 4;
        // 
        // _btnBrowseBase
        // 
        _btnBrowseBase.Location = new Point(1107, 1);
        _btnBrowseBase.Margin = new Padding(3, 1, 3, 1);
        _btnBrowseBase.Name = "_btnBrowseBase";
        _btnBrowseBase.Size = new Size(32, 23);
        _btnBrowseBase.TabIndex = 5;
        _btnBrowseBase.Tag = "secondary";
        _btnBrowseBase.Text = "...";
        _btnBrowseBase.Click += BtnBrowseBase_Click;
        // 
        // _lblProbe
        // 
        _lblProbe.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _lblProbe.AutoSize = false;
        _lblProbe.Location = new Point(3, 29);
        _lblProbe.Margin = new Padding(3, 0, 3, 3);
        _lblProbe.Name = "_lblProbe";
        _lblProbe.Padding = new Padding(0, 0, 6, 0);
        _lblProbe.Size = new Size(96, 23);
        _lblProbe.TextAlign = ContentAlignment.MiddleLeft;
        _lblProbe.TabIndex = 6;
        _lblProbe.Text = "Test AIN:";
        // 
        // _txtProbe
        // 
        _txtProbe.Dock = DockStyle.Fill;
        _txtProbe.Location = new Point(100, 32);
        _txtProbe.Name = "_txtProbe";
        _txtProbe.ReadOnly = true;
        _txtProbe.Size = new Size(430, 23);
        _txtProbe.TabIndex = 7;
        // 
        // _btnBrowseProbe
        // 
        _btnBrowseProbe.Location = new Point(536, 30);
        _btnBrowseProbe.Margin = new Padding(3, 1, 3, 1);
        _btnBrowseProbe.Name = "_btnBrowseProbe";
        _btnBrowseProbe.Size = new Size(32, 23);
        _btnBrowseProbe.TabIndex = 8;
        _btnBrowseProbe.Tag = "secondary";
        _btnBrowseProbe.Text = "...";
        _btnBrowseProbe.Click += BtnBrowseProbe_Click;
        // 
        // _lblExtract
        // 
        _lblExtract.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _lblExtract.AutoSize = false;
        _lblExtract.Location = new Point(574, 29);
        _lblExtract.Margin = new Padding(3, 0, 3, 3);
        _lblExtract.Name = "_lblExtract";
        _lblExtract.Padding = new Padding(0, 0, 6, 0);
        _lblExtract.Size = new Size(124, 23);
        _lblExtract.TextAlign = ContentAlignment.MiddleLeft;
        _lblExtract.TabIndex = 9;
        _lblExtract.Text = "Extracts folder:";
        // 
        // _txtExtract
        // 
        _txtExtract.Dock = DockStyle.Fill;
        _txtExtract.Location = new Point(671, 32);
        _txtExtract.Name = "_txtExtract";
        _txtExtract.ReadOnly = true;
        _txtExtract.Size = new Size(430, 23);
        _txtExtract.TabIndex = 10;
        // 
        // _btnBrowseExtract
        // 
        _btnBrowseExtract.Location = new Point(1107, 30);
        _btnBrowseExtract.Margin = new Padding(3, 1, 3, 1);
        _btnBrowseExtract.Name = "_btnBrowseExtract";
        _btnBrowseExtract.Size = new Size(32, 23);
        _btnBrowseExtract.TabIndex = 11;
        _btnBrowseExtract.Tag = "secondary";
        _btnBrowseExtract.Text = "...";
        _btnBrowseExtract.Click += BtnBrowseExtract_Click;
        // 
        // _lblCatalog
        // 
        _lblCatalog.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _lblCatalog.AutoSize = false;
        _lblCatalog.Location = new Point(3, 58);
        _lblCatalog.Margin = new Padding(3, 0, 3, 3);
        _lblCatalog.Name = "_lblCatalog";
        _lblCatalog.Padding = new Padding(0, 0, 6, 0);
        _lblCatalog.Size = new Size(124, 23);
        _lblCatalog.TextAlign = ContentAlignment.MiddleLeft;
        _lblCatalog.TabIndex = 12;
        _lblCatalog.Text = "Catalog folder:";
        // 
        // _txtCatalogDir
        // 
        _txtCatalogDir.Dock = DockStyle.Fill;
        _txtCatalogDir.Location = new Point(100, 61);
        _txtCatalogDir.Name = "_txtCatalogDir";
        _txtCatalogDir.ReadOnly = true;
        _txtCatalogDir.Size = new Size(430, 23);
        _txtCatalogDir.TabIndex = 13;
        // 
        // _btnBrowseCatalog
        // 
        _btnBrowseCatalog.Location = new Point(536, 59);
        _btnBrowseCatalog.Margin = new Padding(3, 1, 3, 1);
        _btnBrowseCatalog.Name = "_btnBrowseCatalog";
        _btnBrowseCatalog.Size = new Size(32, 23);
        _btnBrowseCatalog.TabIndex = 14;
        _btnBrowseCatalog.Tag = "secondary";
        _btnBrowseCatalog.Text = "...";
        _btnBrowseCatalog.Click += BtnBrowseCatalog_Click;
        // 
        // _lblBuild
        // 
        _lblBuild.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        _lblBuild.AutoSize = false;
        _lblBuild.Location = new Point(574, 58);
        _lblBuild.Margin = new Padding(3, 0, 3, 3);
        _lblBuild.Name = "_lblBuild";
        _lblBuild.Padding = new Padding(0, 0, 6, 0);
        _lblBuild.Size = new Size(110, 23);
        _lblBuild.TextAlign = ContentAlignment.MiddleLeft;
        _lblBuild.TabIndex = 15;
        _lblBuild.Text = "Build folder:";
        // 
        // _txtBuild
        // 
        _txtBuild.Dock = DockStyle.Fill;
        _txtBuild.Location = new Point(671, 61);
        _txtBuild.Name = "_txtBuild";
        _txtBuild.ReadOnly = true;
        _txtBuild.Size = new Size(430, 23);
        _txtBuild.TabIndex = 16;
        // 
        // _btnBrowseBuild
        // 
        _btnBrowseBuild.Location = new Point(1107, 59);
        _btnBrowseBuild.Margin = new Padding(3, 1, 3, 1);
        _btnBrowseBuild.Name = "_btnBrowseBuild";
        _btnBrowseBuild.Size = new Size(32, 23);
        _btnBrowseBuild.TabIndex = 17;
        _btnBrowseBuild.Tag = "secondary";
        _btnBrowseBuild.Text = "...";
        _btnBrowseBuild.Click += BtnBrowseBuild_Click;
        // 
        // _catalogPage
        // 
        _catalogPage.Controls.Add(_splitCatalog);
        _catalogPage.Controls.Add(_bulk);
        _catalogPage.Controls.Add(_pageBar);
        _catalogPage.Controls.Add(_filters);
        _catalogPage.Dock = DockStyle.Fill;
        _catalogPage.Location = new Point(3, 173);
        _catalogPage.Name = "_catalogPage";
        _catalogPage.Padding = new Padding(3);
        _catalogPage.Size = new Size(1158, 523);
        _catalogPage.TabIndex = 2;
        // 
        // _splitCatalog
        // 
        _splitCatalog.Dock = DockStyle.Fill;
        _splitCatalog.Location = new Point(3, 88);
        _splitCatalog.Name = "_splitCatalog";
        _splitCatalog.Panel1.Controls.Add(_leftPanel);
        _splitCatalog.Panel2.Controls.Add(_rightPanel);
        _splitCatalog.Size = new Size(1144, 401);
        _splitCatalog.SplitterDistance = 760;
        _splitCatalog.TabIndex = 3;
        // 
        // _leftPanel
        // 
        _leftPanel.Controls.Add(_grid);
        _leftPanel.Dock = DockStyle.Fill;
        _leftPanel.Location = new Point(0, 0);
        _leftPanel.Name = "_leftPanel";
        _leftPanel.Size = new Size(760, 401);
        _leftPanel.TabIndex = 0;
        // 
        // _rightPanel
        // 
        _rightPanel.Controls.Add(_lblTranslation);
        _rightPanel.Controls.Add(_txtTranslation);
        _rightPanel.Controls.Add(_lblOriginal);
        _rightPanel.Controls.Add(_txtOriginal);
        _rightPanel.Dock = DockStyle.Fill;
        _rightPanel.Location = new Point(0, 0);
        _rightPanel.Name = "_rightPanel";
        _rightPanel.Padding = new Padding(8);
        _rightPanel.Size = new Size(380, 401);
        _rightPanel.TabIndex = 1;
        // 
        // _grid
        // 
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        _grid.Dock = DockStyle.Fill;
        _grid.Name = "_grid";
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.TabIndex = 3;
        _grid.CellBeginEdit += Grid_CellBeginEdit;
        _grid.CellClick += Grid_CellClick;
        _grid.CellEndEdit += Grid_CellEndEdit;
        _grid.EditingControlShowing += Grid_EditingControlShowing;
        _grid.SelectionChanged += Grid_SelectionChanged;
        // 
        // _bulk
        // 
        _bulk.Controls.Add(_lblBulkSelection);
        _bulk.Controls.Add(_btnTodo);
        _bulk.Controls.Add(_btnTranslated);
        _bulk.Controls.Add(_btnApproved);
        _bulk.Controls.Add(_btnSkip);
        _bulk.Controls.Add(_btnClear);
        _bulk.Controls.Add(_btnReclassify);
        _bulk.Dock = DockStyle.Top;
        _bulk.FlowDirection = FlowDirection.LeftToRight;
        _bulk.Location = new Point(3, 85);
        _bulk.Name = "_bulk";
        _bulk.Padding = new Padding(9, 2, 0, 2);
        _bulk.Size = new Size(1144, 39);
        _bulk.TabIndex = 1;
        _bulk.WrapContents = false;
        // 
        // _lblBulkSelection
        // 
        _lblBulkSelection.Location = new Point(9, 8);
        _lblBulkSelection.Margin = new Padding(0, 6, 6, 0);
        _lblBulkSelection.Name = "_lblBulkSelection";
        _lblBulkSelection.Size = new Size(112, 23);
        _lblBulkSelection.TabIndex = 0;
        _lblBulkSelection.Text = "Multi-selection →";
        _lblBulkSelection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _btnTodo
        // 
        _btnTodo.AutoSize = true;
_btnTodo.Location = new Point(127, 2);
_btnTodo.Margin = new Padding(0, 0, 6, 0);
        _btnTodo.Name = "_btnTodo";
        _btnTodo.Padding = new Padding(6, 2, 6, 2);
_btnTodo.Size = new Size(93, 35);
        _btnTodo.TabIndex = 1;
        _btnTodo.Tag = "secondary";
        _btnTodo.Text = "Mark todo";
        _btnTodo.Click += BtnTodo_Click;
        // 
        // _btnTranslated
        // 
        _btnTranslated.AutoSize = true;
_btnTranslated.Location = new Point(226, 2);
_btnTranslated.Margin = new Padding(0, 0, 6, 0);
        _btnTranslated.Name = "_btnTranslated";
        _btnTranslated.Padding = new Padding(6, 2, 6, 2);
_btnTranslated.Size = new Size(126, 35);
        _btnTranslated.TabIndex = 2;
        _btnTranslated.Tag = "secondary";
        _btnTranslated.Text = "Mark translated";
        _btnTranslated.Click += BtnTranslated_Click;
        // 
        // _btnApproved
        // 
        _btnApproved.AutoSize = true;
_btnApproved.Location = new Point(358, 2);
_btnApproved.Margin = new Padding(0, 0, 6, 0);
        _btnApproved.Name = "_btnApproved";
        _btnApproved.Padding = new Padding(6, 2, 6, 2);
_btnApproved.Size = new Size(123, 35);
        _btnApproved.TabIndex = 3;
        _btnApproved.Tag = "secondary";
        _btnApproved.Text = "Mark approved";
        _btnApproved.Click += BtnApproved_Click;
        // 
        // _btnSkip
        // 
        _btnSkip.AutoSize = true;
_btnSkip.Location = new Point(487, 2);
_btnSkip.Margin = new Padding(0, 0, 6, 0);
        _btnSkip.Name = "_btnSkip";
        _btnSkip.Padding = new Padding(6, 2, 6, 2);
_btnSkip.Size = new Size(89, 35);
        _btnSkip.TabIndex = 4;
        _btnSkip.Tag = "secondary";
        _btnSkip.Text = "Mark skip";
        _btnSkip.Click += BtnSkip_Click;
        // 
        // _btnClear
        // 
        _btnClear.AutoSize = true;
_btnClear.Location = new Point(582, 2);
_btnClear.Margin = new Padding(0, 0, 6, 0);
        _btnClear.Name = "_btnClear";
        _btnClear.Padding = new Padding(6, 2, 6, 2);
_btnClear.Size = new Size(130, 35);
        _btnClear.TabIndex = 5;
        _btnClear.Tag = "secondary";
        _btnClear.Text = "Clear translation";
        _btnClear.Click += BtnClear_Click;
        // 
        // _btnReclassify
        // 
        _btnReclassify.AutoSize = true;
_btnReclassify.Location = new Point(718, 2);
_btnReclassify.Margin = new Padding(0, 0, 0, 0);
        _btnReclassify.Name = "_btnReclassify";
        _btnReclassify.Padding = new Padding(6, 2, 6, 2);
_btnReclassify.Size = new Size(102, 35);
        _btnReclassify.TabIndex = 6;
        _btnReclassify.Tag = "secondary";
        _btnReclassify.Text = "Reclassify";
        _btnReclassify.Click += BtnReclassify_Click;
        // 
        // _pageBar
        // 
        _pageBar.AutoSize = true;
        _pageBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _pageBar.Controls.Add(_btnPrev);
        _pageBar.Controls.Add(_numPage);
        _pageBar.Controls.Add(_lblPage);
        _pageBar.Controls.Add(_btnNext);
        _pageBar.Controls.Add(_btnColumns);
        _pageBar.Dock = DockStyle.Top;
        _pageBar.Location = new Point(3, 46);
        _pageBar.Name = "_pageBar";
        _pageBar.Padding = new Padding(8, 5, 8, 5);
        _pageBar.Size = new Size(1144, 39);
        _pageBar.TabIndex = 2;
        _pageBar.WrapContents = false;
        // 
        // _btnPrev
        // 
_btnPrev.Location = new Point(8, 5);
_btnPrev.Margin = new Padding(0, 0, 6, 0);
        _btnPrev.Name = "_btnPrev";
        _btnPrev.Padding = new Padding(6, 2, 6, 2);
_btnPrev.Size = new Size(96, 35);
        _btnPrev.TabIndex = 0;
        _btnPrev.Tag = "secondary";
        _btnPrev.Text = "Previous";
        _btnPrev.Click += BtnPrev_Click;
        // 
        // _numPage
        // 
        _numPage.Location = new Point(110, 8);
        _numPage.Margin = new Padding(0, 3, 6, 0);
        _numPage.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        _numPage.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numPage.Name = "_numPage";
        _numPage.Size = new Size(72, 24);
        _numPage.TabIndex = 1;
        _numPage.Value = new decimal(new int[] { 1, 0, 0, 0 });
        _numPage.ValueChanged += NumPage_ValueChanged;
        // 
        // _lblPage
        // 
        _lblPage.Location = new Point(192, 8);
        _lblPage.Margin = new Padding(4, 3, 4, 0);
        _lblPage.Name = "_lblPage";
        _lblPage.Padding = new Padding(0, 0, 0, 3);
        _lblPage.Size = new Size(143, 26);
        _lblPage.TabIndex = 2;
        _lblPage.Text = "of 1";
        _lblPage.TextAlign = ContentAlignment.MiddleLeft;
        _lblPage.Click += _lblPage_Click;
        // 
        // _btnNext
        // 
_btnNext.Location = new Point(339, 5);
_btnNext.Margin = new Padding(0, 0, 0, 0);
        _btnNext.Name = "_btnNext";
        _btnNext.Padding = new Padding(6, 2, 6, 2);
_btnNext.Size = new Size(90, 35);
        _btnNext.TabIndex = 3;
        _btnNext.Tag = "secondary";
        _btnNext.Text = "Next";
        _btnNext.Click += BtnNext_Click;
        // 
        // _btnColumns
        // 
        _btnColumns.AutoSize = false;
        _btnColumns.Location = new Point(435, 5);
        _btnColumns.Margin = new Padding(6, 0, 0, 0);
        _btnColumns.Name = "_btnColumns";
        _btnColumns.Padding = new Padding(6, 2, 6, 2);
        _btnColumns.Size = new Size(108, 35);
        _btnColumns.TabIndex = 4;
        _btnColumns.Tag = "secondary";
        _btnColumns.Text = "Columns";
        // 
        // _filters
        // 
        _filters.Controls.Add(_lblSearch);
        _filters.Controls.Add(_txtSearch);
        _filters.Controls.Add(_lblType);
        _filters.Controls.Add(_cboType);
        _filters.Controls.Add(_lblStatus);
        _filters.Controls.Add(_cboStatus);
        _filters.Controls.Add(_lblPurpose);
        _filters.Controls.Add(_cboPurpose);
        _filters.Controls.Add(_chkTranslatable);
        _filters.Controls.Add(_btnShow);
        _filters.Dock = DockStyle.Top;
        _filters.Location = new Point(3, 3);
        _filters.Name = "_filters";
        _filters.Size = new Size(1144, 43);
        _filters.TabIndex = 0;
        // 
        // _lblSearch
        // 
        _lblSearch.Location = new Point(6, 11);
        _lblSearch.Name = "_lblSearch";
        _lblSearch.Size = new Size(64, 23);
        _lblSearch.TabIndex = 0;
        _lblSearch.Text = "Search:";
        _lblSearch.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _txtSearch
        // 
        _txtSearch.Location = new Point(72, 12);
        _txtSearch.Name = "_txtSearch";
        _txtSearch.PlaceholderText = "Search (ID, original, translation, section)…";
        _txtSearch.Size = new Size(252, 23);
        _txtSearch.TabIndex = 1;
        _txtSearch.TextChanged += _txtSearch_TextChanged;
        _txtSearch.KeyDown += TxtSearch_KeyDown;
        // 
        // _lblType
        // 
        _lblType.Location = new Point(334, 8);
        _lblType.Name = "_lblType";
        _lblType.Size = new Size(48, 23);
        _lblType.TabIndex = 2;
        _lblType.Text = "Type:";
        _lblType.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _cboType
        // 
        _cboType.Location = new Point(382, 8);
        _cboType.Name = "_cboType";
        _cboType.Size = new Size(90, 23);
        _cboType.TabIndex = 3;
        _cboType.SetOptions(new FilterOption[]
        {
            new("All", "All"),
            new("s", "s"),
            new("m", "m"),
        });
        _cboType.ValueChanged += Filter_Changed;
        // 
        // _lblStatus
        // 
        _lblStatus.Location = new Point(482, 8);
        _lblStatus.Name = "_lblStatus";
        _lblStatus.Size = new Size(56, 23);
        _lblStatus.TabIndex = 4;
        _lblStatus.Text = "Status:";
        _lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _cboStatus
        // 
        _cboStatus.Location = new Point(538, 8);
        _cboStatus.Name = "_cboStatus";
        _cboStatus.Size = new Size(100, 23);
        _cboStatus.TabIndex = 5;
        _cboStatus.SetOptions(new FilterOption[]
        {
            new("All", "All"),
            new("todo", "todo"),
            new("translated", "translated"),
            new("approved", "approved"),
            new("skip", "skip"),
        });
        _cboStatus.ValueChanged += Filter_Changed;
        // 
        // _lblPurpose
        // 
        _lblPurpose.Location = new Point(652, 8);
        _lblPurpose.Name = "_lblPurpose";
        _lblPurpose.Size = new Size(66, 23);
        _lblPurpose.TabIndex = 6;
        _lblPurpose.Text = "Purpose:";
        _lblPurpose.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _cboPurpose
        // 
        _cboPurpose.Location = new Point(719, 8);
        _cboPurpose.Name = "_cboPurpose";
        _cboPurpose.Size = new Size(110, 23);
        _cboPurpose.TabIndex = 7;
        _cboPurpose.SetOptions(Array.ConvertAll(PurposeLabels.All,
            option => new FilterOption(option.Value, option.Display)));
        _cboPurpose.ValueChanged += Filter_Changed;
        // 
        // _chkTranslatable
        // 
        _chkTranslatable.AutoSize = false;
        _chkTranslatable.Location = new Point(835, 8);
        _chkTranslatable.Name = "_chkTranslatable";
        _chkTranslatable.Size = new Size(168, 23);
        _chkTranslatable.TabIndex = 8;
        _chkTranslatable.Text = "Only translatable";
        // 
        // _btnShow
        // 
        _btnShow.AutoSize = true;
        _btnShow.Location = new Point(1010, 4);
        _btnShow.Name = "_btnShow";
        _btnShow.Padding = new Padding(6, 2, 6, 2);
        _btnShow.Size = new Size(58, 29);
        _btnShow.TabIndex = 9;
        _btnShow.Tag = "secondary";
        _btnShow.Text = "Show";
        _btnShow.Click += BtnShow_Click;
        // 
        // _lblOriginal
        // 
        _lblOriginal.AutoSize = true;
        _lblOriginal.Location = new Point(8, 8);
        _lblOriginal.Name = "_lblOriginal";
        _lblOriginal.Size = new Size(58, 15);
        _lblOriginal.TabIndex = 0;
        _lblOriginal.Text = "Original:";
        // 
        // _txtOriginal
        // 
        _txtOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _txtOriginal.BackColor = Color.FromArgb(28, 30, 33);
        _txtOriginal.BorderStyle = BorderStyle.FixedSingle;
        _txtOriginal.Font = new Font("Consolas", 9F);
        _txtOriginal.ForeColor = Color.FromArgb(215, 220, 226);
        _txtOriginal.Location = new Point(8, 28);
        _txtOriginal.Multiline = true;
        _txtOriginal.Name = "_txtOriginal";
        _txtOriginal.ReadOnly = true;
        _txtOriginal.ScrollBars = ScrollBars.Vertical;
        _txtOriginal.Size = new Size(364, 180);
        _txtOriginal.TabIndex = 1;
        // 
        // _lblTranslation
        // 
        _lblTranslation.AutoSize = true;
        _lblTranslation.Location = new Point(8, 220);
        _lblTranslation.Name = "_lblTranslation";
        _lblTranslation.Size = new Size(68, 15);
        _lblTranslation.TabIndex = 2;
        _lblTranslation.Text = "Translation:";
        // 
        // _txtTranslation
        // 
        _txtTranslation.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _txtTranslation.BackColor = Color.FromArgb(28, 30, 33);
        _txtTranslation.BorderStyle = BorderStyle.FixedSingle;
        _txtTranslation.Font = new Font("Consolas", 9F);
        _txtTranslation.ForeColor = Color.FromArgb(215, 220, 226);
        _txtTranslation.Location = new Point(8, 240);
        _txtTranslation.Multiline = true;
        _txtTranslation.Name = "_txtTranslation";
        _txtTranslation.ScrollBars = ScrollBars.Vertical;
        _txtTranslation.Size = new Size(364, 230);
        _txtTranslation.TabIndex = 3;
        _txtTranslation.TextChanged += TxtTranslation_TextChanged;
        // 
        // _status
        // 
        _status.Dock = DockStyle.Fill;
        _status.Items.AddRange(new ToolStripItem[] { _statusLabel });
        _status.Location = new Point(0, 699);
        _status.Name = "_status";
        _status.Size = new Size(1164, 22);
        _status.TabIndex = 3;
        // 
        // _statusLabel
        // 
        _statusLabel.Name = "_statusLabel";
        _statusLabel.Size = new Size(42, 17);
        _statusLabel.Text = "Ready.";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(18, 20, 23);
        ClientSize = new Size(1164, 721);
        Controls.Add(_root);
        ForeColor = Color.FromArgb(215, 220, 226);
        MinimumSize = new Size(1100, 640);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sengoku Rance Translator V1.0";
        _root.ResumeLayout(false);
        _root.PerformLayout();
        _toolbar.ResumeLayout(false);
        _toolbar.PerformLayout();
        _grpPaths.ResumeLayout(false);
        _grpPaths.PerformLayout();
        _pathsTable.ResumeLayout(false);
        _pathsTable.PerformLayout();
        _catalogPage.ResumeLayout(false);
        _catalogPage.PerformLayout();
        _splitCatalog.ResumeLayout(false);
        _leftPanel.ResumeLayout(false);
        _rightPanel.ResumeLayout(false);
        _rightPanel.PerformLayout();
        ((ISupportInitialize)_grid).EndInit();
        _bulk.ResumeLayout(false);
        _bulk.PerformLayout();
        _pageBar.ResumeLayout(false);
        _filters.ResumeLayout(false);
        _filters.PerformLayout();
        _status.ResumeLayout(false);
        _status.PerformLayout();
        ResumeLayout(false);
    }
}
