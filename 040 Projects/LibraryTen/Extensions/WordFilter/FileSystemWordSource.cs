// <copyright file="FileSystemWordSource.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#pragma warning disable SA1636 // File header copyright text should match
// <copyright file="FileSystemWordSource.cs" >
// Copyright Wang, Edi.
// https://github.com/EdiWang/Edi.WordFilter
// </copyright>
#pragma warning restore SA1636 // File header copyright text should match

namespace LibraryTen.WordFilter
{
    using System.IO;
    using System.Text;

    /// <summary>
    /// Defines the <see cref="FileSystemWordSource" />.
    /// </summary>
    public class FileSystemWordSource : IWordSource
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="FileSystemWordSource"/> class.
        /// </summary>
        /// <param name="dataFilePath">The dataFilePath<see cref="string"/>.</param>
        /// <param name="splitChar">The splitChar<see cref="char"/>.</param>
        public FileSystemWordSource(string dataFilePath, char splitChar = '|')
        {
            this.DataFilePath = dataFilePath;
            this.SplitChar = splitChar;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets the DataFilePath.
        /// </summary>
        public string DataFilePath
        {
            get;
        }

        /// <summary>
        /// Gets or sets the SplitChar.
        /// </summary>
        public char SplitChar
        {
            get; set;
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// The GetWordsArray.
        /// </summary>
        /// <returns>The <see cref="string[]"/>.</returns>
        public string[]? GetWordsArray()
        {
            string? fileContent = this.GetBannedWordFromDataFile();
            var words = fileContent?.Split(this.SplitChar);
            return words;
        }

        /// <summary>
        /// The GetBanWordFromDataFile.
        /// </summary>
        /// <returns>The <see cref="string"/>.</returns>
        private string? GetBannedWordFromDataFile()
        {
            using (var reader = new StreamReader(this.DataFilePath, Encoding.UTF8))
            {
                string? content = reader.ReadLine();
                return content;
            }
        }

        #endregion Methods
    }
}