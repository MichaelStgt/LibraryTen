// <copyright file="CollectionViewDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    /// <summary>
    /// The collection view demo page.
    /// </summary>
    public partial class CollectionViewDemoPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CollectionViewDemoPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="MauiControlSamplesViewModel"/>.</param>
        public CollectionViewDemoPage(MauiControlSamplesViewModel? viewModel)
        {
            this.InitializeComponent();
            this.ViewModel = viewModel ?? new MauiControlSamplesViewModel();
            this.BindingContext = this.ViewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public MauiControlSamplesViewModel? ViewModel { get; set; }

        #endregion
    }
}
