// <copyright file="DeviceOrientationServicePage.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.View
{
    // using Plugin.Maui.DeviceOrientation;
    using LibraryTen.Core;
    using LibraryTen.Samples.Attributes;
    using LibraryTen.Services;

    /// <summary>
    /// Defines the <see cref="DeviceOrientationServicePage" />.
    /// </summary>
    [SampleInfo("Device Orientation Service Page", "Using the Device Orientation Service.")]
    public partial class DeviceOrientationServicePage : ContentPage
    {
        #region Fields

        ///// <summary>
        ///// Defines the orientation.
        ///// </summary>
        // private IDeviceOrientation orientation;
        // private IDeviceOrientation DeviceOrientation => LibraryTen.Core.DeviceOrientation.Default;
        private DeviceOrientationService dos;
        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DeviceOrientationServicePage"/> class.
        /// </summary>
        /// <param name="orientation">The orientation<see cref="IDeviceOrientation"/>.</param>
        public DeviceOrientationServicePage(DeviceOrientationService orientation)
        {
            // this.orientation = orientation;

            this.InitializeComponent();
            this.dos = orientation;
            //var x = new LibraryTen.Services.DeviceOrientationService();

            //var y = x.GetOrientation();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                var currentOrientation = this.dos.GetOrientation();
                this.DeviceDisplayInfoLabel.Text = currentOrientation.ToString();

                var y = this.dos.LockOrientation(DisplayOrientation.Landscape);
                //});
                // this.orientation.LockOrientation(LibraryTen.Core.DeviceOrientations.Landscape);
                // Task.Delay(5000).Wait();
                //this.DeviceOrientation.LockOrientation(LibraryTen.Core.DeviceOrientations.LandscapeFlipped);
                //Task.Delay(5000).Wait();
                //LibraryTen.Core.IDeviceOrientation y = LibraryTen.Core.DeviceOrientation.Default;
                //y.LockOrientation(LibraryTen.Core.DeviceOrientations.PortraitFlipped);
                //Task.Delay(5000).Wait();
                //y.LockOrientation(LibraryTen.Core.DeviceOrientations.Portrait);
                //y.UnlockOrientation();
            });

            //this.Dispatcher.Dispatch(() =>
            //{
            //    // this.orientation.LockOrientation(LibraryTen.Core.DeviceOrientations.Landscape);
            //    // Task.Delay(5000).Wait();
            //    this.DeviceOrientation.LockOrientation(LibraryTen.Core.DeviceOrientations.LandscapeFlipped);
            //    Task.Delay(5000).Wait();
            //    LibraryTen.Core.IDeviceOrientation y = LibraryTen.Core.DeviceOrientation.Default;
            //    y.LockOrientation(LibraryTen.Core.DeviceOrientations.PortraitFlipped);
            //    Task.Delay(5000).Wait();
            //    y.LockOrientation(LibraryTen.Core.DeviceOrientations.Portrait);
            //    y.UnlockOrientation();
            //});

            // this.orientation.LockOrientation(DeviceOrientations.LandscapeFlipped);
        }

        #endregion
    }
}