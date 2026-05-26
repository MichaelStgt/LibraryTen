// <copyright file="CurrencySettingView.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="CurrencySettingView" />.
    /// </summary>
    public partial class CurrencySettingView : MVVMBase.View.BasePage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CurrencySettingView"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="CurrencySettingViewModel"/>.</param>
        public CurrencySettingView(CurrencySettingViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        #endregion
    }
}
