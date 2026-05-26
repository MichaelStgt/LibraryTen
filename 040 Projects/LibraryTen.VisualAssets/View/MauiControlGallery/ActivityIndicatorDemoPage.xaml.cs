// <copyright file="ActivityIndicatorDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using Microsoft.Maui.Controls;

    /// <summary>
    /// Defines the <see cref="ActivityIndicatorDemoPage" />.
    /// </summary>
    public partial class ActivityIndicatorDemoPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityIndicatorDemoPage"/> class.
        /// </summary>
        public ActivityIndicatorDemoPage()
        {
            this.InitializeComponent();
            this.ViewModel = new MauiControlSamplesViewModel();

            BindingContext = this.ViewModel;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ActivityIndicatorDemoPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="MauiControlSamplesViewModel"/>.</param>
        public ActivityIndicatorDemoPage(MauiControlSamplesViewModel? viewModel)
        {
            this.InitializeComponent();
            this.ViewModel = viewModel;

            BindingContext = this.ViewModel;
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
