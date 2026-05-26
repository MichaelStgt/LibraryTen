// <copyright file="ValueTypeConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using Microsoft.Maui.Controls;

    /// <summary>
    /// Defines the <see cref="ValueTypeConverter" />.
    /// </summary>
    [ContentProperty(nameof(TypeConverter))]
    public class ValueTypeConverter : IValueConverter
    {
        #region Properties

        /// <summary>
        /// Gets or sets the TypeConverter.
        /// </summary>
        public TypeConverter? TypeConverter
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The Convert.
        /// </summary>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <param name="targetType">The targetType<see cref="Type"/>.</param>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            string? text = (string?)value;

            if (string.IsNullOrEmpty(text))
            {
                return null;
            }

            return this.TypeConverter?.ConvertFromInvariantString(text);
        }

        /// <summary>
        /// The ConvertBack.
        /// </summary>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <param name="targetType">The targetType<see cref="Type"/>.</param>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return this.TypeConverter?.ConvertToInvariantString(value);
        }

        #endregion
    }
}
