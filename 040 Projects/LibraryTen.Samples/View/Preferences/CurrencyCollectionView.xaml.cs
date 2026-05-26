// <copyright file="CurrencyCollectionView.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="CurrencyCollectionView" />.
    /// </summary>
    public partial class CurrencyCollectionView : MVVMBase.View.BasePage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyCollectionView"/> class.
        /// </summary>
        public CurrencyCollectionView()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencyCollectionView"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="CurrencyCollectionViewModel"/>.</param>
        public CurrencyCollectionView(CurrencyCollectionViewModel viewModel)
        : base(viewModel)
        {
            this.InitializeComponent();
        }

        #endregion
    }
}
