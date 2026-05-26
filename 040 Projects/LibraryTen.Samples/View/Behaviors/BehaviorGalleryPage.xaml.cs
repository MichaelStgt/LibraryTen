// <copyright file="BehaviorGalleryPage.xaml.cs" company="Behr, Michael">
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
    /// Defines the <see cref="BehaviorGalleryPage" />.
    /// </summary>
    [SampleInfo("Behavior Gallery Page", "A group of pages to Test the Behaviors.")]
    public partial class BehaviorGalleryPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="BehaviorGalleryPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ConverterGalleryViewModel"/>.</param>
        public BehaviorGalleryPage(BehaviorGalleryViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public BehaviorGalleryViewModel ViewModel
        {
            get; set;
        }

        #endregion
    }
}
