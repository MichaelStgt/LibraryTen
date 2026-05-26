// <copyright file="NumericExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Numerics;

    /// <summary>
    /// Defines the <see cref="NumericExtensions" />.
    /// </summary>
    public static class NumericExtensions
    {
        /// <summary>
        /// Defines the <see cref="string" />.
        /// </summary>
        internal static char DecimalSeparator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator.ToCharArray().First();

        /// <summary>
        /// Adds the right value to the left one.
        /// This is just an example of how to use the new INumber Interface
        /// as parameter Type in Extension methods.
        /// </summary>
        /// <typeparam name="T"/>
        /// <returns>A value of Type T</returns>
        public static T Add<T>(this T left, T right)
            where T : INumber<T>
        {
            return left + right;
        }

        /// <summary>
        /// DecimalPlaces the digits.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="n">The N.</param>
        /// <returns>An int</returns>
        public static int DecimalDigits<T>(this T n)
            where T : INumber<T>
        {
            string? s = n.ToString();
            if (s is null)
            {
                return 0;
            }

            return s.SkipWhile(c => c != DecimalSeparator)
                .Skip(1)
                .Count();

            // return n.ToString(System.Globalization.CultureInfo.InvariantCulture)
            //    .SkipWhile(c => c != '.')
            //    .Skip(1)
            //    .Count();
        }

        ///// <summary>
        ///// The DecimalDigits.
        ///// </summary>
        ///// <param name="n">The n<see cref="decimal"/>.</param>
        ///// <returns>The <see cref="int"/>.</returns>
        // public static int Digits(this decimal n)
        // {
        //    return n.ToString(System.Globalization.CultureInfo.InvariantCulture)
        //            .SkipWhile(c => c != '.')
        //            .Skip(1)
        //            .Count();
        // }

        ///// <summary>
        ///// The DecimalDigits.
        ///// </summary>
        ///// <param name="n">The n<see cref="decimal"/>.</param>
        ///// <returns>The <see cref="int"/>.</returns>
        // public static int Digits(this double n)
        // {
        //    return n.ToString(System.Globalization.CultureInfo.InvariantCulture)
        //            .SkipWhile(c => c != '.')
        //            .Skip(1)
        //            .Count();
        // }
    }
}
