// <copyright file="DeviceOrientation.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core
{
    /// <summary>
    /// Defines the <see cref="DeviceOrientation" />.
    /// Look at the fork of the Plugin at
    /// https://github.com/MichaelStgt/Xamarin.Plugin.DeviceOrientation
    /// Todo: Implement this into the Library and remove the project.
    /// </summary>
    public static class DeviceOrientation
    {
        #region Fields

        /// <summary>
        /// Defines the defaultImplementation.
        /// </summary>
        private static IDeviceOrientation? defaultImplementation;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the Default.
        /// Provides the default implementation for static usage of this API.
        /// </summary>
        public static IDeviceOrientation Default =>
            defaultImplementation ??= new DeviceOrientationImplementation();

        #endregion

        #region Methods

        /// <summary>
        /// The SetDefault.
        /// </summary>
        /// <param name="implementation">The implementation<see cref="IDeviceOrientation"/>.</param>
        internal static void SetDefault(IDeviceOrientation? implementation) =>
            defaultImplementation = implementation;

        #endregion
    }
}
