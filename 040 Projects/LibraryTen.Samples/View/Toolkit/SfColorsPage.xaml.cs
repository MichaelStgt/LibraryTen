// <copyright file="SfColorsPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="SfColorsPage" />.
    /// </summary>
    [Attributes.SampleInfo("Syncfusion Colors Sample Page", "This Page demonstrates the Default Colors applied by the Syncfusion Color Theme.")]
    public partial class SfColorsPage : ContentPage, IShellNavigationTarget
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SfColorsPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ToolkitSampleViewModel"/>.</param>
        public SfColorsPage(ToolkitSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the ViewModel.
        /// </summary>
        public ToolkitSampleViewModel ViewModel => this.BindingContext as ToolkitSampleViewModel ?? throw new NullReferenceException();

        #endregion
    }
}
