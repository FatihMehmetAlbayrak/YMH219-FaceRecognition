using System.Text.Json;
using OpenCvSharp;
using OpenCvSharp.Face;
using YMH219.FaceRecognition.Models;

namespace YMH219.FaceRecognition.Services;

/// <summary>
/// Manages local face datasets, LBPH model training, persistence, and face recognition.
/// </summary>
public sealed class FaceRecognizerService : IDisposable
{
    private const double DistanceThreshold = 95.0;
    private const int FaceSampleSize = 128;

    private LBPHFaceRecognizer? _recognizer;
    private Dictionary<int, string> _idToLabel = new();
    private bool _disposed;

    public string DatasetDirectory { get; }
    public string ModelFilePath => Path.Combine(DatasetDirectory, "trained_lbph_model.yml");
    public string LabelsFilePath => Path.Combine(DatasetDirectory, "labels.json");
    public bool IsTrained => _recognizer is not null && _idToLabel.Count > 0;
    public int TrainedClassCount => _idToLabel.Count;

    public FaceRecognizerService(string? datasetDirectory = null)
    {
        DatasetDirectory = datasetDirectory ?? Path.Combine(AppContext.BaseDirectory, "Dataset");
        Directory.CreateDirectory(DatasetDirectory);
    }

    /// <summary>
    /// Seeds the local dataset from bundled SampleData images if Dataset is currently empty.
    /// </summary>
    public bool SeedSampleDataIfEmpty(FaceDetectorService detector)
    {
        if (GetDatasetClasses().Any(c => c.SampleCount > 0) || !detector.IsModelLoaded)
        {
            return false;
        }

        var sampleRoot = Path.Combine(AppContext.BaseDirectory, "SampleData");
        if (!Directory.Exists(sampleRoot))
        {
            return false;
        }

        int totalSaved = 0;
        foreach (var dir in Directory.GetDirectories(sampleRoot))
        {
            var label = Path.GetFileName(dir);
            foreach (var file in GetImageFiles(dir))
            {
                using var img = Cv2.ImRead(file, ImreadModes.Color);
                if (img.Empty()) continue;

                var faces = detector.DetectFaces(img);
                if (faces.Length == 0) continue;

                var primary = faces.OrderByDescending(r => r.Width * r.Height).First();
                using var normalized = FaceDetectorService.ExtractNormalizedFace(img, primary);
                SaveFaceSample(label, normalized);
                totalSaved++;
            }
        }

        return totalSaved >= 2;
    }

    /// <summary>
    /// Lists all person classes and their sample counts currently stored in the local dataset.
    /// </summary>
    public IReadOnlyList<PersonClassInfo> GetDatasetClasses()
    {
        if (!Directory.Exists(DatasetDirectory))
        {
            return Array.Empty<PersonClassInfo>();
        }

        var classes = new List<PersonClassInfo>();
        foreach (var dir in Directory.GetDirectories(DatasetDirectory).OrderBy(d => d))
        {
            var label = Path.GetFileName(dir);
            var count = GetImageFiles(dir).Count;
            classes.Add(new PersonClassInfo
            {
                Label = label,
                SampleCount = count,
                DirectoryPath = dir
            });
        }

        return classes;
    }

    /// <summary>
    /// Saves a normalized grayscale face sample under the specified person label directory.
    /// </summary>
    public string SaveFaceSample(string label, Mat normalizedGrayFace)
    {
        var sanitizedLabel = SanitizeLabel(label);
        if (string.IsNullOrWhiteSpace(sanitizedLabel))
        {
            throw new ArgumentException("Kişi etiketi boş olamaz.", nameof(label));
        }

        var personDir = Path.Combine(DatasetDirectory, sanitizedLabel);
        Directory.CreateDirectory(personDir);

        var fileName = $"sample_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
        var fullPath = Path.Combine(personDir, fileName);
        Cv2.ImWrite(fullPath, normalizedGrayFace);
        return fullPath;
    }

    /// <summary>
    /// Trains the LBPH face recognizer using all person folders in the local dataset.
    /// </summary>
    public (int ClassCount, int SampleCount) TrainFromDataset()
    {
        var classes = GetDatasetClasses().Where(c => c.SampleCount > 0).ToList();
        if (classes.Count < 2)
        {
            throw new InvalidOperationException(
                "Tanıma modelini eğitmek için en az 2 farklı kişi/etiket ve her birinde en az 1 örnek gereklidir.");
        }

        var images = new List<Mat>();
        var labels = new List<int>();
        var labelMap = new Dictionary<int, string>();

        try
        {
            for (int classId = 0; classId < classes.Count; classId++)
            {
                var person = classes[classId];
                labelMap[classId] = person.Label;

                foreach (var file in GetImageFiles(person.DirectoryPath))
                {
                    using var raw = Cv2.ImRead(file, ImreadModes.Grayscale);
                    if (raw.Empty()) continue;

                    var prepared = new Mat();
                    Cv2.Resize(raw, prepared, new OpenCvSharp.Size(FaceSampleSize, FaceSampleSize));
                    Cv2.EqualizeHist(prepared, prepared);
                    images.Add(prepared);
                    labels.Add(classId);
                }
            }

            if (images.Count < 2)
            {
                throw new InvalidOperationException("Eğitim için yeterli geçerli yüz örneği bulunamadı.");
            }

            _recognizer?.Dispose();
            _recognizer = LBPHFaceRecognizer.Create(1, 8, 8, 8, DistanceThreshold);
            _recognizer.Train(images, labels);
            _idToLabel = labelMap;

            SaveTrainedModel();
            return (labelMap.Count, images.Count);
        }
        finally
        {
            foreach (var img in images)
            {
                img.Dispose();
            }
        }
    }

    /// <summary>
    /// Attempts to load a previously trained LBPH model and label mapping from disk.
    /// </summary>
    public bool TryLoadTrainedModel()
    {
        if (!File.Exists(ModelFilePath) || !File.Exists(LabelsFilePath))
        {
            return false;
        }

        try
        {
            var json = File.ReadAllText(LabelsFilePath);
            var loadedMap = JsonSerializer.Deserialize<Dictionary<int, string>>(json);
            if (loadedMap is null || loadedMap.Count == 0)
            {
                return false;
            }

            var recognizer = LBPHFaceRecognizer.Create(1, 8, 8, 8, DistanceThreshold);
            recognizer.Read(ModelFilePath);

            _recognizer?.Dispose();
            _recognizer = recognizer;
            _idToLabel = loadedMap;
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Predicts the identity and confidence score for a normalized grayscale face image.
    /// </summary>
    public FaceDetectionResult Predict(int faceIndex, Rect boundingBox, Mat normalizedGrayFace)
    {
        if (!IsTrained)
        {
            return new FaceDetectionResult
            {
                FaceIndex = faceIndex,
                BoundingBox = boundingBox,
                Label = "Model Eğitilmedi",
                ConfidencePercent = 0,
                RawDistance = 0,
                IsRecognized = false
            };
        }

        _recognizer!.Predict(normalizedGrayFace, out int predictedId, out double distance);

        string? labelName = null;
        bool recognized = predictedId >= 0 && _idToLabel.TryGetValue(predictedId, out labelName);
        double confidencePercent = DistanceToConfidencePercent(distance);

        return new FaceDetectionResult
        {
            FaceIndex = faceIndex,
            BoundingBox = boundingBox,
            Label = recognized ? labelName! : "Bilinmeyen",
            ConfidencePercent = recognized ? confidencePercent : Math.Max(0, confidencePercent),
            RawDistance = distance,
            IsRecognized = recognized
        };
    }

    private void SaveTrainedModel()
    {
        if (_recognizer is null) return;
        _recognizer.Write(ModelFilePath);
        var json = JsonSerializer.Serialize(_idToLabel, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(LabelsFilePath, json);
    }

    private static double DistanceToConfidencePercent(double distance)
    {
        // In OpenCV LBPH, 0 is a perfect match and DistanceThreshold (95) is the cutoff.
        if (distance <= 0) return 100.0;
        if (distance >= DistanceThreshold * 1.4) return 0.0;
        var score = (1.0 - (distance / (DistanceThreshold * 1.25))) * 100.0;
        return Math.Clamp(Math.Round(score, 1), 0.0, 99.9);
    }

    private static List<string> GetImageFiles(string directory)
    {
        var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".png", ".jpg", ".jpeg", ".bmp" };

        return Directory.GetFiles(directory)
            .Where(f => allowed.Contains(Path.GetExtension(f)))
            .OrderBy(f => f)
            .ToList();
    }

    private static string SanitizeLabel(string label)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var cleaned = new string(label.Trim().Where(c => !invalidChars.Contains(c)).ToArray());
        return cleaned;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _recognizer?.Dispose();
        _recognizer = null;
        _disposed = true;
    }
}
