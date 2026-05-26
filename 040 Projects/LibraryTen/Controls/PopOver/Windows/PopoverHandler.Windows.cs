// <copyright file="PopoverHandler.Windows.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if WINDOWS

namespace LibraryTen.Handler
{
    using LibraryTen.Controls;
    using Microsoft.Maui.Handlers;

    /// <summary>
    /// Defines the <see cref="PopoverHandler" />.
    /// </summary>
    public partial class PopoverHandler : ElementHandler<IPopover, SimpleFlyout>
    {
        #region Methods

        /// <summary>
        /// The MapMargin.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The arg3<see cref="object"/>.</param>
        public static void MapMargin(PopoverHandler handler, IPopover popover, object? parentView)
        {
            if (parentView is not IElement anchor)
            {
                return;
            }

            handler.Margin = popover.Margin;
        }

        /// <summary>
        /// The MapContent.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        public static void MapContent(PopoverHandler handler, IPopover popover)
        {
            handler.PlatformView.ConfigureControl();
        }

        /// <summary>
        /// The MapHide.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The arg3<see cref="object"/>.</param>
        public static void MapHide(PopoverHandler handler, IPopover popover, object? parentView)
        {
            handler.PlatformView.Hide();
        }

        /// <summary>
        /// The MapShow.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        public static void MapShow(PopoverHandler handler, IPopover popover, object? parentView)
        {
            if (parentView is not IElement anchor)
            {
                return;
            }

            handler.PlatformView.Show(anchor);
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
        /// The MapPlacementOptions.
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
        /// The ConnectHandler.
        /// </summary>
        /// <param name="platformView">The platformView<see cref="SimpleFlyout"/>.</param>
        protected override void ConnectHandler(SimpleFlyout platformView)
        {
            platformView.SetElement(this.VirtualView);
            base.ConnectHandler(platformView);
        }

        /// <summary>
        /// The CreatePlatformElement.
        /// </summary>
        /// <returns>The <see cref="SimpleFlyout"/>.</returns>
        protected override SimpleFlyout CreatePlatformElement()
        {
            // Behr, Michael: Ensure MauiContext is not null
            if (this.MauiContext == null)
            {
                throw new InvalidOperationException("MauiContext cannot be null");
            }

            return new SimpleFlyout(this.MauiContext);
        }

        /// <summary>
        /// The DisconnectHandler.
        /// </summary>
        /// <param name="platformView">The platformView<see cref="SimpleFlyout"/>.</param>
        protected override void DisconnectHandler(SimpleFlyout platformView)
        {
            platformView.CleanUp();
        }

        #endregion
    }
}

#endif