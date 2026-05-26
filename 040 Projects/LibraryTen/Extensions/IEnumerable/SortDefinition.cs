// <copyright file="SortDefinition.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System.Collections.Generic
{
    /// <summary>
    /// Defines the <see cref="SortDefinition" />.
    /// </summary>
    public class SortDefinition
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SortDefinition"/> class.
        /// </summary>
        public SortDefinition()
        {
            this.Direction = SortDirection.Descending;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SortDefinition"/> class.
        /// </summary>
        /// <param name="direction">The direction<see cref="SortDirection"/>.</param>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        public SortDefinition(SortDirection direction, string propertyName)
        {
            this.Direction = direction;
            this.PropertyName = propertyName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SortDefinition"/> class.
        /// </summary>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        public SortDefinition(string propertyName)
        {
            this.Direction = SortDirection.Descending;
            this.PropertyName = propertyName;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets or sets the Direction.
        /// </summary>
        public SortDirection Direction
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the ContentPosition.
        /// </summary>
        public string? PropertyName
        {
            get; set;
        }

        #endregion Properties
    }
}