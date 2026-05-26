// <copyright file="LicensePageViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.ViewModel
{
    using System.Text;
    using System.Text.Json;
    using System.Windows.Input;
    using CommunityToolkit.Maui.Storage;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.LicenseLib.Services;
    using LibraryTen.LicenseTool.Model;

    /// <summary>
    /// Defines the <see cref="LicensePageViewModel" />.
    /// </summary>
    public partial class LicensePageViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
    {
        #region Fields

        /// <summary>
        /// Defines the customerName.
        /// </summary>
        private string customerName = "John Doe"; // string.Empty;

        /// <summary>
        /// Defines the expiryDate.
        /// </summary>
        private DateTime expiryDate = DateTime.Today.AddYears(1);

        //private string secretKey = "SuperSecretKey"; // string.Empty;

        /// <summary>
        /// Defines the secretKey.
        /// </summary>
        private string secretKey = "<YOUR_REAL_SECRET_KEY>";

        /// <summary>
        /// Defines the statusMessage.
        /// </summary>
        private string? statusMessage;

        // Fix for MVVMTK0045: Replace [ObservableProperty] field with a partial property for WinRT AOT compatibility

        /// <summary>
        /// Defines the useSaveDialog.
        /// </summary>
        private bool useSaveDialog = true;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LicensePageViewModel"/> class.
        /// </summary>
        public LicensePageViewModel()
        {
            this.GenerateLicenseCommand = new AsyncRelayCommand(this.GenerateLicenseAsync);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the CustomerName.
        /// </summary>
        public string CustomerName { get => this.customerName; set => this.SetProperty(ref this.customerName, value); }

        /// <summary>
        /// Gets or sets the ExpiryDate.
        /// </summary>
        public DateTime ExpiryDate { get => this.expiryDate; set => this.SetProperty(ref this.expiryDate, value); }

        /// <summary>
        /// Gets the GenerateLicenseCommand.
        /// </summary>
        public ICommand GenerateLicenseCommand { get; }

        /// <summary>
        /// Gets or sets the SecretKey.
        /// </summary>
        public string SecretKey { get => this.secretKey; set => this.SetProperty(ref this.secretKey, value); }

        /// <summary>
        /// Gets or sets the StatusMessage.
        /// </summary>
        public string? StatusMessage { get => this.statusMessage; set => this.SetProperty(ref this.statusMessage, value); }

        /// <summary>
        /// Gets or sets a value indicating whether UseSaveDialog.
        /// </summary>
        public bool UseSaveDialog { get => this.useSaveDialog; set => this.SetProperty(ref this.useSaveDialog, value); }

        #endregion

        #region Methods

        /// <summary>
        /// The GenerateLicenseAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        private async Task GenerateLicenseAsync()
        {
            try
            {
                var license = new LicenseFileModel
                {
                    CustomerName = this.CustomerName,
                    ExpiryDate = this.ExpiryDate,
                    Signature = LicenseValidator.GenerateSignature(this.CustomerName, this.SecretKey, this.ExpiryDate),
                };
                var jso = new JsonSerializerOptions { WriteIndented = true };
                var json = JsonSerializer.Serialize(license, jso /*new JsonSerializerOptions { WriteIndented = true }*/);
                var fileName = $"{this.CustomerName.Replace(" ", "_")}_license.json";
                var jsonBytes = Encoding.UTF8.GetBytes(json);

                // -------------------------------------------------------
                // OPTION A: User selected Save As Dialog
                // -------------------------------------------------------
                if (this.UseSaveDialog)
                {
                    var result = await FileSaver.Default.SaveAsync(
                        fileName,
                        new MemoryStream(jsonBytes));

                    if (result.IsSuccessful)
                    {
                        this.StatusMessage = $"✅ License saved to:\n{result.FilePath}";
                    }
                    else
                    {
                        this.StatusMessage = "❌ Save canceled or failed.";
                    }

                    return;
                }

                // -------------------------------------------------------
                // OPTION B: Auto-Save to Downloads folder
                // -------------------------------------------------------
                var downloadsFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "Downloads");

                var directoryInfo = Directory.CreateDirectory(downloadsFolder);

                var fullPath = Path.Combine(downloadsFolder, fileName);

                await File.WriteAllBytesAsync(fullPath, jsonBytes);

                this.StatusMessage = $"✅ License auto-saved to Downloads:\n{fullPath}";
            }
            catch (Exception ex)
            {
                this.StatusMessage = $"❌ Error: {ex.Message}";
            }
        }

        #endregion
    }
}
