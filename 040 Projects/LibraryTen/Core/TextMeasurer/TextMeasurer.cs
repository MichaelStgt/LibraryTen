// <copyright file="TextMeasurer.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core
{
    /// <summary>
    /// Represents a class that can be used to calculate the text size.
    /// </summary>
    internal partial class TextMeasurer
    {
        /// <summary>
        /// Holds the static instance of the this as a Singleton.
        /// </summary>
        [ThreadStatic]
        private static LibraryTen.Core.ITextMeasurer? instance;

        /// <summary>
        /// Static instance for TextMeasurer.
        /// </summary>
        public static ITextMeasurer Instance
        {
            get
            {
                instance ??= CreateTextMeasurer();

                return instance;
            }
        }

        /// <summary>
        /// Here, the CreateTextMeasurer is just a Dummy.
        /// </summary>
        /// <returns>Returns the Current instance of the <see cref="ITextMeasurer"/> this.</returns>
        internal static partial ITextMeasurer CreateTextMeasurer();
    }
}