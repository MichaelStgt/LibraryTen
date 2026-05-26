// <copyright file="StringWordSource.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#pragma warning disable SA1636 // File header copyright text should match
// <copyright file="MaskWordFilter.cs" >
// Copyright Wang, Edi.
// https://github.com/EdiWang/Edi.WordFilter
// </copyright>
#pragma warning restore SA1636 // File header copyright text should match

namespace LibraryTen.WordFilter
{
    /// <summary>
    /// Defines the <see cref="StringWordSource" />.
    /// </summary>
    public class StringWordSource : IWordSource
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="StringWordSource"/> class.
        /// </summary>
        /// <param name="words">The words<see cref="string"/>.</param>
        /// <param name="splitChar">The splitChar<see cref="char"/>.</param>
        public StringWordSource(string words, char splitChar = '|')
        {
            this.Words = words;
            this.SplitChar = splitChar;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets the SplitChar.
        /// </summary>
        public char SplitChar
        {
            get;
        }

        /// <summary>
        /// Gets the Words.
        /// </summary>
        public string Words
        {
            get;
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// The GetWordsArray.
        /// </summary>
        /// <returns>A array of strings.</returns>
        public string[] GetWordsArray()
        {
            return this.Words.Split(this.SplitChar);
        }

        #endregion Methods
    }
}