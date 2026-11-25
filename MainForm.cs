using System.Diagnostics;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using YMH219.FaceRecognition.Models;
using YMH219.FaceRecognition.Services;

namespace YMH219.FaceRecognition;

public partial class MainForm : Form
{
    private readonly FaceDetectorService _detectorService = new();
    private readonly FaceRecognizerService _recognizerService = new();
    private readonly CameraService _cameraService = new();

    private Mat? _currentRawFrame;
    private List<FaceDetectionResult> _lastDetections = new();

    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        splitMain.SplitterDistance = 335;
        splitRight.SplitterDistance = Math.Max(320, splitRight.Height - 190);

        try
        {
            _detectorService.LoadModel();
            if (_recognizerService.SeedSampleDataIfEmpty(_detectorService))
            {
                _recognizerService.TrainFromDataset();
            }
            SetStatus("Haar Cascade yüz algılama modeli başarıyla yüklendi.");
        }
        catch (Exception ex)
        {
            SetStatus($"Model hatası: {ex.Message}");
            MessageBox.Show(
                $"Yüz algılama modeli yüklenemedi:\n{ex.Message}",
                "Model Dosyası Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        if (_recognizerService.TryLoadTrainedModel())
        {
            UpdateModelBadge(true, _recognizerService.TrainedClassCount);
        }
        else
        {
            UpdateModelBadge(false, 0);
        }

        RefreshClassList();
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        StopCamera();
    }

    private void BtnToggleCamera_Click(object? sender, EventArgs e)
    {
        if (_cameraService.IsRunning)
        {
            StopCamera();
            return;
        }

        if (!EnsureDetectorReady()) return;

        try
        {
            int camIndex = (int)numCameraIndex.Value;
            _cameraService.Start(camIndex);
            tmrCamera.Start();

            btnToggleCamera.Text = "Kamerayı Durdur";
            btnToggleCamera.BackColor = Color.FromArgb(220, 38, 38);
            lblCameraBadge.Text = $"Kamera: Aktif (#{camIndex})";
            lblCameraBadge.BackColor = Color.FromArgb(22, 163, 74);
            SetStatus($"Kamera (#{camIndex}) başlatıldı. Yüz algılama aktif.");
        }
        catch (Exception ex)
        {
            StopCamera();
            lblCameraBadge.Text = "Kamera: Hata";
            lblCameraBadge.BackColor = Color.FromArgb(220, 38, 38);
            SetStatus($"Kamera hatası: {ex.Message}");
            MessageBox.Show(ex.Message, "Kamera Başlatma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void StopCamera()
    {
        tmrCamera.Stop();
        _cameraService.Stop();
        btnToggleCamera.Text = "Kamera Başlat";
        btnToggleCamera.BackColor = Color.FromArgb(22, 163, 74);
        lblCameraBadge.Text = "Kamera: Beklemede";
        lblCameraBadge.BackColor = Color.FromArgb(71, 85, 105);
        SetStatus("Kamera durduruldu.");
    }

    private void TmrCamera_Tick(object? sender, EventArgs e)
    {
        using var frame = _cameraService.CaptureFrame();
        if (frame is null) return;

        ProcessAndDisplayFrame(frame);
    }

    private void BtnSelectImage_Click(object? sender, EventArgs e)
    {
        if (!EnsureDetectorReady()) return;

        using var dialog = new OpenFileDialog
        {
            Title = "Yüz Algılama İçin Görüntü Seçin",
            Filter = "Görüntü Dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar|*.*"
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        if (_cameraService.IsRunning)
        {
            StopCamera();
        }

        try
        {
            LoadAndProcessImage(dialog.FileName);
        }
        catch (Exception ex)
        {
            SetStatus($"Görüntü yükleme hatası: {ex.Message}");
            MessageBox.Show(ex.Message, "Görüntü Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Loads an image file from disk, detects faces, runs recognition, and updates the UI.
    /// </summary>
    public void LoadAndProcessImage(string filePath)
    {
        using var image = Cv2.ImRead(filePath, ImreadModes.Color);
        if (image.Empty())
        {
            throw new InvalidDataException("Seçilen görüntü dosyası okunamadı veya bozuk.");
        }

        ProcessAndDisplayFrame(image);
        SetStatus($"Görüntü işlendi: {Path.GetFileName(filePath)} — {_lastDetections.Count} yüz algılandı.");
    }

    private void ProcessAndDisplayFrame(Mat sourceFrame)
    {
        _currentRawFrame?.Dispose();
        _currentRawFrame = sourceFrame.Clone();

        var faceRects = _detectorService.DetectFaces(sourceFrame);
        var results = new List<FaceDetectionResult>(faceRects.Length);

        for (int i = 0; i < faceRects.Length; i++)
        {
            using var normalizedFace = FaceDetectorService.ExtractNormalizedFace(sourceFrame, faceRects[i]);
            var prediction = _recognizerService.Predict(i + 1, faceRects[i], normalizedFace);
            results.Add(prediction);
        }

        _lastDetections = results;

        using var annotated = sourceFrame.Clone();
        FaceImageHelper.DrawDetections(annotated, results);

        var oldImage = picPreview.Image;
        picPreview.Image = BitmapConverter.ToBitmap(annotated);
        oldImage?.Dispose();

        UpdateDetectionsList(results);
    }

    private void UpdateDetectionsList(IReadOnlyList<FaceDetectionResult> results)
    {
        lvDetections.BeginUpdate();
        lvDetections.Items.Clear();

        foreach (var item in results)
        {
            var row = new ListViewItem(item.FaceIndex.ToString());
            row.SubItems.Add(item.Label);
            row.SubItems.Add(item.IsRecognized ? $"%{item.ConfidencePercent:F1}" : "-");
            row.SubItems.Add(item.IsRecognized ? $"{item.RawDistance:F1}" : "-");
            row.SubItems.Add($"X:{item.BoundingBox.X}, Y:{item.BoundingBox.Y}, {item.BoundingBox.Width}x{item.BoundingBox.Height}");
            lvDetections.Items.Add(row);
        }

        lvDetections.EndUpdate();
    }

    private void BtnSaveFaces_Click(object? sender, EventArgs e)
    {
        if (_currentRawFrame is null || _lastDetections.Count == 0)
        {
            MessageBox.Show(
                "Kaydedilecek algılanmış yüz bulunamadı. Önce kamera veya görüntü üzerinden yüz algılayın.",
                "Bilgi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        int saved = FaceImageHelper.SaveDetectedFaceCrops(_currentRawFrame, _lastDetections);
        SetStatus($"{saved} adet algılanan yüz '{FaceImageHelper.SavedFacesDirectory}' klasörüne kaydedildi.");
        MessageBox.Show(
            $"{saved} adet yüz görüntüsü başarıyla kaydedildi:\n{FaceImageHelper.SavedFacesDirectory}",
            "Yüzler Kaydedildi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void BtnOpenSavedFolder_Click(object? sender, EventArgs e)
    {
        Directory.CreateDirectory(FaceImageHelper.SavedFacesDirectory);
        Process.Start(new ProcessStartInfo
        {
            FileName = FaceImageHelper.SavedFacesDirectory,
            UseShellExecute = true
        });
    }

    private void BtnCaptureSample_Click(object? sender, EventArgs e)
    {
        var label = txtPersonLabel.Text.Trim();
        if (string.IsNullOrWhiteSpace(label))
        {
            MessageBox.Show("Lütfen önce bir kişi/sınıf etiketi girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPersonLabel.Focus();
            return;
        }

        if (_currentRawFrame is null || _lastDetections.Count == 0)
        {
            MessageBox.Show(
                "Aktif görüntüde algılanmış bir yüz bulunamadı.",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // Select the largest detected face as the primary sample
        var primaryFace = _lastDetections
            .OrderByDescending(d => d.BoundingBox.Width * d.BoundingBox.Height)
            .First();

        using var normalized = FaceDetectorService.ExtractNormalizedFace(_currentRawFrame, primaryFace.BoundingBox);
        _recognizerService.SaveFaceSample(label, normalized);
        RefreshClassList();
        SetStatus($"'{label}' etiketi için aktif görüntüden 1 yüz örneği eklendi.");
    }

    private void BtnAddSampleFromFile_Click(object? sender, EventArgs e)
    {
        if (!EnsureDetectorReady()) return;

        var label = txtPersonLabel.Text.Trim();
        if (string.IsNullOrWhiteSpace(label))
        {
            MessageBox.Show("Lütfen önce bir kişi/sınıf etiketi girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPersonLabel.Focus();
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = $"'{label}' İçin Yüz Örnekleri Seçin",
            Filter = "Görüntü Dosyaları|*.jpg;*.jpeg;*.png;*.bmp",
            Multiselect = true
        };

        if (dialog.ShowDialog() != DialogResult.OK) return;

        int addedCount = 0;
        int skippedCount = 0;

        foreach (var file in dialog.FileNames)
        {
            using var img = Cv2.ImRead(file, ImreadModes.Color);
            if (img.Empty())
            {
                skippedCount++;
                continue;
            }

            var faces = _detectorService.DetectFaces(img);
            if (faces.Length == 0)
            {
                skippedCount++;
                continue;
            }

            var largest = faces.OrderByDescending(r => r.Width * r.Height).First();
            using var normalized = FaceDetectorService.ExtractNormalizedFace(img, largest);
            _recognizerService.SaveFaceSample(label, normalized);
            addedCount++;
        }

        RefreshClassList();
        SetStatus($"'{label}' sınıfına {addedCount} örnek eklendi ({skippedCount} dosyada yüz bulunamadı).");

        if (addedCount == 0)
        {
            MessageBox.Show(
                "Seçilen dosyalarda yüz algılanamadı. Lütfen yüzün net göründüğü fotoğraflar seçin.",
                "Örnek Eklenemedi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    private void BtnTrainModel_Click(object? sender, EventArgs e)
    {
        try
        {
            var (classCount, sampleCount) = _recognizerService.TrainFromDataset();
            UpdateModelBadge(true, classCount);
            SetStatus($"LBPH modeli eğitildi: {classCount} sınıf, toplam {sampleCount} yüz örneği.");

            // Re-evaluate current image immediately if one is loaded and camera is off
            if (!_cameraService.IsRunning && _currentRawFrame is not null)
            {
                ProcessAndDisplayFrame(_currentRawFrame);
            }

            MessageBox.Show(
                $"Tanıma modeli başarıyla eğitildi!\n\nSınıf Sayısı: {classCount}\nToplam Örnek: {sampleCount}",
                "Eğitim Tamamlandı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SetStatus($"Eğitim hatası: {ex.Message}");
            MessageBox.Show(ex.Message, "Eğitim Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnDeleteClass_Click(object? sender, EventArgs e)
    {
        if (lstClasses.SelectedItem is not PersonClassInfo selected)
        {
            MessageBox.Show("Silmek için listeden bir sınıf seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show(
            $"'{selected.Label}' sınıfı ve içindeki {selected.SampleCount} örnek silinsin mi?",
            "Sınıfı Sil",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        if (Directory.Exists(selected.DirectoryPath))
        {
            Directory.Delete(selected.DirectoryPath, recursive: true);
        }

        RefreshClassList();
        SetStatus($"'{selected.Label}' sınıfı silindi. Değişikliklerin geçerli olması için modeli yeniden eğitin.");
    }

    private void RefreshClassList()
    {
        lstClasses.Items.Clear();
        foreach (var info in _recognizerService.GetDatasetClasses())
        {
            lstClasses.Items.Add(info);
        }
    }

    private bool EnsureDetectorReady()
    {
        if (_detectorService.IsModelLoaded) return true;

        MessageBox.Show(
            $"Yüz algılama modeli yüklü değil:\n{_detectorService.ModelPath}",
            "Model Eksik",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
        return false;
    }

    private void UpdateModelBadge(bool isTrained, int classCount)
    {
        if (isTrained)
        {
            lblModelBadge.Text = $"LBPH Model: Eğitildi ({classCount} Sınıf)";
            lblModelBadge.BackColor = Color.FromArgb(22, 163, 74);
        }
        else
        {
            lblModelBadge.Text = "LBPH Model: Eğitilmedi";
            lblModelBadge.BackColor = Color.FromArgb(180, 83, 9);
        }
    }

    private void SetStatus(string message)
    {
        lblStatus.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
    }
}
