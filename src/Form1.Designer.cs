namespace LegoMosaicCreator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        
        #region Windows Form Designer generated code
        
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelTop = new System.Windows.Forms.Panel();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.btnLoadProject = new System.Windows.Forms.Button();
            this.btnSaveProject = new System.Windows.Forms.Button();
            this.btnSaveHtmlInstructions = new System.Windows.Forms.Button();
            this.btnSaveInstructions = new System.Windows.Forms.Button();
            this.btnSaveMosaic = new System.Windows.Forms.Button();
            this.btnGenerateMosaic = new System.Windows.Forms.Button();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.grpDimensions = new System.Windows.Forms.GroupBox();
            this.labelColumns = new System.Windows.Forms.Label();
            this.numericUpDownColumns = new System.Windows.Forms.NumericUpDown();
            this.labelRows = new System.Windows.Forms.Label();
            this.numericUpDownRows = new System.Windows.Forms.NumericUpDown();
            this.lblBoardSize = new System.Windows.Forms.Label();
            this.grpFilters = new System.Windows.Forms.GroupBox();
            this.lblContrast = new System.Windows.Forms.Label();
            this.trackBarContrast = new System.Windows.Forms.TrackBar();
            this.lblContrastValue = new System.Windows.Forms.Label();
            this.lblSaturation = new System.Windows.Forms.Label();
            this.trackBarSaturation = new System.Windows.Forms.TrackBar();
            this.lblSaturationValue = new System.Windows.Forms.Label();
            this.checkBoxDithering = new System.Windows.Forms.CheckBox();
            this.grpView = new System.Windows.Forms.GroupBox();
            this.labelPieceStyle = new System.Windows.Forms.Label();
            this.cmbPieceType = new System.Windows.Forms.ComboBox();
            this.labelBaseplateColor = new System.Windows.Forms.Label();
            this.btnBaseplateColor = new System.Windows.Forms.Button();
            this.chkTransparentPieces = new System.Windows.Forms.CheckBox();
            this.panelColorsContainer = new System.Windows.Forms.Panel();
            this.flowLayoutPanelColors = new System.Windows.Forms.FlowLayoutPanel();
            this.btnResetColors = new System.Windows.Forms.Button();
            this.splitContainerMain = new System.Windows.Forms.SplitContainer();
            this.panelOriginal = new System.Windows.Forms.Panel();
            this.lblOriginalSize = new System.Windows.Forms.Label();
            this.pictureBoxOriginal = new System.Windows.Forms.PictureBox();
            this.labelOriginalTitle = new System.Windows.Forms.Label();
            this.panelMosaic = new System.Windows.Forms.Panel();
            this.lblMosaicSize = new System.Windows.Forms.Label();
            this.listViewLegend = new System.Windows.Forms.ListView();
            this.columnHeaderName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderCount = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pictureBoxMosaic = new System.Windows.Forms.PictureBox();
            this.labelMosaicTitle = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.grpDimensions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRows)).BeginInit();
            this.grpFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarContrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSaturation)).BeginInit();
            this.grpView.SuspendLayout();
            this.panelColorsContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).BeginInit();
            this.splitContainerMain.Panel1.SuspendLayout();
            this.splitContainerMain.Panel2.SuspendLayout();
            this.splitContainerMain.SuspendLayout();
            this.panelOriginal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOriginal)).BeginInit();
            this.panelMosaic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMosaic)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.cmbLanguage);
            this.panelTop.Controls.Add(this.btnLoadProject);
            this.panelTop.Controls.Add(this.btnSaveProject);
            this.panelTop.Controls.Add(this.btnSaveHtmlInstructions);
            this.panelTop.Controls.Add(this.btnSaveInstructions);
            this.panelTop.Controls.Add(this.btnSaveMosaic);
            this.panelTop.Controls.Add(this.btnGenerateMosaic);
            this.panelTop.Controls.Add(this.btnLoadImage);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(942, 58);
            this.panelTop.TabIndex = 0;
            // 
            // cmbLanguage
            // 
            this.cmbLanguage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.FormattingEnabled = true;
            this.cmbLanguage.Items.AddRange(new object[] {
            "Italiano",
            "English"});
            this.cmbLanguage.Location = new System.Drawing.Point(809, 20);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(121, 21);
            this.cmbLanguage.TabIndex = 7;
            // 
            // btnLoadProject
            // 
            this.btnLoadProject.Location = new System.Drawing.Point(773, 12);
            this.btnLoadProject.Name = "btnLoadProject";
            this.btnLoadProject.Size = new System.Drawing.Size(30, 34);
            this.btnLoadProject.TabIndex = 6;
            this.btnLoadProject.Text = "📂";
            this.btnLoadProject.UseVisualStyleBackColor = true;
            // 
            // btnSaveProject
            // 
            this.btnSaveProject.Location = new System.Drawing.Point(737, 12);
            this.btnSaveProject.Name = "btnSaveProject";
            this.btnSaveProject.Size = new System.Drawing.Size(30, 34);
            this.btnSaveProject.TabIndex = 5;
            this.btnSaveProject.Text = "💾";
            this.btnSaveProject.UseVisualStyleBackColor = true;
            // 
            // btnSaveHtmlInstructions
            // 
            this.btnSaveHtmlInstructions.Enabled = false;
            this.btnSaveHtmlInstructions.Location = new System.Drawing.Point(600, 12);
            this.btnSaveHtmlInstructions.Name = "btnSaveHtmlInstructions";
            this.btnSaveHtmlInstructions.Size = new System.Drawing.Size(130, 34);
            this.btnSaveHtmlInstructions.TabIndex = 4;
            this.btnSaveHtmlInstructions.Text = "Salva HTML";
            this.btnSaveHtmlInstructions.UseVisualStyleBackColor = true;
            // 
            // btnSaveInstructions
            // 
            this.btnSaveInstructions.Enabled = false;
            this.btnSaveInstructions.Location = new System.Drawing.Point(460, 12);
            this.btnSaveInstructions.Name = "btnSaveInstructions";
            this.btnSaveInstructions.Size = new System.Drawing.Size(134, 34);
            this.btnSaveInstructions.TabIndex = 3;
            this.btnSaveInstructions.Text = "Salva Istruzioni (txt)";
            this.btnSaveInstructions.UseVisualStyleBackColor = true;
            this.btnSaveInstructions.Click += new System.EventHandler(this.btnSaveInstructions_Click);
            // 
            // btnSaveMosaic
            // 
            this.btnSaveMosaic.Enabled = false;
            this.btnSaveMosaic.Location = new System.Drawing.Point(320, 12);
            this.btnSaveMosaic.Name = "btnSaveMosaic";
            this.btnSaveMosaic.Size = new System.Drawing.Size(134, 34);
            this.btnSaveMosaic.TabIndex = 2;
            this.btnSaveMosaic.Text = "Salva Mosaico";
            this.btnSaveMosaic.UseVisualStyleBackColor = true;
            this.btnSaveMosaic.Click += new System.EventHandler(this.btnSaveMosaic_Click);
            // 
            // btnGenerateMosaic
            // 
            this.btnGenerateMosaic.Enabled = false;
            this.btnGenerateMosaic.Location = new System.Drawing.Point(180, 12);
            this.btnGenerateMosaic.Name = "btnGenerateMosaic";
            this.btnGenerateMosaic.Size = new System.Drawing.Size(134, 34);
            this.btnGenerateMosaic.TabIndex = 1;
            this.btnGenerateMosaic.Text = "Genera Mosaico";
            this.btnGenerateMosaic.UseVisualStyleBackColor = true;
            this.btnGenerateMosaic.Click += new System.EventHandler(this.btnGenerateMosaic_Click);
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(12, 12);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(162, 34);
            this.btnLoadImage.TabIndex = 0;
            this.btnLoadImage.Text = "Carica Immagine";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.tableLayoutPanel1);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox3.Location = new System.Drawing.Point(0, 413);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(10);
            this.groupBox3.Size = new System.Drawing.Size(942, 220);
            this.groupBox3.TabIndex = 1;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Configurazione";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.Controls.Add(this.grpDimensions, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpFilters, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpView, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelColorsContainer, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 23);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(922, 187);
            this.tableLayoutPanel1.TabIndex = 15;
            // 
            // grpDimensions
            // 
            this.grpDimensions.Controls.Add(this.labelColumns);
            this.grpDimensions.Controls.Add(this.numericUpDownColumns);
            this.grpDimensions.Controls.Add(this.labelRows);
            this.grpDimensions.Controls.Add(this.numericUpDownRows);
            this.grpDimensions.Controls.Add(this.lblBoardSize);
            this.grpDimensions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDimensions.Location = new System.Drawing.Point(3, 3);
            this.grpDimensions.Name = "grpDimensions";
            this.grpDimensions.Size = new System.Drawing.Size(362, 124);
            this.grpDimensions.TabIndex = 0;
            this.grpDimensions.TabStop = false;
            this.grpDimensions.Text = "Dimensioni";
            // 
            // labelColumns
            // 
            this.labelColumns.AutoSize = true;
            this.labelColumns.Location = new System.Drawing.Point(15, 25);
            this.labelColumns.Name = "labelColumns";
            this.labelColumns.Size = new System.Drawing.Size(49, 13);
            this.labelColumns.TabIndex = 0;
            this.labelColumns.Text = "Colonne:";
            // 
            // numericUpDownColumns
            // 
            this.numericUpDownColumns.Location = new System.Drawing.Point(80, 23);
            this.numericUpDownColumns.Name = "numericUpDownColumns";
            this.numericUpDownColumns.Size = new System.Drawing.Size(60, 20);
            this.numericUpDownColumns.TabIndex = 1;
            this.numericUpDownColumns.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelRows
            // 
            this.labelRows.AutoSize = true;
            this.labelRows.Location = new System.Drawing.Point(160, 25);
            this.labelRows.Name = "labelRows";
            this.labelRows.Size = new System.Drawing.Size(38, 13);
            this.labelRows.TabIndex = 3;
            this.labelRows.Text = "Righe:";
            // 
            // numericUpDownRows
            // 
            this.numericUpDownRows.Location = new System.Drawing.Point(210, 23);
            this.numericUpDownRows.Name = "numericUpDownRows";
            this.numericUpDownRows.Size = new System.Drawing.Size(60, 20);
            this.numericUpDownRows.TabIndex = 4;
            this.numericUpDownRows.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblBoardSize
            // 
            this.lblBoardSize.AutoSize = true;
            this.lblBoardSize.Location = new System.Drawing.Point(15, 60);
            this.lblBoardSize.Name = "lblBoardSize";
            this.lblBoardSize.Size = new System.Drawing.Size(0, 13);
            this.lblBoardSize.TabIndex = 5;
            // 
            // grpFilters
            // 
            this.grpFilters.Controls.Add(this.lblContrast);
            this.grpFilters.Controls.Add(this.trackBarContrast);
            this.grpFilters.Controls.Add(this.lblContrastValue);
            this.grpFilters.Controls.Add(this.lblSaturation);
            this.grpFilters.Controls.Add(this.trackBarSaturation);
            this.grpFilters.Controls.Add(this.lblSaturationValue);
            this.grpFilters.Controls.Add(this.checkBoxDithering);
            this.grpFilters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpFilters.Location = new System.Drawing.Point(371, 3);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(270, 124);
            this.grpFilters.TabIndex = 1;
            this.grpFilters.TabStop = false;
            this.grpFilters.Text = "Filtri Immagine";
            // 
            // lblContrast
            // 
            this.lblContrast.AutoSize = true;
            this.lblContrast.Location = new System.Drawing.Point(6, 25);
            this.lblContrast.Name = "lblContrast";
            this.lblContrast.Size = new System.Drawing.Size(55, 13);
            this.lblContrast.TabIndex = 0;
            this.lblContrast.Text = "Contrasto:";
            // 
            // trackBarContrast
            // 
            this.trackBarContrast.AutoSize = false;
            this.trackBarContrast.Location = new System.Drawing.Point(70, 20);
            this.trackBarContrast.Name = "trackBarContrast";
            this.trackBarContrast.Size = new System.Drawing.Size(150, 30);
            this.trackBarContrast.TabIndex = 1;
            this.trackBarContrast.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // lblContrastValue
            // 
            this.lblContrastValue.AutoSize = true;
            this.lblContrastValue.Location = new System.Drawing.Point(225, 25);
            this.lblContrastValue.Name = "lblContrastValue";
            this.lblContrastValue.Size = new System.Drawing.Size(33, 13);
            this.lblContrastValue.TabIndex = 2;
            this.lblContrastValue.Text = "100%";
            // 
            // lblSaturation
            // 
            this.lblSaturation.AutoSize = true;
            this.lblSaturation.Location = new System.Drawing.Point(6, 55);
            this.lblSaturation.Name = "lblSaturation";
            this.lblSaturation.Size = new System.Drawing.Size(66, 13);
            this.lblSaturation.TabIndex = 3;
            this.lblSaturation.Text = "Saturazione:";
            // 
            // trackBarSaturation
            // 
            this.trackBarSaturation.AutoSize = false;
            this.trackBarSaturation.Location = new System.Drawing.Point(70, 50);
            this.trackBarSaturation.Name = "trackBarSaturation";
            this.trackBarSaturation.Size = new System.Drawing.Size(150, 30);
            this.trackBarSaturation.TabIndex = 4;
            this.trackBarSaturation.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // lblSaturationValue
            // 
            this.lblSaturationValue.AutoSize = true;
            this.lblSaturationValue.Location = new System.Drawing.Point(225, 55);
            this.lblSaturationValue.Name = "lblSaturationValue";
            this.lblSaturationValue.Size = new System.Drawing.Size(33, 13);
            this.lblSaturationValue.TabIndex = 5;
            this.lblSaturationValue.Text = "100%";
            // 
            // checkBoxDithering
            // 
            this.checkBoxDithering.AutoSize = true;
            this.checkBoxDithering.Checked = true;
            this.checkBoxDithering.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxDithering.Location = new System.Drawing.Point(9, 90);
            this.checkBoxDithering.Name = "checkBoxDithering";
            this.checkBoxDithering.Size = new System.Drawing.Size(90, 17);
            this.checkBoxDithering.TabIndex = 6;
            this.checkBoxDithering.Text = "Usa Dithering";
            this.checkBoxDithering.UseVisualStyleBackColor = true;
            // 
            // grpView
            // 
            this.grpView.Controls.Add(this.labelPieceStyle);
            this.grpView.Controls.Add(this.cmbPieceType);
            this.grpView.Controls.Add(this.labelBaseplateColor);
            this.grpView.Controls.Add(this.btnBaseplateColor);
            this.grpView.Controls.Add(this.chkTransparentPieces);
            this.grpView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpView.Location = new System.Drawing.Point(647, 3);
            this.grpView.Name = "grpView";
            this.grpView.Size = new System.Drawing.Size(272, 124);
            this.grpView.TabIndex = 2;
            this.grpView.TabStop = false;
            this.grpView.Text = "Opzioni Visualizzazione";
            // 
            // labelPieceStyle
            // 
            this.labelPieceStyle.AutoSize = true;
            this.labelPieceStyle.Location = new System.Drawing.Point(15, 25);
            this.labelPieceStyle.Name = "labelPieceStyle";
            this.labelPieceStyle.Size = new System.Drawing.Size(67, 13);
            this.labelPieceStyle.TabIndex = 0;
            this.labelPieceStyle.Text = "Forma Pezzi:";
            // 
            // cmbPieceType
            // 
            this.cmbPieceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPieceType.Location = new System.Drawing.Point(100, 22);
            this.cmbPieceType.Name = "cmbPieceType";
            this.cmbPieceType.Size = new System.Drawing.Size(121, 21);
            this.cmbPieceType.TabIndex = 1;
            // 
            // labelBaseplateColor
            // 
            this.labelBaseplateColor.AutoSize = true;
            this.labelBaseplateColor.Location = new System.Drawing.Point(15, 60);
            this.labelBaseplateColor.Name = "labelBaseplateColor";
            this.labelBaseplateColor.Size = new System.Drawing.Size(77, 13);
            this.labelBaseplateColor.TabIndex = 2;
            this.labelBaseplateColor.Text = "Colore Sfondo:";
            // 
            // btnBaseplateColor
            // 
            this.btnBaseplateColor.Location = new System.Drawing.Point(100, 55);
            this.btnBaseplateColor.Name = "btnBaseplateColor";
            this.btnBaseplateColor.Size = new System.Drawing.Size(75, 23);
            this.btnBaseplateColor.TabIndex = 3;
            // 
            // chkTransparentPieces
            // 
            this.chkTransparentPieces.AutoSize = true;
            this.chkTransparentPieces.Location = new System.Drawing.Point(18, 90);
            this.chkTransparentPieces.Name = "chkTransparentPieces";
            this.chkTransparentPieces.Size = new System.Drawing.Size(119, 17);
            this.chkTransparentPieces.TabIndex = 4;
            this.chkTransparentPieces.Text = "Effetto Trasparenza";
            this.chkTransparentPieces.UseVisualStyleBackColor = true;
            // 
            // panelColorsContainer
            // 
            this.tableLayoutPanel1.SetColumnSpan(this.panelColorsContainer, 3);
            this.panelColorsContainer.Controls.Add(this.flowLayoutPanelColors);
            this.panelColorsContainer.Controls.Add(this.btnResetColors);
            this.panelColorsContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelColorsContainer.Location = new System.Drawing.Point(3, 133);
            this.panelColorsContainer.Name = "panelColorsContainer";
            this.panelColorsContainer.Size = new System.Drawing.Size(916, 51);
            this.panelColorsContainer.TabIndex = 3;
            // 
            // flowLayoutPanelColors
            // 
            this.flowLayoutPanelColors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelColors.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanelColors.Name = "flowLayoutPanelColors";
            this.flowLayoutPanelColors.Size = new System.Drawing.Size(812, 51);
            this.flowLayoutPanelColors.TabIndex = 0;
            // 
            // btnResetColors
            // 
            this.btnResetColors.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnResetColors.Location = new System.Drawing.Point(812, 0);
            this.btnResetColors.Name = "btnResetColors";
            this.btnResetColors.Size = new System.Drawing.Size(104, 51);
            this.btnResetColors.TabIndex = 1;
            this.btnResetColors.Text = "Reset Colori";
            this.btnResetColors.UseVisualStyleBackColor = true;
            this.btnResetColors.Click += new System.EventHandler(this.btnResetColors_Click);
            // 
            // splitContainerMain
            // 
            this.splitContainerMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerMain.Location = new System.Drawing.Point(0, 58);
            this.splitContainerMain.Name = "splitContainerMain";
            // 
            // splitContainerMain.Panel1
            // 
            this.splitContainerMain.Panel1.Controls.Add(this.panelOriginal);
            // 
            // splitContainerMain.Panel2
            // 
            this.splitContainerMain.Panel2.Controls.Add(this.panelMosaic);
            this.splitContainerMain.Size = new System.Drawing.Size(942, 355);
            this.splitContainerMain.SplitterDistance = 468;
            this.splitContainerMain.TabIndex = 2;
            // 
            // panelOriginal
            // 
            this.panelOriginal.Controls.Add(this.lblOriginalSize);
            this.panelOriginal.Controls.Add(this.pictureBoxOriginal);
            this.panelOriginal.Controls.Add(this.labelOriginalTitle);
            this.panelOriginal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelOriginal.Location = new System.Drawing.Point(0, 0);
            this.panelOriginal.Name = "panelOriginal";
            this.panelOriginal.Size = new System.Drawing.Size(468, 355);
            this.panelOriginal.TabIndex = 0;
            // 
            // lblOriginalSize
            // 
            this.lblOriginalSize.AutoSize = true;
            this.lblOriginalSize.Location = new System.Drawing.Point(12, 35);
            this.lblOriginalSize.Name = "lblOriginalSize";
            this.lblOriginalSize.Size = new System.Drawing.Size(0, 13);
            this.lblOriginalSize.TabIndex = 2;
            // 
            // pictureBoxOriginal
            // 
            this.pictureBoxOriginal.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBoxOriginal.BackColor = System.Drawing.Color.Black;
            this.pictureBoxOriginal.Location = new System.Drawing.Point(12, 51);
            this.pictureBoxOriginal.Name = "pictureBoxOriginal";
            this.pictureBoxOriginal.Size = new System.Drawing.Size(444, 292);
            this.pictureBoxOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxOriginal.TabIndex = 1;
            this.pictureBoxOriginal.TabStop = false;
            // 
            // labelOriginalTitle
            // 
            this.labelOriginalTitle.AutoSize = true;
            this.labelOriginalTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelOriginalTitle.Location = new System.Drawing.Point(12, 9);
            this.labelOriginalTitle.Name = "labelOriginalTitle";
            this.labelOriginalTitle.Size = new System.Drawing.Size(163, 20);
            this.labelOriginalTitle.TabIndex = 0;
            this.labelOriginalTitle.Text = "Immagine Originale";
            // 
            // panelMosaic
            // 
            this.panelMosaic.Controls.Add(this.lblMosaicSize);
            this.panelMosaic.Controls.Add(this.listViewLegend);
            this.panelMosaic.Controls.Add(this.pictureBoxMosaic);
            this.panelMosaic.Controls.Add(this.labelMosaicTitle);
            this.panelMosaic.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMosaic.Location = new System.Drawing.Point(0, 0);
            this.panelMosaic.Name = "panelMosaic";
            this.panelMosaic.Size = new System.Drawing.Size(470, 355);
            this.panelMosaic.TabIndex = 0;
            // 
            // lblMosaicSize
            // 
            this.lblMosaicSize.AutoSize = true;
            this.lblMosaicSize.Location = new System.Drawing.Point(12, 35);
            this.lblMosaicSize.Name = "lblMosaicSize";
            this.lblMosaicSize.Size = new System.Drawing.Size(0, 13);
            this.lblMosaicSize.TabIndex = 2;
            // 
            // listViewLegend
            // 
            this.listViewLegend.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewLegend.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderName,
            this.columnHeaderCount});
            this.listViewLegend.HideSelection = false;
            this.listViewLegend.Location = new System.Drawing.Point(307, 51);
            this.listViewLegend.Name = "listViewLegend";
            this.listViewLegend.Size = new System.Drawing.Size(151, 292);
            this.listViewLegend.TabIndex = 3;
            this.listViewLegend.UseCompatibleStateImageBehavior = false;
            this.listViewLegend.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderName
            // 
            this.columnHeaderName.Text = "Colore";
            this.columnHeaderName.Width = 91;
            // 
            // columnHeaderCount
            // 
            this.columnHeaderCount.Text = "Qtà";
            this.columnHeaderCount.Width = 50;
            // 
            // pictureBoxMosaic
            // 
            this.pictureBoxMosaic.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBoxMosaic.BackColor = System.Drawing.Color.Black;
            this.pictureBoxMosaic.Location = new System.Drawing.Point(12, 51);
            this.pictureBoxMosaic.Name = "pictureBoxMosaic";
            this.pictureBoxMosaic.Size = new System.Drawing.Size(289, 292);
            this.pictureBoxMosaic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMosaic.TabIndex = 1;
            this.pictureBoxMosaic.TabStop = false;
            // 
            // labelMosaicTitle
            // 
            this.labelMosaicTitle.AutoSize = true;
            this.labelMosaicTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelMosaicTitle.Location = new System.Drawing.Point(12, 9);
            this.labelMosaicTitle.Name = "labelMosaicTitle";
            this.labelMosaicTitle.Size = new System.Drawing.Size(162, 20);
            this.labelMosaicTitle.TabIndex = 0;
            this.labelMosaicTitle.Text = "Anteprima Mosaico";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(942, 633);
            this.Controls.Add(this.splitContainerMain);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.panelTop);
            this.Name = "Form1";
            this.Text = "Lego Mosaic Creator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelTop.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.grpDimensions.ResumeLayout(false);
            this.grpDimensions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownColumns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRows)).EndInit();
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarContrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarSaturation)).EndInit();
            this.grpView.ResumeLayout(false);
            this.grpView.PerformLayout();
            this.panelColorsContainer.ResumeLayout(false);
            this.splitContainerMain.Panel1.ResumeLayout(false);
            this.splitContainerMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerMain)).EndInit();
            this.splitContainerMain.ResumeLayout(false);
            this.panelOriginal.ResumeLayout(false);
            this.panelOriginal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxOriginal)).EndInit();
            this.panelMosaic.ResumeLayout(false);
            this.panelMosaic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMosaic)).EndInit();
            this.ResumeLayout(false);

        }
        
        #endregion
        
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnGenerateMosaic;
        private System.Windows.Forms.Button btnSaveMosaic;
        private System.Windows.Forms.Button btnSaveInstructions;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox checkBoxDithering;
        private System.Windows.Forms.Button btnResetColors;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelColors;
        private System.Windows.Forms.Label lblBoardSize;
        private System.Windows.Forms.Label labelColumns;
        private System.Windows.Forms.NumericUpDown numericUpDownColumns;
        private System.Windows.Forms.Label labelRows;
        private System.Windows.Forms.NumericUpDown numericUpDownRows;
        private System.Windows.Forms.SplitContainer splitContainerMain;
        private System.Windows.Forms.Panel panelOriginal;
        private System.Windows.Forms.PictureBox pictureBoxOriginal;
        private System.Windows.Forms.Label labelOriginalTitle;
        private System.Windows.Forms.Panel panelMosaic;
        private System.Windows.Forms.PictureBox pictureBoxMosaic;
        private System.Windows.Forms.Label labelMosaicTitle;
        private System.Windows.Forms.Label lblOriginalSize;
        private System.Windows.Forms.Label lblMosaicSize;
        private System.Windows.Forms.Button btnSaveHtmlInstructions;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox grpDimensions;
        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.GroupBox grpView;
        private System.Windows.Forms.Panel panelColorsContainer;
        private System.Windows.Forms.Label lblContrast;
        private System.Windows.Forms.TrackBar trackBarContrast;
        private System.Windows.Forms.Label lblContrastValue;
        private System.Windows.Forms.Label lblSaturation;
        private System.Windows.Forms.TrackBar trackBarSaturation;
        private System.Windows.Forms.Label lblSaturationValue;
        private System.Windows.Forms.Label labelPieceStyle;
        private System.Windows.Forms.ComboBox cmbPieceType;
        private System.Windows.Forms.Label labelBaseplateColor;
        private System.Windows.Forms.Button btnBaseplateColor;
        private System.Windows.Forms.CheckBox chkTransparentPieces;
        private System.Windows.Forms.ListView listViewLegend;
        private System.Windows.Forms.ColumnHeader columnHeaderName;
        private System.Windows.Forms.ColumnHeader columnHeaderCount;
        private System.Windows.Forms.Button btnLoadProject;
        private System.Windows.Forms.Button btnSaveProject;
        private System.Windows.Forms.ComboBox cmbLanguage;
    }
}