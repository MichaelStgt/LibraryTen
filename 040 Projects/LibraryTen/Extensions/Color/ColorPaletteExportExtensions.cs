// <copyright file="ColorPaletteExportExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using Microsoft.Maui.Controls;
    using System;
    using System.Text;
    // using Microsoft.UI.Xaml;

    /// <summary>
    /// The color palette export extensions.
    /// </summary>
    public static class ColorPaletteExportExtensions
    {
        public static void ExportToDebug(this IEnumerable<Color> palette, string dictionaryName = "GeneratedColors")
        {
            var sb = new StringBuilder();

            for (int i = 0; i < palette.Count(); i++)
            {
                string colorKey = $"ColorBase{(i + 1) * 5}";
                Color c = palette.ElementAt(i);
                string hex = ColorToHex(c);
                sb.AppendLine($"    <Color popOver:Key=\"{colorKey}\">{hex}</Color>");
            }

            Debug.WriteLine(sb.ToString());
        }

        /// <summary>
        /// Export converts to xaml.
        /// </summary>
        /// <param name="palette">The palette.</param>
        /// <param name="dictionaryName">The dictionary name.</param>
        /// <returns>A string</returns>
        public static string ExportToXaml(this ResourceDictionary palette, string dictionaryName = "GeneratedColors")
        {
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
            sb.AppendLine("<ResourceDictionary xmlns=\"http://schemas.microsoft.com/dotnet/2021/maui\"");
            sb.AppendLine("                    xmlns:x=\"http://schemas.microsoft.com/winfx/2009/xaml\">");

            foreach (var key in palette.Keys)
            {
                if (palette[key] is Color color)
                {
                    string hex = ColorToHex(color);
                    sb.AppendLine($"    <Color x:Key=\"{key}\">{hex}</Color>");
                }
            }

            sb.AppendLine("</ResourceDictionary>");
            return sb.ToString();
        }

        /// <summary>
        /// Color converts to hex.
        /// </summary>
        /// <param name="color">The color.</param>
        /// <returns>A string</returns>
        internal static string ColorToHex(Color color)
        {
            int r = (int)(color.Red * 255);
            int g = (int)(color.Green * 255);
            int b = (int)(color.Blue * 255);
            int a = (int)(color.Alpha * 255);

            return a < 255
                ? $"#{a:X2}{r:X2}{g:X2}{b:X2}" // ARGB hex with transparency
                : $"#{r:X2}{g:X2}{b:X2}";       // RGB hex if fully opaque
        }
    }
}
