using OpenCvSharp;

namespace YMH219.FaceRecognition.Services;

/// <summary>
/// Detects human faces in images or video frames using an OpenCV Haar Cascade classifier.
/// </summary>
public sealed class FaceDetectorService : IDisposable
{
    private CascadeClassifier? _cascade;
    private bool _disposed;

    public string ModelPath { get; }
    public bool IsModelLoaded => _cascade is not null && !_cascade.Empty();

    public FaceDetectorService(string? modelPath = null)
    {
        ModelPath = modelPath ?? Path.Combine(
            AppContext.BaseDirectory, "Models", "haarcascade_frontalface_default.xml");
    }

    /// <summary>
    /// Loads the Haar Cascade XML model from disk. Throws if missing or invalid.
    /// </summary>
    public void LoadModel()
    {
        if (!File.Exists(ModelPath))
        {
            throw new FileNotFoundException(
                $"Yüz algılama model dosyası bulunamadı: {ModelPath}", ModelPath);
        }

        _cascade?.Dispose();
        _cascade = new CascadeClassifier(ModelPath);

        if (_cascade.Empty())
        {
            _cascade.Dispose();
            _cascade = null;
            throw new InvalidDataException(
                $"Yüz algılama model dosyası geçersiz veya yüklenemedi: {ModelPath}");
        }
    }

    /// <summary>
    /// Detects all faces in the given BGR frame and returns their bounding rectangles.
    /// </summary>
    public Rect[] DetectFaces(Mat bgrImage)
    {
        if (bgrImage is null || bgrImage.Empty())
        {
            return Array.Empty<Rect>();
        }

        if (!IsModelLoaded)
        {
            throw new InvalidOperationException("Yüz algılama modeli yüklenmeden algılama yapılamaz.");
        }

        using var gray = ConvertToEqualizedGray(bgrImage);
        return _cascade!.DetectMultiScale(
            image: gray,
            scaleFactor: 1.15,
            minNeighbors: 5,
            flags: HaarDetectionTypes.ScaleImage,
            minSize: new OpenCvSharp.Size(48, 48));
    }

    /// <summary>
    /// Extracts a normalized grayscale face crop resized to the target dimensions for recognition.
    /// </summary>
    public static Mat ExtractNormalizedFace(Mat bgrImage, Rect faceRect, int targetSize = 128)
    {
        var safeRect = ClampRect(faceRect, bgrImage.Cols, bgrImage.Rows);
        using var faceRoi = new Mat(bgrImage, safeRect);
        using var gray = new Mat();

        if (faceRoi.Channels() > 1)
        {
            Cv2.CvtColor(faceRoi, gray, ColorConversionCodes.BGR2GRAY);
        }
        else
        {
            faceRoi.CopyTo(gray);
        }

        var resized = new Mat();
        Cv2.Resize(gray, resized, new OpenCvSharp.Size(targetSize, targetSize));
        Cv2.EqualizeHist(resized, resized);
        return resized;
    }

    private static Mat ConvertToEqualizedGray(Mat bgrImage)
    {
        var gray = new Mat();
        if (bgrImage.Channels() > 1)
        {
            Cv2.CvtColor(bgrImage, gray, ColorConversionCodes.BGR2GRAY);
        }
        else
        {
            bgrImage.CopyTo(gray);
        }

        Cv2.EqualizeHist(gray, gray);
        return gray;
    }

    private static Rect ClampRect(Rect rect, int maxWidth, int maxHeight)
    {
        int x = Math.Max(0, rect.X);
        int y = Math.Max(0, rect.Y);
        int w = Math.Min(rect.Width, maxWidth - x);
        int h = Math.Min(rect.Height, maxHeight - y);
        return new Rect(x, y, Math.Max(1, w), Math.Max(1, h));
    }

    public void Dispose()
    {
        if (_disposed) return;
        _cascade?.Dispose();
        _cascade = null;
        _disposed = true;
    }
}
