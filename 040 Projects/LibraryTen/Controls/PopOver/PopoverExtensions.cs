// <copyright file="PopoverExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// The popover extensions.
    /// </summary>
    public static class PopoverExtensions
    {
        /// <summary>
        /// Show the attached popover.
        /// </summary>
        /// <param name="parentView">The parent view.</param>
        public static void ShowAttachedPopover(this ToolbarItem parentView)
        {
            var popover = Popover.GetAttachedPopover(parentView);
            // popover.ToolbarItem = parentView;
            popover.Show(parentView);
        }

        /// <summary>
        /// Show the attached popover.
        /// </summary>
        /// <param name="parentView">The parent view.</param>
        public static void ShowAttachedPopover(this View parentView)
        {
            var popover = Popover.GetAttachedPopover(parentView);
            popover.Show(parentView);
        }

        /// <summary>
        /// Hide the attached popover.
        /// </summary>
        /// <param name="parentView">The parent view.</param>
        public static void HideAttachedPopover(this View parentView)
        {
            var popover = Popover.GetAttachedPopover(parentView);
            popover.Hide();
        }
    }
}
