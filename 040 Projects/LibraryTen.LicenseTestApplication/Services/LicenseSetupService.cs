using Library.LicenseLib.Model;
using Library.LicenseLib.Services;
using Library.LicenseTestApplication.ViewModel;
using System.Text.Json;

namespace Library.LicenseTestApplication.Services;

public class LicenseSetupService
{
    private readonly LicenseStorageService _storage = LicenseStorageService.Current;

    private const string DeveloperSecretKey = "<YOUR_REAL_SECRET_KEY>";

    public string? LastError { get; private set; }

    // ----------------------------------------------------------------------
    // Called by the ViewModel after user enters CompanyName
    // ----------------------------------------------------------------------
    public async Task EnsureCompanyAndKeySavedAsync(string companyName)
    {
        if (!string.IsNullOrWhiteSpace(companyName))
        {
            await _storage.SaveCompanyNameAsync(companyName);
            await _storage.SaveSecretKeyAsync(DeveloperSecretKey);
        }
    }

    // ----------------------------------------------------------------------
    // Import + Validate + Save License
    // ----------------------------------------------------------------------
    public async Task<bool> TryImportLicenseFileAsync(string filePath)
    {
        LastError = null;

        try
        {
            if (!File.Exists(filePath))
            {
                LastError = "License file not found.";
                return await InvalidateAndFail();
            }

            var json = await File.ReadAllTextAsync(filePath);
            var license = JsonSerializer.Deserialize<LicenseModel>(json);

            if (license == null)
            {
                LastError = "Invalid license file format.";
                return await InvalidateAndFail();
            }

            // Stored values
            var storedCompany = await _storage.GetCompanyNameAsync();
            var secretKey = await _storage.GetSecretKeyAsync();

            // Check company name
            if (string.IsNullOrWhiteSpace(storedCompany) ||
                !string.Equals(storedCompany, license.CustomerName, StringComparison.OrdinalIgnoreCase))
            {
                LastError = $"License belongs to '{license.CustomerName}', " +
                            $"but the app is registered to '{storedCompany}'.";
                return await InvalidateAndFail();
            }

            // Check Secret Key
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                LastError = "Missing Secret Key.";
                return await InvalidateAndFail();
            }

            // Validate signature + expiry
            if (!LicenseValidator.ValidateLicense(license, secretKey))
            {
                LastError = "License signature invalid or expired.";
                return await InvalidateAndFail();
            }

            // ✅ Save valid license
            await _storage.SaveLicenseAsync(license);
            LicensingEvents.RaiseLicenseUpdated();
            return true;
        }
        catch (Exception ex)
        {
            LastError = $"Error reading license: {ex.Message}";
            return await InvalidateAndFail();
        }
    }

    // ----------------------------------------------------------------------
    // If anything goes wrong → remove old license + keys + company
    // ----------------------------------------------------------------------
    private async Task<bool> InvalidateAndFail()
    {
        await _storage.InvalidateLicenseAsync();
        return false;
    }
}

