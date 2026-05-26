// <copyright file="IMaskWordFilter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#pragma warning disable SA1636 // File header copyright text should match
// <copyright file="IMaskWordFilter.cs" >
// Copyright Wang, Edi.
// https://github.com/EdiWang/Edi.WordFilter
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#pragma warning restore SA1636 // File header copyright text should match

namespace LibraryTen.WordFilter
{
    /// <summary>
    /// Defines the <see cref="IMaskWordFilter" />.
    /// </summary>
    public interface IMaskWordFilter
    {
        #region Methods

        /// <summary>
        /// The ContainsAnyWord.
        /// </summary>
        /// <param name="content">The content<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        bool ContainsAnyWord(string content);

        /// <summary>
        /// The FilterContent.
        /// </summary>
        /// <param name="content">The content<see cref="string"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        string FilterContent(string content);

        #endregion Methods
    }
}