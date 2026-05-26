// <copyright file="ITextMeasurer.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core
{
    #region Interfaces

    /// <summary>
    /// Defines the <see cref="ITextMeasurer" />.
    /// </summary>
    public interface ITextMeasurer
    {
        #region Methods

        // Size MeasureDesiredSize(string text, double textSize);

        /// <summary>
        /// The MeasureText.
        /// </summary>
        /// <param name="text">The text<see cref="string"/>.</param>
        /// <param name="width">The width<see cref="double"/>.</param>
        /// <param name="textElement">The textElement<see cref="LibraryTen.Core.ITextElement"/>.</param>
        /// <returns>The <see cref="Size"/>.</returns>
        Size MeasureText(string text, double width, LibraryTen.Core.ITextElement textElement);

        /// <summary>
        /// The MeasureText.
        /// </summary>
        /// <param name="text">The text<see cref="string"/>.</param>
        /// <param name="textSize">The textSize<see cref="float"/>.</param>
        /// <param name="attributes">The attributes<see cref="FontAttributes"/>.</param>
        /// <param name="fontFamily">The fontFamily<see cref="string"/>.</param>
        /// <returns>The <see cref="Size"/>.</returns>
        Size MeasureText(string text, float textSize, FontAttributes attributes = FontAttributes.None, string? fontFamily = null);

        /// <summary>
        /// The MeasureText.
        /// </summary>
        /// <param name="text">The text<see cref="string"/>.</param>
        /// <param name="desiredFontSize">The textSize<see cref="float"/>.</param>
        /// <returns>The <see cref="Size"/>.</returns>
        Size MeasureAvailableText(string text, float desiredFontSize);

        /// <summary>
        /// The MeasureText.
        /// </summary>
        /// <param name="text">The text<see cref="string"/>.</param>
        /// <param name="textElement">The textElement<see cref="LibraryTen.Core.ITextElement"/>.</param>
        /// <returns>The <see cref="Size"/>.</returns>
        Size MeasureText(string text, LibraryTen.Core.ITextElement textElement);

        #endregion
    }

    #endregion

}
