// <copyright file="LicenseGenerationViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.ViewModel
{
    using System.Collections.ObjectModel;
    using System.Text;
    using System.Text.Json;
    using CommunityToolkit.Maui.Storage;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.LicenseLib.Services;
    using LibraryTen.LicenseTool.Model;
    using LibraryTen.LicenseTool.Repositories;

    /// <summary>
    /// Defines the <see cref="LicenseGenerationViewModel" />.
    /// </summary>
    [QueryProperty(nameof(CustomerId), "id")]
    public partial class LicenseGenerationViewModel : ObservableObject, IQueryAttributable
    {
        #region Constants

        // Developer-only secret

        /// <summary>
        /// Defines the SecretKey.
        /// </summary>
        private const string SecretKey = "<YOUR_REAL_SECRET_KEY>";

        #endregion

        #region Fields

        /// <summary>
        /// Defines the CachedJsonSerializerOptions.
        /// </summary>
        private static readonly JsonSerializerOptions CachedJsonSerializerOptions = new JsonSerializerOptions { WriteIndented = true };

        /// <summary>
        /// Defines the customerRepo.
        /// </summary>
        private readonly CustomerRepository customerRepo;

        /// <summary>
        /// Defines the historyRepo.
        /// </summary>
        private readonly GeneratedLicenseRepository historyRepo;

        /// <summary>
        /// Defines the customerId.
        /// </summary>
        [ObservableProperty]
        private int customerId;

        /// <summary>
        /// Defines the expiryDate.
        /// </summary>
        [ObservableProperty]
        private DateTime expiryDate = DateTime.Today.AddYears(1);

        /// <summary>
        /// Defines the selectedCustomer.
        /// </summary>
        [ObservableProperty]
        private Customer? selectedCustomer;

        /// <summary>
        /// Defines the statusMessage.
        /// </summary>
        [ObservableProperty]
        private string? statusMessage;

        /// <summary>
        /// Defines the useSaveDialog.
        /// </summary>
        [ObservableProperty]
        private bool useSaveDialog = true;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseGenerationViewModel"/> class.
        /// </summary>
        /// <param name="customerRepository">The customerRepository<see cref="CustomerRepository"/>.</param>
        /// <param name="generatedLicenseRepository">The generatedLicenseRepository<see cref="GeneratedLicenseRepository"/>.</param>
        public LicenseGenerationViewModel(
            CustomerRepository customerRepository,
            GeneratedLicenseRepository generatedLicenseRepository)
        {
            this.customerRepo = customerRepository;
            this.historyRepo = generatedLicenseRepository;

            _ = this.LoadCustomersAsync();
        }

        #endregion

        #region Properties

        // -------------------------------
        // Observable Properties
        // -------------------------------

        /// <summary>
        /// Gets the Customers.
        /// </summary>
        public ObservableCollection<Customer> Customers { get; } = new();

        #endregion

        #region Methods

        /// <summary>
        /// The ApplyQueryAttributes.
        /// </summary>
        /// <param name="query">The query<see cref="IDictionary{string, object}"/>.</param>
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            //if (query.TryGetValue("id", out var idObj))
            //{
            //    if (idObj is string idString && int.TryParse(idString, out int id))
            //    {
            //        this.CustomerId = id;
            //    }

            //    if (idObj is int idInt)
            //    {
            //        this.CustomerId = idInt;
            //    }
            //}
        }

        // -------------------------------
        // Load Customers from SQLite
        // -------------------------------

        /// <summary>
        /// The LoadCustomersAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        public async Task LoadCustomersAsync()
        {
            //Customers.Clear();
            //foreach (var c in await customerRepo.GetAllAsync())
            //    Customers.Add(c);

            this.Customers.Clear();
            var list = await this.customerRepo.GetAllAsync();

            foreach (var c in list)
            {
                this.Customers.Add(c);
            }

            // ✅ After loading, try selecting based on CustomerId
            //if (this.CustomerId > 0)
            //{
            //    this.SelectedCustomer = this.Customers.FirstOrDefault(c => c.Id == this.CustomerId);
            //}
            // ✅ Select customer AFTER loading finishes (correct timing)
            if (this.CustomerId > 0)
            {
                var customer = this.Customers.FirstOrDefault(c => c.Id == this.CustomerId);
                if (customer != null)
                {
                    this.SelectedCustomer = customer;

                    // Apply customer's default expiry automatically
                    this.ExpiryDate = DateTime.Today.AddMonths(customer.DefaultExpiryMonths);
                }
            }
        }

        // -------------------------------
        // Generate License Logic (IDENTICAL to LicensePageViewModel)
        // -------------------------------

        /// <summary>
        /// The GenerateLicenseAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        [RelayCommand]
        private async Task GenerateLicenseAsync()
        {
            try
            {
                if (this.SelectedCustomer == null)
                {
                    this.StatusMessage = "Please select a customer.";
                    return;
                }

                // Construct the license model
                var license = new LicenseLib.Model.LicenseModel
                {
                    CustomerName = this.SelectedCustomer.Name,
                    ExpiryDate = this.ExpiryDate,
                };

                // generate signature (same method as LicensePageViewModel)
                license.Signature = LicenseValidator.GenerateSignature(
                    license.CustomerName,
                    SecretKey,
                    license.ExpiryDate);

                // JSON serialization
                var json = JsonSerializer.Serialize(license, CachedJsonSerializerOptions);
                var fileName = $"{this.SelectedCustomer.Name.Replace(" ", "_")}_license.json";
                var jsonBytes = Encoding.UTF8.GetBytes(json);

                string finalPath;

                // -------------------------------------------------------
                // OPTION A: Save As Dialog (same as LicensePageViewModel)
                // -------------------------------------------------------
                if (this.UseSaveDialog)
                {
                    var result = await FileSaver.Default.SaveAsync(
                        fileName,
                        new MemoryStream(jsonBytes));

                    if (!result.IsSuccessful)
                    {
                        this.StatusMessage = "❌ Save canceled or failed.";
                        return;
                    }

                    finalPath = result.FilePath;
                    this.StatusMessage = $"✅ License saved to:\n{finalPath}";
                }
                else
                {
                    // -------------------------------------------------------
                    // OPTION B: Auto-save to Downloads (same as LicensePageViewModel)
                    // -------------------------------------------------------
                    var downloadsFolder = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                        "Downloads");

                    _ = Directory.CreateDirectory(downloadsFolder);

                    finalPath = Path.Combine(downloadsFolder, fileName);

                    await File.WriteAllBytesAsync(finalPath, jsonBytes);

                    this.StatusMessage = $"✅ License auto-saved to Downloads:\n{finalPath}";
                }

                // -------------------------------------------------------
                // Save metadata in SQLite
                // -------------------------------------------------------
                _ = await this.historyRepo.InsertAsync(new GeneratedLicense
                {
                    CustomerId = this.SelectedCustomer.Id,
                    ExpiryDate = license.ExpiryDate.ToString("O"),
                    LicenseFilePath = finalPath,
                    CreatedAt = DateTime.UtcNow.ToString("O"),
                });
            }
            catch (Exception ex)
            {
                this.StatusMessage = $"❌ Error: {ex.Message}";
            }
        }

        /// <summary>
        /// The LoadSelectedCustomerAsync.
        /// </summary>
        /// <param name="id">The id<see cref="int"/>.</param>
        /// <returns>The <see cref="Task"/>.</returns>
        private async Task LoadSelectedCustomerAsync(int id)
        {
            var customer = await this.customerRepo.GetAsync(id);
            if (customer != null)
            {
                this.SelectedCustomer = customer;
            }
        }

        /// <summary>
        /// The OnCustomerIdChanged.
        /// </summary>
        /// <param name="value">The value<see cref="int"/>.</param>
        partial void OnCustomerIdChanged(int value)
        {
        }

        /// <summary>
        /// The OnSelectedCustomerChanged.
        /// </summary>
        /// <param name="value">The value<see cref="Customer?"/>.</param>
        partial void OnSelectedCustomerChanged(Customer? value)
        {
            if (value != null)
            {
                // Default expiration from DB
                ExpiryDate = DateTime.Today.AddMonths(value.DefaultExpiryMonths);
            }
        }

        #endregion
    }
}
