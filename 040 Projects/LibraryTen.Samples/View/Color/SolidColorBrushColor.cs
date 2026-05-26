// <copyright file="SolidColorBrushColor.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples
{
    using LibraryTen.Samples.Resources;
    using System.ComponentModel;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    /// <summary>
    /// Defines the <see cref="SolidColorBrushColor" />.
    /// </summary>
    public class SolidColorBrushColor : INotifyPropertyChanged, IEquatable<SolidColorBrushColor>, IComparable<SolidColorBrushColor>
    {
        #region Fields

        /// <summary>
        /// Defines the hex.
        /// </summary>
        private string? hex = Colors.Black.ToString().ToString();

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes static members of the <see cref="SolidColorBrushColor"/> class.
        /// </summary>
        static SolidColorBrushColor()
        {
            ApplicationColors.Current.CreateColorPalette(Colors.Green);

            List<SolidColorBrushColor> all = new List<SolidColorBrushColor>();
            all.Add(AddCustomColor("#FF5733"));
            all.Add(AddCustomColor("#1F5c79"));
            all.Add(AddCustomColor("#1b2f56"));
            all.Add(AddCustomColor("#294c68"));
            all.Add(AddCustomColor("#2c4657"));
            all.Add(AddCustomColor("#0e2235"));
            all.Add(AddCustomColor("#005357"));
            all.Add(AddCustomColor("#1F5c79"));
            all.Add(AddCustomColor("#003845"));
            all.Add(AddCustomColor("#004047"));
            all.Add(AddCustomColor("#036367"));
            all.Add(AddCustomColor("#xyz"));

            //AddCustomColor("#FF5733", all); // Example of adding a custom color
            //AddCustomColor("#1F5c79", all); // Example of adding a custom color

            // Loop through the properties of the Brush class
            foreach (PropertyInfo propertyInfo in typeof(Brush).GetRuntimeProperties())
            {
                if (propertyInfo.PropertyType == typeof(SolidColorBrush))
                {
                    // Instantiate a SolidColorBrushColor object
                    SolidColorBrush? brush = (SolidColorBrush?)propertyInfo.GetValue(null);

                    if (brush != null)
                    {
                        SolidColorBrushColor brushColor = new SolidColorBrushColor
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
            All = all;
        }
        static int countCustomColors = 0;

        private static SolidColorBrushColor AddCustomColor(string color, List<SolidColorBrushColor>? list = null)
        {
            bool x = Color.TryParse(color, out Color c);
            SolidColorBrushColor? brushColor = null;
            countCustomColors++;
            if (x)
            {
                brushColor = new SolidColorBrushColor
                {
                    Name = $"{countCustomColors} Custom Color  {c.ToHex()}",
                    Color = c,
                    Hex = c.ToHex()
                };
                // list.Add(brushColor);

            }
            else
            {
                // Handle invalid color string if necessary
                brushColor = new SolidColorBrushColor
                {
                    Name = $"{countCustomColors} Could not parse Color {color}",
                    Color = Colors.Transparent,
                    Hex = "Invalid"
                };
            }

            return brushColor;
        }

        #endregion

        #region Events

        /// <summary>
        /// Defines the PropertyChanged.
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        #endregion

        #region Properties

        /// <summary>
        /// Gets the All.
        /// </summary>
        public static IList<SolidColorBrushColor> All
        {
            get; private set;
        }

        /// <summary>
        /// Gets the Color.
        /// </summary>
        public Color? Color
        {
            get; private set;
        }

        /// <summary>
        /// Gets or sets the Hex.
        /// </summary>
        public string? Hex
        {
            get
            {
                return this.hex;
            }
            set
            {
                this.hex = value;
                var x = Color.TryParse(this.hex, out Color color);
                if (x == true && this.Color?.ToHex() != color.ToHex())
                {
                    this.Color = color;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Color)));
                    this.Name = $"Color changed manually {this.Color.ToHex()}";
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(this.Name)));
                }
            }
        }

        /// <summary>
        /// Gets the Name.
        /// </summary>
        public string? Name
        {
            get; private set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The CompareTo.
        /// </summary>
        /// <param name="other">The other<see cref="SolidColorBrushColor"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public int CompareTo(SolidColorBrushColor? other)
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
        public bool Equals(SolidColorBrushColor? other)
        {
            if (this.Name != null && other?.Name != null)
            {
                return this.Name.Equals(other?.Name);
            }
            return false;
        }

        #endregion
    }
}
