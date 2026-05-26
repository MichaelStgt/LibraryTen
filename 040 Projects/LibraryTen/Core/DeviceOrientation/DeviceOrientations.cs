// <copyright file="DeviceOrientations.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core
{
    /// <summary>
    ///     Current device orientation
    /// </summary>
    public enum DeviceOrientations : uint
    {
        /// <summary>
        ///     Undefined or other orientation
        /// </summary>
        Undefined = 0U,

        /// <summary>
        ///     When rotate the device 0 degrees
        /// </summary>
        Portrait = 2U,

        /// <summary>
        ///     When rotate the device 90 degrees
        /// </summary>
        Landscape = 1U,

        /// <summary>
        ///     When rotate the device 180 degrees
        /// </summary>
        PortraitFlipped = 8U,

        /// <summary>
        ///     When rotate the device 270 degrees
        /// </summary>
        LandscapeFlipped = 4U,

        /// <summary>
        ///     When the device orientation is unknown
        /// </summary>
        Unknown = 16U,
    }
}