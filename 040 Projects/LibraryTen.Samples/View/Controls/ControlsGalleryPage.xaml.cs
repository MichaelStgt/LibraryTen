// <copyright file="ControlsGalleryPage.xaml.cs" company="Behr, Michael">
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
    /// Defines the <see cref="ControlsGalleryPage" />.
    /// </summary>
    [SampleInfo("Toolkit Gallery Page", "A group of pages... that convert a Color to your strings values (RGB, HEX, HSL, etc).")]
    public partial class ControlsGalleryPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ControlsGalleryPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ConverterGalleryViewModel"/>.</param>
        public ControlsGalleryPage(ControlsGalleryViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ControlsGalleryViewModel ViewModel
        {
            get; set;
        }

        #endregion
    }
}
