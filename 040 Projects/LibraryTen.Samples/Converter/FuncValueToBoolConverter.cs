// <copyright file="FuncValueToBoolConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

using System.Globalization;
using LibraryTen.Converter;

namespace LibraryTen.Samples.Converter
{
    public sealed class FuncValueToBoolConverter : MultiValueConverterExtension, ILibraryMultiValueConverter // : IMultiValueConverter
    {
        public object? Convert(object[]? values, Type targetType, object? parameter, CultureInfo? culture)
        {
            if (values is not null && values[0] is Func<object, bool> func)
            {
                return func(values[1]);
            }

            return false;
        }

        public object[] ConvertBack(object? value, Type[] targetTypes, object? parameter, CultureInfo? culture)
        {
            return [];
        }
    }
}