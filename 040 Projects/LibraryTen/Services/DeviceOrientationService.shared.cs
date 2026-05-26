// <copyright file="DeviceOrientationService2.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#if !ANDROID && !IOS && !WINDOWS && !MACCATALYST
namespace LibraryTen.Services
{
    using Microsoft.Maui.Controls.PlatformConfiguration;

    /// <summary>
    /// Defines the <see cref="DeviceOrientationService" />.
    /// </summary>
    public partial class DeviceOrientationService
    {
        public partial bool UnlockOrientation()
        {
            return false;
        }

        #region Methods

        /// <summary>
        /// The GetOrientation.
        /// </summary>
        /// <returns>The <see cref="DeviceOrientation"/>.</returns>
        public partial DisplayOrientation? GetOrientation()
        {
            return DisplayOrientation.Unknown;
        }

        /// <summary>
        /// The LockOrientation.
        /// </summary>
        /// <returns>The <see cref="bool"/>.</returns>
        public partial bool LockOrientation(DisplayOrientation displayOrientation)
        {
            return false;
        }

        #endregion
    }
}
#endif