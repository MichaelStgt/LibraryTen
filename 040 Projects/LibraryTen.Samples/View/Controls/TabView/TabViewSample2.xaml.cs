// <copyright file="TabViewSample1.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2026.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    [Attributes.SampleInfo("TabView Sample 2", "Welcome to .NET MAUI TabView Elements Sample...!")]
    public partial class TabViewSample2 : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="TabViewSample2"/> class.
        /// </summary>
        public TabViewSample2(ControlsSampleViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }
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
