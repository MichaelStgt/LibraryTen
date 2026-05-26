// <copyright file="LicenseSetupViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.ViewModel
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.LicenseTestApplication.Services;
    using LibraryTen.LicenseLib.Model;
    using LibraryTen.LicenseLib.Services;
    using System.Text.Json;

    /// <summary>
    /// Defines the <see cref="LicenseSetupViewModel" />.
    /// </summary>
    public partial class LicenseSetupViewModel : ObservableObject
    {
        #region Constants

        /// <summary>
        /// Defines the DeveloperSecretKey.
        /// </summary>
        private const string DeveloperSecretKey = "<YOUR_REAL_SECRET_KEY>";

        #endregion

        #region Fields

        ///// <summary>
        ///// Defines the JsonFileType.
        ///// </summary>
        // [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.NamingRules", "SA1306:Field names should begin with lower-case letter", Justification = "<Pending>")]
        // private readonly FilePickerFileType JsonFileType = new FilePickerFileType(
        //    new Dictionary<DevicePlatform, IEnumerable<string>>
        //    {
        //        { DevicePlatform.WinUI, new[] { ".json" } },
        //        { DevicePlatform.MacCatalyst, new[] { ".json" } },
        //        { DevicePlatform.iOS, new[] { "public.json" } },
        //        { DevicePlatform.Android, new[] { "application/json" } },
        //    });

        /// <summary>
        /// Defines the companyName.
        /// </summary>
        [NotifyPropertyChangedFor(nameof(CanImportLicense))]
        [ObservableProperty]
        private string companyName = string.Empty;

        /// <summary>
        /// Defines the expirationDate.
        /// </summary>
        [ObservableProperty]
        private DateTime expirationDate = DateTime.Today.AddYears(1);

        /// <summary>
        /// Defines the filePath.
        /// </summary>
        [ObservableProperty]
        private string filePath = string.Empty;

        /// <summary>
        /// Defines the status.
        /// </summary>
        [ObservableProperty]
        private string? status;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseSetupViewModel"/> class.
        /// </summary>
        public LicenseSetupViewModel()
        {
            string fileName = LicenseStorageService.Current.LicensePath;
            this.FilePath = fileName;

            this.Status = $"Current License file:{Environment.NewLine}{fileName}";
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets a value indicating whether CanImportLicense.
        /// </summary>
        public bool CanImportLicense => !string.IsNullOrWhiteSpace(this.CompanyName);

        /// <summary>
        /// Gets the Service.
        /// </summary>
        internal static LicenseStorageService Service => LicenseStorageService.Current;

        #endregion

        #region Methods

        /// <summary>
        /// The EnsureSecretKeySavedAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        private static async Task EnsureSecretKeySavedAsync()
        {
            var existing = await Service.GetSecretKeyAsync();

            if (string.IsNullOrWhiteSpace(existing) || existing != DeveloperSecretKey)
            {
                await Service.SaveSecretKeyAsync(DeveloperSecretKey);
                // await Service.SaveSecretKeyAsync(DeveloperSecretKey);
            }
        }

        /// <summary>
        /// The InvalidateStatus.
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        private async Task<bool> InvalidateStatus()
        {
            // Status = message; // "❌ License invalid. Previous license removed.";

            await Service.InvalidateLicenseAsync();
            await Shell.Current.GoToAsync("//LicenseSetupPage");
            return false;
        }

        /// <summary>
        /// The OnCompanyNameChanged.
        /// </summary>
        /// <param name="value">The value<see cref="string"/>.</param>
        partial void OnCompanyNameChanged(string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                _ = Service.SaveCompanyNameAsync(value);
                // _ = Service.SaveSecretKeyAsync(DeveloperSecretKey);
            }
        }

        /// <summary>
        /// The SaveSecretKeyAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task SaveSecretKeyAsync()
        {
            if (string.IsNullOrWhiteSpace(this.CompanyName))
            {
                this.Status = "Company name is required.";
                return;
            }

            // Developer chooses secret key, user never sees it
            // string secretKey = "<YOUR_REAL_SECRET_KEY>";
            string secretKey = "SuperSecretKey";
            // await licenseService.SaveSecretKeyAsync(secretKey);
            await Service.SaveSecretKeyAsync(secretKey);

            this.Status = "Secret key stored. You can now import the license file.";
        }

        /// <summary>
        /// The SelectLicenseFileAsync.
        /// </summary>
        /// <returns>The <see cref="Task{bool}"/>.</returns>
        [RelayCommand]
        private async Task<bool> SelectLicenseFileAsync()
        {
            if (!this.CanImportLicense)
            {
                this.Status = "Please enter your company name first.";
                return false;
            }

            // Ensure SecretKey is saved
            await EnsureSecretKeySavedAsync();

            // JSON file type for all platforms
            var fileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI,         new[] { ".json" } },
                { DevicePlatform.MacCatalyst,   new[] { ".json" } },
                { DevicePlatform.iOS,           new[] { "public.json" } },
                { DevicePlatform.Android,       new[] { "application/json" } },
            });

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select License File",
                FileTypes = fileType,
            });

            if (result == null)
            {
                this.Status = "No file selected.";
                return false;
            }

            try
            {
                var json = await File.ReadAllTextAsync(result.FullPath);
                var license = JsonSerializer.Deserialize<LicenseModel>(json);

                if (license == null)
                {
                    return await this.InvalidateStatus();
                }

                // CompanyName stored previously
                var storedCompany = await Service.GetCompanyNameAsync();

                if (string.IsNullOrWhiteSpace(storedCompany))
                {
                    return await this.InvalidateStatus();
                }

                // Check company matches the license file
                if (!string.Equals(storedCompany, license.CustomerName, StringComparison.OrdinalIgnoreCase))
                {
                    this.Status = $"❌ License belongs to '{license.CustomerName}', " +
                             $"but you entered '{storedCompany}'.";
                    return await this.InvalidateStatus();
                }

                // Secret Key
                var secretKey = await Service.GetSecretKeyAsync();
                if (string.IsNullOrWhiteSpace(secretKey))
                {
                    return await this.InvalidateStatus();
                }

                // Signature + expiry check
                if (!LicenseValidator.ValidateLicense(license, secretKey))
                {
                    return await this.InvalidateStatus();
                }

                // ✅ All good → Save license
                await Service.SaveLicenseAsync(license);
                LicensingEvents.RaiseLicenseUpdated();

                this.Status = "✅ License validated. App unlocked!";
                await Shell.Current.GoToAsync("//MainPage");

                return true;
            }
            catch (Exception ex)
            {
                this.Status = $"❌ Error reading license: {ex.Message}";
                return await this.InvalidateStatus();
            }
        }

        /// <summary>
        /// The SelectLicenseFileAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1861:Avoid constant arrays as arguments", Justification = "<Pending>")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("CodeQuality", "IDE0079:Remove unnecessary suppression", Justification = "<Pending>")]
        private async Task SelectLicenseFileAsyncX()
        {
            if (string.IsNullOrWhiteSpace(this.CompanyName))
            {
                this.Status = "Please enter your company name first.";

                return;
            }

            // Auto store the SecretKey (only once)
            await LicenseSetupViewModel.EnsureSecretKeySavedAsync();

            // ----- File Picker -----
            var jsonType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI,         new[] { ".json" } },
                { DevicePlatform.MacCatalyst,   new[] { ".json" } },
                { DevicePlatform.iOS,           new[] { "public.json" } },
                { DevicePlatform.Android,       new[] { "application/json" } },
            });

            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select License File",
                FileTypes = jsonType,
            });

            if (result == null)
            {
                this.Status = "No file selected.";
                return;
            }

            try
            {
                var json = await File.ReadAllTextAsync(result.FullPath);
                var license = JsonSerializer.Deserialize<LicenseModel>(json);

                var storedName = await Service.GetCompanyNameAsync();

                if (!string.Equals(storedName, license.CustomerName, StringComparison.OrdinalIgnoreCase))
                {
                    this.Status = $"❌ The license file belongs to '{license.CustomerName}', " +
                             $"but you entered '{storedName}'.";
                    return;
                }

                if (license is null)
                {
                    this.Status = "Invalid license format.";
                    return;
                }

                // Re-load secret key
                var secretKey = await Service.GetSecretKeyAsync();
                if (string.IsNullOrWhiteSpace(secretKey))
                {
                    this.Status = "Internal error: Secret key missing.";
                    return;
                }

                // Validate license
                if (!LicenseValidator.ValidateLicense(license, secretKey))
                {
                    this.Status = "❌ Invalid or expired license.";
                    return;
                }

                // Store license file
                await Service.SaveLicenseAsync(license);
                LicensingEvents.RaiseLicenseUpdated();

                // this.FilePath = result.FullPath;

                this.Status = "✅ License validated. App unlocked!" + Environment.NewLine
                    + this.FilePath;
                await Shell.Current.GoToAsync("//MainPage");
            }
            catch (Exception ex)
            {
                this.Status = $"❌ Error reading license: {ex.Message}";
            }
        }

        #endregion
    }
}
