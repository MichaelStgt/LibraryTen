// <copyright file="PopoverHandler.iOS.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if IOS || MACCATALYST

namespace LibraryTen.Handler
{
    using LibraryTen.Controls;
    using Microsoft.Maui.Handlers;

    /// <summary>
    /// Defines the <see cref="PopoverHandler" />.
    /// </summary>
    public partial class PopoverHandler : ElementHandler<IPopover, PopoverViewController>
    {
        #region Methods

        /// <summary>
        /// The MapContent.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        public static void MapContent(PopoverHandler handler, IPopover popover)
        {
            handler.PlatformView.UpdateContent();
        }

        /// <summary>
        /// The MapHide.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The arg3<see cref="object"/>.</param>
        public static async void MapHide(PopoverHandler handler, IPopover popover, object? parentView)
        {
            var vc = handler.PlatformView.ViewController;
            if (vc is not null)
            {
                await vc.DismissViewControllerAsync(true);
            }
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

            handler.PlatformView?.InitializeView(popover, anchor);
        }

        /// <summary>
        /// The ConnectHandler.
        /// </summary>
        /// <param name="platformView">The platformView<see cref="PopoverViewController"/>.</param>
        protected override void ConnectHandler(PopoverViewController platformView)
        {
            base.ConnectHandler(platformView);
            platformView.SetElement(this.VirtualView);
        }

        /// <summary>
        /// The CreatePlatformElement.
        /// </summary>
        /// <returns>The <see cref="PopoverViewController"/>.</returns>
        protected override PopoverViewController CreatePlatformElement()
        {
            return new PopoverViewController(this.MauiContext!);
        }

        /// <summary>
        /// The DisconnectHandler.
        /// </summary>
        /// <param name="platformView">The platformView<see cref="PopoverViewController"/>.</param>
        protected override void DisconnectHandler(PopoverViewController platformView)
        {
            base.DisconnectHandler(platformView);
            platformView.CleanUp();
        }

        /// <summary>
        /// The MapHorizontalOptions.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        public static void MapHorizontalOptions(PopoverHandler handler, IPopover popover, object? parentView)
        {
        }

        /// <summary>
        /// Defines the MapMargin.
        /// </summary>
        public static void MapMargin(PopoverHandler handler, IPopover popover, object? parentView)
        {
        }

        /// <summary>
        /// The MapPlacementOptions.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        public static void MapPlacementOptions(PopoverHandler handler, IPopover popover, object? parentView)
        {
        }

        #endregion
    }
}

#endif