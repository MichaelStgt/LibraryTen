// <copyright file="ExtendedInputElementsSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="ExtendedInputElementsSample" />.
    /// </summary>
    [Attributes.SampleInfo("Extended Input Elements", "Welcome to .NET MAUI Extended Input Elements Sample...!")]

    public partial class ExtendedInputElementsSample : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ExtendedInputElementsSample"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="ControlsSampleViewModel"/>.</param>
        public ExtendedInputElementsSample(ControlsSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public ControlsSampleViewModel ViewModel
        {
            get; set;
        }

        #endregion
    }
}
