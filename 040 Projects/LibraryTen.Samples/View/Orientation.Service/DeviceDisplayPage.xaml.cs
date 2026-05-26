// <copyright file="DeviceDisplayInfoPage.xaml.cs" company="Behr, Michael">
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
    /// Defines the <see cref="DeviceDisplayInfoPage" />.
    /// </summary>
    [SampleInfo("Device Display Info Page", "Using the .net MAUI build in Device Display Info Service.")]
    public partial class DeviceDisplayInfoPage : ContentPage
    {
        #region Fields

        ///// <summary>
        ///// Defines the orientation.
        ///// </summary>
        // private IDeviceOrientation orientation;
        // private IDeviceOrientation DeviceOrientation => LibraryTen.Core.DeviceOrientation.Default;
        private IDeviceDisplay? DeviceDisplay; // => LibraryTen.Core.DeviceDisplay.Default;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DeviceDisplayInfoPage"/> class.
        /// </summary>
        /// <param name="orientation">The orientation<see cref="IDeviceOrientation"/>.</param>
        public DeviceDisplayInfoPage(IDeviceDisplay? deviceDisplay)
        {
            this.InitializeComponent();
            this.DeviceDisplay = deviceDisplay;
            this.DeviceDisplayInfoLabel.Text = this.DeviceDisplay?.MainDisplayInfo.Orientation.ToString();
        }

        #endregion
    }
}