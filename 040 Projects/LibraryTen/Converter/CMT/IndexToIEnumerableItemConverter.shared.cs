// <copyright file="IndexToIEnumerableItemConverter.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;

    /// <summary>
    /// Converts an <see cref="int"/> index to corresponding array item and vice versa.
    /// this does not make any sense as it does only allow to convert array items, where array
    /// and MVVM is never used. Copy this and change the Parameter type to IEumerable<object?></object>
    /// </summary>
    [AcceptEmptyServiceProvider]
    [ConverterInfo("Index to Array Item Converter", "A converter that allows users to convert a int value binding to an item in an array.")]
    public partial class IndexToIEnumerableItemConverter : BaseConverter<int, object?, IEnumerable<object?>>
    {
        #region Properties

        /// <summary>
        /// Gets or sets the DefaultConvertBackReturnValue.
        /// </summary>
        public override int DefaultConvertBackReturnValue { get; set; } = 0;

        /// <summary>
        /// Gets or sets the DefaultConvertReturnValue.
        /// </summary>
        public override object? DefaultConvertReturnValue { get; set; } = null;

        #endregion

        #region Methods

        /// <summary>
        /// Converts back an array item to the corresponding index of the item in the array.
        /// </summary>
        /// <param name="value">The item from the array.</param>
        /// <param name="parameter">The item array.</param>
        /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
        /// <returns>The index of the item from the array.</returns>
        public override int ConvertBackTo(object? value, IEnumerable<object?> parameter, CultureInfo? culture = null)
        {
            ArgumentNullException.ThrowIfNull(parameter);

            for (var i = 0; i < parameter.Count() - 1; i++)
            {
                var item = parameter.ElementAt(i);
                if ((item is not null && item.Equals(value)) || (item is null && value is null))
                {
                    return i;
                }
            }

            throw new ArgumentException("Value does not exist in the array.", nameof(value));
        }

        /// <summary>
        /// Converts an <see cref="int"/> index to corresponding array item.
        /// </summary>
        /// <param name="value">The index of items array.</param>
        /// <param name="parameter">The items array.</param>
        /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
        /// <returns>The item from the array that corresponds to passed index.</returns>
        public override object? ConvertFrom(int value, [AllowNull] IEnumerable<object?> parameter, CultureInfo? culture = null)
        {
            ArgumentNullException.ThrowIfNull(parameter);

            if (value < 0 || value >= parameter.Count())
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Index was out of range.");
            }

            return parameter.IndexOf(value);
        }

        #endregion
    }
}