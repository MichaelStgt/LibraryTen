// <copyright file="EnumDisplayNameValueConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen._archive.Controls.EnumPicker
{
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Reflection;




    sealed class EnumDisplayNameValueConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return string.Empty;
            }

            Type enumType = value.GetType();
            string? name = value.ToString();

            if (string.IsNullOrWhiteSpace(name))
            {
                return string.Empty;
            }

            FieldInfo? field = enumType.GetField(name);
            DisplayAttribute? display = field?.GetCustomAttribute<DisplayAttribute>();

            return display?.GetName() ?? name;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }

}
