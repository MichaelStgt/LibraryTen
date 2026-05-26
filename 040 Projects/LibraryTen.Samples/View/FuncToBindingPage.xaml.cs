// <copyright file="FuncToBindingPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    /// <summary>
    /// Defines the <see cref="FuncToBindingPage" />.
    /// </summary>
    public partial class FuncToBindingPage : ContentPage, IShellNavigationTarget
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FuncToBindingPage"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="FuncToBindingViewModel"/>.</param>
        public FuncToBindingPage(FuncToBindingViewModel viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = viewModel;
        }

        #endregion
    }
}
