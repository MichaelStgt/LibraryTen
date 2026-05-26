// <copyright file="MatchPropertyAttribute.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions.Attributes
{
    using System;

    /// <summary>
    /// Defines the <see cref="MatchPropertyAttribute" />.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class MatchPropertyAttribute : Attribute
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MatchPropertyAttribute"/> class.
        /// </summary>
        /// <param name="parentPropertyName">The parentPropertyName<see cref="string"/>.</param>
        public MatchPropertyAttribute(string parentPropertyName)
        {
            this.ParentPropertyName = parentPropertyName;
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets or sets the ParentPropertyName.
        /// </summary>
        public string ParentPropertyName
        {
            get; set;
        }

        #endregion Properties
    }
}