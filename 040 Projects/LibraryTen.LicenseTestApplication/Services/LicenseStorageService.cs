// <copyright file="LicenseStorageService.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.Services
{
    using System.Text.Json;
    using LibraryTen.LicenseTestApplication.ViewModel;
    using LibraryTen.LicenseLib.Model;
    using LibraryTen.LicenseLib.Services;

    public class LicenseStorageService
    {
        #region Constants

        private const string CompanyNameStorageKey = "CompanyName";

        private const string LicenseFileName = "license.json";

        private const string SecretKeyStorageKey = "SecretKey";

        #endregion

        #region Fields

        private static LicenseStorageService? current;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1401:Fields should be private", Justification = "<Pending>")]
        private readonly string licensePath =
            Path.Combine(FileSystem.AppDataDirectory, LicenseFileName);

        #endregion

        #region Constructors

        private LicenseStorageService()
        {
        }

        #endregion

        #region Properties

        public static LicenseStorageService Current => current ??= new LicenseStorageService();

        public static bool CurrentLicenseIsValid { get; set; } = false;

        public string LicensePath => this.licensePath;

        #endregion

        #region Methods

        public async Task EnsureDefaultLicenseInstalledAsync()
        {
            if (File.Exists(this.LicensePath))
            {
                return; // License already exists
            }

            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("default_license.json");

                using var reader = new StreamReader(stream);
                string json = await reader.ReadToEndAsync();

                // Write to app's license path
                await File.WriteAllTextAsync(this.LicensePath, json);

                // We DO NOT set CurrentLicenseIsValid here.
                // Validation workflow will evaluate it normally.
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error installing default license: " + ex.Message);
            }
        }

        public Task<string?> GetCompanyNameAsync()
            => SecureStorage.GetAsync(CompanyNameStorageKey);

        public Task<string?> GetSecretKeyAsync()
            => SecureStorage.GetAsync(SecretKeyStorageKey);

        public async Task InvalidateLicenseAsync()
        {
            CurrentLicenseIsValid = false;

            // Delete license.json
            if (File.Exists(this.LicensePath))
            {
                File.Delete(this.LicensePath);
            }

            //// Remove company name and key
            // _ = SecureStorage.Remove("CompanyName");
            // _ = SecureStorage.Remove("SecretKey");

            _ = SecureStorage.Remove(CompanyNameStorageKey);
            _ = SecureStorage.Remove(SecretKeyStorageKey);

            // Notify globally
            LicensingEvents.RaiseLicenseUpdated();

            // For safety, wait a moment
            await Task.Delay(10);
        }

        public Task<bool> LicenseFileExistsAsync()
    => Task.FromResult(File.Exists(this.LicensePath));

        public async Task<LicenseModel?> LoadLicenseAsync()
        {
            if (!File.Exists(this.LicensePath))
            {
                return null;
            }

            try
            {
                var json = await File.ReadAllTextAsync(this.LicensePath);
                return JsonSerializer.Deserialize<LicenseModel>(json);
            }
            catch
            {
                CurrentLicenseIsValid = false;
                return null;
            }
        }

        public Task SaveCompanyNameAsync(string name)
            => SecureStorage.SetAsync(CompanyNameStorageKey, name);

        public async Task SaveLicenseAsync(LicenseModel model)
        {
            CurrentLicenseIsValid = true;

            if (model == null)
            {
                await this.InvalidateLicenseAsync();
                return;
            }

            var json = JsonSerializer.Serialize(model, new JsonSerializerOptions
            {
                WriteIndented = true,
            });

            await File.WriteAllTextAsync(this.LicensePath, json);
        }

        public Task SaveSecretKeyAsync(string key)
    => SecureStorage.SetAsync(SecretKeyStorageKey, key);

        public async Task<bool> ValidateStoredLicenseAsync()
        {
            var license = await this.LoadLicenseAsync();
            if (license is null)
            {
                return false;
            }

            var secretKey = await SecureStorage.GetAsync(SecretKeyStorageKey);
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                return false;
            }
            var result = LicenseValidator.ValidateLicense(license, secretKey);
            CurrentLicenseIsValid = result;

            if (result)
            {
                // --- NEW PART BEGIN ---
                // If no company name stored yet, set default trial user name
                var storedName = await SecureStorage.GetAsync("CompanyName");
                if (string.IsNullOrWhiteSpace(storedName))
                {
                    await SecureStorage.SetAsync("CompanyName", "Test User");
                }
                // --- NEW PART END ---
            }
            return result;
        }

        #endregion
    }

    //public class LicenseStorageService
    //{
    //    private const string LicenseFileName = "license.json";
    //    private const string SecretKeyStorageKey = "SecretKey";

    //    private readonly string licensePath =
    //        Path.Combine(FileSystem.AppDataDirectory, LicenseFileName);

    //    public async Task<bool> LicenseFileExistsAsync()
    //    {
    //        return File.Exists(licensePath);
    //    }

    //    public async Task SaveLicenseAsync(LicenseModel model)
    //    {
    //        var json = JsonSerializer.Serialize(model, new JsonSerializerOptions
    //        {
    //            WriteIndented = true
    //        });

    //        await File.WriteAllTextAsync(licensePath, json);
    //    }

    //    public async Task<LicenseModel?> LoadLicenseAsync()
    //    {
    //        if (!File.Exists(licensePath))
    //            return null;

    //        try
    //        {
    //            var json = await File.ReadAllTextAsync(licensePath);
    //            return JsonSerializer.Deserialize<LicenseModel>(json);
    //        }
    //        catch
    //        {
    //            return null;
    //        }
    //    }

    //    public async Task<bool> ValidateStoredLicenseAsync()
    //    {
    //        var license = await LoadLicenseAsync();
    //        if (license is null)
    //            return false;

    //        var secretKey = await SecureStorage.GetAsync(SecretKeyStorageKey);
    //        if (string.IsNullOrWhiteSpace(secretKey))
    //            return false;

    //        return LicenseValidator.ValidateLicense(license, secretKey);
    //    }

    //    public Task SaveSecretKeyAsync(string key)
    //    {
    //        return SecureStorage.SetAsync(SecretKeyStorageKey, key);
    //    }

    //    public Task<string?> GetSecretKeyAsync()
    //    {
    //        return SecureStorage.GetAsync(SecretKeyStorageKey);
    //    }
    //}
}
