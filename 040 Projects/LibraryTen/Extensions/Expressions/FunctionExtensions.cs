// <copyright file="FunctionExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using System;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="FunctionExtensions" />.
    /// </summary>
    public static partial class FunctionExtensions
    {
        #region Methods

        /// <summary>
        /// The Between.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        /// <param name="lower">The lower<see cref="IComparable"/>.</param>
        /// <param name="upper">The upper<see cref="IComparable"/>.</param>
        /// <returns>The <see cref="Func{T,TBool}"/>.</returns>
        public static Func<T, bool> Between<T>(
            string propertyName,
            IComparable lower,
            IComparable upper)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                throw new ArgumentNullException(nameof(propertyName));
            }

            return obj =>
            {
                if (obj == null)
                {
                    return false;
                }

                if (obj is not T typedObj)
                {
                    return false;
                }

                var propInfo = obj.GetType().GetProperty(
                    propertyName,
                    BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)
                ?? throw new ArgumentException($"Property '{propertyName}' not found on type '{obj.GetType().Name}'");

                var value = propInfo.GetValue(obj);

                if (value is not IComparable comparableValue)
                {
                    throw new InvalidOperationException($"Property '{propertyName}' does not implement IComparable");
                }

                return comparableValue.CompareTo(lower) >= 0 && comparableValue.CompareTo(upper) <= 0;
            };
        }

        /// <summary>
        /// The Between.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <typeparam name="TProperty">.</typeparam>
        /// <param name="propertySelector">The propertySelector<see cref="Func{T, TProperty}"/>.</param>
        /// <param name="lower">The lower.</param>
        /// <param name="upper">The upper.</param>
        /// <returns>The <see cref="Func{T,TBool}"/>.</returns>
        public static Func<T, bool> Between<T, TProperty>(
            Func<T, TProperty> propertySelector,
            TProperty lower,
            TProperty upper)
            where TProperty : IComparable<TProperty>
        {
            ArgumentNullException.ThrowIfNull(propertySelector);

            return obj =>
            {
                if (obj is not T typedObj)
                {
                    return false;
                }

                var value = propertySelector(typedObj);

                if (value == null)
                {
                    return false;
                }

                // var popOver = value.CompareTo(lower) >= 0 && value.CompareTo(upper) <= 0;
                // return popOver;
                return value.CompareTo(lower) >= 0 && value.CompareTo(upper) <= 0;
            };
        }

        #endregion
    }
}