// <copyright file="SolidColorBrushViewModel.cs" company="Behr, Michael">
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
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="SolidColorBrushViewModel" />.
    /// </summary>
    public partial class SolidColorBrushViewModel : ObservableViewModel
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SolidColorBrushViewModel"/> class.
        /// </summary>
        public SolidColorBrushViewModel()
        {
            this.CreateColorsCommand.Execute(null);
        }

        private ColorInfoModel AddCustomColor(Color color)
        {
            ColorInfoModel? brushColor = null;
            brushColor = new ColorInfoModel
            {
                Name = $"_ Custom Color  {color.ToHex()}",
                Color = color,
                Hex = color.ToHex()
            };
            return brushColor;
        }

        private ColorInfoModel AddCustomColor(string color)
        {
            bool x = Color.TryParse(color, out Color c);
            ColorInfoModel? brushColor = null;
            // this.countCustomColors++;
            if (x)
            {
                brushColor = new ColorInfoModel
                {
                    // Name = $"{this.countCustomColors} Custom Color  {c.ToHex()}",
                    Name = $"_ Custom Color  {c.ToHex()}",
                    Color = c,
                    Hex = c.ToHex()
                };
            }
            else
            {
                // Handle invalid color string if necessary
                brushColor = new ColorInfoModel
                {
                    Name = $"Could not parse Color {color}",
                    Color = Colors.Transparent,
                    Hex = "Invalid"
                };
            }

            return brushColor;
        }


        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ItemCollection.
        /// </summary>
        [ObservableProperty]
        public partial ObservableCollection<ColorInfoModel>? ItemCollection
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The AddItem.
        /// </summary>
        [RelayCommand]
        private void CreateColors()
        {
            List<ColorInfoModel> all = new List<ColorInfoModel>();
            all.Add(this.AddCustomColor("#FF5733"));
            all.Add(this.AddCustomColor("#1F5c79"));
            all.Add(this.AddCustomColor("#1b2f56"));
            all.Add(this.AddCustomColor("#294c68"));
            all.Add(this.AddCustomColor("#2c4657"));
            all.Add(this.AddCustomColor("#0e2235"));
            all.Add(this.AddCustomColor("#005357"));
            all.Add(this.AddCustomColor("#1F5c79"));
            all.Add(this.AddCustomColor("#003845"));
            all.Add(this.AddCustomColor("#004047"));
            all.Add(this.AddCustomColor("#036367"));

            //try
            //{
            //    all.Add(this.AddCustomColor(Color.FromArgb("#xyz")));
            //}
            //catch (System.FormatException fe)
            //{
            //    Debug.WriteLine($"Error parsing color: {fe.Message}");
            //}

            foreach (PropertyInfo propertyInfo in typeof(Brush).GetRuntimeProperties())
            {
                if (propertyInfo.PropertyType == typeof(SolidColorBrush))
                {
                    // Instantiate a SolidColorBrushColor object
                    SolidColorBrush? brush = (SolidColorBrush?)propertyInfo.GetValue(null);

                    if (brush != null)
                    {
                        ColorInfoModel brushColor = new ColorInfoModel
                        {
                            Name = propertyInfo.Name,
                            Color = brush?.Color,
                            Hex = brush?.Color.ToHex()
                        };

                        all.Add(brushColor);
                    }
                }
            }

            all.TrimExcess();
            all.Sort();
            this.ItemCollection = new ObservableCollection<ColorInfoModel>(all);
        }

        #endregion
    }
}
