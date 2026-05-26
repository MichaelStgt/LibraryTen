// <copyright file="DeviceOrientation.windows.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#if WINDOWS
namespace LibraryTen.Core
{
    using Windows.Graphics.Display;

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
        // private /*readonly*/ Microsoft.Graphics.Display.DisplayInformation displayInformation2;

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
            // this.displayInformation = DisplayInformation.GetForCurrentView();
            // var orientation = DeviceDisplay.MainDisplayInfo.Orientation;
            //switch
            //{
            //    DisplayOrientation.Portrait => DeviceOrientations.Portrait ?? DeviceOrientations.Portrait,
            //    DisplayOrientation.Landscape => this.LandscapeValue ?? this.DefaultValue,
            //    _ => this.DefaultValue
            //};

            //var popOver = Application.Current.Windows[0];
            //Page p = popOver.Page;
            //if (p != null)
            //{

            //    var y = p.Width;
            //    var z = p.Height;
            //}

            //MainThread.BeginInvokeOnMainThread(() =>
            //{
            //    // Use the current AppWindow's WindowId to get the DisplayInformation for the current window
            //    var windowId = Microsoft.UI.Windowing.AppWindow.GetFromWindowId(
            //        Microsoft.UI.Win32Interop.GetWindowIdFromWindow(
            //            WinRT.Interop.WindowNative.GetWindowHandle(
            //                Microsoft.UI.Xaml.Window.Current
            //            )
            //        )
            //    ).Id;

            //    this.displayInformation2 = Microsoft.Graphics.Display.DisplayInformation.CreateForWindowId(windowId);
            //    // this.displayInformation.AdvancedColorInfoChanged += this.DisplayInformationOnOrientationChanged;
            //    //this.displayInformation = DisplayInformation.CreateForWindowId(windowId);
            //    //this.displayInformation.OrientationChanged += this.DisplayInformationOnOrientationChanged;
            //});
            //return;
            //// DisplayInformation.GetForCurrentView(); doesn't work in WinUI 3.0
            //// We need to find another way for Windows, but as most Windows devices 
            //// aren't rotating, we can leave it like this for now.
            //MainThread.BeginInvokeOnMainThread(() =>
            //{
            //    this.displayInformation = DisplayInformation.GetForCurrentView();
            //    this.displayInformation.OrientationChanged += this.DisplayInformationOnOrientationChanged;
            //});
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the CurrentOrientation.
        /// </summary>
        public override DeviceOrientations CurrentOrientation
        {
            get
            {
                DisplayOrientation orientation = DeviceDisplay.MainDisplayInfo.Orientation;

                if (orientation == DisplayOrientation.Landscape /*|| orientation == DisplayOrientation.LandscapeFlipped*/)
                {
                    return DeviceOrientations.Landscape;
                }
                else if (orientation == DisplayOrientation.Portrait /*|| orientation == DisplayOrientation.PortraitFlipped*/)
                {
                    return DeviceOrientations.Portrait;
                }

                return DeviceOrientations.Unknown;
                //var popOver = Application.Current.Windows[0];
                //Page p = popOver.Page;

                //if (p != null)
                //{

                //    var y = popOver.Width;
                //    var z = p.Height;
                //    if (y > z)
                //    {
                //        return DeviceOrientations.Landscape;
                //    }
                //    else
                //    {
                //        return DeviceOrientations.Portrait;
                //    }
                //}

                // return (DeviceOrientations)this.displayInformation.CurrentOrientation;
            }
        }

        //    public DeviceOrientations CurrentOrientation2 =>
        //(DeviceOrientations)this.displayInformation2.;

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
                //if (disposing)
                //{
                //    this.displayInformation.OrientationChanged -= this.DisplayInformationOnOrientationChanged;
                //}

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
            // return;
            DisplayInformation.AutoRotationPreferences = (DisplayOrientations)orientation;
        }

        /// <summary>
        /// The UnlockOrientation.
        /// </summary>
        public override void UnlockOrientation()
        {
            // return;
            DisplayInformation.AutoRotationPreferences = DisplayOrientations.Landscape
                                                         | DisplayOrientations.LandscapeFlipped
                                                         | DisplayOrientations.Portrait
                                                         | DisplayOrientations.PortraitFlipped;
        }

        /// <summary>
        /// The DisplayInformationOnOrientationChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="DisplayInformation"/>.</param>
        /// <param name="args">The args<see cref="object"/>.</param>
        private void DisplayInformationOnOrientationChanged(DisplayInformation sender, object args)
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