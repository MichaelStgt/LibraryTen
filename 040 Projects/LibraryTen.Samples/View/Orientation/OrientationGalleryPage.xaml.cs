// <copyright file="OrientationGalleryPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Attributes;
    using LibraryTen.Samples.Attributes;
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// Defines the <see cref="OrientationGalleryPage" />.
    /// </summary>
    [SampleInfo("Orientation Gallery Page", "A group of pages to demonstrate the different possiblities to receive and set the Device or View Orientation.")]
    public partial class OrientationGalleryPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="OrientationGalleryPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ConverterGalleryViewModel"/>.</param>
        public OrientationGalleryPage(OrientationGalleryViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public OrientationGalleryViewModel ViewModel
        {
            get; set;
        }

        #endregion
    }
}
