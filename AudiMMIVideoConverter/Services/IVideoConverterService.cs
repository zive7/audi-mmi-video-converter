using AudiMMIVideoConverter.Models;

namespace AudiMMIVideoConverter.Services;

/// <summary>
/// Service interface for video conversion operations
/// </summary>
public interface IVideoConverterService
{
    /// <summary>
    /// Event raised when conversion progress updates
    /// </summary>
    event EventHandler<ConversionProgressEventArgs>? ProgressChanged;

    /// <summary>
    /// Event raised when conversion completes
    /// </summary>
    event EventHandler<ConversionCompletedEventArgs>? ConversionCompleted;

    /// <summary>
    /// Converts a video file using the specified settings
    /// </summary>
    /// <param name="inputPath">Path to the input video file</param>
    /// <param name="outputPath">Path where the converted video will be saved</param>
    /// <param name="settings">Conversion settings to apply</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    Task ConvertVideoAsync(string inputPath, string outputPath, ConversionSettings settings, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if FFmpeg is available and properly configured
    /// </summary>
    bool IsFFmpegAvailable();
}

/// <summary>
/// Event args for conversion progress updates
/// </summary>
public class ConversionProgressEventArgs : EventArgs
{
    public double Percentage { get; set; }
    public TimeSpan ProcessedDuration { get; set; }
    public TimeSpan TotalDuration { get; set; }
    public string Status { get; set; } = string.Empty;
}

/// <summary>
/// Event args for conversion completion
/// </summary>
public class ConversionCompletedEventArgs : EventArgs
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string OutputPath { get; set; } = string.Empty;
}
