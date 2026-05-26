// <copyright file="ColorInfoModel.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Model
{
    using CommunityToolkit.Mvvm.ComponentModel;
    using Microsoft.Maui.Graphics;
    using System.ComponentModel;
    /// <summary>
    /// Defines the <see cref="ColorInfoModel" />.
    /// </summary>
    public partial class ColorInfoModel : ObservableObject, IEquatable<ColorInfoModel>, IComparable<ColorInfoModel>
    {
        public int CompareTo(ColorInfoModel? other)
        {
            if (this.Name != null && other?.Name != null)
            {
                return this.Name.CompareTo(other?.Name);
            }
            return -1;
        }

        /// <summary>
        /// The Equals.
        /// </summary>
        /// <param name="other">The other<see cref="SolidColorBrushColor"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public bool Equals(ColorInfoModel? other)
        {
            if (this.Name != null && other?.Name != null)
            {
                return this.Name.Equals(other?.Name);
            }
            return false;
        }

        #region Properties

        // private Color color;

        [ObservableProperty]
        public partial Color? Color
        {
            get; set;
            //get
            //{
            //    return this.color;
            //}
            //set
            //{
            //    this.SetProperty(ref this.color, value);

            //}
        }

        private string? hex = string.Empty;

        // [ObservableProperty]
        public string? Hex
        {
            get
            {
                return this.hex;
            }
            set
            {
                this.hex = value;
                var x = Microsoft.Maui.Graphics.Color.TryParse(this.hex, out Color color);
                if (x == true && this.Color?.ToHex() != color.ToHex())
                {
                    // this.SetProperty(ref this.color, x);
                    this.Color = color;
                    // PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Color)));
                    this.Name = $"Color changed manually to {this.Color.ToHex()}";
                    // PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Name)));
                }
            }
        }

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        [ObservableProperty]
        public partial string? Name
        {
            get; set;
        }

        #endregion
    }
}
