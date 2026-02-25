namespace UnstructuredManager
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // ── Menú principal ────────────────────────────────────────
            this.menuStrip        = new System.Windows.Forms.MenuStrip();
            this.tsmiArchivo      = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiNuevoSRT     = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiNuevoRTF     = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSepN         = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiAbrir        = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiGuardar      = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiGuardarComo  = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSep1         = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiEliminar     = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSep2         = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiSalir        = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiEditar       = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiBuscar       = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiReemplazar   = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSepE         = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiValidarSRT   = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDesplazarSRT = new System.Windows.Forms.ToolStripMenuItem();

            // ── ToolStrip principal ───────────────────────────────────
            this.toolStrip            = new System.Windows.Forms.ToolStrip();
            this.btnNuevoSrtTS        = new System.Windows.Forms.ToolStripButton();
            this.btnNuevoRtfTS        = new System.Windows.Forms.ToolStripButton();
            this.btnAbrirTS           = new System.Windows.Forms.ToolStripButton();
            this.btnGuardarTS         = new System.Windows.Forms.ToolStripButton();
            this.sepTSArch            = new System.Windows.Forms.ToolStripSeparator();
            this.btnEliminarTS        = new System.Windows.Forms.ToolStripButton();
            this.sepTSEdit            = new System.Windows.Forms.ToolStripSeparator();

            // Botones SRT
            this.btnSrtAgregarTS      = new System.Windows.Forms.ToolStripButton();
            this.btnSrtEliminarTS     = new System.Windows.Forms.ToolStripButton();
            this.btnSrtSubirTS        = new System.Windows.Forms.ToolStripButton();
            this.btnSrtBajarTS        = new System.Windows.Forms.ToolStripButton();
            this.btnSrtValidarTS      = new System.Windows.Forms.ToolStripButton();
            this.sepSRT               = new System.Windows.Forms.ToolStripSeparator();

            // Botones RTF
            this.btnRtfBoldTS         = new System.Windows.Forms.ToolStripButton();
            this.btnRtfItalicTS       = new System.Windows.Forms.ToolStripButton();
            this.btnRtfUnderTS        = new System.Windows.Forms.ToolStripButton();
            this.sepRTF1              = new System.Windows.Forms.ToolStripSeparator();
            this.cboRtfFuenteTS       = new System.Windows.Forms.ToolStripComboBox();
            this.cboRtfTamanoTS       = new System.Windows.Forms.ToolStripComboBox();
            this.sepRTF2              = new System.Windows.Forms.ToolStripSeparator();
            this.btnRtfIzqTS          = new System.Windows.Forms.ToolStripButton();
            this.btnRtfCentroTS       = new System.Windows.Forms.ToolStripButton();
            this.btnRtfDerTS          = new System.Windows.Forms.ToolStripButton();
            this.btnRtfJustTS         = new System.Windows.Forms.ToolStripButton();
            this.sepRTF3              = new System.Windows.Forms.ToolStripSeparator();
            this.btnRtfColorTS        = new System.Windows.Forms.ToolStripButton();
            this.btnRtfFondoTS        = new System.Windows.Forms.ToolStripButton();

            // ── Panel contenedor principal ────────────────────────────
            this.panelContenedor  = new System.Windows.Forms.Panel();

            // ── Panel SRT ─────────────────────────────────────────────
            this.panelSRT         = new System.Windows.Forms.Panel();
            this.splitSRT         = new System.Windows.Forms.SplitContainer();
            this.panelGridHeader  = new System.Windows.Forms.Panel();
            this.lblSrtTitle      = new System.Windows.Forms.Label();
            this.gridSrt          = new System.Windows.Forms.DataGridView();
            this.colNum           = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIni           = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFin           = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDur           = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTexto         = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelSrtEditor   = new System.Windows.Forms.Panel();
            this.lblSrtEditorTitle= new System.Windows.Forms.Label();
            this.txtSrtTexto      = new System.Windows.Forms.RichTextBox();
            this.panelSrtTiempos  = new System.Windows.Forms.Panel();
            this.lblSrtIni        = new System.Windows.Forms.Label();
            this.txtSrtIni        = new System.Windows.Forms.TextBox();
            this.lblSrtFin        = new System.Windows.Forms.Label();
            this.txtSrtFin        = new System.Windows.Forms.TextBox();
            this.lblSrtDur        = new System.Windows.Forms.Label();
            this.lblSrtDurVal     = new System.Windows.Forms.Label();
            this.btnSrtAplicar    = new System.Windows.Forms.Button();

            // ── Panel RTF ─────────────────────────────────────────────
            this.panelRTF         = new System.Windows.Forms.Panel();
            this.panelRtfHeader   = new System.Windows.Forms.Panel();
            this.lblRtfTitle      = new System.Windows.Forms.Label();
            this.rtfEditor        = new System.Windows.Forms.RichTextBox();
            this.panelRtfStats    = new System.Windows.Forms.Panel();
            this.lblRtfStats      = new System.Windows.Forms.Label();

            // ── Status strip ──────────────────────────────────────────
            this.statusStrip      = new System.Windows.Forms.StatusStrip();
            this.lblStatus        = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblArchivoStatus = new System.Windows.Forms.ToolStripStatusLabel();

            this.menuStrip.SuspendLayout();
            this.toolStrip.SuspendLayout();
            this.panelContenedor.SuspendLayout();
            this.panelSRT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitSRT)).BeginInit();
            this.splitSRT.SuspendLayout();
            this.panelGridHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSrt)).BeginInit();
            this.panelSrtEditor.SuspendLayout();
            this.panelSrtTiempos.SuspendLayout();
            this.panelRTF.SuspendLayout();
            this.panelRtfHeader.SuspendLayout();
            this.panelRtfStats.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            // ─────────────────────────────────────────────────────────
            // menuStrip
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiArchivo, this.tsmiEditar });
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1200, 24);
            this.menuStrip.TabIndex = 0;

            // tsmiArchivo
            this.tsmiArchivo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiNuevoSRT, this.tsmiNuevoRTF, this.tsmiSepN,
                this.tsmiAbrir, this.tsmiGuardar, this.tsmiGuardarComo,
                this.tsmiSep1, this.tsmiEliminar, this.tsmiSep2, this.tsmiSalir });
            this.tsmiArchivo.Name = "tsmiArchivo";
            this.tsmiArchivo.Text = "&Archivo";

            this.tsmiNuevoSRT.Name = "tsmiNuevoSRT";
            this.tsmiNuevoSRT.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T;
            this.tsmiNuevoSRT.Text = "Nuevo &SRT (subtítulos)";
            this.tsmiNuevoSRT.Click += new System.EventHandler(this.tsmiNuevoSRT_Click);

            this.tsmiNuevoRTF.Name = "tsmiNuevoRTF";
            this.tsmiNuevoRTF.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R;
            this.tsmiNuevoRTF.Text = "Nuevo &RTF (texto enriquecido)";
            this.tsmiNuevoRTF.Click += new System.EventHandler(this.tsmiNuevoRTF_Click);

            this.tsmiSepN.Name = "tsmiSepN";

            this.tsmiAbrir.Name = "tsmiAbrir";
            this.tsmiAbrir.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            this.tsmiAbrir.Text = "&Abrir archivo...";
            this.tsmiAbrir.Click += new System.EventHandler(this.tsmiAbrir_Click);

            this.tsmiGuardar.Name = "tsmiGuardar";
            this.tsmiGuardar.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            this.tsmiGuardar.Text = "&Guardar";
            this.tsmiGuardar.Click += new System.EventHandler(this.tsmiGuardar_Click);

            this.tsmiGuardarComo.Name = "tsmiGuardarComo";
            this.tsmiGuardarComo.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.S;
            this.tsmiGuardarComo.Text = "Guardar &Como...";
            this.tsmiGuardarComo.Click += new System.EventHandler(this.tsmiGuardarComo_Click);

            this.tsmiSep1.Name = "tsmiSep1";

            this.tsmiEliminar.Name = "tsmiEliminar";
            this.tsmiEliminar.Text = "&Eliminar archivo";
            this.tsmiEliminar.Click += new System.EventHandler(this.tsmiEliminar_Click);

            this.tsmiSep2.Name = "tsmiSep2";

            this.tsmiSalir.Name = "tsmiSalir";
            this.tsmiSalir.Text = "Sa&lir";
            this.tsmiSalir.Click += new System.EventHandler(this.tsmiSalir_Click);

            // tsmiEditar
            this.tsmiEditar.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiBuscar, this.tsmiReemplazar, this.tsmiSepE,
                this.tsmiValidarSRT, this.tsmiDesplazarSRT });
            this.tsmiEditar.Name = "tsmiEditar";
            this.tsmiEditar.Text = "&Editar";

            this.tsmiBuscar.Name = "tsmiBuscar";
            this.tsmiBuscar.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F;
            this.tsmiBuscar.Text = "&Buscar...";
            this.tsmiBuscar.Click += new System.EventHandler(this.tsmiBuscar_Click);

            this.tsmiReemplazar.Name = "tsmiReemplazar";
            this.tsmiReemplazar.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.H;
            this.tsmiReemplazar.Text = "&Reemplazar...";
            this.tsmiReemplazar.Click += new System.EventHandler(this.tsmiReemplazar_Click);

            this.tsmiSepE.Name = "tsmiSepE";

            this.tsmiValidarSRT.Name = "tsmiValidarSRT";
            this.tsmiValidarSRT.Text = "&Validar SRT";
            this.tsmiValidarSRT.Click += new System.EventHandler(this.tsmiValidarSRT_Click);

            this.tsmiDesplazarSRT.Name = "tsmiDesplazarSRT";
            this.tsmiDesplazarSRT.Text = "&Desplazar tiempos SRT...";
            this.tsmiDesplazarSRT.Click += new System.EventHandler(this.tsmiDesplazarSRT_Click);

            // ─────────────────────────────────────────────────────────
            // toolStrip
            this.toolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.btnNuevoSrtTS, this.btnNuevoRtfTS, this.btnAbrirTS, this.btnGuardarTS,
                this.sepTSArch, this.btnEliminarTS, this.sepTSEdit,
                this.btnSrtAgregarTS, this.btnSrtEliminarTS, this.btnSrtSubirTS, this.btnSrtBajarTS,
                this.btnSrtValidarTS, this.sepSRT,
                this.btnRtfBoldTS, this.btnRtfItalicTS, this.btnRtfUnderTS, this.sepRTF1,
                this.cboRtfFuenteTS, this.cboRtfTamanoTS, this.sepRTF2,
                this.btnRtfIzqTS, this.btnRtfCentroTS, this.btnRtfDerTS, this.btnRtfJustTS, this.sepRTF3,
                this.btnRtfColorTS, this.btnRtfFondoTS });
            this.toolStrip.Location = new System.Drawing.Point(0, 24);
            this.toolStrip.Name = "toolStrip";
            this.toolStrip.Size = new System.Drawing.Size(1200, 27);
            this.toolStrip.TabIndex = 1;

            this.btnNuevoSrtTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnNuevoSrtTS.Name = "btnNuevoSrtTS";
            this.btnNuevoSrtTS.Text = "Nuevo SRT";
            this.btnNuevoSrtTS.Click += new System.EventHandler(this.tsmiNuevoSRT_Click);

            this.btnNuevoRtfTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnNuevoRtfTS.Name = "btnNuevoRtfTS";
            this.btnNuevoRtfTS.Text = "Nuevo RTF";
            this.btnNuevoRtfTS.Click += new System.EventHandler(this.tsmiNuevoRTF_Click);

            this.btnAbrirTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAbrirTS.Name = "btnAbrirTS";
            this.btnAbrirTS.Text = "Abrir";
            this.btnAbrirTS.Click += new System.EventHandler(this.tsmiAbrir_Click);

            this.btnGuardarTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnGuardarTS.Name = "btnGuardarTS";
            this.btnGuardarTS.Text = "Guardar";
            this.btnGuardarTS.Click += new System.EventHandler(this.tsmiGuardar_Click);

            this.sepTSArch.Name = "sepTSArch";

            this.btnEliminarTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnEliminarTS.Name = "btnEliminarTS";
            this.btnEliminarTS.Text = "Eliminar";
            this.btnEliminarTS.Click += new System.EventHandler(this.tsmiEliminar_Click);

            this.sepTSEdit.Name = "sepTSEdit";

            // SRT buttons
            this.btnSrtAgregarTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSrtAgregarTS.Name = "btnSrtAgregarTS";
            this.btnSrtAgregarTS.Text = "+ Línea";
            this.btnSrtAgregarTS.Click += new System.EventHandler(this.btnSrtAgregar_Click);

            this.btnSrtEliminarTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSrtEliminarTS.Name = "btnSrtEliminarTS";
            this.btnSrtEliminarTS.Text = "- Línea";
            this.btnSrtEliminarTS.Click += new System.EventHandler(this.btnSrtEliminar_Click);

            this.btnSrtSubirTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSrtSubirTS.Name = "btnSrtSubirTS";
            this.btnSrtSubirTS.Text = "▲";
            this.btnSrtSubirTS.ToolTipText = "Subir subtítulo";
            this.btnSrtSubirTS.Click += new System.EventHandler(this.btnSrtSubir_Click);

            this.btnSrtBajarTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSrtBajarTS.Name = "btnSrtBajarTS";
            this.btnSrtBajarTS.Text = "▼";
            this.btnSrtBajarTS.ToolTipText = "Bajar subtítulo";
            this.btnSrtBajarTS.Click += new System.EventHandler(this.btnSrtBajar_Click);

            this.btnSrtValidarTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSrtValidarTS.Name = "btnSrtValidarTS";
            this.btnSrtValidarTS.Text = "✓ Validar";
            this.btnSrtValidarTS.Click += new System.EventHandler(this.tsmiValidarSRT_Click);

            this.sepSRT.Name = "sepSRT";

            // RTF buttons
            this.btnRtfBoldTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfBoldTS.Name = "btnRtfBoldTS";
            this.btnRtfBoldTS.Text = "N";
            this.btnRtfBoldTS.ToolTipText = "Negrita (Ctrl+B)";
            this.btnRtfBoldTS.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnRtfBoldTS.Click += new System.EventHandler(this.btnRtfBold_Click);

            this.btnRtfItalicTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfItalicTS.Name = "btnRtfItalicTS";
            this.btnRtfItalicTS.Text = "K";
            this.btnRtfItalicTS.ToolTipText = "Cursiva (Ctrl+I)";
            this.btnRtfItalicTS.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Italic);
            this.btnRtfItalicTS.Click += new System.EventHandler(this.btnRtfItalic_Click);

            this.btnRtfUnderTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfUnderTS.Name = "btnRtfUnderTS";
            this.btnRtfUnderTS.Text = "S";
            this.btnRtfUnderTS.ToolTipText = "Subrayado (Ctrl+U)";
            this.btnRtfUnderTS.Click += new System.EventHandler(this.btnRtfUnder_Click);

            this.sepRTF1.Name = "sepRTF1";

            this.cboRtfFuenteTS.Name = "cboRtfFuenteTS";
            this.cboRtfFuenteTS.Size = new System.Drawing.Size(160, 27);
            this.cboRtfFuenteTS.ToolTipText = "Fuente";
            this.cboRtfFuenteTS.SelectedIndexChanged += new System.EventHandler(this.cboRtfFuente_SelectedIndexChanged);

            this.cboRtfTamanoTS.Name = "cboRtfTamanoTS";
            this.cboRtfTamanoTS.Size = new System.Drawing.Size(56, 27);
            this.cboRtfTamanoTS.ToolTipText = "Tamaño";
            this.cboRtfTamanoTS.Items.AddRange(new object[] { "8","9","10","11","12","14","16","18","20","22","24","28","32","36","48","72" });
            this.cboRtfTamanoTS.SelectedIndexChanged += new System.EventHandler(this.cboRtfTamano_SelectedIndexChanged);

            this.sepRTF2.Name = "sepRTF2";

            this.btnRtfIzqTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfIzqTS.Name = "btnRtfIzqTS";
            this.btnRtfIzqTS.Text = "≡←";
            this.btnRtfIzqTS.ToolTipText = "Alinear izquierda";
            this.btnRtfIzqTS.Click += new System.EventHandler(this.btnRtfIzq_Click);

            this.btnRtfCentroTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfCentroTS.Name = "btnRtfCentroTS";
            this.btnRtfCentroTS.Text = "≡≡";
            this.btnRtfCentroTS.ToolTipText = "Centrar";
            this.btnRtfCentroTS.Click += new System.EventHandler(this.btnRtfCentro_Click);

            this.btnRtfDerTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfDerTS.Name = "btnRtfDerTS";
            this.btnRtfDerTS.Text = "≡→";
            this.btnRtfDerTS.ToolTipText = "Alinear derecha";
            this.btnRtfDerTS.Click += new System.EventHandler(this.btnRtfDer_Click);

            this.btnRtfJustTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfJustTS.Name = "btnRtfJustTS";
            this.btnRtfJustTS.Text = "☰";
            this.btnRtfJustTS.ToolTipText = "Justificar";
            this.btnRtfJustTS.Click += new System.EventHandler(this.btnRtfJust_Click);

            this.sepRTF3.Name = "sepRTF3";

            this.btnRtfColorTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfColorTS.Name = "btnRtfColorTS";
            this.btnRtfColorTS.Text = "A🎨";
            this.btnRtfColorTS.ToolTipText = "Color de texto";
            this.btnRtfColorTS.Click += new System.EventHandler(this.btnRtfColor_Click);

            this.btnRtfFondoTS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnRtfFondoTS.Name = "btnRtfFondoTS";
            this.btnRtfFondoTS.Text = "🖊 Fondo";
            this.btnRtfFondoTS.ToolTipText = "Color de fondo de texto";
            this.btnRtfFondoTS.Click += new System.EventHandler(this.btnRtfFondo_Click);

            // ─────────────────────────────────────────────────────────
            // panelContenedor
            this.panelContenedor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenedor.Location = new System.Drawing.Point(0, 51);
            this.panelContenedor.Name = "panelContenedor";
            this.panelContenedor.Size = new System.Drawing.Size(1200, 607);
            this.panelContenedor.Controls.Add(this.panelSRT);
            this.panelContenedor.Controls.Add(this.panelRTF);

            // ─────────────────────────────────────────────────────────
            // panelSRT
            this.panelSRT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSRT.Name = "panelSRT";
            this.panelSRT.Controls.Add(this.splitSRT);
            this.panelSRT.Visible = false;

            // splitSRT
            this.splitSRT.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitSRT.Name = "splitSRT";
            this.splitSRT.Panel1.Controls.Add(this.gridSrt);
            this.splitSRT.Panel1.Controls.Add(this.panelGridHeader);
            this.splitSRT.Panel2.Controls.Add(this.panelSrtEditor);
            this.splitSRT.Size = new System.Drawing.Size(1200, 607);
            this.splitSRT.SplitterDistance = 700;

            // panelGridHeader
            this.panelGridHeader.BackColor = System.Drawing.Color.FromArgb(110, 60, 10);
            this.panelGridHeader.Controls.Add(this.lblSrtTitle);
            this.panelGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGridHeader.Height = 28;
            this.panelGridHeader.Name = "panelGridHeader";

            this.lblSrtTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSrtTitle.ForeColor = System.Drawing.Color.White;
            this.lblSrtTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSrtTitle.Name = "lblSrtTitle";
            this.lblSrtTitle.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.lblSrtTitle.Text = "  Lista de subtítulos";

            // gridSrt
            this.gridSrt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSrt.AllowUserToAddRows = false;
            this.gridSrt.AllowUserToDeleteRows = false;
            this.gridSrt.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridSrt.MultiSelect = false;
            this.gridSrt.EnableHeadersVisualStyles = false;
            this.gridSrt.RowHeadersWidth = 30;
            this.gridSrt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.gridSrt.GridColor = System.Drawing.Color.FromArgb(220, 190, 160);
            this.gridSrt.Name = "gridSrt";
            this.gridSrt.ReadOnly = true;
            this.gridSrt.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colNum, this.colIni, this.colFin, this.colDur, this.colTexto });
            this.gridSrt.SelectionChanged += new System.EventHandler(this.gridSrt_SelectionChanged);
            this.gridSrt.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridSrt_CellDoubleClick);

            this.colNum.HeaderText = "#";
            this.colNum.Name = "colNum";
            this.colNum.Width = 45;
            this.colNum.ReadOnly = true;

            this.colIni.HeaderText = "Inicio";
            this.colIni.Name = "colIni";
            this.colIni.Width = 120;
            this.colIni.ReadOnly = true;

            this.colFin.HeaderText = "Fin";
            this.colFin.Name = "colFin";
            this.colFin.Width = 120;
            this.colFin.ReadOnly = true;

            this.colDur.HeaderText = "Duración";
            this.colDur.Name = "colDur";
            this.colDur.Width = 80;
            this.colDur.ReadOnly = true;

            this.colTexto.HeaderText = "Texto del subtítulo";
            this.colTexto.Name = "colTexto";
            this.colTexto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colTexto.ReadOnly = true;

            // panelSrtEditor
            this.panelSrtEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSrtEditor.Name = "panelSrtEditor";
            this.panelSrtEditor.Controls.Add(this.txtSrtTexto);
            this.panelSrtEditor.Controls.Add(this.panelSrtTiempos);
            this.panelSrtEditor.Controls.Add(this.lblSrtEditorTitle);

            this.lblSrtEditorTitle.BackColor = System.Drawing.Color.FromArgb(110, 60, 10);
            this.lblSrtEditorTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSrtEditorTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSrtEditorTitle.ForeColor = System.Drawing.Color.White;
            this.lblSrtEditorTitle.Height = 28;
            this.lblSrtEditorTitle.Name = "lblSrtEditorTitle";
            this.lblSrtEditorTitle.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.lblSrtEditorTitle.Text = "  Editor de subtítulo";

            // panelSrtTiempos
            this.panelSrtTiempos.BackColor = System.Drawing.Color.FromArgb(250, 243, 235);
            this.panelSrtTiempos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSrtTiempos.Height = 56;
            this.panelSrtTiempos.Name = "panelSrtTiempos";
            this.panelSrtTiempos.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSrtIni, this.txtSrtIni, this.lblSrtFin, this.txtSrtFin,
                this.lblSrtDur, this.lblSrtDurVal, this.btnSrtAplicar });

            this.lblSrtIni.Text = "Inicio:";
            this.lblSrtIni.Location = new System.Drawing.Point(8, 18);
            this.lblSrtIni.Size = new System.Drawing.Size(44, 22);
            this.lblSrtIni.Name = "lblSrtIni";

            this.txtSrtIni.Location = new System.Drawing.Point(56, 15);
            this.txtSrtIni.Size = new System.Drawing.Size(130, 23);
            this.txtSrtIni.Name = "txtSrtIni";
            this.txtSrtIni.Font = new System.Drawing.Font("Consolas", 9.5f);
            this.txtSrtIni.PlaceholderText = "00:00:00,000";
            this.txtSrtIni.TextChanged += new System.EventHandler(this.txtSrtTiempo_TextChanged);

            this.lblSrtFin.Text = "Fin:";
            this.lblSrtFin.Location = new System.Drawing.Point(200, 18);
            this.lblSrtFin.Size = new System.Drawing.Size(30, 22);
            this.lblSrtFin.Name = "lblSrtFin";

            this.txtSrtFin.Location = new System.Drawing.Point(234, 15);
            this.txtSrtFin.Size = new System.Drawing.Size(130, 23);
            this.txtSrtFin.Name = "txtSrtFin";
            this.txtSrtFin.Font = new System.Drawing.Font("Consolas", 9.5f);
            this.txtSrtFin.PlaceholderText = "00:00:00,000";
            this.txtSrtFin.TextChanged += new System.EventHandler(this.txtSrtTiempo_TextChanged);

            this.lblSrtDur.Text = "Dur:";
            this.lblSrtDur.Location = new System.Drawing.Point(378, 18);
            this.lblSrtDur.Size = new System.Drawing.Size(30, 22);
            this.lblSrtDur.Name = "lblSrtDur";

            this.lblSrtDurVal.Text = "—";
            this.lblSrtDurVal.Location = new System.Drawing.Point(410, 18);
            this.lblSrtDurVal.Size = new System.Drawing.Size(80, 22);
            this.lblSrtDurVal.Name = "lblSrtDurVal";
            this.lblSrtDurVal.Font = new System.Drawing.Font("Consolas", 9.5f);
            this.lblSrtDurVal.ForeColor = System.Drawing.Color.FromArgb(110, 60, 10);

            this.btnSrtAplicar.Text = "✔ Aplicar";
            this.btnSrtAplicar.Location = new System.Drawing.Point(500, 13);
            this.btnSrtAplicar.Size = new System.Drawing.Size(90, 28);
            this.btnSrtAplicar.Name = "btnSrtAplicar";
            this.btnSrtAplicar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSrtAplicar.BackColor = System.Drawing.Color.FromArgb(110, 60, 10);
            this.btnSrtAplicar.ForeColor = System.Drawing.Color.White;
            this.btnSrtAplicar.FlatAppearance.BorderSize = 0;
            this.btnSrtAplicar.Click += new System.EventHandler(this.btnSrtAplicar_Click);

            // txtSrtTexto
            this.txtSrtTexto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSrtTexto.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSrtTexto.Name = "txtSrtTexto";
            this.txtSrtTexto.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;

            // ─────────────────────────────────────────────────────────
            // panelRTF
            this.panelRTF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRTF.Name = "panelRTF";
            this.panelRTF.Controls.Add(this.rtfEditor);
            this.panelRTF.Controls.Add(this.panelRtfStats);
            this.panelRTF.Controls.Add(this.panelRtfHeader);
            this.panelRTF.Visible = false;

            this.panelRtfHeader.BackColor = System.Drawing.Color.FromArgb(30, 80, 140);
            this.panelRtfHeader.Controls.Add(this.lblRtfTitle);
            this.panelRtfHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRtfHeader.Height = 28;
            this.panelRtfHeader.Name = "panelRtfHeader";

            this.lblRtfTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRtfTitle.ForeColor = System.Drawing.Color.White;
            this.lblRtfTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRtfTitle.Name = "lblRtfTitle";
            this.lblRtfTitle.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);
            this.lblRtfTitle.Text = "  Editor RTF";

            // panelRtfStats
            this.panelRtfStats.BackColor = System.Drawing.Color.FromArgb(240, 243, 250);
            this.panelRtfStats.Controls.Add(this.lblRtfStats);
            this.panelRtfStats.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelRtfStats.Height = 28;
            this.panelRtfStats.Name = "panelRtfStats";

            this.lblRtfStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRtfStats.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRtfStats.ForeColor = System.Drawing.Color.FromArgb(60, 80, 120);
            this.lblRtfStats.Name = "lblRtfStats";
            this.lblRtfStats.Padding = new System.Windows.Forms.Padding(8, 5, 0, 0);
            this.lblRtfStats.Text = "Palabras: 0  |  Caracteres: 0";

            // rtfEditor
            this.rtfEditor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtfEditor.Font = new System.Drawing.Font("Calibri", 12F);
            this.rtfEditor.Name = "rtfEditor";
            this.rtfEditor.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Both;
            this.rtfEditor.Margin = new System.Windows.Forms.Padding(20);
            this.rtfEditor.TextChanged += new System.EventHandler(this.rtfEditor_TextChanged);
            this.rtfEditor.SelectionChanged += new System.EventHandler(this.rtfEditor_SelectionChanged);
            this.rtfEditor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.rtfEditor_KeyDown);

            // ─────────────────────────────────────────────────────────
            // statusStrip
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.lblStatus, this.lblArchivoStatus });
            this.statusStrip.Location = new System.Drawing.Point(0, 658);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip.TabIndex = 3;

            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Spring = true;
            this.lblStatus.Text = "Listo — Abra o cree un archivo SRT o RTF";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.lblArchivoStatus.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.lblArchivoStatus.Name = "lblArchivoStatus";
            this.lblArchivoStatus.Text = "";

            // ─────────────────────────────────────────────────────────
            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 680);
            this.Controls.Add(this.panelContenedor);
            this.Controls.Add(this.toolStrip);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(900, 550);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestor de Archivos No Estructurados — SRT / RTF";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.toolStrip.ResumeLayout(false);
            this.toolStrip.PerformLayout();
            this.panelSrtTiempos.ResumeLayout(false);
            this.panelSrtTiempos.PerformLayout();
            this.panelSrtEditor.ResumeLayout(false);
            this.panelGridHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSrt)).EndInit();
            this.splitSRT.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitSRT)).EndInit();
            this.panelSRT.ResumeLayout(false);
            this.panelRtfStats.ResumeLayout(false);
            this.panelRtfHeader.ResumeLayout(false);
            this.panelRTF.ResumeLayout(false);
            this.panelContenedor.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // Controles
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem tsmiArchivo, tsmiNuevoSRT, tsmiNuevoRTF;
        private System.Windows.Forms.ToolStripMenuItem tsmiAbrir, tsmiGuardar, tsmiGuardarComo, tsmiEliminar, tsmiSalir;
        private System.Windows.Forms.ToolStripMenuItem tsmiEditar, tsmiBuscar, tsmiReemplazar, tsmiValidarSRT, tsmiDesplazarSRT;
        private System.Windows.Forms.ToolStripSeparator tsmiSepN, tsmiSep1, tsmiSep2, tsmiSepE;
        private System.Windows.Forms.ToolStrip toolStrip;
        private System.Windows.Forms.ToolStripButton btnNuevoSrtTS, btnNuevoRtfTS, btnAbrirTS, btnGuardarTS, btnEliminarTS;
        private System.Windows.Forms.ToolStripButton btnSrtAgregarTS, btnSrtEliminarTS, btnSrtSubirTS, btnSrtBajarTS, btnSrtValidarTS;
        private System.Windows.Forms.ToolStripButton btnRtfBoldTS, btnRtfItalicTS, btnRtfUnderTS;
        private System.Windows.Forms.ToolStripButton btnRtfIzqTS, btnRtfCentroTS, btnRtfDerTS, btnRtfJustTS;
        private System.Windows.Forms.ToolStripButton btnRtfColorTS, btnRtfFondoTS;
        private System.Windows.Forms.ToolStripComboBox cboRtfFuenteTS, cboRtfTamanoTS;
        private System.Windows.Forms.ToolStripSeparator sepTSArch, sepTSEdit, sepSRT, sepRTF1, sepRTF2, sepRTF3;
        private System.Windows.Forms.Panel panelContenedor, panelSRT, panelRTF;
        private System.Windows.Forms.SplitContainer splitSRT;
        private System.Windows.Forms.Panel panelGridHeader;
        private System.Windows.Forms.Label lblSrtTitle;
        private System.Windows.Forms.DataGridView gridSrt;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNum, colIni, colFin, colDur, colTexto;
        private System.Windows.Forms.Panel panelSrtEditor;
        private System.Windows.Forms.Label lblSrtEditorTitle;
        private System.Windows.Forms.RichTextBox txtSrtTexto;
        private System.Windows.Forms.Panel panelSrtTiempos;
        private System.Windows.Forms.Label lblSrtIni, lblSrtFin, lblSrtDur, lblSrtDurVal;
        private System.Windows.Forms.TextBox txtSrtIni, txtSrtFin;
        private System.Windows.Forms.Button btnSrtAplicar;
        private System.Windows.Forms.Panel panelRtfHeader, panelRtfStats;
        private System.Windows.Forms.Label lblRtfTitle, lblRtfStats;
        private System.Windows.Forms.RichTextBox rtfEditor;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus, lblArchivoStatus;
    }
}
