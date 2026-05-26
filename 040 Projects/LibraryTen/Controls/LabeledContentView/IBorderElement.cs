// <copyright file="IBorderElement.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    #region Interfaces

    /// <summary>
    /// Defines the <see cref="IBorderElement" />.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public interface IBorderElement
    {
        #region Properties

        /// <summary>
        /// Gets or sets the Stroke.
        /// </summary>
        Brush? Stroke
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the StrokeShape.
        /// </summary>
        IShape? StrokeShape
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the StrokeThickness.
        /// </summary>
        double StrokeThickness
        {
            get; set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnStrokePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Brush"/>.</param>
        /// <param name="newValue">The newValue<see cref="Brush"/>.</param>
        void OnStrokePropertyChanged(Brush? oldValue, Brush? newValue);

        /// <summary>
        /// The OnStrokeShapePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="IShape"/>.</param>
        /// <param name="newValue">The newValue<see cref="IShape"/>.</param>
        void OnStrokeShapePropertyChanged(IShape? oldValue, IShape? newValue);

        /// <summary>
        /// The StrokeThicknessPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        void StrokeThicknessPropertyChanged(object oldValue, object newValue);

        #endregion
    }

    #endregion
}