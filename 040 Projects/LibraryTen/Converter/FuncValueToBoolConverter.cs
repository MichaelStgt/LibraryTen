// <copyright file="FuncValueToBoolConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System.Globalization;

[ConverterInfo("Function Value to Bool", "A converter that can pass a value to a Func<object, bool> and returns the result of the Func.")]
public sealed class FuncValueToBoolConverter : MultiValueConverterExtension, ILibraryMultiValueConverter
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