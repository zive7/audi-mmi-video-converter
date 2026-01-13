using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AudiMMIVideoConverter.Models;
using AudiMMIVideoConverter.Services;

namespace AudiMMIVideoConverter.ViewModels;

/// <summary>
/// Main ViewModel for the application
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly IVideoConverterService _converterService;
    private readonly SettingsService _settingsService;
    private CancellationTokenSource? _cancellationTokenSource;

    // Supported video extensions
    private static readonly string[] VideoExtensions = { ".mp4", ".avi", ".mkv", ".mov", ".wmv", ".flv", ".webm", ".m4v", ".mpg", ".mpeg" };

    [ObservableProperty]
    private string _sourceFolderPath = string.Empty;

    [ObservableProperty]
    private string _destinationFolderPath = string.Empty;

    [ObservableProperty]
    private double _overallProgressPercentage;

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private bool _isConverting;

    [ObservableProperty]
    private bool _isSettingsExpanded;

    [ObservableProperty]
    private string _videoCountText = "0 videos found";

    [ObservableProperty]
    private bool _isVideoListEmpty = true;

    // Notification properties
    [ObservableProperty]
    private bool _isNotificationVisible;

    [ObservableProperty]
    private string _notificationTitle = string.Empty;

    [ObservableProperty]
    private string _notificationMessage = string.Empty;

    [ObservableProperty]
    private string _notificationDetails = string.Empty;

    [ObservableProperty]
    private bool _hasNotificationDetails;

    [ObservableProperty]
    private string _notificationType = "Success"; // Success, Warning, Error

    [ObservableProperty]
    private bool _showOpenFolderButton;

    // Video files collection
    public ObservableCollection<VideoFileItem> VideoFiles { get; } = new();

    // Resolution options
    private static readonly Dictionary<string, (int Width, int Height)> ResolutionOptions = new()
    {
        { "720 x 480 (SD - Audi MMI)", (720, 480) },
        { "640 x 480 (VGA)", (640, 480) },
        { "800 x 480 (WVGA)", (800, 480) },
        { "854 x 480 (FWVGA)", (854, 480) },
        { "1280 x 720 (HD 720p)", (1280, 720) },
        { "1920 x 1080 (Full HD 1080p)", (1920, 1080) }
    };

    // Conversion Settings Properties
    [ObservableProperty]
    private string _selectedResolution = "720 x 480 (SD - Audi MMI)";

    private int _width = 720;
    private int _height = 480;

    public int Width => _width;
    public int Height => _height;

    partial void OnSelectedResolutionChanged(string value)
    {
        if (ResolutionOptions.TryGetValue(value, out var resolution))
        {
            _width = resolution.Width;
            _height = resolution.Height;
        }
    }

    [ObservableProperty]
    private int _frameRate = 30;

    [ObservableProperty]
    private string _videoCodec = "mpeg4";

    [ObservableProperty]
    private int _videoBitrate = 2000;

    [ObservableProperty]
    private AudioMode _audioMode = AudioMode.Copy;

    [ObservableProperty]
    private int _audioBitrate = 128;

    // Batch conversion tracking
    private int _currentVideoIndex;
    private int _completedCount;
    private int _failedCount;
    private int _skippedCount;
    private readonly List<VideoFileItem> _failedVideos = new();
    private readonly List<VideoFileItem> _skippedVideos = new();

    public MainViewModel(IVideoConverterService converterService, SettingsService settingsService)
    {
        _converterService = converterService;
        _settingsService = settingsService;

        // Subscribe to converter events
        _converterService.ProgressChanged += OnProgressChanged;
        _converterService.ConversionCompleted += OnConversionCompleted;

        // Load saved settings
        LoadSettings();
    }

    [RelayCommand]
    private void BrowseSourceFolder()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "Select Source Folder with Videos"
        };

        if (dialog.ShowDialog() == true)
        {
            SourceFolderPath = dialog.FolderName;
            LoadVideoFiles();

            // Auto-set destination folder if not set
            if (string.IsNullOrEmpty(DestinationFolderPath))
            {
                DestinationFolderPath = Path.Combine(SourceFolderPath, "converted");
            }
        }
    }

    [RelayCommand]
    private void BrowseDestinationFolder()
    {
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "Select Destination Folder"
        };

        if (dialog.ShowDialog() == true)
        {
            DestinationFolderPath = dialog.FolderName;
            ConvertCommand.NotifyCanExecuteChanged();
        }
    }

    /// <summary>
    /// Loads all video files from the source folder
    /// </summary>
    private void LoadVideoFiles()
    {
        VideoFiles.Clear();

        if (string.IsNullOrEmpty(SourceFolderPath) || !Directory.Exists(SourceFolderPath))
        {
            UpdateVideoCount();
            return;
        }

        try
        {
            var files = Directory.GetFiles(SourceFolderPath)
                .Where(f => VideoExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
                .OrderBy(f => f)
                .ToList();

            foreach (var file in files)
            {
                var fileInfo = new FileInfo(file);
                VideoFiles.Add(new VideoFileItem
                {
                    FileName = Path.GetFileName(file),
                    FilePath = file,
                    FileSize = FormatFileSize(fileInfo.Length),
                    Status = VideoConversionStatus.Pending,
                    StatusText = "Pending"
                });
            }

            // Show message if no videos found
            if (files.Count == 0)
            {
                StatusMessage = "No video files found in the selected folder";
                ShowNotification(
                    "No Videos Found",
                    $"Supported formats: {string.Join(", ", VideoExtensions.Select(e => e.TrimStart('.').ToUpper()))}",
                    "Warning");
            }
            else
            {
                StatusMessage = $"Found {files.Count} video(s) ready for conversion";
                IsNotificationVisible = false;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading video files: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        UpdateVideoCount();
    }

    /// <summary>
    /// Updates the video count text
    /// </summary>
    private void UpdateVideoCount()
    {
        var count = VideoFiles.Count;
        VideoCountText = count == 1 ? "1 video found" : $"{count} videos found";
        IsVideoListEmpty = count == 0;
        
        // Notify the Convert command to re-evaluate CanExecute
        ConvertCommand.NotifyCanExecuteChanged();
    }

    /// <summary>
    /// Formats file size to human readable format
    /// </summary>
    private static string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB" };
        int order = 0;
        double size = bytes;
        while (size >= 1024 && order < sizes.Length - 1)
        {
            order++;
            size /= 1024;
        }
        return $"{size:0.##} {sizes[order]}";
    }

    [RelayCommand(CanExecute = nameof(CanConvert))]
    private async Task ConvertAsync()
    {
        if (!ValidateInputs())
            return;

        try
        {
            IsConverting = true;
            IsNotificationVisible = false;
            OverallProgressPercentage = 0;
            _currentVideoIndex = 0;
            _completedCount = 0;
            _failedCount = 0;
            _skippedCount = 0;
            _failedVideos.Clear();
            _skippedVideos.Clear();

            // Create cancellation token
            _cancellationTokenSource = new CancellationTokenSource();

            // Ensure destination folder exists
            if (!Directory.Exists(DestinationFolderPath))
            {
                Directory.CreateDirectory(DestinationFolderPath);
            }

            // Reset all video statuses
            foreach (var video in VideoFiles)
            {
                video.Status = VideoConversionStatus.Pending;
                video.StatusText = "Pending";
                video.Progress = 0;
            }

            // Create settings from current values
            var settings = new ConversionSettings
            {
                Width = Width,
                Height = Height,
                FrameRate = FrameRate,
                VideoCodec = VideoCodec,
                VideoBitrate = VideoBitrate,
                AudioMode = AudioMode,
                AudioBitrate = AudioBitrate
            };

            // Save settings for next time
            _settingsService.SaveSettings(settings);

            // Convert videos one by one
            for (int i = 0; i < VideoFiles.Count; i++)
            {
                if (_cancellationTokenSource.Token.IsCancellationRequested)
                    break;

                _currentVideoIndex = i;
                var video = VideoFiles[i];

                // Build output path
                var outputPath = Path.Combine(DestinationFolderPath, video.OutputFileName);

                // Check if file already exists in destination
                if (File.Exists(outputPath))
                {
                    video.Status = VideoConversionStatus.AlreadyExists;
                    video.StatusText = "Already exists";
                    video.Progress = 100;
                    _skippedCount++;
                    _skippedVideos.Add(video);
                    
                    // Update overall progress
                    OverallProgressPercentage = ((i + 1) * 100.0) / VideoFiles.Count;
                    StatusMessage = $"Skipped {video.FileName} (already exists)";
                    continue;
                }

                try
                {
                    video.Status = VideoConversionStatus.Converting;
                    video.StatusText = "Converting...";
                    video.Progress = 0;

                    StatusMessage = $"Converting {i + 1} of {VideoFiles.Count}: {video.FileName}";

                    // Start conversion
                    await _converterService.ConvertVideoAsync(
                        video.FilePath,
                        outputPath,
                        settings,
                        _cancellationTokenSource.Token);

                    // Note: OnConversionCompleted will update the status
                }
                catch (OperationCanceledException)
                {
                    video.Status = VideoConversionStatus.Skipped;
                    video.StatusText = "Cancelled";
                    
                    // Mark remaining videos as skipped
                    for (int j = i + 1; j < VideoFiles.Count; j++)
                    {
                        VideoFiles[j].Status = VideoConversionStatus.Skipped;
                        VideoFiles[j].StatusText = "Skipped";
                    }
                    break;
                }
                catch (Exception ex)
                {
                    video.Status = VideoConversionStatus.Failed;
                    video.StatusText = "Failed";
                    video.ErrorMessage = ex.Message;
                    video.HasError = true;
                    _failedCount++;
                    _failedVideos.Add(video);
                    // Continue with next video
                }
            }

            // Final status update
            UpdateFinalStatus();
        }
        catch (Exception ex)
        {
            StatusMessage = "Batch conversion failed";
            MessageBox.Show($"Error during batch conversion: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsConverting = false;
            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = null;
        }
    }

    /// <summary>
    /// Updates the final status message after batch conversion
    /// </summary>
    private void UpdateFinalStatus()
    {
        string failedDetails = BuildFailedVideosReport();
        string skippedDetails = BuildSkippedVideosReport();
        string allDetails = CombineDetails(failedDetails, skippedDetails);

        if (_cancellationTokenSource?.Token.IsCancellationRequested == true)
        {
            StatusMessage = $"Conversion cancelled. Completed: {_completedCount}, Failed: {_failedCount}, Skipped: {_skippedCount}";
            
            ShowNotification(
                "Conversion Cancelled",
                BuildSummaryMessage(),
                "Warning",
                string.IsNullOrEmpty(allDetails) ? null : allDetails,
                _completedCount > 0);
        }
        else
        {
            OverallProgressPercentage = 100;
            StatusMessage = $"Batch conversion completed! Successful: {_completedCount}, Failed: {_failedCount}, Skipped: {_skippedCount}";

            if (_failedCount > 0)
            {
                ShowNotification(
                    "Conversion Completed with Errors",
                    BuildSummaryMessage(),
                    "Warning",
                    allDetails,
                    true);
            }
            else if (_skippedCount > 0 && _completedCount == 0)
            {
                ShowNotification(
                    "All Videos Already Exist",
                    $"All {_skippedCount} video(s) already exist in the destination folder",
                    "Warning",
                    skippedDetails,
                    true);
            }
            else if (_skippedCount > 0)
            {
                ShowNotification(
                    "Conversion Completed",
                    BuildSummaryMessage(),
                    "Success",
                    skippedDetails,
                    true);
            }
            else
            {
                ShowNotification(
                    "Conversion Completed Successfully!",
                    $"All {_completedCount} video(s) converted successfully",
                    "Success",
                    null,
                    true);
            }
        }
    }

    /// <summary>
    /// Builds a summary message with counts
    /// </summary>
    private string BuildSummaryMessage()
    {
        var parts = new List<string>();
        if (_completedCount > 0) parts.Add($"Converted: {_completedCount}");
        if (_skippedCount > 0) parts.Add($"Skipped: {_skippedCount}");
        if (_failedCount > 0) parts.Add($"Failed: {_failedCount}");
        return string.Join(" • ", parts);
    }

    /// <summary>
    /// Combines failed and skipped details
    /// </summary>
    private static string CombineDetails(string failedDetails, string skippedDetails)
    {
        if (string.IsNullOrEmpty(failedDetails) && string.IsNullOrEmpty(skippedDetails))
            return string.Empty;
        if (string.IsNullOrEmpty(failedDetails))
            return skippedDetails;
        if (string.IsNullOrEmpty(skippedDetails))
            return failedDetails;
        return $"{failedDetails}\n\n{skippedDetails}";
    }

    /// <summary>
    /// Builds a report of failed videos with their error messages
    /// </summary>
    private string BuildFailedVideosReport()
    {
        if (_failedVideos.Count == 0)
            return string.Empty;

        var report = new System.Text.StringBuilder();
        report.AppendLine("Failed videos:");

        foreach (var video in _failedVideos)
        {
            var errorMsg = !string.IsNullOrEmpty(video.ErrorMessage) 
                ? $" — {video.ErrorMessage}" 
                : "";
            report.AppendLine($"• {video.FileName}{errorMsg}");
        }

        return report.ToString().TrimEnd();
    }

    /// <summary>
    /// Builds a report of skipped videos (already exist)
    /// </summary>
    private string BuildSkippedVideosReport()
    {
        if (_skippedVideos.Count == 0)
            return string.Empty;

        var report = new System.Text.StringBuilder();
        report.AppendLine("Skipped (already exist):");

        foreach (var video in _skippedVideos)
        {
            report.AppendLine($"• {video.FileName}");
        }

        return report.ToString().TrimEnd();
    }

    [RelayCommand(CanExecute = nameof(CanCancel))]
    private void Cancel()
    {
        _cancellationTokenSource?.Cancel();
        StatusMessage = "Cancelling...";
    }

    [RelayCommand]
    private void DismissNotification()
    {
        IsNotificationVisible = false;
    }

    [RelayCommand]
    private void OpenOutputFolder()
    {
        if (!string.IsNullOrEmpty(DestinationFolderPath) && Directory.Exists(DestinationFolderPath))
        {
            System.Diagnostics.Process.Start("explorer.exe", DestinationFolderPath);
        }
    }

    /// <summary>
    /// Shows a notification banner
    /// </summary>
    private void ShowNotification(string title, string message, string type, string? details = null, bool showOpenFolder = false)
    {
        NotificationTitle = title;
        NotificationMessage = message;
        NotificationType = type;
        NotificationDetails = details ?? string.Empty;
        HasNotificationDetails = !string.IsNullOrEmpty(details);
        ShowOpenFolderButton = showOpenFolder;
        IsNotificationVisible = true;
    }

    [RelayCommand]
    private void ResetToDefaults()
    {
        var defaults = ConversionSettings.GetDefault();
        SelectedResolution = GetResolutionString(defaults.Width, defaults.Height);
        FrameRate = defaults.FrameRate;
        VideoCodec = defaults.VideoCodec;
        VideoBitrate = defaults.VideoBitrate;
        AudioMode = defaults.AudioMode;
        AudioBitrate = defaults.AudioBitrate;

        _settingsService.SaveSettings(defaults);
        StatusMessage = "Settings reset to defaults";
    }

    /// <summary>
    /// Gets the resolution string from width and height values
    /// </summary>
    private static string GetResolutionString(int width, int height)
    {
        foreach (var option in ResolutionOptions)
        {
            if (option.Value.Width == width && option.Value.Height == height)
                return option.Key;
        }
        // Default to Audi MMI resolution if not found
        return "720 x 480 (SD - Audi MMI)";
    }

    private bool CanConvert() => !IsConverting && VideoFiles.Count > 0 && !string.IsNullOrEmpty(DestinationFolderPath);

    private bool CanCancel() => IsConverting;

    private bool ValidateInputs()
    {
        if (string.IsNullOrEmpty(SourceFolderPath))
        {
            ShowNotification("Validation Error", "Please select a source folder.", "Error");
            return false;
        }

        if (!Directory.Exists(SourceFolderPath))
        {
            ShowNotification("Validation Error", "The selected source folder does not exist.", "Error");
            return false;
        }

        if (VideoFiles.Count == 0)
        {
            ShowNotification("Validation Error", "No video files found in the source folder.", "Error");
            return false;
        }

        if (string.IsNullOrEmpty(DestinationFolderPath))
        {
            ShowNotification("Validation Error", "Please select a destination folder.", "Error");
            return false;
        }

        // Check if source and destination folders are the same
        var sourcePath = Path.GetFullPath(SourceFolderPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var destPath = Path.GetFullPath(DestinationFolderPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        
        if (string.Equals(sourcePath, destPath, StringComparison.OrdinalIgnoreCase))
        {
            ShowNotification("Validation Error", "Source and destination folders cannot be the same. The converted files would overwrite the originals.", "Error");
            return false;
        }

        return true;
    }

    private void LoadSettings()
    {
        var settings = _settingsService.LoadSettings();
        SelectedResolution = GetResolutionString(settings.Width, settings.Height);
        FrameRate = settings.FrameRate;
        VideoCodec = settings.VideoCodec;
        VideoBitrate = settings.VideoBitrate;
        AudioMode = settings.AudioMode;
        AudioBitrate = settings.AudioBitrate;
    }

    private void OnProgressChanged(object? sender, ConversionProgressEventArgs e)
    {
        // Update on UI thread
        Application.Current.Dispatcher.Invoke(() =>
        {
            // Update current video progress
            if (_currentVideoIndex >= 0 && _currentVideoIndex < VideoFiles.Count)
            {
                var currentVideo = VideoFiles[_currentVideoIndex];
                currentVideo.Progress = e.Percentage;
                currentVideo.StatusText = $"{e.Percentage:F0}%";
            }

            // Calculate overall progress
            double completedVideosProgress = _currentVideoIndex * 100.0;
            double currentVideoProgress = e.Percentage;
            OverallProgressPercentage = (completedVideosProgress + currentVideoProgress) / VideoFiles.Count;
        });
    }

    private void OnConversionCompleted(object? sender, ConversionCompletedEventArgs e)
    {
        // Update on UI thread
        Application.Current.Dispatcher.Invoke(() =>
        {
            if (_currentVideoIndex >= 0 && _currentVideoIndex < VideoFiles.Count)
            {
                var currentVideo = VideoFiles[_currentVideoIndex];
                
                if (e.Success)
                {
                    currentVideo.Status = VideoConversionStatus.Completed;
                    currentVideo.StatusText = "Completed";
                    currentVideo.Progress = 100;
                    currentVideo.HasError = false;
                    currentVideo.ErrorMessage = string.Empty;
                    _completedCount++;
                }
                else
                {
                    currentVideo.Status = VideoConversionStatus.Failed;
                    currentVideo.StatusText = "Failed";
                    currentVideo.HasError = true;
                    currentVideo.ErrorMessage = e.ErrorMessage ?? "Unknown error occurred";
                    _failedCount++;
                    
                    // Add to failed list if not already added
                    if (!_failedVideos.Contains(currentVideo))
                    {
                        _failedVideos.Add(currentVideo);
                    }
                }
            }
        });
    }
}
