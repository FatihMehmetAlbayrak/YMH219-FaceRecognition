using OpenCvSharp;

namespace YMH219.FaceRecognition.Services;

/// <summary>
/// Manages webcam capture lifecycle and safe frame retrieval using OpenCvSharp VideoCapture.
/// </summary>
public sealed class CameraService : IDisposable
{
    private VideoCapture? _capture;
    private bool _disposed;

    public bool IsRunning => _capture is not null && _capture.IsOpened();
    public int CameraIndex { get; private set; }

    /// <summary>
    /// Opens the specified camera device index. Throws if no camera is available.
    /// </summary>
    public void Start(int cameraIndex = 0)
    {
        Stop();

        CameraIndex = cameraIndex;
        _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
        if (!_capture.IsOpened())
        {
            _capture.Dispose();
            _capture = new VideoCapture(cameraIndex);
        }

        if (!_capture.IsOpened())
        {
            _capture.Dispose();
            _capture = null;
            throw new InvalidOperationException(
                $"Kamera (İndeks: {cameraIndex}) başlatılamadı. Lütfen kameranın bağlı ve başka bir uygulama tarafından kullanılmadığından emin olun.");
        }

        _capture.Set(VideoCaptureProperties.FrameWidth, 640);
        _capture.Set(VideoCaptureProperties.FrameHeight, 480);
    }

    /// <summary>
    /// Captures the next video frame into a new Mat. Returns null if no frame could be read.
    /// </summary>
    public Mat? CaptureFrame()
    {
        if (!IsRunning) return null;

        var frame = new Mat();
        if (!_capture!.Read(frame) || frame.Empty())
        {
            frame.Dispose();
            return null;
        }

        return frame;
    }

    /// <summary>
    /// Stops and releases the active camera capture.
    /// </summary>
    public void Stop()
    {
        if (_capture is not null)
        {
            if (_capture.IsOpened())
            {
                _capture.Release();
            }
            _capture.Dispose();
            _capture = null;
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        Stop();
        _disposed = true;
    }
}
