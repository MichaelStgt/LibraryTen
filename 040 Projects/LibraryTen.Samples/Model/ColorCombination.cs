// <copyright file="ColorCombination.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.Model
{
    using System;

    /// <summary>
    /// The color combination.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the <see cref="ColorCombination"/> class.
    /// </remarks>
    /// <param name="name">The name.</param>
    /// <param name="color">The color.</param>
    public partial class ColorCombination(string name, Color color)
        : IEquatable<ColorCombination>
    {

        #region Constructors

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Color.
        /// </summary>
        public Color Color { get; set; } = color;

        /// <summary>
        /// Gets or sets the Name.
        /// </summary>
        public string Name { get; set; } = name;

        #endregion

        #region Methods

        /// <summary>
        /// The Equals.
        /// </summary>
        /// <param name="other">The other.</param>
        /// <returns>A bool.</returns>
        public bool Equals(ColorCombination? other)
        {
            if (other == null)
            {
                return false;
            }

            return this.Name == other.Name && this.Color == other.Color;
        }

        /// <summary>
        /// The Equals.
        /// </summary>
        /// <param name="obj">The obj<see cref="object"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public override bool Equals(object? obj)
        {
            return this.Equals(obj as ColorCombination);
        }

        /// <summary>
        /// Get hash code.
        /// </summary>
        /// <returns>An int.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(this.Name, this.Color);
        }

        #endregion
    }
}
