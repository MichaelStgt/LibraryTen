// <copyright file="IWordSource.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#pragma warning disable SA1636 // File header copyright text should match
// <copyright file="IWordSource.cs" >
// Copyright Wang, Edi.
// https://github.com/EdiWang/Edi.WordFilter
// </copyright>
#pragma warning restore SA1636 // File header copyright text should match

namespace LibraryTen.WordFilter
{
    #region Interfaces

    /// <summary>
    /// Defines the <see cref="IWordSource" />.
    /// </summary>
    public interface IWordSource
    {
        #region Properties

        /// <summary>
        /// Gets the SplitChar.
        /// </summary>
        char SplitChar
        {
            get;
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// The GetWordsArray.
        /// </summary>
        /// <returns>The <see cref="string[]"/>.</returns>
        string[]? GetWordsArray();

        #endregion Methods
    }

    #endregion Interfaces
}