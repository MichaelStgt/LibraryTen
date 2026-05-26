// <copyright file="MathExpressionConverterPage.xaml.cs" company="Behr, Michael">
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
    public partial class MathExpressionConverterPage : ContentPage
    {
        /// <summary>
        /// Gets the view model.
        /// </summary>
        /// <value>A ConverterSampleViewModel</value>
        public ConverterSampleViewModel ViewModel => this.BindingContext as ConverterSampleViewModel ?? throw new NullReferenceException();
        /// <summary>
        /// Initializes a new instance of the <see cref="MathExpressionConverterPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public MathExpressionConverterPage(ConverterSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        ///// <summary>
        ///// On toggle toolbar item clicked.
        ///// </summary>
        ///// <param name="sender">The sender.</param>
        ///// <param name="e">The E.</param>
        //private void OnToggleToolbarItemClicked(object sender, EventArgs e)
        //{
        //    // this.ViewModel.IsToggled = !this.ViewModel.IsToggled;
        //    this.ViewModel.ToggleCommand.Execute(null);
        //}
    }
}
