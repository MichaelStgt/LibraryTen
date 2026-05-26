// <copyright file="ShellSampleViewModel.cs" company="Behr, Michael">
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
    /// Defines the <see cref="ShellSampleViewModel" />.
    /// </summary>
    public partial class ShellSampleViewModel : ObservableViewModel
    {
        [ObservableProperty]
        public partial FlyoutBehavior FlyoutBehavior
        {
            get; set;
        }

        [RelayCommand]
        private void SwitchShellFlyoutBehavior()
        {
            if (this.FlyoutBehavior == FlyoutBehavior.Locked)
            {
                this.FlyoutBehavior = FlyoutBehavior.Flyout;
            }
            else
            {
                this.FlyoutBehavior = FlyoutBehavior.Locked;
            }

            ShellEvents.FlyoutBehaviorUpdated();
        }

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ShellSampleViewModel"/> class.
        /// </summary>
        public ShellSampleViewModel()
        {
        }

        #endregion

        #region Properties

        [RelayCommand]
        private void Back()
        {
            Microsoft.Maui.ApplicationModel.MainThread.BeginInvokeOnMainThread(async () =>
            {

                Window? p = Application.Current?.Windows.FirstOrDefault(w => w.Page == this.CurrentPage);

                if (p != null)
                {
                    // this.CurrentPage = null;
                    Application.Current?.CloseWindow(p);

                }
            });

            Window? mainWindow = Application.Current?.Windows.LastOrDefault(p => p.Page is AppShell);
            // Window? x = Application.Current?.Windows.FirstOrDefault(p => p.Page == this.CurrentPage);

            if (mainWindow != null)
            {
#if WINDOWS
                var mauiWinUIWindow = mainWindow.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
                mauiWinUIWindow?.Activate();
#endif
            }
        }

        /// <summary>
        /// Gets or sets the CurrentPage.
        /// </summary>
        public SampleBaseShell? CurrentPage
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OpenInNewWindow.
        /// </summary>
        /// <param name="sbs">The sbs<see cref="SampleBaseShell"/>.</param>
        public void OpenInNewWindow(SampleBaseShell sbs)
        {
            string title = sbs.GetType().Name;
            var window = new MainWindow(sbs, new MainWindowViewModel(title, default, true));
            window.Destroying += this.Window_Destroying;
#if WINDOWS
            Application.Current?.OpenWindow(window);
            var mauiWinUIWindow = window.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
            mauiWinUIWindow?.Activate();
#else
            // Application.Current?.MainPage = sbs;
#endif
        }

        /// <summary>
        /// The Window_Destroying.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void Window_Destroying(object? sender, EventArgs e)
        {
            if (sender is Window currentWindow)
            {

            }
        }

        #endregion
    }
}
