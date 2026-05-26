// <copyright file="NullOrEmptyToValueConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.Globalization;
    using Microsoft.Maui.Controls;

    public class NullOrEmptyToValueConverter : IValueConverter
    {
        public object? NullValue
        {
            get; set;
        }
        public object? DefaultValue
        {
            get; set;
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return this.NullValue;
            }
            else if (value is string str && string.IsNullOrEmpty(str))
            {
                return this.NullValue;
            }
            else
            {
                return this.DefaultValue;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
