// <copyright file="DeviceOrientation.android.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#if ANDROID
namespace LibraryTen.Core
{
    using Android.Content;
    using Android.Content.PM;
    using Android.Content.Res;
    using Android.Hardware;
    using Android.Runtime;
    using Android.Views;

    /// <summary>
    /// The device orientation implementation.
    /// </summary>
    public partial class DeviceOrientationImplementation : BaseDeviceOrientationImplementation, IDeviceOrientation
    {
        /// <summary>
        /// The listener.
        /// </summary>
        private readonly OrientationListener listener;

        /// <summary>
        /// The disposed.
        /// </summary>
        private bool disposed;

        /// <summary>
        /// Is listener enabled.
        /// </summary>
        private bool isListenerEnabled = true;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeviceOrientationImplementation"/> class.
        /// </summary>
        public DeviceOrientationImplementation()
        {
            this.listener = new OrientationListener(this.OnOrientationChanged);

            if (this.listener.CanDetectOrientation())
            {
                this.listener.Enable();
            }
        }

        /// <summary>
        /// Sets a value indicating whether listener enabled.
        /// </summary>
        /// <value>A bool.</value>
        protected bool IsListenerEnabled
        {
            set
            {
                if (this.listener == null)
                {
                    return;
                }

                if (value == this.isListenerEnabled)
                {
                    return;
                }

                if (value)
                {
                    this.listener.Enable();
                }
                else
                {
                    this.listener.Disable();
                }

                this.isListenerEnabled = value;
            }
        }




        /// <summary>
        /// Gets the current orientation.
        /// </summary>
        /// <value>A DeviceOrientations</value>
        public override DeviceOrientations CurrentOrientation
        {
            get
            {
                Android.App.Activity? activity = Platform.CurrentActivity;
                // var rotation = activity.WindowManager.DefaultDisplay.Rotation;
                var rotation = activity?.WindowManager?.DefaultDisplay?.Rotation ?? SurfaceOrientation.Rotation0;
                return this.Convert(rotation);
            }
        }

        /// <summary>
        /// Lock the orientation.
        /// </summary>
        /// <param name="orientation">The orientation.</param>
        public override void LockOrientation(DeviceOrientations orientation)
        {
            Android.App.Activity? activity = Platform.CurrentActivity;

            if (activity != null)
            {
                activity.RequestedOrientation = this.Convert(orientation);
            }
        }

        /// <summary>
        /// Unlock the orientation.
        /// </summary>
        public override void UnlockOrientation()
        {
            Android.App.Activity? activity = Platform.CurrentActivity;
            if (activity != null)
            {
                activity.RequestedOrientation = this.Convert(DeviceOrientations.Undefined);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="disposing">If true, disposing.</param>
        public override void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing && this.listener != null)
                {
                    this.listener.Disable();
                    this.listener.Dispose();
                }

                this.disposed = true;
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// Notifies orientation change.
        /// </summary>
        /// <param name="newOrientation">The new orientation.</param>
        /// <param name="isForms">If true, is forms.</param>
        /// <exception cref="InvalidCastException"></exception>
        public static void NotifyOrientationChange(Orientation newOrientation, bool isForms = true)
        {
            var instance = (DeviceOrientationImplementation)DeviceOrientation.Default;

            if (instance == null)
            {
                throw new InvalidCastException("Cast from IDeviceOrientation to Android.DeviceOrientationImplementation");
            }

            instance.IsListenerEnabled = !isForms;

            instance.OnOrientationChanged(new OrientationChangedEventArgs
            {
                Orientation = DeviceOrientation.Default.CurrentOrientation
            });
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orientation">The orientation.</param>
        /// <returns>A ScreenOrientation</returns>
        private ScreenOrientation Convert(DeviceOrientations orientation)
        {
            switch (orientation)
            {
                case DeviceOrientations.Portrait:
                    return ScreenOrientation.Portrait;
                case DeviceOrientations.PortraitFlipped:
                    return ScreenOrientation.ReversePortrait;
                case DeviceOrientations.Landscape:
                    return ScreenOrientation.Landscape;
                case DeviceOrientations.LandscapeFlipped:
                    return ScreenOrientation.ReverseLandscape;
                default:
                    return ScreenOrientation.Unspecified;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="orientation">The orientation.</param>
        /// <returns>A DeviceOrientations</returns>
        public DeviceOrientations Convert(SurfaceOrientation orientation)
        {
            switch (orientation)
            {
                case SurfaceOrientation.Rotation0:
                    return DeviceOrientations.Portrait;
                case SurfaceOrientation.Rotation180:
                    return DeviceOrientations.PortraitFlipped;
                case SurfaceOrientation.Rotation90:
                    return DeviceOrientations.Landscape;
                case SurfaceOrientation.Rotation270:
                    return DeviceOrientations.LandscapeFlipped;
                default:
                    return DeviceOrientations.Undefined;
            }
        }
    }



    /// <summary>
    ///     OrientationEventListener Android API:
    ///     http://developer.android.com/reference/android/view/OrientationEventListener.html
    /// </summary>
    public class OrientationListener : OrientationEventListener
    {
        /// <summary>
        /// On orientation changed.
        /// </summary>
        private readonly Action<OrientationChangedEventArgs>? _onOrientationChanged;

        /// <summary>
        /// The cached orientation.
        /// </summary>
        private DeviceOrientations _cachedOrientation;

        /// <summary>
        /// Initializes a new instance of the <see cref="OrientationListener"/> class.
        /// </summary>
        /// <param name="onOrientationChanged">The on orientation changed.</param>
        public OrientationListener(Action<OrientationChangedEventArgs> onOrientationChanged)
            : base(Platform.AppContext, SensorDelay.Normal)
        {
            this._onOrientationChanged = onOrientationChanged;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrientationListener"/> class.
        /// </summary>
        /// <param name="javaReference">The java reference.</param>
        /// <param name="transfer">The transfer.</param>
        public OrientationListener(IntPtr javaReference, JniHandleOwnership transfer)
            : base(javaReference, transfer)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrientationListener"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        public OrientationListener(Context context)
            : base(context)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="OrientationListener"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="rate">The rate.</param>
        public OrientationListener(Context context, SensorDelay rate)
            : base(context, rate)
        {
        }

        /// <summary>
        /// On orientation changed.
        /// </summary>
        /// <param name="rotationDegrees">The rotation degrees.</param>
        public override void OnOrientationChanged(int rotationDegrees)
        {
            if (Platform.CurrentActivity == null)
            {
                return;
            }
            var currentOrientation = DeviceOrientation.Default.CurrentOrientation;

            if (currentOrientation != this._cachedOrientation)
            {
                this._cachedOrientation = currentOrientation;

                // Fix CS8602: Dereference of a possibly null reference.
                if (this._onOrientationChanged != null)
                {
                    this._onOrientationChanged(new OrientationChangedEventArgs
                    {
                        Orientation = currentOrientation
                    });
                }
            }
        }
    }
}
#endif