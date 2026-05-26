// <copyright file="DefaultMauiControlSamples.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using MVVMBaseTen.ViewModel;

    /// <summary>
    /// Defines the <see cref="MauiControlSamplesView" />.
    /// </summary>
    public partial class MauiControlSamplesView : ContentPage, IShellNavigationTarget
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MauiControlSamplesView"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="MauiControlSamplesViewModel"/>.</param>
        public MauiControlSamplesView(MauiControlSamplesViewModel viewModel)
        {
            this.InitializeComponent();
            this.ViewModel = viewModel;

            this.BindingContext = this.ViewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        // public MauiControlSamplesViewModel? ViewModel { get; set; }
        public IObservableViewModel? ViewModel { get; set; }

        #endregion
    }
}
