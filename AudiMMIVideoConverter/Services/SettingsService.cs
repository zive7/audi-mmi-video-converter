using System.IO;
using System.Text.Json;
using AudiMMIVideoConverter.Models;

namespace AudiMMIVideoConverter.Services;

/// <summary>
/// Service for persisting and loading user settings
/// </summary>
public class SettingsService
{
    private readonly string _settingsFilePath;
    private const string SettingsFileName = "settings.json";

    public SettingsService()
    {
        // Store settings in AppData\Local\AudiMMIVideoConverter
        var appDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AudiMMIVideoConverter");

        Directory.CreateDirectory(appDataFolder);
        _settingsFilePath = Path.Combine(appDataFolder, SettingsFileName);
    }

    /// <summary>
    /// Loads settings from disk, or returns default settings if file doesn't exist
    /// </summary>
    public ConversionSettings LoadSettings()
    {
        try
        {
            if (File.Exists(_settingsFilePath))
            {
                var json = File.ReadAllText(_settingsFilePath);
                var settings = JsonSerializer.Deserialize<ConversionSettings>(json);
                return settings ?? ConversionSettings.GetDefault();
            }
        }
        catch (Exception ex)
        {
            // Log error if needed, but return defaults
            System.Diagnostics.Debug.WriteLine($"Error loading settings: {ex.Message}");
        }

        return ConversionSettings.GetDefault();
    }

    /// <summary>
    /// Saves settings to disk
    /// </summary>
    public void SaveSettings(ConversionSettings settings)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(settings, options);
            File.WriteAllText(_settingsFilePath, json);
        }
        catch (Exception ex)
        {
            // Log error if needed
            System.Diagnostics.Debug.WriteLine($"Error saving settings: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Resets settings to default values
    /// </summary>
    public ConversionSettings ResetToDefaults()
    {
        var defaultSettings = ConversionSettings.GetDefault();
        SaveSettings(defaultSettings);
        return defaultSettings;
    }
}
