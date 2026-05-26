// <copyright file="DeviceOrientationService2.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Services
{
    /// <summary>
    /// Defines the <see cref="DeviceOrientationService" />.
    /// </summary>
    public partial class DeviceOrientationService
    {
        #region Methods

        IDeviceDisplay DeviceDisplay => Microsoft.Maui.Devices.DeviceDisplay.Current;

        public DeviceOrientationService()
        {
        }

        public DisplayOrientation? CurrentOrientation =>
            Microsoft.Maui.Devices.DeviceDisplay.Current.MainDisplayInfo.Orientation;

        public partial bool UnlockOrientation();

        /// <summary>
        /// The GetOrientation.
        /// </summary>
        /// <returns>The <see cref="DeviceOrientation"/>.</returns>
        // public partial DeviceOrientation GetOrientation();
        public partial DisplayOrientation? GetOrientation();

        /// <summary>
        /// The LockOrientation.
        /// </summary>
        /// <returns>The <see cref="bool"/>.</returns>
        public partial bool LockOrientation(DisplayOrientation displayOrientation);

        #endregion
    }
}