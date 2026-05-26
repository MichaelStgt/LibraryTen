// <copyright file="MultiMathExpressionConverterPage.xaml.cs" company="Behr, Michael">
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
    public partial class MultiMathExpressionConverterPage : ContentPage
    {
        /// <summary>
        /// Gets the view model.
        /// </summary>
        /// <value>A ConverterSampleViewModel</value>
        public ConverterSampleViewModel ViewModel => this.BindingContext as ConverterSampleViewModel ?? throw new NullReferenceException();

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiMathExpressionConverterPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public MultiMathExpressionConverterPage(ConverterSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        private void ButtonAddX0_Clicked(object sender, EventArgs e)
        {
            this.ViewModel.X0++;
        }

        private void ButtonAddX1_Clicked(object sender, EventArgs e)
        {
            this.ViewModel.X1++;
        }

        private void ButtonAddX2_Clicked(object sender, EventArgs e)
        {
            this.ViewModel.X2++;
        }
        private void ButtonMinusX0_Clicked(object sender, EventArgs e)
        {
            this.ViewModel.X0--;
        }
        private void ButtonMinusX1_Clicked(object sender, EventArgs e)
        {
            this.ViewModel.X1--;
        }

        private void ButtonMinusX2_Clicked(object sender, EventArgs e)
        {
            this.ViewModel.X2--;
        }
    }
}
