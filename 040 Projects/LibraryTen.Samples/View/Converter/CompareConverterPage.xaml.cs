// <copyright file="CompareConverterPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// The bool converts to object converter sample.
    /// </summary>
    public partial class CompareConverterPage : ContentPage
    {
        /// <summary>
        /// Gets the view model.
        /// </summary>
        /// <value>A ConverterSampleViewModel</value>
        public ConverterSampleViewModel ViewModel => this.BindingContext as ConverterSampleViewModel ?? throw new NullReferenceException();

        /// <summary>
        /// Initializes a new instance of the <see cref="CompareConverterPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public CompareConverterPage(ConverterSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
            // this.ViewModel.SliderValue = 0.5;
        }

        /// <summary>
        /// On toggle toolbar item clicked.
        /// This is just a sample how to execute a command from the view model.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The E.</param>
        private void OnToggleToolbarItemClicked(object sender, EventArgs e)
        {
            // this.ViewModel.ToggleCommand.Execute(null);
        }
    }
}
