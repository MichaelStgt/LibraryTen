// <copyright file="ImageSourceConverter.cs" company="Behr, Michael">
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
    using Microsoft.Maui.Devices;

    public class ImageSourceConverter : IValueConverter
    {
        public object? Convert(object? value, Type type, object? parameter, CultureInfo culture)
        {
            if (value != null && DeviceInfo.Platform == DevicePlatform.WinUI)
            {
                return string.Format("Assets\\{0}", value);
            }

            return value;
        }

        public object? ConvertBack(object? value, Type type, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
