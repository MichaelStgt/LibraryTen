// <copyright file="AlphaRenamingExpressionVisitor.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

// namespace LibraryTen.Extensions.IEnumerable
namespace LibraryTen.Extensions
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq.Expressions;

    /// <summary>
    /// Defines the <see cref="ExpressionExtensions" />.
    /// </summary>
    public static partial class ExpressionExtensions
    {
        /// <summary>
        /// Defines the <see cref="AlphaRenamingExpressionVisitor" />.
        /// </summary>
        private class AlphaRenamingExpressionVisitor : ExpressionVisitor
        {
            #region Fields

            /// <summary>
            /// Defines the newParameter.
            /// </summary>
            [NotNull]
            private readonly ParameterExpression newParameter;

            /// <summary>
            /// Defines the oldParameterName.
            /// </summary>
            [NotNull]
            private readonly string oldParameterName;

            #endregion

            #region Constructors

            /// <summary>
            /// Initializes a new instance of the <see cref="AlphaRenamingExpressionVisitor"/> class.
            /// </summary>
            /// <param name="oldParameterName">The oldParameterName<see cref="string"/>.</param>
            /// <param name="newParameter">The newParameter<see cref="ParameterExpression"/>.</param>
            public AlphaRenamingExpressionVisitor(
                [NotNull] string oldParameterName,
                [NotNull] ParameterExpression newParameter)
            {
                this.oldParameterName = oldParameterName ?? throw new ArgumentNullException(nameof(oldParameterName));
                this.newParameter = newParameter ?? throw new ArgumentNullException(nameof(newParameter));
            }

            #endregion

            #region Methods

            /// <inheritdoc />
            protected override Expression VisitParameter([NotNull] ParameterExpression node)
            {
                ArgumentNullException.ThrowIfNull(node);

                return node.Name == this.oldParameterName ? this.newParameter : node;
            }

            #endregion
        }
    }
}
