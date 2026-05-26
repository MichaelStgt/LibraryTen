// <copyright file="Parentheses.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.ExpressionEvaluator
{
    /// <summary>
    /// The parentheses.
    /// </summary>
    internal class Parentheses : Symbol
    {
        /// <summary>
        /// The left.
        /// </summary>
        public static readonly Parentheses Left = new Parentheses();

        /// <summary>
        /// The right.
        /// </summary>
        public static readonly Parentheses Right = new Parentheses();

        /// <summary>
        /// Prevents a default instance of the <see cref="Parentheses"/> class from being created.
        /// </summary>
        private Parentheses()
        {
        }
    }
}