// <copyright file="ProgressBarDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using Microsoft.Maui.Dispatching;

    /// <summary>
    /// Defines the <see cref="ProgressBarDemoPage" />.
    /// </summary>
    public partial class ProgressBarDemoPage : ContentPage
    {
        #region Fields

        /// <summary>
        /// Defines the timer.
        /// </summary>
        IDispatcherTimer? timer;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ProgressBarDemoPage"/> class.
        /// </summary>
        public ProgressBarDemoPage()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Methods

        ~ProgressBarDemoPage() => timer?.Tick -= OnTimerTick;

        /// <summary>
        /// The OnAppearing.
        /// </summary>
        protected override void OnAppearing()
        {
            base.OnAppearing();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(0.1);
            timer.Tick += this.OnTimerTick;
            timer.Start();
        }

        /// <summary>
        /// The OnTimerTick.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        void OnTimerTick(object? sender, EventArgs e)
        {
            progressBar.Progress += 0.025;
            if (progressBar.Progress == 1)
            {
                progressBar.Progress = 0;
                // timer.Stop();
            }

        }

        #endregion
    }
}