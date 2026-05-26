// <copyright file="ThemeColorsViewModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using CommunityToolkit.Mvvm.Input;
    using LibraryTen.Samples.Model;
    using System;
    using System.Collections.ObjectModel;
    using System.Text;

    /// <summary>
    /// Defines the <see cref="ThemeColorsViewModel" />.
    /// </summary>
    public partial class ThemeColorsViewModel : ObservableViewModel
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ThemeColorsViewModel"/> class.
        /// </summary>
        public ThemeColorsViewModel()
        {
            this.ItemCollection = new ObservableCollection<ColorInfoModel>();

            this.CreateColorsCommand.Execute(null);
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Alpha.
        /// </summary>
        [ObservableProperty]
        public partial int Alpha { get; set; } = 255;

        /// <summary>
        /// Gets or sets the Blue.
        /// </summary>
        [ObservableProperty]
        public partial int Blue { get; set; } = 255;

        /// <summary>
        /// Gets or sets the Green.
        /// </summary>
        [ObservableProperty]
        public partial int Green { get; set; } = 255;

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<ColorInfoModel> ItemCollection
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Key.
        /// </summary>
        [ObservableProperty]
        public partial string? Key { get; set; } = "Default";

        /// <summary>
        /// Gets or sets the Red.
        /// </summary>
        [ObservableProperty]
        public partial int Red { get; set; } = 255;

        /// <summary>
        /// Gets or sets the Steps.
        /// </summary>
        [ObservableProperty]
        public partial int Steps { get; set; } = 10;

        /// <summary>
        /// Gets or sets the Xaml.
        /// </summary>
        [ObservableProperty]
        public partial string? Xaml { get; set; } = string.Empty;

        #endregion

        #region Methods

        /// <summary>
        /// The ExportToXaml.
        /// </summary>
        /// <param name="dictionaryName">The dictionaryName<see cref="string"/>.</param>
        public void ExportToXaml(string dictionaryName = "GeneratedColors")
        {
            ResourceDictionary palette = new ResourceDictionary();

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
            sb.AppendLine("<ResourceDictionary xmlns=\"http://schemas.microsoft.com/dotnet/2021/maui\"");
            sb.AppendLine("                    xmlns:x=\"http://schemas.microsoft.com/winfx/2009/xaml\">");

            foreach (var item in this.ItemCollection)
            {
                if (item.Color is Color color)
                {
                    sb.AppendLine($"    <Color x:Key=\"{item.Name}\">{item.Hex}</Color>");
                }
            }

            sb.AppendLine("</ResourceDictionary>");

            string fullPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Resources/Styles/Generated", $"{this.Key}.xaml");

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
            File.WriteAllText(fullPath, sb.ToString());
        }

        /// <summary>
        /// The AddItem.
        /// </summary>
        [RelayCommand]
        private void CreateColors()
        {
            this.ItemCollection.Clear();
            var sb = new StringBuilder();
            for (int i = 0; i <= this.Steps; i++)
            {
                double factor = (double)(100 / this.Steps * i) / 100;
                int r = (int)(this.Red * factor);
                int g = (int)(this.Green * factor);
                int b = (int)(this.Blue * factor);

                // Ensure values stay within the 0-255 range
                r = Math.Min(255, Math.Max(0, r));
                g = Math.Min(255, Math.Max(0, g));
                b = Math.Min(255, Math.Max(0, b));

                // Add the generated color to the list
                Color c = Color.FromRgba(r, g, b, this.Alpha);
                string colorName = $"{this.Key}{String.Format("{0:0##}", (100 / this.Steps * i))}";
                this.ItemCollection.Add(new ColorInfoModel
                {
                    Color = c,
                    Name = colorName,
                    Hex = c.ToArgbHex(this.Alpha == 255 ? false : true),
                });

                sb.AppendLine($"    <Color x:Key=\"{colorName}\">{c.ToHex()}</Color>");
            }

            this.Xaml = sb.ToString();
            this.ExportToXaml();
            Debug.WriteLine(sb.ToString());
        }

        #endregion
    }
}
