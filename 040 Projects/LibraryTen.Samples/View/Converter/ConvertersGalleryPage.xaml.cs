// <copyright file="ConvertersGalleryPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// Defines the <see cref="ConvertersGalleryPage" />.
    /// </summary>
    public partial class ConvertersGalleryPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ConvertersGalleryPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ConverterGalleryViewModel"/>.</param>
        /// <param name="info">The info<see cref="IDeviceInfo?"/>.</param>
        public ConvertersGalleryPage(ConverterGalleryViewModel viewModel, IDeviceInfo? info = null)
        {
            var x = info;
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ConverterGalleryViewModel ViewModel
        {
            get; set;
        }

        #endregion
    }
}
