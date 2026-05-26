// <copyright file="LoginView.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    // using LibraryTen.Samples.Services;

    /// <summary>
    /// Defines the <see cref="LoginView" />.
    /// </summary>
    public partial class LoginView : MVVMBase.View.BasePage
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginView"/> class.
        /// </summary>
        public LoginView()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OKButton_Clicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void OKButton_Clicked(object sender, EventArgs e)
        {
            string? s = PreferencesService.Current?.Get<string>("Pin");

            if (this.PinEntry.Equals(s))
            {
                this.Redirect();
            }
        }

        /// <summary>
        /// The PinEntry_TextChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="TextChangedEventArgs"/>.</param>
        private void PinEntry_TextChanged(object sender, TextChangedEventArgs e)
        {
            string? s = PreferencesService.Current?.Get<string>("Pin");

            if (e.NewTextValue.Length == s?.Length)
            {
                if (e.NewTextValue.Equals(s))
                {
                    this.Redirect();
                }
            }
        }

        /// <summary>
        /// The Redirect.
        /// </summary>
        private void Redirect()
        {
#if WINDOWS
                    Application.Current?.Dispatcher.DispatchAsync(() =>
                    {
                        Window? shell = new Window(new AppShell());
                        Application.Current?.OpenWindow(shell);
                        Application.Current?.CloseWindow(this.GetParentWindow());
                        Application.Current?.ActivateWindow(shell);
                    });
#else
            Application.Current?.Dispatcher.DispatchAsync(() =>
            {
                if (Application.Current != null)
                {
#pragma warning disable CS0618 // Type or member is obsolete
                    Application.Current.MainPage = new AppShell();
#pragma warning restore CS0618 // Type or member is obsolete
                }
            });
#endif
        }

        #endregion
    }
}