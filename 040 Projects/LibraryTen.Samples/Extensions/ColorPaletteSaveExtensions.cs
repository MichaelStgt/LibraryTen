namespace LibraryTen.Extensions
{
    using LibraryTen.Extensions;
    using Microsoft.Maui.Controls;
    using System;
    using System.IO;

    public static class ColorPaletteSaveExtensions
    {
        /// <summary>
        /// Generates and saves a color palette as a ResourceDictionary XAML file.
        /// </summary>
        /// <param name="palette">The ResourceDictionary containing colors.</param>
        /// <param name="fileName">File name without extension (e.g., "GreenGrayPalette").</param>
        /// <param name="relativePath">Relative path inside the project (e.g., "Resources/Styles/Generated").</param>
        public static void SaveToXamlFile(this ResourceDictionary palette, string fileName, string relativePath = "Resources/Styles/Generated")
        {
            string xaml = palette.ExportToXaml();
            //string fullPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", relativePath, $"{fileName}.xaml");
            string fullPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", relativePath, $"{fileName}.xaml");

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, xaml);
        }
    }

}
