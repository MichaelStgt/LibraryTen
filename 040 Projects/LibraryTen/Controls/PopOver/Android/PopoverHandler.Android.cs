// <copyright file="PopoverHandler.Android.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if ANDROID

namespace LibraryTen.Handler
{
    using LibraryTen.Controls;
    using Microsoft.Maui.Handlers;

    /// <summary>
    /// The popover Handler.
    /// </summary>
    public partial class PopoverHandler : ElementHandler<IPopover, SimplePopupWindow>
    {
        #region Methods

        /// <summary>
        /// Maps the content.
        /// </summary>
        /// <param name="handler">The Handler.</param>
        /// <param name="popover">The popover.</param>
        public static void MapContent(PopoverHandler handler, IPopover popover)
        {
            handler.PlatformView.SetContent(popover);
        }

        /// <summary>
        /// Maps the hide.
        /// </summary>
        /// <param name="handler">The Handler.</param>
        /// <param name="popover">The popover.</param>
        /// <param name="parentView">The arg3.</param>
        public static void MapHide(PopoverHandler handler, IPopover popover, object? parentView)
        {
            handler.PlatformView.Hide();
        }

        /// <summary>
        /// The MapHorizontalOptions.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        public static void MapHorizontalOptions(PopoverHandler handler, IPopover popover, object? parentView)
        {
            if (parentView is not IElement anchor)
            {
                return;
            }

            handler.HorizontalOptions = popover.HorizontalOptions;
        }

        /// <summary>
        /// The MapMargin.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        public static void MapMargin(PopoverHandler handler, IPopover popover, object? parentView)
        {
            if (parentView is not IElement anchor)
            {
                return;
            }

            handler.Margin = popover.Margin;
        }

        /// <summary>
        /// The MapLayoutAlignment.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        public static void MapPlacementOptions(PopoverHandler handler, IPopover popover, object? parentView)
        {
            if (parentView is not IElement anchor)
            {
                return;
            }

            handler.PlacementOptions = popover.PlacementOptions;
        }

        /// <summary>
        /// Maps the show.
        /// </summary>
        /// <param name="handler">The Handler.</param>
        /// <param name="popover">The popover.</param>
        /// <param name="parentView">The parent view.</param>
        public static void MapShow(PopoverHandler handler, IPopover popover, object? parentView)
        {
            if (parentView is not IElement anchor)
            {
                return;
            }

            handler.PlatformView.Show(anchor);
        }

        /// <summary>
        /// Creates the platform element.
        /// </summary>
        /// <returns>A SimplePopupWindow.</returns>
        protected override SimplePopupWindow CreatePlatformElement()
        {
            var mauiContext = this.MauiContext ?? throw new InvalidOperationException("MauiContext cannot be null.");
            var context = mauiContext.Context ?? throw new InvalidOperationException("MauiContext.Context cannot be null.");
            return new SimplePopupWindow(context, mauiContext);
        }

        /// <summary>
        /// Connect Handler.
        /// </summary>
        /// <param name="platformView">The platform view.</param>
        protected override void ConnectHandler(SimplePopupWindow platformView)
        {
            platformView.SetElement(this.VirtualView);
            base.ConnectHandler(platformView);
        }

        /// <summary>
        /// Disconnects the Handler.
        /// </summary>
        /// <param name="platformView">The platform view.</param>
        protected override void DisconnectHandler(SimplePopupWindow platformView)
        {
            platformView.CleanUp();
        }

        #endregion
    }
}

#endif