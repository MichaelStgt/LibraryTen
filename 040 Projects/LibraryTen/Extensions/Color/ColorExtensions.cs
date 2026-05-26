// <copyright file="ColorExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Microsoft.Maui.Graphics
{
    using System.Reflection;
    using LibraryTen.Extensions;

    /// <summary>
    /// Defines the <see cref="ColorExtensions" />.
    /// </summary>
    public static class ColorExtensions
    {
        public static IReadOnlyDictionary<string, Color> GetNamedColorList()
        {
            IReadOnlyDictionary<string, Color> colors = typeof(Colors)
                .GetFields(BindingFlags.Static | BindingFlags.Public)
                .ToDictionary(c => c.Name.SplitByUpperCaseToString(), c => (Color)(c.GetValue(null) ?? throw new InvalidOperationException()));
            return colors;
            // return null;
        }

        /// <summary>
        /// Randoms the color.
        /// </summary>
        /// <param name="opacity">The opacity.</param>
        /// <returns>A Microsoft.Maui.Graphics.Color</returns>
        public static Microsoft.Maui.Graphics.Color RandomColor(double opacity)
        {
            Random r = new Random();

            int value = r.Next(0, 255);

            Color randomColor = Color.FromRgba(r.Next(0, 255), r.Next(0, 255), r.Next(0, 255), (int)(255 * opacity));
            return randomColor;
        }

        #region Methods

        /// <summary>
        /// Applies the supplied <paramref name="transparentComponent"/> to this <see cref="Color"/>.
        /// </summary>
        /// <param name="color">The <see cref="Color"/> to modify.</param>
        /// <param name="transparentComponent">The cyan component to apply to the existing <see cref="Color"/>. Note this value must be between 0 and 1.</param>
        /// <returns>A <see cref="Color"/> with the supplied <paramref name="transparentComponent"/> applied.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="color"/> is null.</exception>
        public static Color WithTransparency(this Color color, double transparentComponent)
        {
            ArgumentNullException.ThrowIfNull(color);

            return transparentComponent is < 0 or > 1
                    ? throw new ArgumentOutOfRangeException(nameof(transparentComponent))
                    : Color.FromRgba(color.Red, color.Green, color.Blue, transparentComponent);
        }

        /// <summary>
        /// Applies the supplied <paramref name="redComponent"/> to this <see cref="Color"/>.
        /// </summary>
        /// <param name="color">The <see cref="Color"/> to modify.</param>
        /// <param name="redComponent">The red component to apply to the existing <see cref="Color"/>. Note this value must be between 0 and 1.</param>
        /// <returns>A <see cref="Color"/> with the supplied <paramref name="redComponent"/> applied.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="color"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="redComponent"/> is <b>not</b> between 0 and 1.</exception>
        public static Color ChangeRed(this Color color, double redComponent)
        {
            ArgumentNullException.ThrowIfNull(color);
            return redComponent is < 0 or > 1
                    ? throw new ArgumentOutOfRangeException(nameof(redComponent))
                    : Color.FromRgba(redComponent, color.Green, color.Blue, color.Alpha);
        }

        public static Color ChangeRed(this Color color, byte redComponent)
        {
            ArgumentNullException.ThrowIfNull(color);

            return Color.FromRgba((double)redComponent / 255, color.Green, color.Blue, color.Alpha);
        }

        /// <summary>
        /// Applies the supplied <paramref name="greenComponent"/> to this <see cref="Color"/>.
        /// </summary>
        /// <param name="color">The <see cref="Color"/> to modify.</param>
        /// <param name="greenComponent">The green component to apply to the existing <see cref="Color"/>. Note this value must be between 0 and 1.</param>
        /// <returns>A <see cref="Color"/> with the supplied <paramref name="greenComponent"/> applied.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="color"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="greenComponent"/> is <b>not</b> between 0 and 1.</exception>
        public static Color ChangeGreen(this Color color, double greenComponent)
        {
            ArgumentNullException.ThrowIfNull(color);
            return greenComponent is < 0 or > 1
                    ? throw new ArgumentOutOfRangeException(nameof(greenComponent))
                    : Color.FromRgba(color.Red, greenComponent, color.Blue, color.Alpha);
        }

        public static Color ChangeGreen(this Color color, byte greenComponent)
        {
            ArgumentNullException.ThrowIfNull(color);

            return Color.FromRgba(color.Red, (double)greenComponent / 255, color.Blue, color.Alpha);
        }

        /// <summary>
        /// Applies the supplied <paramref name="blueComponent"/> to this <see cref="Color"/>.
        /// </summary>
        /// <param name="color">The <see cref="Color"/> to modify.</param>
        /// <param name="blueComponent">The blue component to apply to the existing <see cref="Color"/>. Note this value must be between 0 and 1.</param>
        /// <returns>A <see cref="Color"/> with the supplied <paramref name="blueComponent"/> applied.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="color"/> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="blueComponent"/> is <b>not</b> between 0 and 1.</exception>
        public static Color ChangeBlue(this Color color, double blueComponent)
        {
            ArgumentNullException.ThrowIfNull(color);

            return blueComponent is < 0 or > 1
                    ? throw new ArgumentOutOfRangeException(nameof(blueComponent))
                    : Color.FromRgba(color.Red, color.Green, blueComponent, color.Alpha);
        }

        public static Color ChangeBlue(this Color color, byte blueComponent)
        {
            ArgumentNullException.ThrowIfNull(color);

            return Color.FromRgba(color.Red, color.Green, (double)blueComponent / 255, color.Alpha);
        }

        /// <summary>
        /// The AddTransparency.
        /// </summary>
        /// <param name="color">The color<see cref="Color"/>.</param>
        /// <param name="opacity">The transparency<see cref="double"/>.</param>
        /// <returns>The <see cref="Color"/>.</returns>
        public static Color SetOpacity(this Color? color, float opacity)
        {
            if (color == null || color == default)
            {
                throw new ArgumentNullException(string.Empty);
            }

            float alpha = float.Clamp(opacity, 0, 1);

            var c = new Color(color.Red, color.Green, color.Blue, alpha);
            return c; // new Color(color.Red, color.Green, color.Blue, opacity);
        }

        /// <summary>
        /// The AddTransparency.
        /// </summary>
        /// <param name="color">The color<see cref="Color"/>.</param>
        /// <param name="transparency">The transparency<see cref="double"/>.</param>
        /// <returns>The <see cref="Color"/>.</returns>
        [Obsolete("Use the Default Color Method WithAlpha(float alpha)")]
        public static Color AddTransparency(this Color color, float transparency)
        {
            // transparency.Clamp(0, 1);
            transparency = transparency.Clamp<float>(0, 1);
            // float alpha = 1.0f - ((1.0f / 100.0f) * transparency);
            float alpha = 1.0f - transparency;
            return new Color(color.Red, color.Green, color.Blue, 1.0f - ((1.0f / 100.0f) * transparency));
        }

        /// <summary>
        /// The InvertColor.
        /// </summary>
        /// <param name="color">The color<see cref="Color"/>.</param>
        /// <returns>The <see cref="Color"/>.</returns>
        public static Color InvertColor(this Color color)
        {
            return new Color(1f - color.Red, 1f - color.Green, 1f - color.Blue);
        }

        /// <summary>
        /// Converts to dark or light.
        /// </summary>
        /// <param name="color">The color.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns>A Color</returns>
        public static Color ToDarkOrLight(this Color color)
        {
            ArgumentNullException.ThrowIfNull(color, nameof(color));

            if (!color.IsDarkForTheEye())
            {
                return Colors.Black;
            }

            return Colors.White;
        }

        /// <summary>
        /// Checks if is dark for the eye.
        /// </summary>
        /// <param name="color">The color.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns>A bool</returns>
        public static bool IsDarkForTheEye(this Color color)
        {
            ArgumentNullException.ThrowIfNull(color, nameof(color));
            return (color.GetByteRed() * 0.299) + (color.GetByteGreen() * 0.587) + (color.GetByteBlue() * 0.114) <= 186.0;
        }

        /// <summary>
        /// Checks if is dark.
        /// </summary>
        /// <param name="color">The color.</param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <returns>A bool</returns>
        public static bool IsDark(this Color color)
        {
            ArgumentNullException.ThrowIfNull(color, nameof(color));
            return color.GetByteRed() + color.GetByteGreen() + color.GetByteBlue() + color.GetByteAlpha() <= 550;
        }

        ///// <summary>
        ///// Get byte alpha.
        ///// </summary>
        ///// <param name="color">The color.</param>
        ///// <exception cref="ArgumentNullException"></exception>
        ///// <returns>A byte</returns>
        //public static byte GetByteAlpha(this Color color)
        //{
        //    ArgumentNullException.ThrowIfNull(color, nameof(color));
        //    return ToByte(color.Alpha * 255f);
        //}

        ///// <summary>
        ///// Get byte red.
        ///// </summary>
        ///// <param name="color">The color.</param>
        ///// <exception cref="ArgumentNullException"></exception>
        ///// <returns>A byte</returns>
        //public static byte GetByteRed(this Color color)
        //{
        //    ArgumentNullException.ThrowIfNull(color, nameof(color));
        //    return ToByte(color.Red * 255f);
        //}

        ///// <summary>
        ///// Get byte green.
        ///// </summary>
        ///// <param name="color">The color.</param>
        ///// <exception cref="ArgumentNullException"></exception>
        ///// <returns>A byte</returns>
        //public static byte GetByteGreen(this Color color)
        //{
        //    ArgumentNullException.ThrowIfNull(color, nameof(color));
        //    return ToByte(color.Green * 255f);
        //}

        ///// <summary>
        ///// Get byte blue.
        ///// </summary>
        ///// <param name="color">The color.</param>
        ///// <exception cref="ArgumentNullException"></exception>
        ///// <returns>A byte</returns>
        //public static byte GetByteBlue(this Color color)
        //{
        //    ArgumentNullException.ThrowIfNull(color, nameof(color));
        //    return ToByte(color.Blue * 255f);
        //}

        /// <summary>
        /// Converts to the byte.
        /// </summary>
        /// <param name="input">The input.</param>
        /// <returns>A byte</returns>
        private static byte ToByte(float input)
        {
            return (byte)Math.Round(Math.Clamp(input, 0f, 255f));
        }

        /// <summary>
        /// The GetContrastingColor.
        /// </summary>
        /// <param name="color">The color<see cref="Color"/>.</param>
        /// <returns>The <see cref="Color"/>.</returns>
        public static Color GetContrastingColor(this Color color)
        {
            throw new NotImplementedException("Das hier funkioniert net.");

            // int d /* = 0*/;

            //// Counting the perceptive luminance - human eye favors green color
            // double a = 1 - (((0.299 * color.Red) + (0.587 * color.Green) + (0.114 * color.Blue)) / 255);

            // if (a < 0.5)
            // {
            //    d = 0; // bright colors - black font
            // }
            // else
            // {
            //    d = 255; // dark colors - white font
            // }

            // return Color.FromRgb(d, d, d);
        }

        #region Obsolete Items

        /// <summary>
        /// The ConvertARGBtoHEX.
        /// </summary>
        /// <param name="r">The r<see cref="int"/>.</param>
        /// <param name="g">The g<see cref="int"/>.</param>
        /// <param name="b">The ContentBorder<see cref="int"/>.</param>
        /// <param name="a">The a<see cref="int"/>.</param>
        /// <returns>The <see cref="Color"/>.</returns>
        [Obsolete("Use Color.FromRgba(r, g, b, a).ToHex() or Color.FromRgb(r, g, b).ToHex() instead ")]
        public static string ConvertARGBtoHEX(int r, int g, int b, int a = 255)
        {
            // string hex = string.Empty;
            // hex += "#";
            // hex += string.Format("Hexadecimal: {0:X}", a);
            // hex += string.Format("Hexadecimal: {0:X}", r);
            // hex += string.Format("Hexadecimal: {0:X}", g);
            // hex += string.Format("Hexadecimal: {0:X}", ContentBorder);

            return Color.FromRgba(r, g, b, a).ToHex();

            // return Color.FromRgb(r, g, ContentBorder).ToHex();

            // return hex;
        }

        /// <summary>
        /// Convert a (A)RGB string to a Color object
        /// </summary>
        /// <param name="argb">An RGB or an ARGB string</param>
        /// <returns>a Color object</returns>
        [Obsolete("Use Color.FromArgb(\"Hex\") instead")]
        public static Color ToColor(this string argb)
        {
            throw new NotImplementedException();

            //// argb = argb.Replace("#", string.Empty);

            //// byte a = System.Convert.ToByte("ff", 16);
            //// byte pos = 0;

            //// if (argb.Length == 8)
            //// {
            ////    a = System.Convert.ToByte(argb.Substring(pos, 2), 16);
            ////    pos = 2;
            //// }

            //// byte r = System.Convert.ToByte(argb.Substring(pos, 2), 16);
            //// pos += 2;
            //// byte g = System.Convert.ToByte(argb.Substring(pos, 2), 16);
            //// pos += 2;
            //// byte ContentBorder = System.Convert.ToByte(argb.Substring(pos, 2), 16);
            // return Color.FromArgb(argb);
        }
        #endregion Obsolete Items

        #endregion
    }
}