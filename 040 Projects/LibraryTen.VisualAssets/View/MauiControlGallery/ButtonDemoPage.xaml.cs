// <copyright file="ButtonDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    /// <summary>
    /// Defines the <see cref="ButtonDemoPage" />.
    /// </summary>
    public partial class ButtonDemoPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ButtonDemoPage"/> class.
        /// </summary>
        public ButtonDemoPage()
        {
            this.InitializeComponent();
            this.ViewModel = new MauiControlSamplesViewModel();
            this.BindingContext = this.ViewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the view model.
        /// </summary>
        public MauiControlSamplesViewModel? ViewModel { get; set; }

        #endregion
    }
}
