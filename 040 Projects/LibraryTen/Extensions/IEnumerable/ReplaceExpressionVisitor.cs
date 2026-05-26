// <copyright file="ReplaceExpressionVisitor.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq.Expressions;

    /// <summary>
    /// The replace expression visitor.
    /// this is taken from the sample described in:
    /// https://stackoverflow.com/questions/457316/combining-two-expressions-expressionfunct-bool
    /// </summary>
    internal class ReplaceExpressionVisitor
        : ExpressionVisitor
    {
        /// <summary>
        /// Defines the oldParameterName.
        /// </summary>
        [NotNull] private readonly string? oldParameterName = null;

        /// <summary>
        /// The old value.
        /// </summary>
        [NotNull] private readonly ParameterExpression oldValue;

        /// <summary>
        /// The new value.
        /// </summary>
        [NotNull] private readonly ParameterExpression newValue;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplaceExpressionVisitor"/> class.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        public ReplaceExpressionVisitor(ParameterExpression oldValue, ParameterExpression newValue)
        {
            // this.oldValue = oldValue;
            // this.newValue = newValue;

            this.oldValue = oldValue ?? throw new ArgumentNullException(nameof(oldValue));
            this.newValue = newValue ?? throw new ArgumentNullException(nameof(newValue));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ReplaceExpressionVisitor"/> class.
        /// </summary>
        /// <param name="oldParameterName">The old parameter name.</param>
        /// <param name="newValue">The new value.</param>
        public ReplaceExpressionVisitor(string oldParameterName, ParameterExpression newValue)
        {
            this.oldParameterName = oldParameterName ?? throw new ArgumentNullException(nameof(oldParameterName));
            this.newValue = newValue ?? throw new ArgumentNullException(nameof(newValue));
            this.oldValue = null!;
        }

        /// <summary>
        /// Dispatches the expression to one of the more specialized visit methods in this class.
        /// </summary>
        /// <param name="node">The expression to visit.</param>
        /// <returns>The modified expression, if it or any subexpression was modified;
        /// otherwise, returns the original expression.</returns>
        public override Expression? Visit(Expression? node)
        {
            if (node == this.oldValue)
            {
                return base.Visit(this.newValue);
                // return this.newValue;
            }

            return base.Visit(node);
        }

        /// <summary>
        /// Dispatches the expression to one of the more specialized visit methods in this class.
        /// </summary>
        /// <param name="node">The expression to visit.</param>
        /// <returns>The modified expression, if it or any subexpression was modified;
        /// otherwise, returns the original expression.</returns>
        protected override Expression VisitParameter([NotNull] ParameterExpression node)
        {
            ArgumentNullException.ThrowIfNull(node);

            return node.Name == this.oldParameterName ? this.newValue : node;
        }
    }
}
