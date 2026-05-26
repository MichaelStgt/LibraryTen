// <copyright file="ApplicationColors.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Resources
{
    using LibraryTen.Extensions;
    using Microsoft.Maui.Controls;

    /// <summary>
    /// The ApplicationColors.
    /// </summary>
    public partial class ApplicationColors : ResourceDictionary
    {
        /// <summary>
        /// Defines the current.
        /// </summary>
        private static ApplicationColors current; // = new ApplicationColors();

        /// <summary>
        /// Gets the current.
        /// </summary>
        /// <value>An ApplicationColors</value>
        public static ApplicationColors Current
        {
            get
            {
                if (current == null)
                {
                    current = new ApplicationColors();
                }

                return current;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationColors"/> class.
        /// </summary>
        public ApplicationColors()
        {
            this.InitializeComponent();
        }

        [Obsolete("This method is just for testing and will be removed in the future. It is not intended to be used in production code.")]
        public void CreateColorPalette(Color color)
        {
            // Todo: Move this stuff to a sample to create Color palettes where the user can select the RGB values
            // and then generate a palette based on that color.
            // The Color palette will be displayed in a ListView or CollectionView and the
            // user can select a color from the palette to use in the app.
            // We can then save those palettes as XAML files and include them as ResourceDictionaries in XAML files.
            // Then we can load those ResourceDictionaries in the app and use the colors from there.
            if (true)
            {

                var greenGrayColors = new List<Color>
            {
                Color.FromArgb("#0D120F"),
                Color.FromArgb("#1A241F"),
                Color.FromArgb("#26352E"),
                Color.FromArgb("#33473E"),
                Color.FromArgb("#40594E"),
                Color.FromArgb("#4D6A5E"),
                Color.FromArgb("#5A7C6E"),
                Color.FromArgb("#678E7E"),
                Color.FromArgb("#74A08E"),
                Color.FromArgb("#81B29E"),
                Color.FromArgb("#90BBA7"),
                Color.FromArgb("#9FC4B0"),
                Color.FromArgb("#AECDB9"),
                Color.FromArgb("#BDD6C2"),
                Color.FromArgb("#CCDFCB"),
                Color.FromArgb("#DBE8D4"),
                Color.FromArgb("#EAF1DD"),
                Color.FromArgb("#F0F5ED"),
                Color.FromArgb("#F7FAF6"),
                Color.FromArgb("#FFFFFF"),
            };

                for (int i = 0; i < greenGrayColors.Count; i++)
                {
                    string colorKey = $"GreenGray{(i + 1) * 5}";
                    this.Add(colorKey, greenGrayColors[i]);
                }
            }
            // var x = LibraryTen.Extensions.ColorPaletteGenerator.GenerateColorPalette(255, 255, 255);
            ResourceDictionary rd1 = ColorPaletteGenerator.GenerateGrayPalette();
            ResourceDictionary rd = ColorPaletteGenerator.GenerateColorPaletteResourceDictionary(256, 256, 256, 12, "Gray");
            rd.SaveToXamlFile("GrayPalette");

            rd = ColorPaletteGenerator.GenerateColorPaletteResourceDictionary(12, 200, 220, 12, "BlueGreenGray");
            rd.SaveToXamlFile("NewPalette");

            return;
            //foreach (var c in x)
            //{
            //    Debug.WriteLine(c.ToHex());
            //    // this.Add(x.Name, c);
            //}



            var palette = new ResourceDictionary();
            palette.GenerateGreenBluePalette(transparency: 0.8);
            palette.GenerateColorPaletteWithTransparencyResourceDisctionary(0, 128, 99, transparency: 1);
            // palette.GenerateGrayPalette();
            palette.SaveToXamlFile("GreenGrayPalette");
        }

    }
}