// <copyright file="SimplePopupWindow.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if ANDROID

namespace LibraryTen.Handler
{
    using System.Diagnostics.CodeAnalysis;
    using Android.Content;
    using Android.Graphics.Drawables;
    using Android.Widget;
    using LibraryTen.Controls;
    using Microsoft.Maui;
    using Microsoft.Maui.Platform;
    using AView = Android.Views.View;
    using Math = System.Math;

    /// <summary>
    /// The simple popup window.
    /// </summary>
    public class SimplePopupWindow : PopupWindow
    {
        #region Fields

        /// <summary>
        /// Defines the mauiContext.
        /// </summary>
        private readonly IMauiContext mauiContext;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SimplePopupWindow"/> class.
        /// </summary>
        /// <param name="context">The context<see cref="Context"/>.</param>
        /// <param name="mauiContext">The mauiContext<see cref="IMauiContext"/>.</param>
        public SimplePopupWindow(Context context, IMauiContext mauiContext)
            : base(context)
        {
            this.mauiContext = mauiContext ?? throw new ArgumentNullException(nameof(mauiContext));

            this.OutsideTouchable = true;
            this.Focusable = true;
            this.Elevation = 0;

            this.SetBackgroundDrawable(new ColorDrawable(Colors.Transparent.ToPlatform()));
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the VirtualView.
        /// </summary>
        public IPopover? VirtualView
        {
            get; private set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Clean up.
        /// </summary>
        public void CleanUp()
        {
            this.VirtualView = null;
        }

        /// <summary>
        /// Hide this window.
        /// </summary>
        public void Hide()
        {
            this.Dismiss();
        }

        /// <summary>
        /// Sets the content.
        /// </summary>
        /// <param name="popup">The popup.</param>
        public void SetContent(IPopover popup)
        {
            if (popup.Content is null)
            {
                return;
            }

            try
            {
                var content = popup.Content.ToPlatform(this.mauiContext);

                this.ContentView = content;
            }
            catch (Exception ex)
            {
                ex.WriteLine(nameof(this.SetContent), ex.Message);
                // throw;
            }
        }

        /// <summary>
        /// Sets the element.
        /// </summary>
        /// <param name="element">The element.</param>
        public /*AView*/ void SetElement(IPopover element)
        {
            ArgumentNullException.ThrowIfNull(element);

            this.VirtualView = element;

            // this.SetContent(this.VirtualView);

            // return this.ContentView;
        }

        /// <summary>
        /// Shows the Popup at the position of the Anchor.
        /// </summary>
        /// <param name="anchor">The anchor.</param>
        public void Show(IElement anchor)
        {
            if (this.VirtualView is null)
            {
                return;
            }

            Size measure = (this.VirtualView.Content as IView).Measure(double.PositiveInfinity, double.PositiveInfinity);
            double density = DeviceDisplay.Current.MainDisplayInfo.Density;
            int width = (int)Math.Round(measure.Width * density);
            int height = (int)Math.Round(measure.Height * density);

            // var content = VirtualView.Content.ToPlatform(mauiContext);
            // content.Measure(ViewGroup.LayoutParams.WrapContent, ViewGroup.LayoutParams.WrapContent);

            // content.Post(() =>
            // {
            //    VirtualView.Content.Layout(new Rect(0, 0, width, height));
            // });

            if (anchor is Microsoft.Maui.Controls.Page page)
            {
                Debug.WriteLine(string.Empty);
                if (this.VirtualView.Parent != null)
                {
                    AView? platformAnchor = this.VirtualView.Parent.ToPlatform(this.mauiContext);
                    var shift = (int)Math.Round(72 * density);
                    this.ShowAtLocation(platformAnchor, Android.Views.GravityFlags.Right | Android.Views.GravityFlags.Top, 0, shift);
                }
                else
                {
                    throw new ArgumentException("Parent of the Virtual View is null");
                }

                // return;
                // this.ShowAsDropDown(platformAnchor, 0, 8, Android.Views.GravityFlags.Right);
                return;
            }

            // Height and Width have to be set to not show the PopupWindow outside of screen bounds
            if (width != 0 || height != 0)
            {
                this.Width = width;
                this.Height = height;
                // this.VirtualView.Content.Layout(new Rect(0, 0, width, height));
                this.VirtualView.Content.Arrange(new Rect(0, 0, width, height));
            }

            if (anchor is not null)
            {
                var platformAnchor = anchor.ToPlatform(this.mauiContext);
                this.ShowAsDropDown(platformAnchor);
            }
            else
            {
                ArgumentNullException.ThrowIfNull(this.VirtualView.Parent);
                var platformAnchor = this.VirtualView.Parent.ToPlatform(this.mauiContext);
                this.ShowAsDropDown(platformAnchor);
            }
        }

        /// <summary>
        /// Dispose this.
        /// </summary>
        /// <param name="disposing">If true, disposing.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.VirtualView = null;
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// Try create container.
        /// </summary>
        /// <param name="popup">The popup.</param>
        /// <param name="container">The container.</param>
        /// <returns>A bool.</returns>
        private bool TryCreateContainer(in IPopover popup, [NotNullWhen(true)] out AView? container)
        {
            container = null;

            if (popup.Content is null)
            {
                return false;
            }

            container = popup.Content.ToPlatform(this.mauiContext);

            return true;
        }

        #endregion
    }
}

#endif