// <copyright file="SolidColorBrushPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="SolidColorBrushPage" />.
    /// </summary>
    [Attributes.SampleInfo("Solid Color Brushes Demo Page", "Lists all predefined Colors from the Colors struct and displays the Color in a Collection View")]
    public partial class SolidColorBrushPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SolidColorBrushPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="SolidColorBrushViewModel"/>.</param>
        public SolidColorBrushPage(SolidColorBrushViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public SolidColorBrushViewModel ViewModel
        {
            get; set;
        }

        #endregion
    }
}
