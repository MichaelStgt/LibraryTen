// <copyright file="OrderDefinition.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Entities
{
    using System.Linq.Expressions;

    /// <summary>
    /// The order definition.
    /// </summary>
    /// <typeparam name="T"/>
    /// <typeparam name="TProp"/>
    public class OrderDefinition<T, TProp>
    {
        /// <summary>
        /// Creates a <see langword="new"/> instance of the <see cref="OrderDefinition{T, TProp}"/> class.
        /// </summary>
        public OrderDefinition()
        {
        }

        /// <summary>
        /// Creates a new instance of the <see cref="OrderDefinition{T, TProp}"/> class.
        /// </summary>
        public OrderDefinition(Expression<Func<T, TProp>> keySelector, OrderDirection direction)
        {
            this.KeySelector = keySelector;
            this.Direction = direction;
        }

        /// <summary>
        /// The direction in which to order the results.
        /// </summary>
        public OrderDirection Direction { get; set; }

        /// <summary>
        /// The key selector to use to order the results.
        /// </summary>
        public Expression<Func<T, TProp>> KeySelector { get; set; } = default!;
    }
}