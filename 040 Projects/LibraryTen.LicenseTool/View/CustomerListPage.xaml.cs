// <copyright file="CustomerListPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool.View
{
    using LibraryTen.LicenseTool.ViewModel;

    /// <summary>
    /// The customer list page.
    /// </summary>
    public partial class CustomerListPage : ContentPage
    {
        /// <summary>
        /// The vm.
        /// </summary>
        private readonly CustomerListViewModel vm;

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomerListPage"/> class.
        /// </summary>
        /// <param name="vm">The vm.</param>
        public CustomerListPage(CustomerListViewModel vm)
        {
            this.InitializeComponent();
            this.vm = vm;
            this.BindingContext = this.vm;
        }

        /// <summary>
        /// On appearing.
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();

            // Automatically reload customers
            this.vm.LoadCustomersCommand.Execute(null);
        }
    }
}
