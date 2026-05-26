// <copyright file="App.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool
{
    using LibraryTen.LicenseLib.Model;
    using LibraryTen.LicenseLib.Services;

    /// <summary>
    /// Defines the <see cref="App" />.
    /// </summary>
    public partial class App : Application
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="App"/> class.
        /// </summary>
        public App()
        {
            this.InitializeComponent();
            this.TestLicensing();
        }

        #endregion

        #region Methods

        /// <summary>
        /// The CreateWindow.
        /// </summary>
        /// <param name="activationState">The activationState<see cref="IActivationState?"/>.</param>
        /// <returns>The <see cref="Window"/>.</returns>
        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window w = new Window(new AppShell());
#if WINDOWS
            w.Title = "License Tool";
#endif
            return w;
            // return new Window(new AppShell());
        }

        /// <summary>
        /// The TestLicensing.
        /// </summary>
        private void TestLicensing()
        {
            var customer = "John Doe";
            var secret = "MySuperSecretKey123!";
            var expiry = DateTime.UtcNow.AddYears(1);

            var signature = LicenseValidator.GenerateSignature(customer, secret, expiry);

            var license = new LicenseModel
            {
                CustomerName = customer,
                ExpiryDate = expiry,
                Signature = signature,
            };

            bool valid = LicenseValidator.ValidateLicense(license, secret);
            Debug.WriteLine($"License valid: {valid}");
            license.CustomerName = "Jane Doe"; // Tamper with the license for a different name
            valid = LicenseValidator.ValidateLicense(license, secret);
            Debug.WriteLine($"License valid: {valid}");
        }

        #endregion
    }
}
