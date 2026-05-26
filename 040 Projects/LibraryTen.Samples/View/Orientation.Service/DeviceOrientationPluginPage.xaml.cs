// <copyright file="DeviceOrientationPluginPage.xaml.cs" company="Behr, Michael">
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

    /// <summary>
    /// Defines the <see cref="DeviceOrientationPluginPage" />.
    /// </summary>
    [SampleInfo("Device Orientation Plugin Page", "Using the Device Orientation Plugin.")]
    public partial class DeviceOrientationPluginPage : ContentPage
    {
        #region Fields

        ///// <summary>
        ///// Defines the orientation.
        ///// </summary>
        // private IDeviceOrientation orientation;
        private IDeviceOrientation DeviceOrientation => LibraryTen.Core.DeviceOrientation.Default;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DeviceOrientationPluginPage"/> class.
        /// </summary>
        /// <param name="orientation">The orientation<see cref="IDeviceOrientation"/>.</param>
        public DeviceOrientationPluginPage(/*IDeviceOrientation orientation*/)
        {
            // this.orientation = orientation;

            this.InitializeComponent();

            //var x = new LibraryTen.Services.DeviceOrientationService();

            //var y = x.GetOrientation();
            var x = this.DeviceOrientation.CurrentOrientation;
            MainThread.BeginInvokeOnMainThread(() =>
            {
                // this.orientation.LockOrientation(LibraryTen.Core.DeviceOrientations.Landscape);
                // Task.Delay(5000).Wait();
                var x = this.DeviceOrientation.CurrentOrientation;
                this.DeviceDisplayInfoLabel.Text = x.ToString();
                // this.DeviceOrientation.LockOrientation(LibraryTen.Core.DeviceOrientations.Portrait);
                // this.DeviceOrientation.LockOrientation(LibraryTen.Core.DeviceOrientations.LandscapeFlipped);
                // Task.Delay(5000).Wait();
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