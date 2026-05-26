using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Library.LicenseTestApplication.Services;

namespace Library.LicenseTestApplication.ViewModel;

public partial class LicenseSetupViewModel : ObservableObject
{
    private readonly LicenseSetupService _setupService = new LicenseSetupService();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanImportLicense))]
    private string companyName = string.Empty;

    [ObservableProperty]
    private string? status;

    public bool CanImportLicense => !string.IsNullOrWhiteSpace(CompanyName);

    // Save company name and secret key automatically
    partial void OnCompanyNameChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            _ = _setupService.EnsureCompanyAndKeySavedAsync(value);
        }
    }

    // ----------------------------------------------------------------------
    // Import license
    // ----------------------------------------------------------------------
    [RelayCommand]
    private async Task<bool> SelectLicenseFileAsync()
    {
        if (!CanImportLicense)
        {
            Status = "Please enter your company name first.";
            return false;
        }

        // var fileType = FilePickerFileType.Json; // Use your custom JSON type
        // JSON file type for all platforms
        var fileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI,      new[] { ".json" } },
                { DevicePlatform.MacCatalyst,new[] { ".json" } },
                { DevicePlatform.iOS,        new[] { "public.json" } },
                { DevicePlatform.Android,    new[] { "application/json" } },
            });

        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Select License File",
            FileTypes = fileType
        });

        if (result == null)
        {
            Status = "No file selected.";
            return false;
        }

        bool success = await _setupService.TryImportLicenseFileAsync(result.FullPath);

        if (!success)
        {
            Status = _setupService.LastError;
            await Shell.Current.GoToAsync("//LicenseSetupPage");
            return false;
        }

        Status = "✅ License installed. App unlocked.";
        await Shell.Current.GoToAsync("//MainPage");
        return true;
    }
}