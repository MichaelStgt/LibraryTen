// <copyright file="FormatDateUtilityPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2026.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// Defines the <see cref="FormatDateUtilityPage" />.
    /// </summary>
    public partial class FormatDateUtilityPage : ContentPage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormatDateUtilityPage"/> class.
        /// </summary>
        public FormatDateUtilityPage()
        {
            this.InitializeComponent();
            // this.SizeChanged += this.FormatDateUtilityPage_SizeChanged;
            this.ViewModel = new FormatDateUtilityViewModel();
            this.BindingContext = this.ViewModel;
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public FormatDateUtilityViewModel ViewModel
        {
            get; set;
        }
    }
}