// <copyright file="OrientationChangedEventArgs.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core
{
    using System;

    /// <summary>
    /// Arguments to pass to event handlers.
    /// </summary>
    public class OrientationChangedEventArgs : EventArgs
    {
        #region Properties

        /// <summary>
        /// Gets or sets the Orientation.
        /// Gets or sets device orientation
        /// </summary>
        public DeviceOrientations Orientation { get; set; }

        #endregion
    }
}