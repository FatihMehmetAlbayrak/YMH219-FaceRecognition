using OpenCvSharp;

namespace YMH219.FaceRecognition.Models;

/// <summary>
/// Represents a single detected and optionally recognized face in a frame or image.
/// </summary>
public sealed class FaceDetectionResult
{
    public int FaceIndex { get; init; }
    public Rect BoundingBox { get; init; }
    public string Label { get; init; } = "Bilinmeyen";
    public double ConfidencePercent { get; init; }
    public double RawDistance { get; init; }
    public bool IsRecognized { get; init; }
}
