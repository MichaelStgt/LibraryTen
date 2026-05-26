// <copyright file="DeviceOrientationService.windows.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#if WINDOWS

namespace LibraryTen.Services
{
    /// <summary>
    /// Defines the <see cref="DeviceOrientationService" />.
    /// </summary>
    public partial class DeviceOrientationService
    {
        #region Methods

        /// <summary>
        /// The GetOrientation.
        /// </summary>
        /// <returns>The <see cref="DeviceOrientation"/>.</returns>
        public partial DisplayOrientation? GetOrientation()
        {
            return this.DeviceDisplay.MainDisplayInfo.Orientation;
        }

        /// <summary>
        /// The LockOrientation.
        /// </summary>
        /// <param name="displayOrientation">The displayOrientation<see cref="DisplayOrientation"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public partial bool LockOrientation(DisplayOrientation displayOrientation)
        {
            return false;
        }

        /// <summary>
        /// The UnlockOrientation.
        /// </summary>
        /// <returns>The <see cref="bool"/>.</returns>
        public partial bool UnlockOrientation()
        {
            return false;
        }

        #endregion
    }
}
#endif