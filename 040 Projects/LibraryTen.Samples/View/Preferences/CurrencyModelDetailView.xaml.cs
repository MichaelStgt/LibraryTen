// <copyright file="CurrencyModelDetailView.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="CurrencyModelDetailView" />.
    /// </summary>
    public partial class CurrencyModelDetailView
        : MVVMBase.View.BasePage, IShellNavigationTarget
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyModelDetailView"/> class.
        /// </summary>
        public CurrencyModelDetailView()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyModelDetailView"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="CurrencyModelDetailViewModel"/>.</param>
        public CurrencyModelDetailView(CurrencyModelDetailViewModel viewModel)
        : base(viewModel)
        {
            this.InitializeComponent();
        }

        #endregion
    }
}
