namespace AudiMMIVideoConverter.Models;

/// <summary>
/// Model representing video conversion settings for Audi MMI compatibility
/// </summary>
public class ConversionSettings
{
    /// <summary>
    /// Target video width in pixels
    /// </summary>
    public int Width { get; set; } = 720;

    /// <summary>
    /// Target video height in pixels
    /// </summary>
    public int Height { get; set; } = 480;

    /// <summary>
    /// Target frame rate in frames per second
    /// </summary>
    public int FrameRate { get; set; } = 30;

    /// <summary>
    /// Video codec to use (e.g., "mpeg4", "libx264")
    /// </summary>
    public string VideoCodec { get; set; } = "mpeg4";

    /// <summary>
    /// Video bitrate in kbps (e.g., 2000 for 2000k)
    /// </summary>
    public int VideoBitrate { get; set; } = 2000;

    /// <summary>
    /// Audio handling mode
    /// </summary>
    public AudioMode AudioMode { get; set; } = AudioMode.Copy;

    /// <summary>
    /// Audio bitrate in kbps (used when re-encoding audio)
    /// </summary>
    public int AudioBitrate { get; set; } = 128;

    /// <summary>
    /// Creates a copy of the current settings
    /// </summary>
    public ConversionSettings Clone()
    {
        return new ConversionSettings
        {
            Width = Width,
            Height = Height,
            FrameRate = FrameRate,
            VideoCodec = VideoCodec,
            VideoBitrate = VideoBitrate,
            AudioMode = AudioMode,
            AudioBitrate = AudioBitrate
        };
    }

    /// <summary>
    /// Gets the default Audi MMI settings
    /// </summary>
    public static ConversionSettings GetDefault()
    {
        return new ConversionSettings
        {
            Width = 720,
            Height = 480,
            FrameRate = 30,
            VideoCodec = "mpeg4",
            VideoBitrate = 2000,
            AudioMode = AudioMode.Copy,
            AudioBitrate = 128
        };
    }
}

/// <summary>
/// Audio handling modes for conversion
/// </summary>
public enum AudioMode
{
    /// <summary>
    /// Copy audio stream without re-encoding
    /// </summary>
    Copy,

    /// <summary>
    /// Re-encode audio to AAC
    /// </summary>
    AAC,

    /// <summary>
    /// Remove audio track
    /// </summary>
    Mute
}
