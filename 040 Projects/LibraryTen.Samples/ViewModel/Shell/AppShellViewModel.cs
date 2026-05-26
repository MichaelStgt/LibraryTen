// <copyright file="AppShellViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2026.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using LibraryTen.LicenseTestApplication.ViewModel;

    // using MVVMBase.ViewModel;

    /// <summary>
    /// Defines the <see cref="AppShellViewModel" />.
    /// </summary>
    public partial class AppShellViewModel : ObservableViewModel
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AppShellViewModel"/> class.
        /// </summary>
        public AppShellViewModel()
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// The Close.
        /// </summary>
        [RelayCommand]
        private void Close()
        {
            App.Current?.Quit();
        }

        /// <summary>
        /// The SwitchFlyoutBehavior.
        /// </summary>
        [RelayCommand]
        [Obsolete("Use the local clicked event instead instead.")]
        private void SwitchFlyoutBehavior()
        {
            //if (this.FlyoutBehavior == FlyoutBehavior.Locked)
            //{
            //    this.FlyoutBehavior = FlyoutBehavior.Flyout;
            //}
            //else
            //{
            //    this.FlyoutBehavior = FlyoutBehavior.Locked;
            //}

            ShellEvents.FlyoutBehaviorUpdated();
        }

        /// <summary>
        /// The SwitchTheme.
        /// </summary>
        [RelayCommand]
        private void SwitchTheme()
        {
            if (App.Current?.UserAppTheme == AppTheme.Dark)
            {
                Debug.WriteLine("Current theme is Dark, setting to Light");
                App.Current.UserAppTheme = AppTheme.Light;
            }
            else if (App.Current?.UserAppTheme == AppTheme.Light)
            {
                Debug.WriteLine("Current theme is Light, setting to Dark");
                App.Current.UserAppTheme = AppTheme.Dark;
            }
            else
            {
                Debug.WriteLine("Current theme is Unspecified, setting to Dark as default");
                App.Current?.UserAppTheme = AppTheme.Dark;
            }

            Shell.Current.FlyoutIsPresented = false;
        }

        #endregion
    }
}
