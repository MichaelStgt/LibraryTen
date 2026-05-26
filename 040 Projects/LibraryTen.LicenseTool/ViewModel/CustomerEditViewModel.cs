// <copyright file="CustomerEditViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.ViewModel
{
    using System.Collections.ObjectModel;
    using System.Text.Json;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.LicenseLib.Model;
    using LibraryTen.LicenseTool.Common;
    using LibraryTen.LicenseTool.Model;
    using LibraryTen.LicenseTool.Repositories;
    using LibraryTen.LicenseTool.View;

    /// <summary>
    /// The customer edit view model.
    /// </summary>
    [QueryProperty(nameof(CustomerId), "id")]
    public partial class CustomerEditViewModel : ObservableObject
    {
        #region Fields

        /// <summary>
        /// License repo.
        /// </summary>
        private readonly GeneratedLicenseRepository licenseRepo;

        /// <summary>
        /// The repo.
        /// </summary>
        private readonly CustomerRepository repo;

        /// <summary>
        /// The customer id.
        /// </summary>
        [ObservableProperty]
        private int customerId;

        /// <summary>
        /// The default expiry months.
        /// </summary>
        [ObservableProperty]
        private int defaultExpiryMonths = 12;

        /// <summary>
        /// The email.
        /// </summary>
        [ObservableProperty]
        private string? email;

        // Values from the License File

        /// <summary>
        /// License customer.
        /// </summary>
        [ObservableProperty]
        private string? licenseCustomer;

        /// <summary>
        /// Defines the licenseDetailsExpanded.
        /// </summary>
        [ObservableProperty]
        private bool licenseDetailsExpanded;

        /// <summary>
        /// License expiry.
        /// </summary>
        [ObservableProperty]
        private DateTime? licenseExpiry;

        /// <summary>
        /// License file name.
        /// </summary>
        [ObservableProperty]
        private string? licenseFileName;

        /// <summary>
        /// Defines the licenseHistoryExpanded.
        /// </summary>
        [ObservableProperty]
        private bool licenseHistoryExpanded = false;

        [ObservableProperty]
        private bool licenseHistoryIsVisible = true;

        /// <summary>
        /// License raw json.
        /// </summary>
        [ObservableProperty]
        private string? licenseRawJson;

        /// <summary>
        /// License signature.
        /// </summary>
        [ObservableProperty]
        private string? licenseSignature;

        /// <summary>
        /// Name.
        /// </summary>
        [ObservableProperty]
        private string name = string.Empty;

        /// <summary>
        /// Note.
        /// </summary>
        [ObservableProperty]
        private string? note;

        /// <summary>
        /// The selected license.
        /// </summary>
        [ObservableProperty]
        private GeneratedLicense? selectedLicense;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerEditViewModel"/> class.
        /// </summary>
        /// <param name="r">The R.</param>
        /// <param name="licenseRepository">The license repository.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0290:Use primary constructor", Justification = "<Pending>")]
        public CustomerEditViewModel(
            CustomerRepository r,
            GeneratedLicenseRepository licenseRepository)
        {
            this.repo = r;
            this.licenseRepo = licenseRepository;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the license history.
        /// </summary>
        public ObservableCollection<GeneratedLicense> LicenseHistory { get; } = new();

        #endregion

        #region Methods

        /// <summary>
        /// The CopyJsonAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task CopyJsonAsync()
        {
            if (string.IsNullOrWhiteSpace(this.LicenseRawJson))
            {
                await Shell.Current.DisplayAlert("Error", "No license data loaded.", "OK");
                return;
            }

            await Clipboard.SetTextAsync(this.LicenseRawJson);
            string message = $"{this.LicenseRawJson}{Environment.NewLine} copied to clipboard.";
            await Shell.Current.DisplayAlert("License JSON", message, "OK");
            // await Shell.Current.DisplayAlert("Copied", "License JSON copied to clipboard.", "OK");
        }

        /// <summary>
        /// Navigate to Generate License Page.
        /// </summary>
        /// <returns>A Task.</returns>
        [RelayCommand]
        private async Task GenerateLicenseAsync()
        {
            if (this.CustomerId > 0)
            {
                await Shell.Current.GoToAsync($"{nameof(LicenseGenerationPage)}?id={this.CustomerId}");
            }
        }

        /// <summary>
        /// The LoadAsync.
        /// </summary>
        /// <param name="id">The id.</param>
        /// <returns>A Task.</returns>
        private async Task LoadAsync(int id)
        {
            // Load customer
            var c = await this.repo.GetAsync(id);
            if (c != null)
            {
                this.Name = c.Name;
                this.Email = c.Email;
                this.Note = c.Note;
                this.DefaultExpiryMonths = c.DefaultExpiryMonths;
            }

            // Load license history
            await this.LoadLicenseHistoryAsync();
        }

        /// <summary>
        /// Load license from file asynchronously.
        /// </summary>
        /// <param name="filePath">The file path.</param>
        /// <returns>A Task.</returns>
        private async Task LoadLicenseFromFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                await Shell.Current.DisplayAlert("Error", "License file not found.", "OK");
                // this.LicenseDetailsExpanded = false;
                return;
            }

            try
            {
                var json = await File.ReadAllTextAsync(filePath);
                this.LicenseRawJson = json;

                var model = JsonSerializer.Deserialize<LicenseModel>(json);

                if (model == null)
                {
                    await Shell.Current.DisplayAlert("Error", "Invalid license format.", "OK");
                    // this.LicenseDetailsExpanded = false;
                    return;
                }

                this.LicenseCustomer = model.CustomerName;
                this.LicenseExpiry = model.ExpiryDate;
                this.LicenseSignature = model.Signature;
                this.LicenseFileName = filePath;
                this.LicenseDetailsExpanded = true;
            }
            catch (Exception ex)
            {
                // this.LicenseDetailsExpanded = false;
                await Shell.Current!.DisplayAlert("Error", $"Could not load license: {ex.Message}", "OK");
            }
        }

        //private async Task LoadLicenseHistoryAsync()
        //{
        //    LicenseHistory.Clear();

        //    if (CustomerId == 0)
        //        return;

        //    var list = await licenseRepo.GetForCustomerAsync(CustomerId);

        //    foreach (var item in list)
        //        LicenseHistory.Add(item);
        //}

        /// <summary>
        /// Load license history asynchronously.
        /// </summary>
        /// <returns>A Task.</returns>
        private async Task LoadLicenseHistoryAsync()
        {
            this.LicenseHistory.Clear();

            if (this.CustomerId == 0)
            {
                return;
            }

            var list = await this.licenseRepo.GetForCustomerAsync(this.CustomerId);

            foreach (var item in list)
            {
                this.LicenseHistory.Add(item);
            }

            if (list.Count > 0)
            {
                this.LicenseHistoryExpanded = true;
                this.LicenseHistoryIsVisible = true;
            }
            else
            {
                this.LicenseHistoryIsVisible = false;
            }

            // ✅ Auto-load latest entry if exists
            var latest = list.OrderByDescending(x => x.CreatedAt).FirstOrDefault();
            if (latest != null)
            {
                await this.LoadLicenseFromFileAsync(latest.LicenseFilePath);
            }
        }

        /// <summary>
        /// Open the Open License File asynchronously.
        /// </summary>
        /// <param name="license">The license.</param>
        /// <returns>A Task.</returns>
        [RelayCommand]
        private async Task OpenFileAsync(GeneratedLicense license)
        {
            if (license == null)
            {
                return;
            }

            await this.LoadLicenseFromFileAsync(license.LicenseFilePath);
        }

        /// <summary>
        /// Open the folder asynchronously.
        /// </summary>
        /// <param name="license">The license.</param>
        /// <returns>A Task.</returns>
        [RelayCommand]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "<Pending>")]
        private async Task OpenFolderAsync(GeneratedLicense license)
        {
            if (license == null)
            {
                return;
            }

            var folder = Path.GetDirectoryName(license.LicenseFilePath);

            if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
            {
                await Shell.Current.DisplayAlert("Error", "Folder not found.", "OK");
                return;
            }


            //  TODO: Unmerged change from project 'LibraryTen.LicenseTool (net9.0-android)', Before:
            //            var success = await Common.FolderOpener.OpenFolderAsync(folder);
            //=======
            //            var success = await LibraryTen.LicenseTool.Common.FolderOpener.OpenFolderAsync(folder);
            //>>>>>>> After
            var success = await FolderOpener.OpenFolderAsync(folder);

            if (!success)
            {
                await Shell.Current.DisplayAlert("Error", "Could not open folder.", "OK");
            }
        }

        /// <summary>
        /// Save customer.
        /// </summary>
        /// <returns>A Task.</returns>
        [RelayCommand]
        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(this.Name))
            {
                await Shell.Current.DisplayAlert("Error", "Name is required.", "OK");
                return;
            }

            if (this.CustomerId == 0)
            {
                _ = await this.repo.InsertAsync(new Customer
                {
                    Name = this.Name,
                    Email = this.Email,
                    Note = this.Note,
                    DefaultExpiryMonths = this.DefaultExpiryMonths,
                });
            }
            else
            {
                _ = await this.repo.UpdateAsync(new Customer
                {
                    Id = this.CustomerId,
                    Name = this.Name,
                    Email = this.Email,
                    Note = this.Note,
                    DefaultExpiryMonths = this.DefaultExpiryMonths,
                });
            }

            await Shell.Current.GoToAsync("..");
        }

        // -----------------------------------------------------
        // Load customer when navigating to page
        // -----------------------------------------------------
        /// <summary>
        /// On customer id changed.
        /// </summary>
        /// <param name="value">The value.</param>
        partial void OnCustomerIdChanged(int value)
        {
            if (value > 0)
                _ = LoadAsync(value);
        }

        /// <summary>
        /// On selected license changed.
        /// </summary>
        /// <param name="value">The value.</param>
        partial void OnSelectedLicenseChanged(GeneratedLicense? value)
        {
            if (value != null)
                _ = LoadLicenseFromFileAsync(value.LicenseFilePath);
            SelectedLicense = null; // removes the highlight
        }

        #endregion
    }
}
