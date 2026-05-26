// <copyright file="FormatNumberUtilityPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    using LibraryTen.Samples.ViewModel;

    /// <summary>
    /// Defines the <see cref="FormatNumberUtilityPage" />.
    /// </summary>
    public partial class FormatNumberUtilityPage : ContentPage
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FormatNumberUtilityPage"/> class.
        /// </summary>
        public FormatNumberUtilityPage()
        {
            this.InitializeComponent();
            this.ViewModel = new FormatNumberUtilityViewModel();
            this.BindingContext = this.ViewModel;
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public FormatNumberUtilityViewModel ViewModel
        {
            get; set;
        }
    }
}