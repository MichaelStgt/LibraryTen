// <copyright file="DeviceOrientationService.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#if ANDROID

namespace LibraryTen.Services
{
    using Android.App;
    using Android.Content.PM;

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

            // Android.App.Activity? activity = Platform.CurrentActivity;
            Activity? activity = ActivityStateManager.Default.GetCurrentActivity();
            if (activity != null)
            {
                switch (displayOrientation)
                {
                    case DisplayOrientation.Portrait:

                        activity.RequestedOrientation = ScreenOrientation.Portrait;
                        return true;
                    case DisplayOrientation.Landscape:
                        activity.RequestedOrientation = ScreenOrientation.Landscape;
                        return true;
                    default:
                        activity.RequestedOrientation = ScreenOrientation.Unspecified;
                        return false;
                }
            }

            // Check, which method is the better on to get the current Activity
            throw new NotImplementedException();
            // return false;
        }

        /// <summary>
        /// The UnlockOrientation.
        /// </summary>
        /// <returns>The <see cref="bool"/>.</returns>
        public partial bool UnlockOrientation()
        {
            Android.App.Activity? activity = Platform.CurrentActivity;
            if (activity != null)
            {
                activity.RequestedOrientation = ScreenOrientation.Unspecified;
                return true;
            }
            return false;
        }

        #endregion
    }
}
#endif