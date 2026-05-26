// <copyright file="MobilePlatforms.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    [Flags]
    public enum MobilePlatforms
    {
        /// <summary>
        /// No text decoration.
        /// </summary>
        None = 0,

        /// <summary>
        /// A text underline.
        /// </summary>
        Underline = 1 << 0,

        /// <summary>
        /// A single-line strikethrough.
        /// </summary>
        Strikethrough = 1 << 1,
    }
}
