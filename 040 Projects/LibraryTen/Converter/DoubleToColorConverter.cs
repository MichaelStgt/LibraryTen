// <copyright file="DoubleToColorConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.Globalization;

    /// <summary>
    /// Defines the <see cref="DoubleToColorConverter" />.
    /// </summary>
    public class DoubleToColorConverter
        : BaseConverterOneWay<object?, Color?>
    {
        /// <summary>
        /// Gets or sets the default convert return value.
        /// </summary>
        /// <value>A Color?</value>
        public override Color? DefaultConvertReturnValue
        {
            get; set;
        } = Colors.Silver;

        /// <summary>
        /// Gets or sets the positive color.
        /// </summary>
        /// <value>A Color</value>
        public Color? PositiveColor
        {
            get; set;
        }
        /// <summary>
        /// Gets or sets the negative color.
        /// </summary>
        /// <value>A Color</value>
        public Color? NegativeColor
        {
            get; set;
        }
        /// <summary>
        /// Gets or sets the neutral color.
        /// </summary>
        /// <value>A Color</value>
        public Color? NeutralColor
        {
            get; set;
        }

        /// <summary>
        /// Convert the from.
        /// Todo: Think about how to handle the value once the Colors are not set.
        /// see the class below to compare.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="culture">The culture.</param>
        /// <exception cref="NotImplementedException"></exception>
        /// <returns>A Color?</returns>
        public override Color? ConvertFrom(object? value, CultureInfo? culture)
        {
            Color? c = null;

            if (value is double d)
            {
                if (d < 0.0)
                {
                    c = this.NegativeColor ??= Colors.Red;
                    return c;
                }
                else if (d > 0.0)
                {
                    c = this.PositiveColor ??= Colors.Green;
                    return c;
                }
                else if (d == 0.0)
                {
                    if (this.NeutralColor == null)
                    {
                        this.NeutralColor = this.DefaultConvertReturnValue ?? Colors.Silver;
                    }

                    c = this.NeutralColor;
                    return c;
                }
            }
            return this.DefaultConvertReturnValue;
        }
    }
    internal class ValueToColorConverter : IValueConverter
    {
        #region Properties

        public Color? NegativeColor
        {
            get; set;
        }

        public Color? NeutralColor
        {
            get; set;
        }

        public Color? PositiveColor
        {
            get; set;
        }

        #endregion

        #region Methods

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is not double doubleValue)
            {
                throw new ArgumentException("Invalid value type", nameof(value));
            }

            if (doubleValue > 0)
            {
                return this.PositiveColor;
            }

            if (doubleValue < 0)
            {
                return this.NegativeColor;
            }

            return this.NeutralColor;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        #endregion
    }
}