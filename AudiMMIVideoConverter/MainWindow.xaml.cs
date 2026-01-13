using System.Windows;
using AudiMMIVideoConverter.Services;
using AudiMMIVideoConverter.ViewModels;

namespace AudiMMIVideoConverter;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Initialize services and ViewModel
        var converterService = new VideoConverterService();
        var settingsService = new SettingsService();
        var viewModel = new MainViewModel(converterService, settingsService);

        DataContext = viewModel;
    }
}