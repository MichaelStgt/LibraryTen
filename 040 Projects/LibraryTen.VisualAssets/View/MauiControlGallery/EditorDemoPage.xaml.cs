// <copyright file="EditorDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using Microsoft.Maui.Controls;

    /// <summary>
    /// Defines the <see cref="EditorDemoPage" />.
    /// </summary>
    public partial class EditorDemoPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="EditorDemoPage"/> class.
        /// </summary>
        public EditorDemoPage()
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
