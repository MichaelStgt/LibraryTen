// <copyright file="DelegateExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using System;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// The delegate extensions.
    /// </summary>
    public static partial class DelegateExtensions
    {
        /// <summary>
        /// Ands also.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="e1">The e1.</param>
        /// <param name="e2">The e2.</param>
        /// <returns><![CDATA[Func<T, bool>]]></returns>
        public static Func<T, bool> AndAlso<T>(this Func<T, bool> e1, Func<T, bool> e2)
        {
            if (e1 == null)
            {
                return e2;
            }
            else
            {
                Func<T, bool> predicate3 =
                t => e1(t) && e2(t);
                return predicate3;
            }
        }

        /// <summary>
        /// Ands and return a func.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="e1">The e1.</param>
        /// <param name="e2">The e2.</param>
        /// <returns><![CDATA[Func<T, bool>]]></returns>
        public static Func<T, bool> And<T>(this Func<T, bool> e1, [NotNull] Func<T, bool> e2)
        {
            // If the given Delegate is null, just return the second
            if (e1 == null)
            {
                return e2;
            }
            else
            {
                Func<T, bool> predicate3 =
                t => e1(t) & e2(t);
                return predicate3;
            }
        }

        /// <summary>
        /// Ands and return a func.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="e1">The e1.</param>
        /// <param name="e2">The e2.</param>
        /// <returns><![CDATA[Func<T, bool>]]></returns>
        public static Func<T, bool> Or<T>(this Func<T, bool> e1, [NotNull] Func<T, bool> e2)
        {
            // If the given Delegate is null, just return the second
            if (e1 == null)
            {
                return e2;
            }
            else
            {
                Func<T, bool> predicate3 =
                t => e1(t) | e2(t);
                return predicate3;
            }
        }

        /// <summary>
        /// Ands and return a func.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="e1">The e1.</param>
        /// <param name="e2">The e2.</param>
        /// <returns><![CDATA[Func<T, bool>]]></returns>
        public static Func<T, bool> OrElse<T>(this Func<T, bool> e1, [NotNull] Func<T, bool> e2)
        {
            // If the given Delegate is null, just return the second
            if (e1 == null)
            {
                return e2;
            }
            else
            {
                Func<T, bool> predicate3 =
                t => e1(t) || e2(t);
                return predicate3;
            }
        }
    }
}
