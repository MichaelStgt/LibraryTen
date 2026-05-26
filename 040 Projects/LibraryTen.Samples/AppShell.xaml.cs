// <copyright file="AppShell.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples
{
    using LibraryTen.LicenseTestApplication.ViewModel;
    using MVVMBaseTen.Common;
    using System.Windows.Input;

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
            this.InitializeComponent();

            this.ViewModel = new AppShellViewModel();
            this.BindingContext = this;
            this.RegisterRoutes(typeof(IShellNavigationTarget));
            // if (false)
            // {

            //    this.NavigateCommand = new Command<object>(async (o) =>
            //    {
            //        if (o is ShellItem bsi)
            //        {
            //            await this.GoToAsync($"///{bsi.Route}");
            //            // VisualStateManager.GoToState(bsi, "Normal");
            //            // bsi.IsChecked = !bsi.IsChecked;
            //            this.FlyoutIsPresented = false;
            //        }
            //    });
            //    this.BindingContext = this;
            //    var x = this.FlyoutItems;
            // }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AppShell"/> class.
        /// </summary>
        /// <param name="viewModel">The viewModel<see cref="AppShellViewModel"/>.</param>
        public AppShell(AppShellViewModel? viewModel)
        {
            this.InitializeComponent();
            this.BindingContext = this;
            this.ViewModel = viewModel;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the NavigateCommand.
        /// </summary>
        public ICommand? NavigateCommand
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the ViewModel.
        /// </summary>
        public AppShellViewModel? ViewModel
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The SwitchFlyoutBehavior_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void SwitchFlyoutBehavior_Clicked(object sender, EventArgs e)
        {
            if (this.FlyoutBehavior == FlyoutBehavior.Flyout)
            {
                this.FlyoutBehavior = FlyoutBehavior.Locked;
            }
            else
            {
                this.FlyoutBehavior = FlyoutBehavior.Flyout;
                this.FlyoutIsPresented = false;
            }
        }

        #endregion
    }
}