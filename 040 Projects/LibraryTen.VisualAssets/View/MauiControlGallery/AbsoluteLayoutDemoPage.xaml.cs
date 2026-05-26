// <copyright file="AbsoluteLayoutDemoPage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.VisualAssets.View
{
    using Microsoft.Maui.Controls;
    using Microsoft.Maui.Graphics;
    using MVVMBaseTen.ViewModel;
    using System;
    using System.Diagnostics;

    /// <summary>
    /// Defines the <see cref="AbsoluteLayoutDemoPage" />.
    /// </summary>
    public partial class AbsoluteLayoutDemoPage : ContentPage, IShellNavigationTarget
    {

        /// <summary>
        /// Defines the isRunning.
        /// </summary>
        bool isRunning = true;

        /// <summary>
        /// Defines the timer.
        /// </summary>
        Timer? timer;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbsoluteLayoutDemoPage"/> class.
        /// </summary>
        public AbsoluteLayoutDemoPage()
        {
            this.InitializeComponent();
        }
        ~AbsoluteLayoutDemoPage() => timer?.Dispose();

        public IObservableViewModel? ViewModel
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        /// <summary>
        /// The OnAppearing.
        /// </summary>
        protected override void OnAppearing()
        {

            base.OnAppearing();
            if (this.isRunning)
            {
                DateTime beginTime = DateTime.Now;
                try
                {
                    timer = new Timer(new TimerCallback((s) =>
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            double seconds = (DateTime.Now - beginTime).TotalSeconds;
                            double offset = 1 - Math.Abs((seconds % 2) - 1);

                            AbsoluteLayout.SetLayoutBounds(text1,
                                new Rect(offset, offset,
                                    AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize));

                            AbsoluteLayout.SetLayoutBounds(text2,
                                new Rect(1 - offset, offset,
                                    AbsoluteLayout.AutoSize, AbsoluteLayout.AutoSize));
                        })),
                        null,
                        TimeSpan.Zero,
                        TimeSpan.FromSeconds(1.0 / 30));
                }
                catch (Exception)
                {
                    Debug.WriteLine("Exception in timer setup or execution.");
                }
            }
        }

        /// <summary>
        /// The OnDisappearing.
        /// </summary>
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            this.isRunning = false;
        }

    }
}
