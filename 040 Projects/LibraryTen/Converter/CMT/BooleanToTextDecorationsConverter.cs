// <copyright file="BooleanToTextDecorationsConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System.Globalization;

    /// <summary>
    /// Defines the <see cref="BooleanToTextDecorationsConverter" />.
    /// </summary>
    [ConverterInfo("BooleanToTextDecorationsConverter", "A converter that compares two IComparable objects and returns a boolean value or one of two specified objects.")]
    public class BooleanToTextDecorationsConverter : BaseConverterOneWay<bool?, TextDecorations> // : IValueConverter, IMarkupExtension
    {
        #region Properties

        /// <summary>
        /// Gets or sets the DefaultConvertReturnValue.
        /// </summary>
        public override TextDecorations DefaultConvertReturnValue { get; set; } = TextDecorations.None;

        #endregion

        #region Methods

        /// <summary>
        /// The ConvertFrom.
        /// </summary>
        /// <param name="value">The value<see cref="bool"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="TextDecorations"/>.</returns>
        public override TextDecorations ConvertFrom(bool? value, CultureInfo? culture)
        {
            if (value == true && this.DefaultConvertReturnValue != default)
            {
                return this.DefaultConvertReturnValue;
            }
            return TextDecorations.None;
        }

        #endregion
    }
}
