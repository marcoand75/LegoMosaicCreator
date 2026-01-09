using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace LegoMosaicCreator
{
    public partial class Form1 : Form
    {
        private Bitmap originalImage;
        private Bitmap mosaicImage;
        private Bitmap rawMosaicImage;
        private List<LegoColor> legoColors;
        private Size currentBoardSize;
        private ImageList legendImageList;

        // --- State for new options ---
        private Color currentBaseplateColor = Color.Black;

        // --- Cropping Fields ---
        private enum SelectionMode { None, Selecting, Moving, Resizing }
        private SelectionMode currentMode = SelectionMode.None;
        private Rectangle selectionRectInImageCoords;
        private Point startPointInImageCoords;
        private Point lastMousePositionInControlCoords;
        private const int HandleSize = 8;
        private int? resizingHandle;

        public Form1()
        {
            InitializeComponent();
            InitializeOptionsUI(); 
            ApplyModernTheme();
            InitializeLegoColors();
            
            pictureBoxOriginal.MouseDown += PictureBoxOriginal_MouseDown;
            pictureBoxOriginal.MouseMove += PictureBoxOriginal_MouseMove;
            pictureBoxOriginal.MouseUp += PictureBoxOriginal_MouseUp;
            pictureBoxOriginal.Paint += PictureBoxOriginal_Paint;
            pictureBoxOriginal.MouseLeave += (s, e) => { pictureBoxOriginal.Cursor = Cursors.Default; };

            numericUpDownColumns.ValueChanged += BoardSize_ValueChanged;
            numericUpDownRows.ValueChanged += BoardSize_ValueChanged;
            
            btnSaveHtmlInstructions.Click += btnSaveHtmlInstructions_Click;
            btnSaveProject.Click += btnSaveProject_Click;
            btnLoadProject.Click += btnLoadProject_Click;
            cmbLanguage.SelectedIndexChanged += CmbLanguage_SelectedIndexChanged;
            cmbLanguage.SelectedIndex = 0; // Default Italiano

            // Drag & Drop
            this.AllowDrop = true;
            this.DragEnter += Form1_DragEnter;
            this.DragDrop += Form1_DragDrop;
        }

        private void InitializeOptionsUI()
        {
            // Configure filter trackbars
            this.trackBarContrast.Minimum = 50;
            this.trackBarContrast.Maximum = 200;
            this.trackBarContrast.Value = 120;
            this.trackBarContrast.TickFrequency = 10;
            this.lblContrastValue.Text = $"{this.trackBarContrast.Value}%";

            this.trackBarSaturation.Minimum = 50;
            this.trackBarSaturation.Maximum = 200;
            this.trackBarSaturation.Value = 130;
            this.trackBarSaturation.TickFrequency = 10;
            this.lblSaturationValue.Text = $"{this.trackBarSaturation.Value}%";

            // Configure preview options
            this.cmbPieceType.Items.AddRange(new object[] { "Rotondi", "Quadrati" });
            this.cmbPieceType.SelectedIndex = 0;
            this.btnBaseplateColor.BackColor = this.currentBaseplateColor;

            // Wire up new event handlers
            this.trackBarContrast.Scroll += FilterTrackBar_Scroll;
            this.trackBarSaturation.Scroll += FilterTrackBar_Scroll;
            this.btnBaseplateColor.Click += PreviewOption_Changed;
            this.cmbPieceType.SelectedIndexChanged += PreviewOption_Changed;
            this.chkTransparentPieces.CheckedChanged += PreviewOption_Changed;
        }


        private void ApplyModernTheme()
        {
            var backColor = Color.FromArgb(45, 45, 48);
            var foreColor = Color.FromArgb(220, 220, 220);
            var panelColor = Color.FromArgb(62, 62, 66);
            var borderColor = Color.FromArgb(80, 80, 80);
            var buttonColor = Color.FromArgb(85, 85, 85);
            this.BackColor = backColor;
            this.ForeColor = foreColor;

            // Helper ricorsivo per applicare il tema
            void ApplyThemeRecursive(Control parent)
            {
                foreach (Control c in parent.Controls)
                {
                    if (c is Button b) { b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 1; b.FlatAppearance.BorderColor = borderColor; b.BackColor = buttonColor; b.ForeColor = foreColor; }
                    else if (c is GroupBox gb) { gb.ForeColor = foreColor; ApplyThemeRecursive(gb); }
                    else if (c is Panel p) { p.ForeColor = foreColor; ApplyThemeRecursive(p); }
                    else if (c is Label l) { l.ForeColor = foreColor; }
                    else if (c is CheckBox cb) { cb.ForeColor = foreColor; }
                    else if (c is NumericUpDown nud) { nud.BackColor = backColor; nud.ForeColor = foreColor; }
                    else if (c is ComboBox cmb) { cmb.BackColor = backColor; cmb.ForeColor = foreColor; }
                    else if (c is ListView lv) { lv.BackColor = backColor; lv.ForeColor = foreColor; }
                    else if (c is ComboBox cbx) { cbx.BackColor = backColor; cbx.ForeColor = foreColor; }
                    
                    if (c.HasChildren) ApplyThemeRecursive(c);
                }
            }

            ApplyThemeRecursive(this);

            groupBox3.BackColor = panelColor;
            panelOriginal.BackColor = panelColor;
            panelMosaic.BackColor = panelColor;
            labelOriginalTitle.ForeColor = foreColor;
            labelMosaicTitle.ForeColor = foreColor;
            lblOriginalSize.ForeColor = Color.LightGray;
            lblMosaicSize.ForeColor = Color.LightGray;
            pictureBoxOriginal.BackColor = backColor;
            pictureBoxMosaic.BackColor = backColor;
            numericUpDownColumns.BackColor = backColor; numericUpDownColumns.ForeColor = foreColor;
            numericUpDownRows.BackColor = backColor; numericUpDownRows.ForeColor = foreColor;
        }

        private void CmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            string langFile = cmbLanguage.SelectedIndex == 0 ? "lang_it.json" : "lang_en.json";
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, langFile);
            LegoMosaicCreator.LocalizationManager.LoadLanguage(path);
            UpdateUIText();
        }

        private void UpdateUIText()
        {
            this.Text = LegoMosaicCreator.LocalizationManager.GetString("AppTitle");
            btnLoadImage.Text = LegoMosaicCreator.LocalizationManager.GetString("LoadImage");
            toolTip1.SetToolTip(btnLoadImage, LegoMosaicCreator.LocalizationManager.GetString("DragDropTooltip"));
            btnGenerateMosaic.Text = LegoMosaicCreator.LocalizationManager.GetString("GenerateMosaic");
            btnSaveMosaic.Text = LegoMosaicCreator.LocalizationManager.GetString("SaveMosaic");
            btnSaveInstructions.Text = LegoMosaicCreator.LocalizationManager.GetString("SaveInstructions");
            btnSaveHtmlInstructions.Text = LegoMosaicCreator.LocalizationManager.GetString("SaveHtml");
            
            toolTip1.SetToolTip(btnSaveProject, LegoMosaicCreator.LocalizationManager.GetString("SaveProject"));
            toolTip1.SetToolTip(btnLoadProject, LegoMosaicCreator.LocalizationManager.GetString("LoadProject"));

            groupBox3.Text = LegoMosaicCreator.LocalizationManager.GetString("ConfigTitle");
            grpDimensions.Text = LegoMosaicCreator.LocalizationManager.GetString("DimensionsTitle");
            labelColumns.Text = LegoMosaicCreator.LocalizationManager.GetString("Columns");
            labelRows.Text = LegoMosaicCreator.LocalizationManager.GetString("Rows");
            
            grpFilters.Text = LegoMosaicCreator.LocalizationManager.GetString("FiltersTitle");
            lblContrast.Text = LegoMosaicCreator.LocalizationManager.GetString("Contrast");
            lblSaturation.Text = LegoMosaicCreator.LocalizationManager.GetString("Saturation");
            checkBoxDithering.Text = LegoMosaicCreator.LocalizationManager.GetString("UseDithering");
            
            grpView.Text = LegoMosaicCreator.LocalizationManager.GetString("ViewOptionsTitle");
            labelPieceStyle.Text = LegoMosaicCreator.LocalizationManager.GetString("PieceShape");
            labelBaseplateColor.Text = LegoMosaicCreator.LocalizationManager.GetString("BackgroundColor");
            chkTransparentPieces.Text = LegoMosaicCreator.LocalizationManager.GetString("Transparency");
            btnResetColors.Text = LegoMosaicCreator.LocalizationManager.GetString("ResetColors");
            
            labelOriginalTitle.Text = LegoMosaicCreator.LocalizationManager.GetString("OriginalImageTitle");
            labelMosaicTitle.Text = LegoMosaicCreator.LocalizationManager.GetString("MosaicPreviewTitle");
            
            if(listViewLegend.Columns.Count > 1)
            {
                listViewLegend.Columns[0].Text = LegoMosaicCreator.LocalizationManager.GetString("LegendColor");
                listViewLegend.Columns[1].Text = LegoMosaicCreator.LocalizationManager.GetString("LegendQty");
            }
            pictureBoxOriginal.Invalidate(); // Ridisegna per aggiornare il testo del suggerimento
        }

        private void InitializeLegoColors()
        {
            legoColors = ColorHelper.GetStandardLegoColors();
            UpdateColorPaletteDisplay();
        }

        private void UpdateColorPaletteDisplay()
        {
            flowLayoutPanelColors.Controls.Clear();
            foreach (var color in legoColors)
            {
                var colorPanel = new Panel { Width = 30, Height = 30, BackColor = color.Color, BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(2), Cursor = Cursors.Hand };
                colorPanel.Click += (sender, e) => {
                    var dialog = new ColorDialog { Color = color.Color, FullOpen = true };
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        int index = legoColors.FindIndex(lc => lc.Color == color.Color);
                        if (index != -1)
                        {
                            legoColors[index] = new LegoColor(legoColors[index].Name, dialog.Color);
                            colorPanel.BackColor = dialog.Color;
                            UpdatePreview();
                        }
                    }
                };
                toolTip1.SetToolTip(colorPanel, $"{color.Name}\nRGB: {color.Color.R}, {color.Color.G}, {color.Color.B}");
                flowLayoutPanelColors.Controls.Add(colorPanel);
            }
        }
        
        private void BoardSize_ValueChanged(object sender, EventArgs e)
        {
            const int basePlateSize = 16;
            currentBoardSize = new Size((int)numericUpDownColumns.Value * basePlateSize, (int)numericUpDownRows.Value * basePlateSize);
            lblBoardSize.Text = $"({currentBoardSize.Width}x{currentBoardSize.Height} studs)";
            selectionRectInImageCoords = new Rectangle();
            if (pictureBoxOriginal.Image != null) pictureBoxOriginal.Invalidate();
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog { Filter = "Image files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg; *.jpeg; *.png; *.bmp" })
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    LoadImageFromFile(openFileDialog.FileName);
                }
            }
        }

        private void LoadImageFromFile(string filePath)
        {
            try
            {
                originalImage = new Bitmap(filePath);
                pictureBoxOriginal.Image = originalImage;
                lblOriginalSize.Text = $"Dimensioni: {originalImage.Width}x{originalImage.Height}";
                selectionRectInImageCoords = new Rectangle();
                pictureBoxOriginal.Invalidate();
                btnGenerateMosaic.Enabled = true;
            }
            catch (Exception ex) { MessageBox.Show(string.Format(LegoMosaicCreator.LocalizationManager.GetString("MsgErrorLoadImage"), ex.Message), "Errore"); }
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0)
                {
                    string ext = Path.GetExtension(files[0]).ToLower();
                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp") e.Effect = DragDropEffects.Copy;
                    else e.Effect = DragDropEffects.None;
                }
            }
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                if (files != null && files.Length > 0)
                {
                    LoadImageFromFile(files[0]);
                }
            }
        }

        private void btnGenerateMosaic_Click(object sender, EventArgs e)
        {
            if (originalImage == null) { MessageBox.Show(LegoMosaicCreator.LocalizationManager.GetString("MsgLoadImageFirst"), "Attenzione"); return; }
            Cursor = Cursors.WaitCursor;
            btnGenerateMosaic.Enabled = false;
            try
            {
                Bitmap imageToProcess = originalImage;
                if (!selectionRectInImageCoords.IsEmpty && selectionRectInImageCoords.Width > 1 && selectionRectInImageCoords.Height > 1)
                {
                    var validRect = new Rectangle(Math.Max(0, selectionRectInImageCoords.X), Math.Max(0, selectionRectInImageCoords.Y), Math.Min(selectionRectInImageCoords.Width, originalImage.Width - selectionRectInImageCoords.X), Math.Min(selectionRectInImageCoords.Height, originalImage.Height - selectionRectInImageCoords.Y));
                    if (validRect.Width > 0 && validRect.Height > 0) imageToProcess = originalImage.Clone(validRect, originalImage.PixelFormat);
                }
                
                float contrast = (float)trackBarContrast.Value / 100.0f;
                float saturation = (float)trackBarSaturation.Value / 100.0f;
                
                rawMosaicImage = MosaicGenerator.GenerateLegoMosaic(imageToProcess, currentBoardSize, legoColors, checkBoxDithering.Checked, contrast, saturation);
                
                UpdatePreview();
                UpdateMosaicStats();
                
                btnSaveMosaic.Enabled = true;
                btnSaveInstructions.Enabled = true;
                btnSaveHtmlInstructions.Enabled = true;
            }
            catch (Exception ex) { MessageBox.Show($"Errore nella generazione del mosaico: {ex.Message}", "Errore"); }
            finally { Cursor = Cursors.Default; btnGenerateMosaic.Enabled = true; }
        }

        private void UpdateMosaicStats()
        {
            if (rawMosaicImage == null) return;

            var colorCounts = new Dictionary<Color, int>();
            int totalPieces = 0;

            for (int y = 0; y < rawMosaicImage.Height; y++)
            {
                for (int x = 0; x < rawMosaicImage.Width; x++)
                {
                    Color c = rawMosaicImage.GetPixel(x, y);
                    if (!colorCounts.ContainsKey(c)) colorCounts[c] = 0;
                    colorCounts[c]++;
                    totalPieces++;
                }
            }

            lblMosaicSize.Text = $"Mosaico: {currentBoardSize.Width}x{currentBoardSize.Height} - Totale: {totalPieces} pezzi";

            listViewLegend.Items.Clear();
            if (legendImageList == null)
            {
                legendImageList = new ImageList();
                legendImageList.ImageSize = new Size(16, 16);
                legendImageList.ColorDepth = ColorDepth.Depth32Bit;
                listViewLegend.SmallImageList = legendImageList;
            }
            legendImageList.Images.Clear();

            listViewLegend.BeginUpdate();
            int imgIndex = 0;
            foreach (var legoColor in legoColors)
            {
                if (colorCounts.ContainsKey(legoColor.Color))
                {
                    int count = colorCounts[legoColor.Color];
                    
                    Bitmap bmp = new Bitmap(16, 16);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(legoColor.Color);
                        g.DrawRectangle(Pens.Gray, 0, 0, 15, 15);
                    }
                    legendImageList.Images.Add(bmp);

                    var item = new ListViewItem(legoColor.Name, imgIndex++);
                    item.SubItems.Add(count.ToString());
                    listViewLegend.Items.Add(item);
                }
            }
            listViewLegend.EndUpdate();
        }

        private void UpdatePreview()
        {
            if (rawMosaicImage == null) return;
            var pieceType = (PieceType)cmbPieceType.SelectedIndex;
            mosaicImage = MosaicGenerator.CreatePreview(rawMosaicImage, 20, currentBaseplateColor, pieceType, chkTransparentPieces.Checked);
            pictureBoxMosaic.Image = mosaicImage;
        }

        private void PreviewOption_Changed(object sender, EventArgs e)
        {
            if(sender is Button) 
            {
                var dialog = new ColorDialog { Color = currentBaseplateColor };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    currentBaseplateColor = dialog.Color;
                    btnBaseplateColor.BackColor = currentBaseplateColor;
                }
            }
            UpdatePreview();
        }

        private void FilterTrackBar_Scroll(object sender, EventArgs e)
        {
            if (sender == trackBarContrast) lblContrastValue.Text = $"{trackBarContrast.Value}%";
            else if (sender == trackBarSaturation) lblSaturationValue.Text = $"{trackBarSaturation.Value}%";
        }
        
        #region Coordinate Transformation
        private RectangleF GetImageBoundsInControl()
        {
            var picBox = pictureBoxOriginal;
            if (picBox.Image == null) return new RectangleF();
            var controlSize = picBox.ClientSize;
            var imageSize = picBox.Image.Size;
            float imageAspect = (float)imageSize.Width / imageSize.Height;
            float controlAspect = (float)controlSize.Width / controlSize.Height;
            float scale = (imageAspect > controlAspect) ? (float)controlSize.Width / imageSize.Width : (float)controlSize.Height / imageSize.Height;
            float offsetX = (controlSize.Width - (imageSize.Width * scale)) / 2;
            float offsetY = (controlSize.Height - (imageSize.Height * scale)) / 2;
            return new RectangleF(offsetX, offsetY, imageSize.Width * scale, imageSize.Height * scale);
        }

        private Point PointToImage(Point controlPoint)
        {
            var imageBounds = GetImageBoundsInControl();
            if (imageBounds.IsEmpty || !imageBounds.Contains(controlPoint) || originalImage == null) return Point.Empty;
            float scale = imageBounds.Width / originalImage.Width;
            int imgX = (int)((controlPoint.X - imageBounds.X) / scale);
            int imgY = (int)((controlPoint.Y - imageBounds.Y) / scale);
            return new Point(imgX, imgY);
        }

        private Rectangle RectangleToControl(Rectangle imageRect)
        {
            var imageBounds = GetImageBoundsInControl();
            if (imageBounds.IsEmpty || originalImage == null) return Rectangle.Empty;
            float scale = imageBounds.Width / originalImage.Width;
            int ctrlX = (int)(imageBounds.X + (imageRect.X * scale));
            int ctrlY = (int)(imageBounds.Y + (imageRect.Y * scale));
            int ctrlWidth = (int)(imageRect.Width * scale);
            int ctrlHeight = (int)(imageRect.Height * scale);
            return new Rectangle(ctrlX, ctrlY, ctrlWidth, ctrlHeight);
        }
        #endregion

        #region Cropping Logic
        private void PictureBoxOriginal_MouseDown(object sender, MouseEventArgs e)
        {
            if (originalImage == null) return;
            lastMousePositionInControlCoords = e.Location;
            Point currentPointInImageCoords = PointToImage(e.Location);
            if (currentPointInImageCoords.IsEmpty) return;
            resizingHandle = GetResizeHandleAt(e.Location);
            if (resizingHandle.HasValue) currentMode = SelectionMode.Resizing;
            else if (selectionRectInImageCoords.Contains(currentPointInImageCoords)) currentMode = SelectionMode.Moving;
            else
            {
                currentMode = SelectionMode.Selecting;
                startPointInImageCoords = currentPointInImageCoords;
                selectionRectInImageCoords = new Rectangle(currentPointInImageCoords, Size.Empty);
            }
            pictureBoxOriginal.Invalidate();
        }

        private void PictureBoxOriginal_MouseMove(object sender, MouseEventArgs e)
        {
            if (originalImage == null) return;
            if (e.Button == MouseButtons.None)
            {
                var handle = GetResizeHandleAt(e.Location);
                if (handle.HasValue) pictureBoxOriginal.Cursor = GetResizeCursor(handle.Value);
                else if (RectangleToControl(selectionRectInImageCoords).Contains(e.Location)) pictureBoxOriginal.Cursor = Cursors.SizeAll;
                else if (GetImageBoundsInControl().Contains(e.Location)) pictureBoxOriginal.Cursor = Cursors.Cross;
                else pictureBoxOriginal.Cursor = Cursors.Default;
            }
            if (e.Button != MouseButtons.Left) return;
            Point currentPointInImageCoords = PointToImage(e.Location);
            if (currentPointInImageCoords.IsEmpty && currentMode != SelectionMode.Moving) return;
            switch (currentMode)
            {
                case SelectionMode.Selecting: UpdateSelectionRectangle(currentPointInImageCoords); break;
                case SelectionMode.Moving:
                    Point lastPosInImage = PointToImage(lastMousePositionInControlCoords);
                    if (lastPosInImage.IsEmpty) break;
                    int dx = currentPointInImageCoords.X - lastPosInImage.X;
                    int dy = currentPointInImageCoords.Y - lastPosInImage.Y;
                    selectionRectInImageCoords.Offset(dx, dy);
                    break;
                case SelectionMode.Resizing: ResizeSelectionRectangle(currentPointInImageCoords); break;
            }
            lastMousePositionInControlCoords = e.Location;
            pictureBoxOriginal.Invalidate();
        }

        private void PictureBoxOriginal_MouseUp(object sender, MouseEventArgs e)
        {
            if (originalImage != null && !selectionRectInImageCoords.IsEmpty)
            {
                selectionRectInImageCoords.Intersect(new Rectangle(Point.Empty, originalImage.Size));
            }
            currentMode = SelectionMode.None;
            resizingHandle = null;
        }

        private void PictureBoxOriginal_Paint(object sender, PaintEventArgs e)
        {
            if (originalImage == null)
            {
                // Disegna il suggerimento per il Drag & Drop
                string hintText = LegoMosaicCreator.LocalizationManager.GetString("DragDropHint");
                using (var font = new Font("Segoe UI", 14, FontStyle.Regular))
                using (var brush = new SolidBrush(Color.Gray))
                using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    e.Graphics.DrawString(hintText, font, brush, pictureBoxOriginal.ClientRectangle, format);
                }
                return;
            }

            if (selectionRectInImageCoords.IsEmpty) return;
            Rectangle selectionInControlCoords = RectangleToControl(selectionRectInImageCoords);
            if (selectionInControlCoords.Width < 2 || selectionInControlCoords.Height < 2) return;
            using (var pen = new Pen(Color.Cyan, 2) { DashStyle = DashStyle.Dash })
            {
                e.Graphics.DrawRectangle(pen, selectionInControlCoords);
            }
            foreach (var handle in GetResizeHandles(selectionInControlCoords))
            {
                e.Graphics.FillRectangle(Brushes.White, handle);
                e.Graphics.DrawRectangle(Pens.Black, handle);
            }
        }
        
        private void UpdateSelectionRectangle(Point currentPointInImageCoords)
        {
            int x = Math.Min(startPointInImageCoords.X, currentPointInImageCoords.X);
            int y = Math.Min(startPointInImageCoords.Y, currentPointInImageCoords.Y);
            int width = Math.Abs(startPointInImageCoords.X - currentPointInImageCoords.X);
            int height = Math.Abs(startPointInImageCoords.Y - currentPointInImageCoords.Y);
            if (currentBoardSize.Height == 0 || height == 0) return;
            float aspectRatio = (float)currentBoardSize.Width / currentBoardSize.Height;
            if ((float)width / height > aspectRatio) height = (int)(width / aspectRatio);
            else width = (int)(height * aspectRatio);
            selectionRectInImageCoords = new Rectangle(x, y, width, height);
        }

        private void ResizeSelectionRectangle(Point currentPointInImageCoords)
        {
            Point anchor = Point.Empty, moving = currentPointInImageCoords;
            switch (resizingHandle)
            {
                case 0: anchor = new Point(selectionRectInImageCoords.Right, selectionRectInImageCoords.Bottom); break;
                case 1: anchor = new Point(selectionRectInImageCoords.Left, selectionRectInImageCoords.Bottom); break;
                case 2: anchor = new Point(selectionRectInImageCoords.Right, selectionRectInImageCoords.Top); break;
                case 3: anchor = new Point(selectionRectInImageCoords.Left, selectionRectInImageCoords.Top); break;
            }
            int newWidth = Math.Abs(anchor.X - moving.X), newHeight = Math.Abs(anchor.Y - moving.Y);
            if (newHeight == 0) return;
            float aspectRatio = (float)currentBoardSize.Width / (float)currentBoardSize.Height;
            if (newWidth / (float)newHeight > aspectRatio) newHeight = (int)(newWidth / aspectRatio);
            else newWidth = (int)(newHeight * aspectRatio);
            int newX = (moving.X < anchor.X) ? anchor.X - newWidth : anchor.X;
            int newY = (moving.Y < anchor.Y) ? anchor.Y - newHeight : anchor.Y;
            selectionRectInImageCoords = new Rectangle(newX, newY, newWidth, newHeight);
        }
        
        private Rectangle[] GetResizeHandles(Rectangle rectInControlCoords)
        {
            var handles = new Rectangle[4];
            int half = HandleSize / 2;
            handles[0] = new Rectangle(rectInControlCoords.Left - half, rectInControlCoords.Top - half, HandleSize, HandleSize);
            handles[1] = new Rectangle(rectInControlCoords.Right - half, rectInControlCoords.Top - half, HandleSize, HandleSize);
            handles[2] = new Rectangle(rectInControlCoords.Left - half, rectInControlCoords.Bottom - half, HandleSize, HandleSize);
            handles[3] = new Rectangle(rectInControlCoords.Right - half, rectInControlCoords.Bottom - half, HandleSize, HandleSize);
            return handles;
        }

        private int? GetResizeHandleAt(Point p)
        {
            if (selectionRectInImageCoords.IsEmpty) return null;
            var handles = GetResizeHandles(RectangleToControl(selectionRectInImageCoords));
            for (int i = 0; i < handles.Length; i++)
            {
                if (handles[i].Contains(p)) return i;
            }
            return null;
        }
        
        private Cursor GetResizeCursor(int handleIndex) => (handleIndex == 0 || handleIndex == 3) ? Cursors.SizeNWSE : Cursors.SizeNESW;
        #endregion
        
        private void btnSaveMosaic_Click(object sender, EventArgs e)
        {
            if (mosaicImage == null) return;
            using (var sfd = new SaveFileDialog { Filter = "PNG Image|*.png|JPEG Image|*.jpg", Title = "Salva mosaico", FileName = "mosaico_lego.png" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try { mosaicImage.Save(sfd.FileName); MessageBox.Show(LegoMosaicCreator.LocalizationManager.GetString("MsgMosaicSaved"), "Successo"); }
                    catch (Exception ex) { MessageBox.Show(string.Format(LegoMosaicCreator.LocalizationManager.GetString("MsgErrorSave"), ex.Message), "Errore"); }
                }
            }
        }
        
        private void btnSaveInstructions_Click(object sender, EventArgs e)
        {
            if (rawMosaicImage == null) return;
            using (var sfd = new SaveFileDialog { Filter = "Text file|*.txt", Title = "Salva istruzioni", FileName = "istruzioni_lego.txt" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try { MosaicGenerator.SaveInstructions(rawMosaicImage, legoColors, sfd.FileName, LegoMosaicCreator.LocalizationManager.GetString); MessageBox.Show(LegoMosaicCreator.LocalizationManager.GetString("MsgInstructionsSaved"), "Successo"); }
                    catch (Exception ex) { MessageBox.Show(string.Format(LegoMosaicCreator.LocalizationManager.GetString("MsgErrorSave"), ex.Message), "Errore"); }
                }
            }
        }

        private void btnSaveHtmlInstructions_Click(object sender, EventArgs e)
        {
            if (rawMosaicImage == null) return;
            using (var sfd = new SaveFileDialog { Filter = "HTML File|*.html", Title = "Salva istruzioni HTML", FileName = "istruzioni_mosaico.html" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var pieceType = (PieceType)cmbPieceType.SelectedIndex;
                        MosaicGenerator.SaveInstructionsAsHtml(rawMosaicImage, legoColors, sfd.FileName, pieceType, LegoMosaicCreator.LocalizationManager.GetString);
                        MessageBox.Show(LegoMosaicCreator.LocalizationManager.GetString("MsgHtmlSaved"), "Successo");
                    }
                    catch (Exception ex) { MessageBox.Show(string.Format(LegoMosaicCreator.LocalizationManager.GetString("MsgErrorSave"), ex.Message), "Errore"); }
                }
            }
        }

        private void btnSaveProject_Click(object sender, EventArgs e)
        {
            if (originalImage == null) return;
            using (var sfd = new SaveFileDialog { Filter = "JSON Project|*.json", Title = "Salva Progetto", FileName = "progetto_lego.json" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var state = new ProjectState
                        {
                            Columns = (int)numericUpDownColumns.Value,
                            Rows = (int)numericUpDownRows.Value,
                            Contrast = trackBarContrast.Value,
                            Saturation = trackBarSaturation.Value,
                            Dithering = checkBoxDithering.Checked,
                            PieceTypeIndex = cmbPieceType.SelectedIndex,
                            BaseplateColorArgb = currentBaseplateColor.ToArgb(),
                            Transparent = chkTransparentPieces.Checked
                        };

                        using (MemoryStream ms = new MemoryStream())
                        {
                            originalImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            state.ImageBase64 = Convert.ToBase64String(ms.ToArray());
                        }

                        File.WriteAllText(sfd.FileName, SimpleJson.Serialize(state));
                        MessageBox.Show(LegoMosaicCreator.LocalizationManager.GetString("MsgProjectSaved"), "Successo");
                    }
                    catch (Exception ex) { MessageBox.Show(string.Format(LegoMosaicCreator.LocalizationManager.GetString("MsgErrorSave"), ex.Message), "Errore"); }
                }
            }
        }

        private void btnLoadProject_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "JSON Project|*.json", Title = "Carica Progetto" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string json = File.ReadAllText(ofd.FileName);
                        var state = SimpleJson.Deserialize<ProjectState>(json);

                        if (!string.IsNullOrEmpty(state.ImageBase64))
                        {
                            byte[] imageBytes = Convert.FromBase64String(state.ImageBase64);
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                originalImage = new Bitmap(ms);
                                pictureBoxOriginal.Image = originalImage;
                                lblOriginalSize.Text = $"Dimensioni: {originalImage.Width}x{originalImage.Height}";
                            }
                        }

                        numericUpDownColumns.Value = state.Columns;
                        numericUpDownRows.Value = state.Rows;
                        trackBarContrast.Value = state.Contrast;
                        trackBarSaturation.Value = state.Saturation;
                        checkBoxDithering.Checked = state.Dithering;
                        cmbPieceType.SelectedIndex = state.PieceTypeIndex;
                        currentBaseplateColor = Color.FromArgb(state.BaseplateColorArgb);
                        btnBaseplateColor.BackColor = currentBaseplateColor;
                        chkTransparentPieces.Checked = state.Transparent;

                        // Aggiorna UI
                        lblContrastValue.Text = $"{trackBarContrast.Value}%";
                        lblSaturationValue.Text = $"{trackBarSaturation.Value}%";
                        selectionRectInImageCoords = new Rectangle();
                        pictureBoxOriginal.Invalidate();
                        btnGenerateMosaic.Enabled = true;
                        
                        // Rigenera anteprima se possibile
                        btnGenerateMosaic_Click(null, null);
                        
                        MessageBox.Show(LegoMosaicCreator.LocalizationManager.GetString("MsgProjectLoaded"), "Successo");
                    }
                    catch (Exception ex) { MessageBox.Show(string.Format(LegoMosaicCreator.LocalizationManager.GetString("MsgErrorLoad"), ex.Message), "Errore"); }
                }
            }
        }
        
        private void btnResetColors_Click(object sender, EventArgs e)
        {
            InitializeLegoColors();
            UpdatePreview();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            BoardSize_ValueChanged(null, null);
        }
    }
}