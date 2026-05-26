// <copyright file="LicenseDetailsPopup.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.View
{
    using CommunityToolkit.Maui.Views;
    using LibraryTen.LicenseTestApplication.ViewModel;

    /// <summary>
    /// Defines the <see cref="LicenseDetailsPopup" />.
    /// </summary>
    public partial class LicenseDetailsPopup : Popup
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseDetailsPopup"/> class.
        /// </summary>
        public LicenseDetailsPopup()
        {
            this.InitializeComponent();
            this.BindingContext = new LicenseDetailsViewModel(this);
        }

        #endregion
    }
}