// <copyright file="ResourceFileWordSource.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.WordFilter
{
    using System;
    using System.IO;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="ResourceFileWordSource" />.
    /// </summary>
    public class ResourceFileWordSource : IWordSource
    {
        // Todo: Look at CustomControls and fully re-implement this
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ResourceFileWordSource"/> class.
        /// </summary>
        /// <param name="assembly">The assembly<see cref="Assembly"/>.</param>
        /// <param name="filename">The filename<see cref="string"/>.</param>
        /// <param name="splitChar">The splitChar<see cref="char"/>.</param>
        public ResourceFileWordSource(Assembly assembly, string filename, char splitChar = '|')
        {
            this.Assembly = assembly;
            this.DataFilePath = filename;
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

        /// <summary>
        /// Gets the Assembly.
        /// </summary>
        private Assembly Assembly
        {
            get;
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// The GetWordsArray.
        /// </summary>
        /// <returns>Returns a Word Array.</returns>
        public string[] GetWordsArray()
        {
            string? fileContent = this.GetBannedWordFromDataFile();

            if (fileContent != null)
            {
                string[] words = fileContent.Split(this.SplitChar);
                return words;
            }

            throw new NotImplementedException("couldn't get Words Array from file");
        }

        /// <summary>
        /// The GetBannedWordFromDataFile.
        /// </summary>
        /// <returns>The <see cref="string"/>.</returns>
        private string? GetBannedWordFromDataFile()
        {
            Stream? stream = this.Assembly.GetManifestResourceStream(this.DataFilePath);
            if (stream != null)
            {
                string text = string.Empty;
                using (var reader = new StreamReader(stream))
                {
                    text = reader.ReadToEnd();
                    text = text.Replace(Environment.NewLine, string.Empty);
                    return text;
                }
            }
            return null;
        }

        #endregion Methods
    }
}