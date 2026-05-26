// <copyright file="Filter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using System.Linq.Expressions;

    /// <summary>
    /// The filter.
    /// </summary>
    public class Filter
    {
        /// <summary>
        /// Gets or sets the column name.
        /// </summary>
        public string? ColumnName { get; set; }

        /// <summary>
        /// Gets or sets the value.
        /// </summary>
        public object? Value { get; set; }

        /// <summary>
        /// Gets or sets the comparison type.
        /// </summary>
        public ExpressionType? ExpressionType { get; set; }
    }
}