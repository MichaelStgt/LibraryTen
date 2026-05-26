// <copyright file="ColorPaletteGenerator.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using Microsoft.Maui.Controls;  // Use MAUI namespace instead of Xamarin.Forms
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Defines the <see cref="ColorPaletteGenerator" />.
    /// </summary>
    public static class ColorPaletteGenerator
    {
        #region Methods

        /// <summary>
        /// Generate color palette.
        /// </summary>
        /// <param name="baseRed">The base red.</param>
        /// <param name="baseGreen">The base green.</param>
        /// <param name="baseBlue">The base blue.</param>
        /// <returns>A ResourceDictionary</returns>
        public static IEnumerable<Color> GenerateColorPalette(int baseRed, int baseGreen, int baseBlue)
        {
            List<Color> colorList = new List<Color>();

            // Generate colors in 5% increments from the base color
            // 20 steps for a 5% step size
            for (int i = 0; i <= 20; i++)
            {
                double factor = i * 0.05; // 5% increment
                int r = (int)(baseRed * factor);
                int g = (int)(baseGreen * factor);
                int b = (int)(baseBlue * factor);

                // Ensure values stay within the 0-255 range
                r = Math.Min(255, Math.Max(0, r));
                g = Math.Min(255, Math.Max(0, g));
                b = Math.Min(255, Math.Max(0, b));

                // Add the generated color to the list
                colorList.Add(Color.FromRgb(r, g, b));
                // colorList.Add(Color.FromRgba(r, g, b));
            }

            return colorList;
        }

        /// <summary>
        /// The GenerateColorPaletteWithTransparencyResourceDisctionary.
        /// This one creates a paletter based on red, green, blue and alpha values.
        /// if alpha is not provided, it defaults to 255 (fully opaque).
        /// if transparency is not provided, it defaults to 1.0 (fully opaque).
        /// the alpha value is used to calculate the transparency of the color and
        /// is included to the calcuatation of the color result.
        /// the transparency value is used to calculate the transparency of the color that
        /// is generated and is NOT included to the calculation of the color result.
        /// </summary>
        /// <param name="baseRed">The baseRed<see cref="int"/>.</param>
        /// <param name="baseGreen">The baseGreen<see cref="int"/>.</param>
        /// <param name="baseBlue">The baseBlue<see cref="int"/>.</param>
        /// <param name="alpha">The alpha<see cref="int"/>.</param>
        /// <param name="transparency">The transparency<see cref="double"/>.</param>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static IEnumerable<Color> GenerateColorPaletteWithTransparency(int baseRed, int baseGreen, int baseBlue, int? alpha = default, double? transparency = null)
        {
            List<Color> colorList = new List<Color>();

            // Generate colors in 5% increments from the base color
            // 20 steps for a 5% step size
            for (int i = 0; i <= 20; i++)
            {
                double factor = i * 0.05; // 5% increment
                int r = (int)(baseRed * factor);
                int g = (int)(baseGreen * factor);
                int b = (int)(baseBlue * factor);
                int a = alpha ?? 255; // Default to 255 if alpha is not provided
                                      // Ensure values stay within the 0-255 range
                r = Math.Min(255, Math.Max(0, r));
                g = Math.Min(255, Math.Max(0, g));
                b = Math.Min(255, Math.Max(0, b));
                a = Math.Min(255, Math.Max(0, a));

                if (alpha.HasValue)
                {
                    a = (int)(alpha * factor);
                    a = Math.Min(255, Math.Max(0, a));
                }

                // If transparency is provided, use it, otherwise default to 255 (fully opaque)
                float alphaF = (transparency.HasValue ? transparency.Value : 1.0).ConvertTo<float>(); // 1.0 = fully opaque

                // Add the generated color to the list with the optional transparency
                colorList.Add(new Color(r / 255.0f, g / 255.0f, b / 255.0f, a / 255.0f)); // Use normalized RGBA for .NET MAUI
                colorList.Add(new Color(r / 255.0f, g / 255.0f, b / 255.0f, alphaF)); // Use normalized RGBA for .NET MAUI
            }

            return colorList;
        }

        /// <summary>
        /// The GenerateColorPaletteResourceDictionary.
        /// Method to generate the color palette based on base RGB values.
        /// </summary>
        /// <param name="baseRed">The baseRed<see cref="int"/>.</param>
        /// <param name="baseGreen">The baseGreen<see cref="int"/>.</param>
        /// <param name="baseBlue">The baseBlue<see cref="int"/>.</param>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static ResourceDictionary GenerateColorPaletteResourceDictionary(int baseRed, int baseGreen, int baseBlue, int steps = 10, string key = "Color")
        {
            var resourceDictionary = new ResourceDictionary();
            var colorList = new List<Color>();

            // Generate colors in 5% increments from the base color
            // 20 steps for a 5% step size
            // for (int i = 0; i <= 20; i++)

            for (int i = 0; i <= steps; i++)
            {
                // double factor = i * 0.05; // 5% increment
                double factor = (double)(100 / steps * i) / 100; // 5% increment
                int r = (int)(baseRed * factor);
                int g = (int)(baseGreen * factor);
                int b = (int)(baseBlue * factor);

                // Ensure values stay within the 0-255 range
                r = Math.Min(255, Math.Max(0, r));
                g = Math.Min(255, Math.Max(0, g));
                b = Math.Min(255, Math.Max(0, b));

                // Add the generated color to the list
                colorList.Add(Color.FromRgb(r, g, b));
                // colorList.Add(Color.FromRgba(r, g, b));
            }

            // Add colors to the ResourceDictionary with keys like ColorBase05, ColorBase10, etc.
            for (int i = 0; i < colorList.Count; i++)
            {
                string colorKey = $"{key}{(i + 1) * 5}";
                colorKey = $"{key}{(100 / steps * i)}";
                resourceDictionary.Add(colorKey, colorList[i]);
            }

            return resourceDictionary;
        }

        /// <summary>
        /// The GenerateColorPaletteWithTransparencyResourceDisctionary.
        /// This one creates a paletter based on red, green, blue and alpha values.
        /// if alpha is not provided, it defaults to 255 (fully opaque).
        /// if transparency is not provided, it defaults to 1.0 (fully opaque).
        /// the alpha value is used to calculate the transparency of the color and
        /// is included to the calcuatation of the color result.
        /// the transparency value is used to calculate the transparency of the color that
        /// is generated and is NOT included to the calculation of the color result.
        /// </summary>
        /// <param name="resourceDictionary">The resourceDictionary<see cref="ResourceDictionary"/>.</param>
        /// <param name="baseRed">The baseRed<see cref="int"/>.</param>
        /// <param name="baseGreen">The baseGreen<see cref="int"/>.</param>
        /// <param name="baseBlue">The baseBlue<see cref="int"/>.</param>
        /// <param name="alpha">The alpha<see cref="int?"/>.</param>
        /// <param name="transparency">The transparency<see cref="double?"/>.</param>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static ResourceDictionary GenerateColorPaletteWithTransparencyResourceDisctionary(this ResourceDictionary resourceDictionary, int baseRed, int baseGreen, int baseBlue, int? alpha = default, double? transparency = null)
        {
            var colorList = new List<Color>();

            // Generate colors in 5% increments from the base color
            // 20 steps for a 5% step size
            for (int i = 0; i <= 20; i++)
            {
                double factor = i * 0.05; // 5% increment
                int r = (int)(baseRed * factor);
                int g = (int)(baseGreen * factor);
                int b = (int)(baseBlue * factor);
                int a = alpha ?? 255; // Default to 255 if alpha is not provided
                                      // Ensure values stay within the 0-255 range
                r = Math.Min(255, Math.Max(0, r));
                g = Math.Min(255, Math.Max(0, g));
                b = Math.Min(255, Math.Max(0, b));
                a = Math.Min(255, Math.Max(0, a));

                if (transparency.HasValue)
                {
                    float alphaF = (transparency.HasValue ? transparency.Value : 1.0).ConvertTo<float>(); // 1.0 = fully opaque
                    colorList.Add(new Color(r / 255.0f, g / 255.0f, b / 255.0f, alphaF));
                }
                else
                {
                    if (alpha.HasValue)
                    {
                        a = (int)(alpha * factor);
                        a = Math.Min(255, Math.Max(0, a));
                    }

                    colorList.Add(new Color(r / 255.0f, g / 255.0f, b / 255.0f, a / 255.0f)); // Use normalized RGBA for .NET MAUI
                }

                // If transparency is provided, use it, otherwise default to 255 (fully opaque)

                // Add the generated color to the list with the optional transparency
                // colorList.Add(new Color(r / 255.0f, g / 255.0f, b / 255.0f, alphaF)); // Use normalized RGBA for .NET MAUI
            }

            // Add colors to the ResourceDictionary with keys like ColorBase05, ColorBase10, etc.
            for (int i = 0; i < colorList.Count; i++)
            {
                string colorKey = $"ColorBase{(i + 1) * 5}";
                resourceDictionary.Add(colorKey, colorList[i]);
            }

            return resourceDictionary;
        }

        /// <summary>
        /// The GenerateColorPaletteWithTransparencyResourceDisctionary.
        /// </summary>
        /// <param name="resourceDictionary">The resourceDictionary<see cref="ResourceDictionary"/>.</param>
        /// <param name="transparency">The transparency<see cref="double?"/>.</param>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static ResourceDictionary GenerateColorPaletteWithTransparency(this ResourceDictionary resourceDictionary, double? transparency = null)
        {
            return resourceDictionary.GenerateColorPaletteWithTransparencyResourceDisctionary(255, 0, 255, transparency: transparency);  // Red-Blue base color
        }

        /// <summary>
        /// The GenerateGrayPalette.
        /// Creates a gray color palette based on a base RGB value.
        /// Sample!!.
        /// </summary>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static ResourceDictionary GenerateGrayPalette()
        {
            return GenerateColorPaletteResourceDictionary(0, 0, 0, 15);  // Grayish green base color
        }

        /// <summary>
        /// Generate green blue palette.
        /// </summary>
        /// <param name="resourceDictionary">The resource dictionary.</param>
        /// <param name="transparency">The transparency.</param>
        /// <returns>A ResourceDictionary</returns>
        public static ResourceDictionary GenerateGreenBluePalette(this ResourceDictionary resourceDictionary, double? transparency = null)
        {
            return resourceDictionary.GenerateColorPaletteWithTransparencyResourceDisctionary(0, 255, 255, transparency: transparency);  // Grayish green base color
        }

        /// <summary>
        /// The GenerateGreenGrayPalette.
        /// </summary>
        /// <param name="resourceDictionary">The resourceDictionary<see cref="ResourceDictionary"/>.</param>
        /// <param name="transparency">The transparency<see cref="double?"/>.</param>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static ResourceDictionary GenerateGreenGrayPalette(this ResourceDictionary resourceDictionary, double? transparency = null)
        {
            return resourceDictionary.GenerateColorPaletteWithTransparencyResourceDisctionary(128, 255, 128, transparency: transparency);  // Grayish green base color
        }

        /// <summary>
        /// The GenerateRedBluePalette.
        /// Generate Red-Blue Palette (Base color is Red: 255, Green: 0, Blue: 255).
        /// Sample!!.
        /// </summary>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static ResourceDictionary GenerateRedBluePalette()
        {
            return GenerateColorPaletteResourceDictionary(255, 0, 255);  // Red-Blue base color
        }

        // Generate Red-Green Palette (Base color is Red: 255, Green: 0, Blue: 0)

        /// <summary>
        /// The GenerateRedGreenPalette.
        /// Sample!!.
        /// </summary>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static ResourceDictionary GenerateRedGreenPalette()
        {
            return GenerateColorPaletteResourceDictionary(255, 0, 0);  // Red base color
        }

        /// <summary>
        /// The GenerateRedGreenPalette.
        /// </summary>
        /// <param name="resourceDictionary">The resourceDictionary<see cref="ResourceDictionary"/>.</param>
        /// <param name="transparency">The transparency<see cref="double?"/>.</param>
        /// <returns>The <see cref="ResourceDictionary"/>.</returns>
        public static ResourceDictionary GenerateRedGreenPalette(this ResourceDictionary resourceDictionary, double? transparency = null)
        {
            return resourceDictionary.GenerateColorPaletteWithTransparencyResourceDisctionary(255, 0, 0, transparency: transparency);  // Red base color
        }

        #endregion
    }
}
