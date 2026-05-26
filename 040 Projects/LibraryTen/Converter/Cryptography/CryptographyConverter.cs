// <copyright file="CryptographyConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System.Globalization;
    using LibraryTen.Extensions.Cryptography;

    /// <summary>
    /// Defines the <see cref="CryptographyConverter" />.
    /// </summary>
    [ConverterInfo("Cryptography Converter", "A converter that can convert string values to the encrypted or decrypted form.")]

    public class CryptographyConverter : BaseConverter<object?, object?, object?> // : IMarkupExtension, IValueConverter
    {
        #region Properties

        /// <summary>
        /// Gets or sets the DefaultConvertBackReturnValue.
        /// </summary>
        public override object? DefaultConvertBackReturnValue
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the DefaultConvertReturnValue.
        /// </summary>
        public override object? DefaultConvertReturnValue
        {
            get; set;
        }

        #endregion

        #region Methods


        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="value">The value.</param>
        ///// <param name="targetType">The target type.</param>
        ///// <param name="parameter">The parameter.</param>
        ///// <param name="culture">The culture.</param>
        ///// <returns>An object?</returns>
        //public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        //{
        //    if (value == null || parameter == null)
        //    {
        //        return value;
        //    }

        //    try
        //    {
        //        return value?.ToString()?.Decrypt(parameter?.ToString());
        //    }
        //    catch
        //    {
        //        return value; // Return original if decryption fails
        //    }
        //}

        ///// <summary>
        ///// Convert the back.
        ///// </summary>
        ///// <param name="value">The value.</param>
        ///// <param name="targetType">The target type.</param>
        ///// <param name="parameter">The parameter.</param>
        ///// <param name="culture">The culture.</param>
        ///// <returns>An object?</returns>
        //public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        //{
        //    if (value == null || parameter == null)
        //    {
        //        return value;
        //    }

        //    try
        //    {
        //        return value?.ToString().Encrypt(parameter.ToString());
        //    }
        //    catch
        //    {
        //        return value;
        //    }
        //}

        /// <summary>
        /// The ConvertBackTo.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="parameter">The parameter.</param>
        /// <param name="culture">The culture.</param>
        /// <returns>An object?.</returns>
        public override object? ConvertBackTo(object? value, object? parameter, CultureInfo? culture)
        {
            if (value == null || parameter == null)
            {
                return value;
            }

            try
            {
                return value?.ToString().Encrypt(parameter.ToString());
            }
            catch
            {
                return value;
            }
        }

        /// <summary>
        /// The ConvertFrom.
        /// </summary>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public override object? ConvertFrom(object? value, object? parameter, CultureInfo? culture)
        {
            if (value == null || parameter == null)
            {
                return value;
            }

            try
            {
                return value?.ToString()?.Decrypt(parameter?.ToString());
            }
            catch
            {
                return value; // Return original if decryption fails
            }
        }

        #endregion
    }
}
