// <copyright file="IPopover.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Popover that can be anchored to a view.
    /// </summary>
    public interface IPopover : IElement
    {
        /// <summary>
        /// Gets or sets content of the popover
        /// </summary>
        View Content
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets content of the popover
        /// </summary>
        Microsoft.Maui.Controls.LayoutOptions HorizontalOptions
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Margin of the popover content
        /// </summary>
        Thickness Margin
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets content of the popover
        /// </summary>
        PlacementOptions PlacementOptions
        {
            get;
            set;
        }

        /// <summary>
        /// Hides the popover.
        /// </summary>
        void Hide();

        /// <summary>
        /// Shows the popover anchored to the view.
        /// </summary>
        /// <param name="parentView">The view to which the popover is anchored.</param>
        void Show(View parentView);
    }
}
