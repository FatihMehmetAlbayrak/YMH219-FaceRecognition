#nullable enable
namespace YMH219.FaceRecognition;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel pnlTop = null!;
    private Label lblAppTitle = null!;
    private Label lblCameraBadge = null!;
    private Label lblModelBadge = null!;

    private SplitContainer splitMain = null!;
    private Panel pnlLeft = null!;
    private GroupBox grpSource = null!;
    private Button btnToggleCamera = null!;
    private Label lblCamIndex = null!;
    private NumericUpDown numCameraIndex = null!;
    private Button btnSelectImage = null!;
    private Button btnSaveFaces = null!;
    private Button btnOpenSavedFolder = null!;

    private GroupBox grpTraining = null!;
    private Label lblPersonName = null!;
    private TextBox txtPersonLabel = null!;
    private Button btnCaptureSample = null!;
    private Button btnAddSampleFromFile = null!;
    private Button btnTrainModel = null!;
    private ListBox lstClasses = null!;
    private Button btnDeleteClass = null!;

    private SplitContainer splitRight = null!;
    private PictureBox picPreview = null!;
    private GroupBox grpResults = null!;
    private ListView lvDetections = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatus = null!;
    private System.Windows.Forms.Timer tmrCamera = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _cameraService?.Dispose();
            _detectorService?.Dispose();
            _recognizerService?.Dispose();
            _currentRawFrame?.Dispose();
            picPreview?.Image?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlTop = new Panel();
        lblAppTitle = new Label();
        lblCameraBadge = new Label();
        lblModelBadge = new Label();
        splitMain = new SplitContainer();
        pnlLeft = new Panel();
        grpSource = new GroupBox();
        btnToggleCamera = new Button();
        lblCamIndex = new Label();
        numCameraIndex = new NumericUpDown();
        btnSelectImage = new Button();
        btnSaveFaces = new Button();
        btnOpenSavedFolder = new Button();
        grpTraining = new GroupBox();
        lblPersonName = new Label();
        txtPersonLabel = new TextBox();
        btnCaptureSample = new Button();
        btnAddSampleFromFile = new Button();
        btnTrainModel = new Button();
        lstClasses = new ListBox();
        btnDeleteClass = new Button();
        splitRight = new SplitContainer();
        picPreview = new PictureBox();
        grpResults = new GroupBox();
        lvDetections = new ListView();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        tmrCamera = new System.Windows.Forms.Timer(components);

        pnlTop.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        pnlLeft.SuspendLayout();
        grpSource.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)numCameraIndex).BeginInit();
        grpTraining.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitRight).BeginInit();
        splitRight.Panel1.SuspendLayout();
        splitRight.Panel2.SuspendLayout();
        splitRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
        grpResults.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // Top Header Panel
        pnlTop.BackColor = Color.FromArgb(24, 34, 48);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 56;
        pnlTop.Padding = new Padding(14, 10, 14, 10);

        var pnlBadges = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 4, 0, 0)
        };
        pnlBadges.Controls.Add(lblCameraBadge);
        pnlBadges.Controls.Add(lblModelBadge);

        pnlTop.Controls.Add(lblAppTitle);
        pnlTop.Controls.Add(pnlBadges);

        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(14, 15);
        lblAppTitle.Text = "OpenCV Yüz Algılama ve Tanıma Sistemi (YMH 219)";

        lblCameraBadge.BackColor = Color.FromArgb(71, 85, 105);
        lblCameraBadge.ForeColor = Color.White;
        lblCameraBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCameraBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblCameraBadge.Size = new Size(155, 28);
        lblCameraBadge.Margin = new Padding(0, 0, 10, 0);
        lblCameraBadge.Text = "Kamera: Beklemede";

        lblModelBadge.BackColor = Color.FromArgb(180, 83, 9);
        lblModelBadge.ForeColor = Color.White;
        lblModelBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblModelBadge.TextAlign = ContentAlignment.MiddleCenter;
        lblModelBadge.Size = new Size(205, 28);
        lblModelBadge.Text = "LBPH Model: Eğitilmedi";

        // Main SplitContainer
        splitMain.Dock = DockStyle.Fill;
        splitMain.Size = new Size(1165, 640);
        splitMain.FixedPanel = FixedPanel.Panel1;
        splitMain.Panel1MinSize = 320;
        splitMain.SplitterDistance = 335;

        // Left Control Panel
        pnlLeft.AutoScroll = true;
        pnlLeft.BackColor = Color.FromArgb(244, 246, 249);
        pnlLeft.Dock = DockStyle.Fill;
        pnlLeft.Padding = new Padding(10);
        pnlLeft.Controls.Add(grpTraining);
        pnlLeft.Controls.Add(grpSource);

        // Source GroupBox
        grpSource.Dock = DockStyle.Top;
        grpSource.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpSource.Height = 205;
        grpSource.Text = "Görüntü Kaynağı ve İşlemler";
        grpSource.Controls.Add(btnToggleCamera);
        grpSource.Controls.Add(lblCamIndex);
        grpSource.Controls.Add(numCameraIndex);
        grpSource.Controls.Add(btnSelectImage);
        grpSource.Controls.Add(btnSaveFaces);
        grpSource.Controls.Add(btnOpenSavedFolder);

        btnToggleCamera.BackColor = Color.FromArgb(22, 163, 74);
        btnToggleCamera.FlatStyle = FlatStyle.Flat;
        btnToggleCamera.FlatAppearance.BorderSize = 0;
        btnToggleCamera.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnToggleCamera.ForeColor = Color.White;
        btnToggleCamera.Location = new Point(12, 28);
        btnToggleCamera.Size = new Size(180, 34);
        btnToggleCamera.Text = "Kamera Başlat";
        btnToggleCamera.UseVisualStyleBackColor = false;
        btnToggleCamera.Click += BtnToggleCamera_Click;

        lblCamIndex.AutoSize = true;
        lblCamIndex.Font = new Font("Segoe UI", 8.5F);
        lblCamIndex.Location = new Point(200, 36);
        lblCamIndex.Text = "Kam:";

        numCameraIndex.Font = new Font("Segoe UI", 9F);
        numCameraIndex.Location = new Point(236, 33);
        numCameraIndex.Maximum = 5;
        numCameraIndex.Minimum = 0;
        numCameraIndex.Size = new Size(44, 23);

        btnSelectImage.BackColor = Color.FromArgb(37, 99, 235);
        btnSelectImage.FlatStyle = FlatStyle.Flat;
        btnSelectImage.FlatAppearance.BorderSize = 0;
        btnSelectImage.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSelectImage.ForeColor = Color.White;
        btnSelectImage.Location = new Point(12, 70);
        btnSelectImage.Size = new Size(268, 34);
        btnSelectImage.Text = "Görüntü Seç (Dosyadan)";
        btnSelectImage.UseVisualStyleBackColor = false;
        btnSelectImage.Click += BtnSelectImage_Click;

        btnSaveFaces.BackColor = Color.FromArgb(15, 118, 110);
        btnSaveFaces.FlatStyle = FlatStyle.Flat;
        btnSaveFaces.FlatAppearance.BorderSize = 0;
        btnSaveFaces.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnSaveFaces.ForeColor = Color.White;
        btnSaveFaces.Location = new Point(12, 114);
        btnSaveFaces.Size = new Size(268, 32);
        btnSaveFaces.Text = "Algılanan Yüzleri Kaydet";
        btnSaveFaces.UseVisualStyleBackColor = false;
        btnSaveFaces.Click += BtnSaveFaces_Click;

        btnOpenSavedFolder.BackColor = Color.FromArgb(100, 116, 139);
        btnOpenSavedFolder.FlatStyle = FlatStyle.Flat;
        btnOpenSavedFolder.FlatAppearance.BorderSize = 0;
        btnOpenSavedFolder.Font = new Font("Segoe UI", 9F);
        btnOpenSavedFolder.ForeColor = Color.White;
        btnOpenSavedFolder.Location = new Point(12, 154);
        btnOpenSavedFolder.Size = new Size(268, 30);
        btnOpenSavedFolder.Text = "Kayıtlı Yüzler Klasörünü Aç";
        btnOpenSavedFolder.UseVisualStyleBackColor = false;
        btnOpenSavedFolder.Click += BtnOpenSavedFolder_Click;

        // Training GroupBox
        grpTraining.Dock = DockStyle.Top;
        grpTraining.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpTraining.Height = 380;
        grpTraining.Text = "Eğitim ve Veri Ekleme (Yerel Küme)";
        grpTraining.Controls.Add(lblPersonName);
        grpTraining.Controls.Add(txtPersonLabel);
        grpTraining.Controls.Add(btnCaptureSample);
        grpTraining.Controls.Add(btnAddSampleFromFile);
        grpTraining.Controls.Add(btnTrainModel);
        grpTraining.Controls.Add(lstClasses);
        grpTraining.Controls.Add(btnDeleteClass);

        lblPersonName.AutoSize = true;
        lblPersonName.Font = new Font("Segoe UI", 9F);
        lblPersonName.Location = new Point(12, 28);
        lblPersonName.Text = "Kişi / Sınıf Etiketi:";

        txtPersonLabel.Font = new Font("Segoe UI", 9.5F);
        txtPersonLabel.Location = new Point(12, 50);
        txtPersonLabel.PlaceholderText = "Örn: Ahmet veya Kisi_1";
        txtPersonLabel.Size = new Size(268, 24);

        btnCaptureSample.BackColor = Color.FromArgb(124, 58, 237);
        btnCaptureSample.FlatStyle = FlatStyle.Flat;
        btnCaptureSample.FlatAppearance.BorderSize = 0;
        btnCaptureSample.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnCaptureSample.ForeColor = Color.White;
        btnCaptureSample.Location = new Point(12, 84);
        btnCaptureSample.Size = new Size(268, 32);
        btnCaptureSample.Text = "Aktif Görüntüden Örnek Ekle";
        btnCaptureSample.UseVisualStyleBackColor = false;
        btnCaptureSample.Click += BtnCaptureSample_Click;

        btnAddSampleFromFile.BackColor = Color.FromArgb(79, 70, 229);
        btnAddSampleFromFile.FlatStyle = FlatStyle.Flat;
        btnAddSampleFromFile.FlatAppearance.BorderSize = 0;
        btnAddSampleFromFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAddSampleFromFile.ForeColor = Color.White;
        btnAddSampleFromFile.Location = new Point(12, 122);
        btnAddSampleFromFile.Size = new Size(268, 32);
        btnAddSampleFromFile.Text = "Dosyadan Yüz Örneği Ekle";
        btnAddSampleFromFile.UseVisualStyleBackColor = false;
        btnAddSampleFromFile.Click += BtnAddSampleFromFile_Click;

        btnTrainModel.BackColor = Color.FromArgb(217, 119, 6);
        btnTrainModel.FlatStyle = FlatStyle.Flat;
        btnTrainModel.FlatAppearance.BorderSize = 0;
        btnTrainModel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnTrainModel.ForeColor = Color.White;
        btnTrainModel.Location = new Point(12, 164);
        btnTrainModel.Size = new Size(268, 36);
        btnTrainModel.Text = "Modeli Eğit (LBPH)";
        btnTrainModel.UseVisualStyleBackColor = false;
        btnTrainModel.Click += BtnTrainModel_Click;

        lstClasses.Font = new Font("Segoe UI", 9F);
        lstClasses.Location = new Point(12, 210);
        lstClasses.Size = new Size(268, 120);

        btnDeleteClass.BackColor = Color.FromArgb(220, 38, 38);
        btnDeleteClass.FlatStyle = FlatStyle.Flat;
        btnDeleteClass.FlatAppearance.BorderSize = 0;
        btnDeleteClass.Font = new Font("Segoe UI", 9F);
        btnDeleteClass.ForeColor = Color.White;
        btnDeleteClass.Location = new Point(12, 336);
        btnDeleteClass.Size = new Size(268, 30);
        btnDeleteClass.Text = "Seçili Sınıfı Sil";
        btnDeleteClass.UseVisualStyleBackColor = false;
        btnDeleteClass.Click += BtnDeleteClass_Click;

        splitMain.Panel1.Controls.Add(pnlLeft);

        // Right SplitContainer (Preview + Results)
        splitRight.Dock = DockStyle.Fill;
        splitRight.Orientation = Orientation.Horizontal;
        splitRight.SplitterDistance = 460;
        splitRight.Panel2MinSize = 140;

        picPreview.BackColor = Color.FromArgb(15, 23, 42);
        picPreview.Dock = DockStyle.Fill;
        picPreview.SizeMode = PictureBoxSizeMode.Zoom;
        splitRight.Panel1.Controls.Add(picPreview);

        grpResults.Dock = DockStyle.Fill;
        grpResults.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grpResults.Text = "Algılanan Yüzler ve Tanıma Sonuçları";
        grpResults.Controls.Add(lvDetections);

        lvDetections.Dock = DockStyle.Fill;
        lvDetections.Font = new Font("Segoe UI", 9.5F);
        lvDetections.FullRowSelect = true;
        lvDetections.GridLines = true;
        lvDetections.View = View.Details;
        lvDetections.Columns.Add("#", 45);
        lvDetections.Columns.Add("Tahmin Edilen Etiket", 220);
        lvDetections.Columns.Add("Güven Skoru", 120);
        lvDetections.Columns.Add("LBPH Mesafe", 120);
        lvDetections.Columns.Add("Yüz Bölgesi (X, Y, W, H)", 220);

        splitRight.Panel2.Controls.Add(grpResults);
        splitMain.Panel2.Controls.Add(splitRight);

        // StatusStrip
        statusStrip.Items.Add(lblStatus);
        lblStatus.Text = "Uygulama hazır.";

        // Timer
        tmrCamera.Interval = 40; // ~25 FPS
        tmrCamera.Tick += TmrCamera_Tick;

        // Form
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1165, 720);
        MinimumSize = new Size(960, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH 219 - OpenCV ile Yüz Algılama ve Tanıma";
        Controls.Add(splitMain);
        Controls.Add(pnlTop);
        Controls.Add(statusStrip);
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        pnlLeft.ResumeLayout(false);
        grpSource.ResumeLayout(false);
        grpSource.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)numCameraIndex).EndInit();
        grpTraining.ResumeLayout(false);
        grpTraining.PerformLayout();
        splitRight.Panel1.ResumeLayout(false);
        splitRight.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitRight).EndInit();
        splitRight.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
        grpResults.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
