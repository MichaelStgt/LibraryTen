// <copyright file="ConverterSample.xaml.cs" company="Behr, Michael">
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
    public partial class IsNotEqualConveterPage : ContentPage
    {
        /// <summary>
        /// Gets the view model.
        /// </summary>
        /// <value>A ConverterSampleViewModel</value>
        public ConverterSampleViewModel ViewModel => this.BindingContext as ConverterSampleViewModel ?? throw new NullReferenceException();

        /// <summary>
        /// Initializes a new instance of the <see cref="IsNotEqualConveterPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public IsNotEqualConveterPage(ConverterSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }
        public IsNotEqualConveterPage()
        {
            this.InitializeComponent();
        }

    }
}
