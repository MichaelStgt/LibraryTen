// <copyright file="StringToColorConverter.cs" company="Behr, Michael">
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
    /// Defines the <see cref="StringToColorConverter" />.
    /// </summary>
    [AcceptEmptyServiceProvider]
    [Obsolete("Check, if we still need this converter or can use any other one")]
    public class StringToColorConverter : IValueConverter, IMarkupExtension
    {
        #region Fields

        /// <summary>
        /// Defines the defaultColor.
        /// </summary>
        private Color defaultColor = Colors.Transparent;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the DefaultColor.
        /// </summary>
        public Color DefaultColor
        {
            get
            {
                return this.defaultColor;
            }

            set
            {
                this.defaultColor = value;
            }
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
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return this.DefaultColor;
            }

            string? valueAsString = value?.ToString();

            if (valueAsString == string.Empty)
            {
                return this.DefaultColor;
            }
            else
            {
                var c = Color.FromArgb(valueAsString);
                return c; // Color.FromArgb(valueAsString);
            }

            //switch (valueAsString)
            //{
            //    case "":
            //        {
            //            return this.DefaultColor;
            //            // return Color.FromArgb("#00000000");
            //        }

            //    case "Accent":
            //        {
            //            return this.DefaultColor;
            //            // return Color.FromArgb("#00000000");
            //        }

            //    default:
            //        {
            //            // var converter = new ColorTypeConverter();
            //            // var result = converter.ConvertFromInvariantString(valueAsString);
            //            var result = Color.FromArgb(valueAsString);
            //            return result;
            //        }
            //}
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
            if (value is Color c)
            {
                c.ToHex();
            }

            return null;
        }

        /// <summary>
        /// The ProvideValue.
        /// </summary>
        /// <param name="serviceProvider">The serviceProvider<see cref="IServiceProvider"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        #endregion
    }
}
