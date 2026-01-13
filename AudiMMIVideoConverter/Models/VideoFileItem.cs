using CommunityToolkit.Mvvm.ComponentModel;

namespace AudiMMIVideoConverter.Models;

/// <summary>
/// Represents a video file in the batch conversion queue
/// </summary>
public partial class VideoFileItem : ObservableObject
{
    [ObservableProperty]
    private string _fileName = string.Empty;

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _fileSize = string.Empty;

    [ObservableProperty]
    private VideoConversionStatus _status = VideoConversionStatus.Pending;

    [ObservableProperty]
    private double _progress;

    [ObservableProperty]
    private string _statusText = "Pending";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    public string OutputFileName => $"{System.IO.Path.GetFileNameWithoutExtension(FileName)}.mp4";
}

/// <summary>
/// Status of video conversion
/// </summary>
public enum VideoConversionStatus
{
    Pending,
    Converting,
    Completed,
    Failed,
    Skipped,
    AlreadyExists
}
