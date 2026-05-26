// <copyright file="ExpandedChangedEventArgs.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="ExpandedChangedEventArgs" />.
    /// </summary>
    public class ExpandedChangedEventArgs(bool? isExpanded) : EventArgs
    {
        #region Properties

        /// <summary>
        /// Gets a value indicating whether IsExpanded.
        /// True if Is Expanded.
        /// </summary>
        public bool? IsExpanded { get; set; } = isExpanded;

        #endregion
    }
}
