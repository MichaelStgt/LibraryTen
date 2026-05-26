// <copyright file="SQLExpressionExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using System;
    using System.Linq.Expressions;

    /// <summary>
    /// Defines the <see cref="ExpressionExtensions" />.
    /// </summary>
    public static partial class ExpressionExtensions
    {
        #region Methods

        /// <summary>
        /// The Between.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <typeparam name="TProperty">.</typeparam>
        /// <param name="propertySelector">The propertySelector<see cref="Expression{Func{T, TProperty}}"/>.</param>
        /// <param name="lower">The lower.</param>
        /// <param name="upper">The upper.</param>
        /// CS1584
        /// <returns>The <see cref="Expression{Func{T, bool}}"/>.</returns>
        public static Expression<Func<T, bool>> Between<T, TProperty>(
            Expression<Func<T, TProperty>> propertySelector,
            TProperty lower,
            TProperty upper)
            where TProperty : IComparable<TProperty>
        {
            ArgumentNullException.ThrowIfNull(propertySelector);

            var param = propertySelector.Parameters[0];
            var property = propertySelector.Body;

            // Build the expressions: (property >= lower) && (property <= upper)
            var greaterThanOrEqual = Expression.GreaterThanOrEqual(
                property,
                Expression.Constant(lower, typeof(TProperty)));

            var lessThanOrEqual = Expression.LessThanOrEqual(
                property,
                Expression.Constant(upper, typeof(TProperty)));

            var andExpression = Expression.AndAlso(greaterThanOrEqual, lessThanOrEqual);

            return Expression.Lambda<Func<T, bool>>(andExpression, param);
        }

        #endregion
    }
}