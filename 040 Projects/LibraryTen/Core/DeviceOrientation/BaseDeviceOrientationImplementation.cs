// <copyright file="BaseDeviceOrientationImplementation.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core
{
    /// <summary>
    /// The base device orientation implementation.
    /// This is based on the Plugin.Maui.DeviceOrientation.
    /// https://github.com/MichaelStgt/Plugin.Maui.DeviceOrientation
    /// </summary>
    public abstract class BaseDeviceOrientationImplementation : IDeviceOrientation, IDisposable
    {
        /// <summary>
        /// The disposed.
        /// </summary>
        private bool disposed;

        /// <summary>
        /// Finalizes an instance of the <see cref="BaseDeviceOrientationImplementation"/> class.
        /// </summary>
        ~BaseDeviceOrientationImplementation()
        {
            this.Dispose(false);
        }

        /// <summary>
        ///     Event that fires when orientation changes
        /// </summary>
        public event OrientationChangedEventHandler? OrientationChanged;

        /// <summary>
        ///     Gets the current device orientation.
        /// </summary>
        public abstract DeviceOrientations CurrentOrientation
        {
            get;
        }

        /// <summary>
        ///     Lock orientation in the specified position.
        /// </summary>
        /// <param name="orientation">Position for lock.</param>
        public abstract void LockOrientation(DeviceOrientations orientation);

        /// <summary>
        ///     Unlock orientation.
        /// </summary>
        public abstract void UnlockOrientation();

        /// <summary>
        ///     Dispose of class and parent classes.
        /// </summary>
        public void Dispose()
        {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        ///     When orientation changes.
        /// </summary>
        /// <param name="e">.</param>
        protected virtual void OnOrientationChanged(OrientationChangedEventArgs e)
        {
            this.OrientationChanged?.Invoke(this, e);
        }

        /// <summary>
        ///     Dispose method
        /// </summary>
        /// <param name="disposing">.</param>
        public virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                // if (disposing)
                // {
                //    // dispose only
                // }

                this.disposed = true;
            }
        }
    }
}