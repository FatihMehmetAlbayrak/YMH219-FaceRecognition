namespace YMH219.FaceRecognition.Models;

/// <summary>
/// Summary information for a labeled person class in the local dataset.
/// </summary>
public sealed class PersonClassInfo
{
    public string Label { get; init; } = string.Empty;
    public int SampleCount { get; init; }
    public string DirectoryPath { get; init; } = string.Empty;

    public override string ToString() => $"{Label} ({SampleCount} örnek)";
}
