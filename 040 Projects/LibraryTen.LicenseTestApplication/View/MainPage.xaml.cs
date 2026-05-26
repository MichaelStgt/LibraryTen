// <copyright file="MainPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.View
{
    using LibraryTen.LicenseTestApplication.Common;

    /// <summary>
    /// Defines the <see cref="MainPage" />.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        #region Fields

        /// <summary>
        /// Defines the count.
        /// </summary>
        private int count = 0;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MainPage"/> class.
        /// </summary>
        public MainPage()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnCounterClicked.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void OnCounterClicked(object? sender, EventArgs e)
        {
            this.count++;

            if (this.count == 1)
            {
                this.CounterBtn.Text = $"Clicked {this.count} time";
            }
            else
            {
                this.CounterBtn.Text = $"Clicked {this.count} times";
            }

            SemanticScreenReader.Announce(this.CounterBtn.Text);
        }

        #endregion

        private void TerminateButton_Clicked(object sender, EventArgs e)
        {
            AppTerminator.Terminate();
        }
    }
}
