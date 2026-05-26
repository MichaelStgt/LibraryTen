// <copyright file="App.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication
{
    /// <summary>
    /// Defines the <see cref="App" />.
    /// </summary>
    public partial class App : Application
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="App"/> class.
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        /// <summary>
        /// The CreateWindow.
        /// </summary>
        /// <param name="activationState">The activationState<see cref="IActivationState?"/>.</param>
        /// <returns>The <see cref="Window"/>.</returns>
        protected override Window CreateWindow(IActivationState? activationState)
        {
            Window w = new Window(new AppShell());
#if WINDOWS
            w.Title = "License Tool Test Application";
#endif
            return w;
        }

        #endregion
    }
}
