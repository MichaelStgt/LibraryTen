// <copyright file="DeviceOrientation.windows.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#if !ANDROID && !IOS && !WINDOWS && !MACCATALYST
namespace LibraryTen.Core
{

    /// <summary>
    /// Defines the <see cref="DeviceOrientationImplementation" />.
    /// </summary>
    public partial class DeviceOrientationImplementation : BaseDeviceOrientationImplementation, IDeviceOrientation
    {
        #region Fields

        /// <summary>
        /// Defines the _displayInformation.
        /// </summary>
        // private /*readonly*/ DisplayInformation displayInformation;

        /// <summary>
        /// Defines the _disposed.
        /// </summary>
        private bool disposed;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DeviceOrientationImplementation"/> class.
        /// </summary>
        public DeviceOrientationImplementation()
        {
            // DisplayInformation.GetForCurrentView(); doesn't work in WinUI 3.0
            // We need to find another way for Windows, but as most Windows devices 
            // aren't rotating, we can leave it like this for now.
            //MainThread.BeginInvokeOnMainThread(() =>
            //{

            //});
            return;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the CurrentOrientation.
        /// </summary>
        public override DeviceOrientations CurrentOrientation => throw new NotImplementedException();
        // (DeviceOrientations)this.displayInformation.CurrentOrientation;

        #endregion

        #region Methods

        /// <summary>
        /// The Dispose.
        /// </summary>
        /// <param name="disposing">The disposing<see cref="bool"/>.</param>
        public override void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    // this.displayInformation.OrientationChanged -= this.DisplayInformationOnOrientationChanged;
                }

                this.disposed = true;
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// The LockOrientation.
        /// </summary>
        /// <param name="orientation">The orientation<see cref="DeviceOrientations"/>.</param>
        public override void LockOrientation(DeviceOrientations orientation)
        {
            return;
        }

        /// <summary>
        /// The UnlockOrientation.
        /// </summary>
        public override void UnlockOrientation()
        {
            return;
        }

        /// <summary>
        /// The DisplayInformationOnOrientationChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="DisplayInformation"/>.</param>
        /// <param name="args">The args<see cref="object"/>.</param>
        private void DisplayInformationOnOrientationChanged(object sender, object args)
        {
            this.OnOrientationChanged(new OrientationChangedEventArgs
            {
                Orientation = this.CurrentOrientation,
            });
        }

        #endregion
    }
}
#endif
