// <copyright file="ConverterSample.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using System;
    using System.Globalization;
    using System.Text;
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// The bool converts to object converter sample.
    /// </summary>
    public partial class TimeToStringConverterPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="TimeToStringConverterPage"/> class.
        /// </summary>
        /// <param name="viewModel">The view model.</param>
        public TimeToStringConverterPage(ConverterSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the view model.
        /// </summary>
        public ConverterSampleViewModel ViewModel => this.BindingContext as ConverterSampleViewModel ?? throw new NullReferenceException();

        #endregion

    }
}
