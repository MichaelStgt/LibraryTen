// <copyright file="StringPathConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.Collections;
    using System.Globalization;
    using System.Linq;
    using Microsoft.Maui.Controls;

    // >> string-path-converter
    public class StringPathConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string path)
            {
                return path.Split('/', '\\', StringSplitOptions.RemoveEmptyEntries);
            }

            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is IEnumerable path)
            {
                var items = path.OfType<object>();

                return string.Join("/", items);
            }

            return null;
        }
    }
    // << string-path-converter
}
