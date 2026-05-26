// <copyright file="KeyValueConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using Microsoft.Maui.Controls;

    [ContentProperty(nameof(Resources))]
    public class KeyValueConverter : IValueConverter
    {
        public ResourceDictionary Resources
        {
            get;
        }

        public KeyValueConverter()
        {
            this.Resources = new ResourceDictionary();
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return this.Resources[(string?)value];
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return this.Resources
                .Where(pair => pair.Value.Equals(value))
                .Select(pair => pair.Key)
                .FirstOrDefault();
        }
    }
}
