// <copyright file="FontIconConverter.cs" company="Behr, Michael">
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
    using Microsoft.Maui.Graphics;

    // >> fonticon-converter
    public class FontIconConverter : IValueConverter
    {
        public string? FontFamily
        {
            get; set;
        }
        public double FontSize
        {
            get; set;
        }
        public Color? TextColor
        {
            get; set;
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is string textGlyph)
            {
                return new FontImageSource
                {
                    Glyph = textGlyph,
                    FontFamily = this.FontFamily,
                    Size = this.FontSize,
                    Color = this.TextColor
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
    // << fonticon-converter
}
