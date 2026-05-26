// <copyright file="String.Contains.Extensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Defines the <see cref="StringExtensions" />.
    /// </summary>
    public static partial class StringExtensions
    {
        #region Methods

        /// <summary>
        /// The Contains.
        /// </summary>
        /// <param name="source">The current<see cref="string"/>.</param>
        /// <param name="value">The itemCollection<see cref="string"/>.</param>
        /// <param name="comparison">The comparison<see cref="StringComparison"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        [Obsolete("Use the Contains")]
        public static bool Contains(this string source, string value, StringComparison comparison)
        {
            return source.Contains(value, comparison);
        }

        /// <summary>
        /// The ContainsAll.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <param name="values">The values<see cref="IEnumerable{TString}"/>.</param>
        /// <param name="comparison">The comp<see cref="StringComparison"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool ContainsAll(this string source, IEnumerable<string> values, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            var result = values.All(value => source.Contains(value, comparison));
            return result;
        }

        /// <summary>
        /// The ContainsAll.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <param name="value">The values<see cref="string"/>.</param>
        /// <param name="comparison">The comp<see cref="StringComparison"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool ContainsAll(this string source, string value, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            IEnumerable<string> xy = value.ToList<char>().Select(value => value.ToString()); /*.Cast<char>()*/
            // var result = xy.All(value => source.IndexOf(value.ToString(), comparison) >= 0);
            var result = xy.All(value => source.Contains(value.ToString(), comparison));
            return result;
        }

        /// <summary>
        /// Contains all.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="comparison">The comparison.</param>
        /// <param name="values">The values.</param>
        /// <returns>A bool.</returns>
        public static bool ContainsAll(this string source, StringComparison comparison = StringComparison.Ordinal, params string[] values)
        {
            var result = values.All(value => source.Contains(value, comparison));
            return result;
        }

        /// <summary>
        /// The ContainsAll.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <param name="values">The values<see cref="IEnumerable{TChar}"/>.</param>
        /// <param name="comparison">The comp<see cref="StringComparison"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool ContainsAll(this string source, IEnumerable<char> values, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            // var result = values.All(value => source.IndexOf(value.ToString(), comparison) >= 0);
            var result = values.All(value => source.Contains(value.ToString(), comparison));
            return result;
        }

        /// <summary>
        /// The ContainsAny.
        /// </summary>
        /// <param name="source">The source<see cref="string"/>.</param>
        /// <param name="values">The values<see cref="IEnumerable{TString}"/>.</param>
        /// <param name="comparison">The comp<see cref="StringComparison"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool ContainsAny(this string source, IEnumerable<string> values, StringComparison comparison = StringComparison.OrdinalIgnoreCase)
        {
            // return values.Any(value => source.IndexOf(value, comparison) >= 0);
            return values.Any(value => source.Contains(value, comparison));
        }

        /// <summary>
        /// Contains any.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="args">The values.</param>
        /// <returns>A bool.</returns>
        public static bool ContainsAny(this string source, params string[] args)
        {
            var result = args.Any(value => source.Contains(value/*, comparison*/));
            return result;
        }

        /// <summary>
        /// Checks if a string contains another string, ignoring case.
        /// </summary>
        /// <param name="str">The string passed in<see cref="string"/>.</param>
        /// <param name="a">The a<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool ContainsIgnoreCase(this string str, string a)
        {
            return str.Contains(a, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Checks string object's value to array of string values.
        /// </summary>
        /// <param name="source">The value<see cref="string"/>.</param>
        /// <param name="comparison">The comparison<see cref="StringComparison"/>.</param>
        /// <param name="stringValues">Array of string values to compare.</param>
        /// <returns>Return true if any string value matches.</returns>
        public static bool ContainsOnOff(this string source, StringComparison comparison = StringComparison.OrdinalIgnoreCase, params string[] stringValues)
        {
            foreach (string otherValue in stringValues)
            {
                if (comparison == StringComparison.OrdinalIgnoreCase)
                {
                    // return if the input contains any of the values, WITHOUT taking care of the case
                    // bool result = source.IndexOf(otherValue, StringComparison.OrdinalIgnoreCase) >= 0;
                    bool result = source.Contains(otherValue, StringComparison.OrdinalIgnoreCase);
                    return result;
                }
                else
                {
                    // return if the input contains any of the params, WITH taking care of the case
                    return source.Contains(otherValue);
                }
            }

            return false;
        }

        /// <summary>
        /// Contains string.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="stringValues">The string values.</param>
        /// <returns>A bool.</returns>
        [Obsolete($"Use {nameof(ContainsAny)} instead")]
        public static bool ContainsString(this string source, params string[] stringValues)
        {
            foreach (string otherValue in stringValues)
            {
                if (source.Contains(otherValue))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks string object's value to array of string values
        /// usage:
        /// var result = "CoreSystem".In("CoreSystem", "Library");.
        /// </summary>
        /// <param name="source">The value<see cref="string"/>.</param>
        /// <param name="values">Array of string values to compare.</param>
        /// <returns>Return true if any string value matches.</returns>
        public static bool In(this string source, params string[] values)
        {
            foreach (string otherValue in values)
            {
                if (string.Equals(source, otherValue))
                {
                    return true;
                }
            }

            return false;
        }

        #endregion
    }
}
