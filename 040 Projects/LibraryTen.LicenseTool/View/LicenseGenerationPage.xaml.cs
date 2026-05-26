// <copyright file="LicenseGenerationPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.View
{
    using LibraryTen.LicenseTool.ViewModel;

    /// <summary>
    /// Defines the <see cref="LicenseGenerationPage" />.
    /// </summary>
    public partial class LicenseGenerationPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LicenseGenerationPage"/> class.
        /// </summary>
        /// <param name="vm">The vm<see cref="LicenseGenerationViewModel"/>.</param>
        public LicenseGenerationPage(LicenseGenerationViewModel vm)
        {
            this.InitializeComponent();
            this.BindingContext = vm;
        }

        #endregion
    }
}