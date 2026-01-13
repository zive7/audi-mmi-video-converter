# Audi MMI Video Converter

A Windows desktop application for converting videos to Audi MMI (Multi Media Interface) compatible format. Built with WPF and .NET 8, featuring a modern yellow and black themed UI.

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-8.0-purple.svg)

## Screenshot

![Audi MMI Video Converter App](Resources/audi-mmi-video-converter-app.png)

## Features

### Core Functionality

- **Batch Video Conversion** - Convert multiple videos from a source folder in one operation
- **Folder-Based Workflow** - Select source and destination folders for efficient batch processing
- **Default Settings** - Pre-configured with optimal settings for Audi MMI (720x480, 30fps, MPEG4, 2000k bitrate)
- **Advanced Settings** - Customize resolution, frame rate, video codec, bitrate, and audio handling
- **Settings Persistence** - Your custom settings are automatically saved for next time

### User Experience

- **Real-time Progress Tracking** - Individual video progress bars and overall batch progress
- **Smart Notifications** - Success/warning/error notifications with detailed information
- **Duplicate Detection** - Automatically skips videos that already exist in destination folder
- **Error Handling** - Continues batch conversion even if individual videos fail
- **Cancellation Support** - Cancel ongoing conversions at any time
- **Open Output Folder** - Quick access to converted videos from notification banner
- **Modern UI** - Clean, intuitive interface with Audi-inspired yellow and black theme

### Video Status Indicators

- **Pending** - Video waiting to be converted
- **Converting** - Video currently being processed (with progress percentage)
- **Completed** - Video successfully converted
- **Failed** - Conversion error (hover for details)
- **Skipped** - Video cancelled during batch conversion
- **Already Exists** - Video file already exists in destination folder

## Default Conversion Settings

The application uses the following default settings optimized for Audi MMI:

```text
Resolution: 720x480
Frame Rate: 30 fps
Video Codec: MPEG4
Video Bitrate: 2000 kbps
Audio: Copy (no re-encoding)
```

These settings are based on the FFmpeg command:

```bash
ffmpeg -i input.mp4 -vf scale=720:480 -r 30 -c:v mpeg4 -b:v 2000k -c:a copy output.mp4
```

## Prerequisites

- **Windows 10/11** (64-bit)
- **.NET 8.0 Runtime** - [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)
- **FFmpeg** - See installation instructions below

## FFmpeg Installation

The application requires FFmpeg binaries to function. Follow these steps:

### Option 1: Download Pre-built FFmpeg (Recommended)

1. Download FFmpeg essentials build from: <https://www.gyan.dev/ffmpeg/builds/>
   - Click on **"ffmpeg-release-essentials.zip"**

2. Extract the downloaded ZIP file

3. Copy **ffmpeg.exe** and **ffprobe.exe** from the `bin` folder to:

   ```text
   AudiMMIVideoConverter\FFmpeg\
   ```

### Option 2: Download from Official FFmpeg Website

1. Visit <https://ffmpeg.org/download.html>
2. Click on **"Windows"** under "Get packages & executable files"
3. Download a Windows build (gyan.dev or BtbN builds recommended)
4. Extract and copy **ffmpeg.exe** and **ffprobe.exe** to the `FFmpeg` folder

### Verify Installation

After placing the FFmpeg files, your folder structure should look like:

```text
AudiMMIVideoConverter/
├── AudiMMIVideoConverter.exe
├── FFmpeg/
│   ├── ffmpeg.exe
│   └── ffprobe.exe
└── ... (other files)
```

## Building from Source

### Requirements

- Visual Studio 2022 or later (with .NET desktop development workload)
- .NET 8.0 SDK

### Steps

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd AudiMMIVideoConverterApp
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Build the solution:
   ```bash
   dotnet build --configuration Release
   ```

4. Add FFmpeg binaries to the output folder as described above

5. Run the application:
   ```bash
   dotnet run --project AudiMMIVideoConverter
   ```

## Usage

### Basic Workflow

1. **Select Source Folder**
   - Click "Browse..." next to "Source Folder"
   - Choose the folder containing your video files
   - The app will automatically scan and list all supported video files
   - Supported formats: MP4, AVI, MKV, MOV, WMV, FLV, WebM, M4V, MPG, MPEG

2. **Select Destination Folder**
   - Click "Browse..." next to "Destination Folder"
   - Choose where you want the converted videos saved
   - If not specified, a "converted" subfolder will be created in the source folder
   - **Important**: Source and destination folders must be different to prevent overwriting originals

3. **Review Video List**
   - View all detected videos with their file sizes
   - Check the video count indicator (e.g., "5 videos found")
   - Each video shows its status icon and current state

4. **Adjust Settings (Optional)**
   - Expand "Advanced Settings" to customize conversion parameters
   - Modify resolution, frame rate, codec, bitrate, or audio settings
   - Click "Reset to Defaults" to restore optimal Audi MMI settings
   - Settings are automatically saved for future sessions

5. **Convert All Videos**
   - Click the "Convert All Videos" button
   - Monitor overall progress bar and individual video progress
   - View real-time status updates for each video
   - Click "Cancel" if you need to stop the batch conversion

6. **Review Results**
   - Check the notification banner for conversion summary
   - See counts for: Converted, Skipped, and Failed videos
   - Click "Open Folder" to view your converted videos
   - Review any error messages for failed conversions

### Output Files

- **Naming Convention**: `[original-name]_AudiMMI.mp4`
- **Example**: `vacation.mp4` → `vacation_AudiMMI.mp4`
- **Duplicate Handling**: Videos with existing output files are automatically skipped

## Advanced Settings

### Resolution

- **Default**: 720x480 (optimal for Audi MMI)
- **Custom**: Enter width and height values

### Frame Rate

- Common values: 24, 25, 30, 60 fps
- **Default**: 30 fps

### Video Codec

- **MPEG4** (default) - Best compatibility with Audi MMI
- **H.264** (libx264) - Alternative codec with better compression
- **H.265** (libx265) - Modern codec with excellent compression
- **Xvid** (libxvid) - Alternative MPEG-4 codec
- **MS MPEG4v2** (msmpeg4v2) - Legacy Microsoft codec

### Video Bitrate

- Range: 1000-5000 kbps
- **Default**: 2000 kbps
- Higher values = better quality but larger file size

### Audio Mode

- **Copy** (default) - Keep original audio without re-encoding (fastest)
- **Re-encode to AAC** - Convert audio to AAC format
- **Mute** - Remove audio track completely

## Supported Input Formats

The application supports most common video formats:

- MP4, AVI, MKV, MOV, WMV, FLV, WebM, M4V, MPG, MPEG
- And many more formats supported by FFmpeg

## Output Format

- **Container**: MP4
- **Video Codec**: MPEG4 (or as configured)
- **Audio Codec**: Copy or AAC (as configured)
- **File naming**: `[original-name]_AudiMMI.mp4`

## Troubleshooting

### "FFmpeg binaries not found" Error

**Solution**: Make sure ffmpeg.exe and ffprobe.exe are in the `FFmpeg` folder next to the application executable.

### Conversion Fails

**Possible causes**:

1. Input file is corrupted or unsupported
2. Insufficient disk space in destination folder
3. FFmpeg binaries are missing or corrupted
4. Source and destination folders are the same

**Solutions**:

- Try a different input file
- Check available disk space
- Re-download and replace FFmpeg binaries
- Ensure source and destination folders are different
- Check the error message in the video list (hover over failed videos)
- Review the notification banner for detailed error information

### Application Won't Start

**Solution**: Ensure .NET 8.0 Runtime is installed. Download from: <https://dotnet.microsoft.com/download/dotnet/8.0>

### Slow Conversion

**Tips**:

- Lower the video bitrate for faster processing
- Use "Copy" audio mode to skip audio re-encoding
- Close other applications to free up system resources
- Convert smaller batches of videos at a time

### Videos Already Exist

**Behavior**: The application automatically skips videos that already exist in the destination folder to prevent overwriting.

**Solution**:

- Delete or rename existing converted files if you want to reconvert them
- Choose a different destination folder
- Review the "Skipped" count in the notification banner

### Batch Conversion Interrupted

**Behavior**: If you cancel a batch conversion:

- Completed videos remain in the destination folder
- The current video being converted is marked as "Skipped"
- Remaining videos are marked as "Skipped"

**Solution**: Simply run the conversion again - already converted videos will be automatically skipped

## Technical Details

### Architecture

- **Framework**: .NET 8.0 WPF
- **Pattern**: MVVM (Model-View-ViewModel)
- **Video Processing**: FFMpegCore library
- **Settings Storage**: JSON in AppData\Local\AudiMMIVideoConverter

### Dependencies

- **FFMpegCore** (5.4.0) - FFmpeg wrapper for .NET
- **CommunityToolkit.Mvvm** (8.4.0) - MVVM helpers

### Project Structure

```text
AudiMMIVideoConverter/
├── Models/              # Data models
├── Services/            # Business logic
├── ViewModels/          # MVVM ViewModels
├── Views/               # XAML views
├── Resources/           # Styles and resources
├── Converters/          # Value converters
└── FFmpeg/              # FFmpeg binaries (user-provided)
```

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

- **FFmpeg** - Multimedia framework (<https://ffmpeg.org/>)
- **FFMpegCore** - .NET wrapper for FFmpeg
- **CommunityToolkit** - MVVM toolkit for .NET

## Support

For issues, questions, or contributions, please open an issue on the project repository.

## Key Features Explained

### Batch Processing

The application is designed for efficient batch conversion:
- Process entire folders of videos in one operation
- Automatic video file detection in source folder
- Sequential processing with individual progress tracking
- Continues processing even if individual videos fail

### Smart Duplicate Handling

Prevents wasted processing time:
- Automatically detects existing converted files
- Skips videos that already exist in destination
- Shows "Already Exists" status with blue indicator
- Allows you to rerun conversions without duplicating work

### Comprehensive Status Tracking

Know exactly what's happening:
- **Overall Progress Bar**: Shows total batch completion percentage
- **Individual Progress**: Each video shows its own conversion progress
- **Status Messages**: Real-time updates on current operation
- **Video Count**: Always visible count of total videos found
- **Color-Coded Icons**: Quick visual status identification

### Notification System

Stay informed about conversion results:
- **Success Notifications**: Green border, shows successful conversion count
- **Warning Notifications**: Yellow border, indicates partial success or skipped files
- **Error Notifications**: Red border, highlights failed conversions
- **Detailed Reports**: Lists all failed and skipped videos with error messages
- **Quick Actions**: "Open Folder" button for immediate access to results

### Flexible Audio Handling

Three audio processing modes:
- **Copy** (Default): Fastest - keeps original audio without re-encoding
- **AAC**: Re-encodes audio to AAC format with configurable bitrate
- **Mute**: Removes audio track completely for video-only output

## Version History

### v1.0.0 (Current Release)

- Batch video conversion from source to destination folders
- Multiple video format support (MP4, AVI, MKV, MOV, WMV, FLV, WebM, M4V, MPG, MPEG)
- Advanced settings with 6 resolution presets and 5 video codec options
- Real-time progress tracking for individual videos and overall batch
- Smart duplicate detection and automatic skipping
- Comprehensive notification system with success/warning/error states
- Settings persistence across sessions
- Cancellation support with graceful handling
- Error reporting with detailed failure information
- Modern yellow/black themed UI with Audi branding
- "Open Folder" quick action in notifications

---

**Note**: This application is not affiliated with or endorsed by Audi AG. Audi and MMI are trademarks of Audi AG.
