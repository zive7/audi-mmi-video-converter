using System.IO;
using System.Windows;
using FFMpegCore;

namespace AudiMMIVideoConverter;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Configure FFmpeg binary location
        var ffmpegPath = Path.Combine(AppContext.BaseDirectory, "FFmpeg");
        GlobalFFOptions.Configure(options =>
        {
            options.BinaryFolder = ffmpegPath;
        });

        // Check if FFmpeg exists
        var ffmpegExe = Path.Combine(ffmpegPath, "ffmpeg.exe");
        if (!File.Exists(ffmpegExe))
        {
            MessageBox.Show(
                "FFmpeg binaries not found!\n\n" +
                "Please download FFmpeg and place ffmpeg.exe and ffprobe.exe in the FFmpeg folder.\n\n" +
                "See README.md for instructions.",
                "FFmpeg Not Found",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }
}

