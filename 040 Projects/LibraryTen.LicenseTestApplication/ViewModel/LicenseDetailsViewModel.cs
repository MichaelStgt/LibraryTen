// <copyright file="LicenseDetailsViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.ViewModel
{
    using CommunityToolkit.Maui.Views;
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.LicenseTestApplication.Services;

    using System;
    using System.Threading.Tasks;

    /// <summary>
    /// The license details view model.
    /// </summary>
    public partial class LicenseDetailsViewModel : ObservableObject
    {
        /// <summary>
        /// The popup.
        /// </summary>
        private readonly Popup popup;

        /// <summary>
        /// The customer name.
        /// </summary>
        [ObservableProperty]
        private string customerName = string.Empty;

        /// <summary>
        /// The expiry date.
        /// </summary>
        [ObservableProperty]
        private string expiryDate = string.Empty;

        /// <summary>
        /// The days left.
        /// </summary>
        [ObservableProperty]
        private int daysLeft;

        /// <summary>
        /// The status text.
        /// </summary>
        [ObservableProperty]
        private string statusText = string.Empty;

        /// <summary>
        /// The status color.
        /// </summary>
        [ObservableProperty]
        private Color statusColor = Colors.White;

        /// <summary>
        /// File path.
        /// </summary>
        [ObservableProperty]
        private string filePath = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseDetailsViewModel"/> class.
        /// </summary>
        /// <param name="popupRef">The popup ref.</param>
        public LicenseDetailsViewModel(Popup popupRef)
        {
            this.popup = popupRef;
            this.LoadLicense();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseDetailsViewModel"/> class.
        /// </summary>
        public LicenseDetailsViewModel()
        {
            this.LoadLicense();
        }

        /// <summary>
        /// Load the license.
        /// </summary>
        private async void LoadLicense()
        {
            var license = await LicenseStorageService.Current.LoadLicenseAsync();

            if (license == null)
            {
                this.StatusText = "No license installed.";
                this.StatusColor = Colors.OrangeRed;
                return;
            }

            this.CustomerName = license.CustomerName;
            this.ExpiryDate = license.ExpiryDate.ToString("yyyy-MM-dd");
            this.FilePath = LicenseStorageService.Current.LicensePath;

            int days = (license.ExpiryDate.Date - DateTime.UtcNow.Date).Days;
            this.DaysLeft = days;

            (this.StatusText, this.StatusColor) = days switch
            {
                <= 0 => ("Expired", Colors.Red),
                <= 60 => ($"Expiring Soon ({days} days left)", Colors.Orange),
                _ => ($"Valid ({days} days left)", Colors.LightGreen),
            };
        }

        /// <summary>
        /// Replace the license asynchronously.
        /// </summary>
        /// <returns>A Task</returns>
        [RelayCommand]
        private async Task ReplaceLicenseAsync()
        {
            await this.popup.CloseAsync();
            await Shell.Current.GoToAsync("//LicenseSetupPage");
        }

        /// <summary>
        /// Just close the popup.
        /// </summary>
        /// <returns>A Task</returns>
        [RelayCommand]
        private async Task Close()
        {
            await this.popup.CloseAsync();
            // popup.Close();
        }
    }
}