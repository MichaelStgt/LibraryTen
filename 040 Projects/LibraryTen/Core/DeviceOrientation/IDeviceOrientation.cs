// <copyright file="IDeviceOrientation.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core
{
    /// <summary>
    /// Provide relevant comments for your API.
    /// </summary>
    public interface IDeviceOrientation
    {
        /// <summary>
        ///     Event handler when orientation changes
        /// </summary>
        event OrientationChangedEventHandler OrientationChanged;

        /// <summary>
        ///     Gets current device orientation.
        /// </summary>
        DeviceOrientations CurrentOrientation { get; }



        /// <summary>
        ///     Lock orientation in the specified position.
        /// </summary>
        /// <param name="orientation">Position for lock.</param>
        void LockOrientation(DeviceOrientations orientation);

        /// <summary>
        ///     Unlock orientation.
        /// </summary>
        void UnlockOrientation();
    }





}
