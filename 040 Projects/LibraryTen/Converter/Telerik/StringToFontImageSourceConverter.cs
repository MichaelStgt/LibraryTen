// <copyright file="StringToFontImageSourceConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

public class StringToFontImageSourceConverter : IValueConverter
{
    public string? FontFamily
    {
        get; set;
    }
    public Color? Color
    {
        get; set;
    }
    public double Size
    {
        get; set;
    }

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string glyph)
        {
            return new FontImageSource
            {
                Glyph = glyph,
                FontFamily = this.FontFamily,
                Size = this.Size,
                Color = this.Color
            };
        }

        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is FontImageSource imageSource)
        {
            return imageSource.Glyph;
        }

        return null;
    }
}