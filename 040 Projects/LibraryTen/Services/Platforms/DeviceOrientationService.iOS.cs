#if IOS || MACCATALYST

namespace LibraryTen.Services
{
    using System;
    using UIKit;

    /// <summary>
    /// Defines the <see cref="DeviceOrientationService" />.
    /// </summary>
    public partial class DeviceOrientationService
    {
        #region Methods

        /// <summary>
        /// The GetOrientation.
        /// </summary>
        /// <returns>The <see cref="DisplayOrientation?"/>.</returns>
        public partial DisplayOrientation? GetOrientation()
        {
            return this.DeviceDisplay.MainDisplayInfo.Orientation;
        }

        // public partial bool LockOrientation(DeviceOrientation orientation)

        /// <summary>
        /// The SetOrientation.
        /// </summary>
        /// <param name="displayOrientation">The displayOrientation<see cref="DisplayOrientation"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public partial bool LockOrientation(DisplayOrientation displayOrientation)
        {
            if (displayOrientation == DisplayOrientation.Unknown)
            {
                return false;
            }
#if (IOS && !__IOS_9_0__) || (MACCATALYST && !__MACCATALYST_9_0__)
            if (displayOrientation == DisplayOrientation.Portrait)
            {
#pragma warning disable CA1422 // Suppress obsolete API usage warning for supported versions
                UIApplication.SharedApplication.SetStatusBarOrientation(UIInterfaceOrientation.Portrait, true);
#pragma warning restore CA1422
            }
            else if (displayOrientation == DisplayOrientation.Landscape)
            {
#pragma warning disable CA1422
                UIApplication.SharedApplication.SetStatusBarOrientation(UIInterfaceOrientation.LandscapeLeft, true);
#pragma warning restore CA1422
            }
#else
            // SetStatusBarOrientation is obsolete and not supported on iOS 9+ and MacCatalyst 9+.
            // There is no supported public API to programmatically set orientation in these versions.
            throw new NotImplementedException("Setting the Device Orientation is not supported on iOS 9+ or MacCatalyst 9+.");
#endif
            throw new NotImplementedException("Setting the Device Orientation is not supported on iOS");
            // return false;
        }

        /// <summary>
        /// The UnlockOrientation.
        /// </summary>
        /// <returns>The <see cref="bool"/>.</returns>
        public partial bool UnlockOrientation()
        {
            // throw new NotImplementedException("Unlocking the Device Orientation is not yet supported on iOS");
            return false;
        }

        #endregion
    }
}
#endif