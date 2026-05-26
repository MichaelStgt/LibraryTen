// <copyright file="InvertedBoolConverter.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System.Globalization;

    /// <summary>
    /// Converts true to false and false to true.
    /// </summary>
    [AcceptEmptyServiceProvider]
    [ConverterInfo("Invert Boolean Converter", "A converter that allows users to convert a bool value binding to its inverted value.")]
    public partial class InvertBooleanConverter : BaseConverter<bool, bool>
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether DefaultConvertBackReturnValue.
        /// </summary>
        public override bool DefaultConvertBackReturnValue { get; set; } = false;

        /// <summary>
        /// Gets or sets a value indicating whether DefaultConvertReturnValue.
        /// </summary>
        public override bool DefaultConvertReturnValue { get; set; } = false;

        #endregion

        #region Methods

        /// <summary>
        /// Converts a <see cref="bool"/> to its inverse value.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
        /// <returns>An inverted <see cref="bool"/> from the one coming in.</returns>
        public override bool ConvertBackTo(bool value, CultureInfo? culture = null) => !value;

        /// <summary>
        /// Converts a <see cref="bool"/> to its inverse value.
        /// </summary>
        /// <param name="value">The value to convert.</param>
        /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
        /// <returns>An inverted <see cref="bool"/> from the one coming in.</returns>
        public override bool ConvertFrom(bool value, CultureInfo? culture = null) => !value;

        #endregion
    }
}
