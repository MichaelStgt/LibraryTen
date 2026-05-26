// <copyright file="PopoverHandler.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#if WINDOWS || ANDROID || IOS || MACCATALYST

namespace LibraryTen.Handler
{
    using LibraryTen.Controls;

    /// <summary>
    /// Defines the <see cref="PopoverHandler" />.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1401:Fields should be private", Justification = "<Pending>")]
    public partial class PopoverHandler
    {
        #region Fields

        /// <summary>
        /// Defines the CommandMapper.
        /// </summary>
        public static CommandMapper<IPopover, PopoverHandler> CommandMapper =
            new(ElementCommandMapper)
            {
                [nameof(IPopover.Show)] = MapShow,
                [nameof(IPopover.Hide)] = MapHide,
                [nameof(IPopover.Margin)] = MapMargin,
                [nameof(IPopover.PlacementOptions)] = MapPlacementOptions,
                [nameof(IPopover.HorizontalOptions)] = MapHorizontalOptions,
            };

        /// <summary>
        /// Defines the Mapper.
        /// </summary>
        public static IPropertyMapper<IPopover, PopoverHandler> Mapper =
            new PropertyMapper<IPopover, PopoverHandler>(ElementMapper)
            {
                [nameof(IPopover.Content)] = MapContent,
            };

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PopoverHandler"/> class.
        /// </summary>
        public PopoverHandler()
           : base(Mapper, CommandMapper)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PopoverHandler"/> class.
        /// </summary>
        /// <param name="mapper">The mapper<see cref="IPropertyMapper"/>.</param>
        /// <param name="commandMapper">The commandMapper<see cref="CommandMapper"/>.</param>
        public PopoverHandler(IPropertyMapper mapper, CommandMapper commandMapper)
            : base(mapper ?? Mapper, commandMapper ?? CommandMapper)
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Margin.
        /// </summary>
        public Thickness Margin
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the HorizontalOptions.
        /// </summary>
        public Microsoft.Maui.Controls.LayoutOptions HorizontalOptions
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the PlacementOptions.
        /// </summary>
        public PlacementOptions PlacementOptions
        {
            get;
            set;
        }

        #endregion
    }
}
#endif