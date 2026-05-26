// <copyright file="PopoverHandler.Standard.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if !(WINDOWS || ANDROID || IOS || MACCATALYST)

namespace LibraryTen.Handler
{
    using LibraryTen.Controls;

    /// <summary>
    /// Defines the <see cref="PopoverHandler" />.
    /// </summary>
    public partial class PopoverHandler : Microsoft.Maui.Handlers.ElementHandler<IPopover, object>
    {
        /// <summary>
        /// Defines the CommandMapper.
        /// </summary>
        public static CommandMapper<IPopover, PopoverHandler> CommandMapper = new(ElementCommandMapper)
        {
        };

        /// <summary>
        /// Defines the Mapper.
        /// </summary>
        public static IPropertyMapper<IPopover, PopoverHandler> Mapper = new PropertyMapper<IPopover, PopoverHandler>(ElementMapper)
        {
        };

        ///// <summary>
        ///// Initializes a new instance of the <see cref="PopoverHandler"/> class.
        ///// </summary>
        public PopoverHandler()
            : base(Mapper, CommandMapper)
        {
        }

        ///// <summary>
        ///// Initializes a new instance of the <see cref="PopoverHandler"/> class.
        ///// </summary>
        public PopoverHandler(IPropertyMapper mapper, CommandMapper commandMapper)
            : base(mapper ?? Mapper, commandMapper ?? CommandMapper)
        {
        }

        #region Methods

        /// <summary>
        /// The MapContent.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        public static void MapContent(PopoverHandler handler, IPopover popover)
        {
        }

        /// <summary>
        /// The MapHide.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="arg3">The arg3<see cref="object"/>.</param>
        public static void MapHide(PopoverHandler handler, IPopover popover, object arg3)
        {
        }

        /// <summary>
        /// The MapHorizontalOptions.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        /// Behr, Michael, 2024.01.13: Added new Mapping
        public static void MapHorizontalOptions(PopoverHandler handler, IPopover popover, object parentView)
        {
        }

        /// <summary>
        /// Defines the MapMargin.
        /// </summary>
        public static void MapMargin(PopoverHandler handler, IPopover popover, object parentView)
        {
        }

        /// <summary>
        /// The MapPlacementOptions.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        public static void MapPlacementOptions(PopoverHandler handler, IPopover popover, object parentView)
        {
        }

        /// <summary>
        /// The MapShow.
        /// </summary>
        /// <param name="handler">The Handler<see cref="PopoverHandler"/>.</param>
        /// <param name="popover">The popover<see cref="IPopover"/>.</param>
        /// <param name="parentView">The parentView<see cref="object"/>.</param>
        public static void MapShow(PopoverHandler handler, IPopover popover, object parentView)
        {
        }

        /// <summary>
        /// The CreatePlatformElement.
        /// </summary>
        /// <returns>The <see cref="object"/>.</returns>
        protected override object CreatePlatformElement() => throw new NotSupportedException();

        #endregion
    }
}

#endif