// <copyright file="SecureEntryPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="SecureEntryPage" />.
    /// </summary>
    [Attributes.SampleInfo("SecureEntry Page", "The Secure Entry is able to encrypt and decrypt sensitive information on the fly while the user is typing.")]

    public partial class SecureEntryPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SecureEntryPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="SecureEntryViewModel"/>.</param>
        public SecureEntryPage(SecureEntryViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this.ViewModel = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public SecureEntryViewModel ViewModel
        {
            get; set;
        }

        #endregion
    }
}
