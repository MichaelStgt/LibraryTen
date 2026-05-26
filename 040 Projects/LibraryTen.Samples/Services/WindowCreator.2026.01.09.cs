// <copyright file="WindowCreator.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Services
{
    using LibraryTen.Authentication;
    using LibraryTen.Samples.Internal;

    /// <summary>
    /// Defines the <see cref="WindowCreator" />.
    /// </summary>
    public partial class WindowCreator : IWindowCreator
    {
        private static WindowCreator? current;
        public static WindowCreator? Current
        {
            get
            {
                if (current == null)
                {
                    current = new WindowCreator();
                }
                return current;
            }
            // private set;
        }
        #region Fields

        /// <summary>
        /// Defines the biometric.
        /// </summary>
        private readonly IBiometric? biometric;

        /// <summary>
        /// The biometric view.
        /// </summary>
        private BiometricAuthenticationView? biometricView;

        #endregion

        #region Constructors
        public WindowCreator()
        {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="WindowCreator"/> class.
        /// </summary>
        /// <param name="biometric">The biometric<see cref="IBiometric"/>.</param>
        public WindowCreator(IBiometric biometric)
        {
            this.biometric = biometric ?? throw new ArgumentNullException(nameof(biometric));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the current window.
        /// </summary>
        public Window? CurrentWindow
        {
            get; private set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The CreateWindow.
        /// </summary>
        /// <param name="app">The app<see cref="Application"/>.</param>
        /// <param name="activationState">The activationState<see cref="IActivationState"/>.</param>
        /// <returns>The <see cref="Window"/>.</returns>
        public Window CreateWindow(Application app, IActivationState? activationState)
        {
            if (Debugger.IsAttached)
            {
                // return this.CreateAndTrackWindow(new AppShell());
            }

            // if (PreferencesService.Current?.UseBiometrics == true)
            if (AppPreferences.UseBiometrics == true)
            {
                this.biometricView = new BiometricAuthenticationView(this);
                var window = this.CreateAndTrackWindow(this.biometricView);
                _ = this.AuthenticateUserAsync();
                return window;
            }

            // Move to the AppShell if no biometric or pin is set or, if authentication is not required/available.
            return this.CreateAndTrackWindow(new AppShell());
        }

        /// <summary>
        /// Retries the authentication asynchronously.
        /// </summary>
        /// <returns>A Task.</returns>
        public async Task RetryAuthenticationAsync()
        {
            await this.AuthenticateUserAsync();
        }

        /// <summary>
        /// The AuthenticateUserAsync.
        /// </summary>
        /// <returns>The <see cref="Task"/>.</returns>
        private async Task AuthenticateUserAsync()
        {
            try
            {
                if (this.biometric == null)
                {
                    this.UpdateBiometricView("Biometric hardware not available or not enrolled.", true);
                    return;
                }

                BiometricHwStatus result = await this.biometric.GetAuthenticationStatusAsync();
                if (result == BiometricHwStatus.Success)
                {
                    var authenticationRequest = new AuthenticationRequest()
                    {
                        Title = AppResources.AuthenticationRequestMessage,
                        NegativeText = "Cancel",
                        AllowPasswordAuth = false,
                    };

                    this.UpdateBiometricView(AppResources.AuthenticationRequestMessage, false, true);

                    var authenticationResult = await this.biometric.AuthenticateAsync(authenticationRequest, CancellationToken.None);

                    if (authenticationResult.Status == BiometricResponseStatus.Success)
                    {
                        AppShellViewModel? viewModel = ServiceHelper.GetService<AppShellViewModel>();
                        var appShell = new AppShell(viewModel);
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            Window? x = App.Current?.Windows[0];
                            if (x != null)
                            {
                                x.Page = appShell;
                            }
#if WINDOWS
                            var mauiWinUIWindow = x.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
                            mauiWinUIWindow?.Activate();
#endif
                            // Application.Current?.MainPage = appShell;
                        });


                        //#if WINDOWS

                        //                        //MainThread.BeginInvokeOnMainThread(() =>
                        //                        //{
                        //                        //    // Try this on Android, it may work now, if we just

                        //                        //    Window? x = App.Current?.Windows[0];
                        //                        //    if (x != null)
                        //                        //    {
                        //                        //        x.Page = appShell;
                        //                        //    }
                        //                        //    // Application.Current?.MainPage = appShell;
                        //                        //});
                        //                        //return;
                        //                        var newWindow = new MainWindow(appShell, new MainWindowViewModel(string.Empty, default, false));
                        //                        if (Application.Current != null)
                        //                        {
                        //                            Application.Current?.OpenWindow(newWindow);
                        //                            await this.CloseBiometricWindow();
                        //                        }
                        //                        var mauiWinUIWindow = newWindow.Handler?.PlatformView as Microsoft.UI.Xaml.Window;
                        //                        mauiWinUIWindow?.Activate();
                        //#else

                        //                        MainThread.BeginInvokeOnMainThread(() =>
                        //                        {
                        //                            // Try this on Android, it may work now, if we just

                        //                            Window? x = App.Current?.Windows[0];
                        //                            if (x != null)
                        //                            {
                        //                                x.Page = appShell;
                        //                            }
                        //                            // Application.Current?.MainPage = appShell;
                        //                        });
                        //#endif
                    }
                    else
                    {
                        this.UpdateBiometricView(authenticationResult.ErrorMsg, true);
                    }
                }
                else
                {
                    // XXXX Replace this with opening the App without Biometric Authentication, if
                    // it is not available
                    this.UpdateBiometricView("Biometric hardware not available or not enrolled.", true);
                }
            }
            catch (Exception ex)
            {
                this.UpdateBiometricView($"Authentication error: {ex.Message}", true);
            }
        }

        /// <summary>
        /// The CreateAndTrackWindow.
        /// </summary>
        /// <param name="page">The page<see cref="Page"/>.</param>
        /// <returns>The <see cref="Window"/>.</returns>
        private Window CreateAndTrackWindow(Page page, string? title = null)
        {
#if WINDOWS
            // var window = new Window(page);
            var window = new MainWindow(page, new MainWindowViewModel(string.Empty, default, false));
#else
            var window = new Window(page);
#endif
            //window.Created += this.CurrentWindow_Created;
            //window.Destroying += this.CurrentWindow_Destroying;

            return window;
        }

        ///// <summary>
        ///// The CurrentWindow_Created.
        ///// </summary>
        ///// <param name="sender">The sender<see cref="object"/>.</param>
        ///// <param name="e">The e<see cref="EventArgs"/>.</param>
        //private void CurrentWindow_Created(object? sender, EventArgs e)
        //{
        //    //if (sender is Window x)
        //    //{
        //    //    this.CurrentWindow = x;
        //    //    // Debug.WriteLine($"Window {x.Title} created");
        //    //}
        //}

        ///// <summary>
        ///// The CurrentWindow_Destroying.
        ///// </summary>
        ///// <param name="sender">The sender<see cref="object"/>.</param>
        ///// <param name="e">The e<see cref="EventArgs"/>.</param>
        //private void CurrentWindow_Destroying(object? sender, EventArgs e)
        //{
        //    if (sender is Window currentWindow)
        //    {
        //        currentWindow.Created -= this.CurrentWindow_Created;
        //        currentWindow.Destroying -= this.CurrentWindow_Destroying;
        //    }
        //}

        /// <summary>
        /// Update biometric view.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="showRetry">If true, show retry.</param>
        private void UpdateBiometricView(string? message, bool showRetry, bool isAuthenticating = false)
        {
            if (this.biometricView != null)
            {
                Microsoft.Maui.ApplicationModel.MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (this.biometricView.BindingContext is AuthenticationViewModel viewModel)
                    {
                        viewModel.Message = message;
                        viewModel.IsAuthenticating = isAuthenticating;
                        viewModel.ShowRetry = showRetry;
                    }
                });
            }
        }

        /// <summary>
        /// Closes the biometric window.
        /// </summary>
        private async Task CloseBiometricWindow()
        {
            // if (this.CurrentWindow != null)
            if (this.biometricView != null)
            {
                Microsoft.Maui.ApplicationModel.MainThread.BeginInvokeOnMainThread(async () =>
                {
                    // await Task.Delay(1000);
                    //if (this.CurrentWindow != null && Application.Current?.Windows.Contains(this.CurrentWindow) == true)
                    //{
                    // this.CurrentWindow.Page = null;
                    Window? p = Application.Current?.Windows.FirstOrDefault(w => w.Page is BiometricAuthenticationView);

                    if (p != null)
                    {
                        Application.Current?.CloseWindow(p);
                        this.biometricView = null;
                    }

                    //Application.Current?.CloseWindow(this.CurrentWindow);
                    //this.biometricView = null;
                    // this.CurrentWindow = null;
                    // }

                    //#if ANDROID
                    //    this.CloseBiometricWindowPlatformSpecific();
                    //#endif
                });
            }
        }

        /// <summary>
        /// Platform-specific biometric window close logic (optional).
        /// </summary>
        partial void CloseBiometricWindowPlatformSpecific();

        #endregion
    }
}
