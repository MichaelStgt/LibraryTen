// <copyright file="AppShell.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool
{
    using LibraryTen.LicenseTool.View;

    /// <summary>
    /// Defines the <see cref="AppShell" />.
    /// </summary>
    public partial class AppShell : Shell
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AppShell"/> class.
        /// </summary>
        public AppShell()
        {
            this.Items.Add(new ShellContent
            {
                Title = "Customers",
                ContentTemplate = new DataTemplate(typeof(CustomerListPage)),
            });

            this.InitializeComponent();

            Routing.RegisterRoute(nameof(CustomerListPage), typeof(CustomerListPage));
            Routing.RegisterRoute(nameof(CustomerEditPage), typeof(CustomerEditPage));
            Routing.RegisterRoute(nameof(LicenseGenerationPage), typeof(LicenseGenerationPage));
        }

        #endregion
    }
}