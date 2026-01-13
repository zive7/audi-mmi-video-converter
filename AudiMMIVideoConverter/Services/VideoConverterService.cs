using System.IO;
using AudiMMIVideoConverter.Models;
using FFMpegCore;
using FFMpegCore.Enums;

namespace AudiMMIVideoConverter.Services;

/// <summary>
/// Service for converting videos using FFMpegCore
/// </summary>
public class VideoConverterService : IVideoConverterService
{
    public event EventHandler<ConversionProgressEventArgs>? ProgressChanged;
    public event EventHandler<ConversionCompletedEventArgs>? ConversionCompleted;

    /// <summary>
    /// Converts a video file using the specified settings
    /// </summary>
    public async Task ConvertVideoAsync(string inputPath, string outputPath, ConversionSettings settings, CancellationToken cancellationToken = default)
    {
        try
        {
            // Get video info to calculate progress
            var mediaInfo = await FFProbe.AnalyseAsync(inputPath, cancellationToken: cancellationToken);
            var totalDuration = mediaInfo.Duration;

            // Build FFmpeg arguments with the specified settings
            var conversion = FFMpegArguments
                .FromFileInput(inputPath)
                .OutputToFile(outputPath, overwrite: true, options => ConfigureOutput(options, settings));

            // Add progress notification
            conversion.NotifyOnProgress(progress =>
            {
                var percentage = totalDuration.TotalSeconds > 0 
                    ? (progress.TotalSeconds / totalDuration.TotalSeconds) * 100 
                    : 0;

                ProgressChanged?.Invoke(this, new ConversionProgressEventArgs
                {
                    Percentage = Math.Min(percentage, 100),
                    ProcessedDuration = progress,
                    TotalDuration = totalDuration,
                    Status = $"Converting... {percentage:F1}%"
                });
            });

            // Process the conversion
            var success = await conversion.ProcessAsynchronously(throwOnError: false);

            // Notify completion
            ConversionCompleted?.Invoke(this, new ConversionCompletedEventArgs
            {
                Success = success,
                OutputPath = outputPath,
                ErrorMessage = success ? null : "Conversion failed. Please check the input file and settings."
            });
        }
        catch (OperationCanceledException)
        {
            ConversionCompleted?.Invoke(this, new ConversionCompletedEventArgs
            {
                Success = false,
                OutputPath = outputPath,
                ErrorMessage = "Conversion was cancelled."
            });
            throw;
        }
        catch (Exception ex)
        {
            ConversionCompleted?.Invoke(this, new ConversionCompletedEventArgs
            {
                Success = false,
                OutputPath = outputPath,
                ErrorMessage = $"Error during conversion: {ex.Message}"
            });
            throw;
        }
    }

    /// <summary>
    /// Configures the FFmpeg output options based on conversion settings
    /// </summary>
    private FFMpegArgumentOptions ConfigureOutput(FFMpegArgumentOptions options, ConversionSettings settings)
    {
        // Set video codec
        options = options.WithVideoCodec(settings.VideoCodec);

        // Set video bitrate
        options = options.WithVideoBitrate(settings.VideoBitrate);

        // Set frame rate
        options = options.WithFramerate(settings.FrameRate);

        // Set resolution using scale filter
        options = options.WithVideoFilters(filterOptions => filterOptions.Scale(settings.Width, settings.Height));

        // Configure audio based on mode
        options = settings.AudioMode switch
        {
            AudioMode.Copy => options.CopyChannel(Channel.Audio),
            AudioMode.AAC => options.WithAudioCodec(AudioCodec.Aac).WithAudioBitrate(settings.AudioBitrate),
            AudioMode.Mute => options.WithoutMetadata().DisableChannel(Channel.Audio),
            _ => options.CopyChannel(Channel.Audio)
        };

        return options;
    }

    /// <summary>
    /// Checks if FFmpeg is available and properly configured
    /// </summary>
    public bool IsFFmpegAvailable()
    {
        try
        {
            // Check if ffmpeg.exe exists in the configured location
            var ffmpegPath = Path.Combine(AppContext.BaseDirectory, "FFmpeg", "ffmpeg.exe");
            return File.Exists(ffmpegPath);
        }
        catch
        {
            return false;
        }
    }
}
