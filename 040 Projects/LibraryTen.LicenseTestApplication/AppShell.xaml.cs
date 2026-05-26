// <copyright file="AppShell.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication
{
    using System.Windows.Input;
    using CommunityToolkit.Maui.Extensions;
    using LibraryTen.LicenseTestApplication.Services;
    using LibraryTen.LicenseTestApplication.ViewModel;

    /// <summary>
    /// The app shell.
    /// </summary>
    public partial class AppShell : Shell
    {
        #region Fields

        /// <summary>
        /// Is redirecting.
        /// </summary>
        private bool isRedirecting = false;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AppShell"/> class.
        /// </summary>
        public AppShell()
        {
            Routing.RegisterRoute("//LicenseSetupPage", typeof(View.LicenseSetupPage));
            Routing.RegisterRoute("//LicenseDetailsPage", typeof(View.LicenseDetailsPage));

            this.InitializeComponent();
            // Todo: Use this where ever we need to react to a event from somewhere else
            LicensingEvents.LicenseUpdated += this.UpdateFooter;
            this.UpdateFooter();
            this.Navigating += this.AppShell_Navigating;
            this.BindingContext = this;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the open license details command.
        /// </summary>
        /// <value>An ICommand</value>
        public ICommand OpenLicenseDetailsCommand
        {
            get
            {
                return new Command(async () =>
                {
                    var popup = new View.LicenseDetailsPopup();

                    // Behr, Michael, 2025.12.09: Using Application.Current.Windows to get the main page to show the popup on
                    // this approach is a workaround for an issue where Shell.Current.Page or Application.Current.MainPage is null in some scenarios.
                    // var x = Application.Current.MainPage;
                    var mainPage = Application.Current?.Windows.FirstOrDefault()?.Page;
                    if (mainPage != null)
                    {
                        _ = await mainPage.ShowPopupAsync(popup);
                    }
                    return;
                });
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// On appearing.
        /// </summary>
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await this.CheckLicenseAsync();
        }

        /// <summary>
        /// On back button pressed.
        /// </summary>
        /// <returns>A bool</returns>
        protected override bool OnBackButtonPressed()
        {
            bool hasValidLicense = LicenseStorageService.CurrentLicenseIsValid;
            if (hasValidLicense)
            {
                return base.OnBackButtonPressed();
            }
            else
            {
                return !hasValidLicense;
            }
        }

        /// <summary>
        /// Apps shell navigating.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private async void AppShell_Navigating(object? sender, ShellNavigatingEventArgs e)
        {
            if (this.isRedirecting)
            {
                return;
            }

            string target = e.Target?.Location?.OriginalString ?? string.Empty;

            if (target == "//LicenseSetupPage" || target.EndsWith("/LicenseSetupPage"))
            {
                return;
            }

            if (target.Contains("//LicenseSetupPage"))
            {
                return;
            }

            if (!LicenseStorageService.CurrentLicenseIsValid)
            {
                _ = e.Cancel();
                this.isRedirecting = true;
                await Task.Delay(50); // minor buffer
                await this.GoToAsync("//LicenseSetupPage");
                this.isRedirecting = false;
            }
        }

        //private async void AppShell_Navigating1(object? sender, ShellNavigatingEventArgs e)
        //{
        //    string target = e.Target?.Location?.OriginalString ?? string.Empty;

        //    // Allow access to setup page
        //    if (target.Contains("//LicenseSetupPage"))
        //    {
        //        return;
        //    }

        //    // If license not valid, block navigation
        //    if (!LicenseStorageService.CurrentLicenseIsValid)
        //    {
        //        e.Cancel();
        //        await this.GoToAsync("//LicenseSetupPage");
        //    }
        //}

        /// <summary>
        /// Buttons the clicked.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private async void Button_Clicked(object sender, EventArgs e)
        {
            await this.GoToAsync("//LicenseSetupPage");
        }

        /// <summary>
        /// Check the license asynchronously.
        /// </summary>
        /// <returns>A Task</returns>
        private async Task CheckLicenseAsync()
        {
            // Run only once
            await Task.Delay(50); // tiny delay to allow Shell to build navigation stack

            await LicenseStorageService.Current.EnsureDefaultLicenseInstalledAsync();

            bool isValid = await LicenseStorageService.Current.ValidateStoredLicenseAsync();

            if (!isValid)
            {
                await this.GoToAsync("//LicenseSetupPage");
            }
            else
            {
                await this.GoToAsync("//MainPage");
            }
        }

        /// <summary>
        /// Update the footer.
        /// </summary>
        private async void UpdateFooter()
        {
            var license = await LicenseStorageService.Current.LoadLicenseAsync();
            if (license == null)
            {
                this.LicenseFooterLabel.Text = "⚠ No license installed";
                return;
            }

            var daysLeft = (license.ExpiryDate.Date - DateTime.UtcNow.Date).Days;

            string status = daysLeft switch
            {
                <= 0 => "❌ License expired",
                <= 60 => "⚠ License expiring soon",
                _ => "✅ License valid"
            };

            this.LicenseFooterLabel.Text =
                $"{status} {Environment.NewLine}→ Expires: {license.ExpiryDate:yyyy-MM-dd} {Environment.NewLine} ({daysLeft} days left)";
        }

        #endregion
    }
}
