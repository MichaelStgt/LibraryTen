// <copyright file="LicenseSetupPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.View
{
    using LibraryTen.LicenseTestApplication.ViewModel;

    /// <summary>
    /// Defines the <see cref="//LicenseSetupPage" />.
    /// </summary>
    public partial class LicenseSetupPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseSetupPage"/> class.
        /// </summary>
        /// <param name="vm">The vm<see cref="LicenseSetupViewModel"/>.</param>
        public LicenseSetupPage(LicenseSetupViewModel vm)
        {
            this.InitializeComponent();
            this.BindingContext = vm;
        }

        #endregion
    }
}
