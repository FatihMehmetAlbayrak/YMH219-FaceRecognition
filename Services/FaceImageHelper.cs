using OpenCvSharp;
using YMH219.FaceRecognition.Models;

namespace YMH219.FaceRecognition.Services;

/// <summary>
/// Handles annotation rendering on frames and saving detected face crops to disk.
/// </summary>
public static class FaceImageHelper
{
    public static string SavedFacesDirectory =>
        Path.Combine(AppContext.BaseDirectory, "SavedFaces");

    /// <summary>
    /// Draws bounding boxes, labels, and confidence scores onto a copy of the frame.
    /// </summary>
    public static void DrawDetections(Mat frame, IReadOnlyList<FaceDetectionResult> results)
    {
        foreach (var item in results)
        {
            var color = item.IsRecognized
                ? new Scalar(46, 204, 113)   // Green for recognized
                : new Scalar(52, 152, 219);  // Amber/Blue for detected/unknown

            Cv2.Rectangle(frame, item.BoundingBox, color, 2);

            string caption = item.IsRecognized
                ? $"{item.Label} (%{item.ConfidencePercent:F1})"
                : $"{item.Label}";

            int baseline = 0;
            var textSize = Cv2.GetTextSize(caption, HersheyFonts.HersheySimplex, 0.6, 2, out baseline);
            int labelY = Math.Max(item.BoundingBox.Y - 8, textSize.Height + 6);

            var bgTopLeft = new OpenCvSharp.Point(item.BoundingBox.X, labelY - textSize.Height - 6);
            var bgBottomRight = new OpenCvSharp.Point(item.BoundingBox.X + textSize.Width + 10, labelY + 4);
            Cv2.Rectangle(frame, bgTopLeft, bgBottomRight, color, -1);

            Cv2.PutText(
                frame,
                caption,
                new OpenCvSharp.Point(item.BoundingBox.X + 5, labelY - 2),
                HersheyFonts.HersheySimplex,
                0.6,
                Scalar.White,
                2);
        }
    }

    /// <summary>
    /// Saves cropped face images for all detected faces into the SavedFaces folder.
    /// </summary>
    public static int SaveDetectedFaceCrops(Mat originalFrame, IReadOnlyList<FaceDetectionResult> results)
    {
        if (results.Count == 0) return 0;

        Directory.CreateDirectory(SavedFacesDirectory);
        int saved = 0;

        foreach (var result in results)
        {
            using var crop = FaceDetectorService.ExtractNormalizedFace(originalFrame, result.BoundingBox);
            var safeLabel = string.IsNullOrWhiteSpace(result.Label) ? "Yuz" : result.Label.Replace(' ', '_');
            var fileName = $"{safeLabel}_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{result.FaceIndex}.png";
            var path = Path.Combine(SavedFacesDirectory, fileName);
            Cv2.ImWrite(path, crop);
            saved++;
        }

        return saved;
    }
}
