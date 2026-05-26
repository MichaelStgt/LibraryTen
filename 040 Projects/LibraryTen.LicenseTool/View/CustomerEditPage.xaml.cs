// <copyright file="CustomerEditPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.View
{
    using LibraryTen.LicenseTool.ViewModel;

    /// <summary>
    /// Defines the <see cref="CustomerEditPage" />.
    /// </summary>
    public partial class CustomerEditPage : ContentPage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerEditPage"/> class.
        /// </summary>
        /// <param name="vm">The vm<see cref="CustomerEditViewModel"/>.</param>
        public CustomerEditPage(CustomerEditViewModel vm)
        {
            this.InitializeComponent();
            this.BindingContext = vm;
        }

        #endregion
    }
}