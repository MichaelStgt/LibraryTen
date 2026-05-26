// <copyright file="Operation.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.ExpressionEvaluator
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;

    /// <summary>
    /// The operation.
    /// </summary>
    internal sealed class Operation : Symbol
    {
        /// <summary>
        /// The addition.
        /// </summary>
        public static readonly Operation Addition = new Operation(1, Expression.Add, "Addition");

        /// <summary>
        /// The subtraction.
        /// </summary>
        public static readonly Operation Subtraction = new Operation(1, Expression.Subtract, "Subtraction");

        /// <summary>
        /// The multiplication.
        /// </summary>
        public static readonly Operation Multiplication = new Operation(2, Expression.Multiply, "Multiplication");

        /// <summary>
        /// The division.
        /// </summary>
        public static readonly Operation Division = new Operation(2, Expression.Divide, "Division");

        /// <summary>
        /// The unary minus.
        /// </summary>
        public static readonly Operation UnaryMinus = new Operation(2, Expression.Negate, "Negation");

        /// <summary>
        /// The operations.
        /// </summary>
        private static readonly Dictionary<char, Operation> Operations = new Dictionary<char, Operation>
        {
            { '+', Addition },
            { '-', Subtraction },
            { '*', Multiplication },
            { '/', Division },
        };

        /// <summary>
        /// The operation.
        /// </summary>
        private readonly Func<Expression, Expression, Expression> operation;

        /// <summary>
        /// The unary operation.
        /// </summary>
        private readonly Func<Expression, Expression> unaryOperation;

        /// <summary>
        /// Prevents a default instance of the <see cref="Operation"/> class from being created.
        /// </summary>
        /// <param name="precedence">The precedence.</param>
        /// <param name="name">The name.</param>
        private Operation(int precedence, string name)
        {
            this.Name = name;
            this.Precedence = precedence;
        }

        /// <summary>
        /// Prevents a default instance of the <see cref="Operation"/> class from being created.
        /// </summary>
        /// <param name="precedence">The precedence.</param>
        /// <param name="unaryOperation">The unary operation.</param>
        /// <param name="name">The name.</param>
        private Operation(int precedence, Func<Expression, Expression> unaryOperation, string name)
            : this(precedence, name)
        {
            this.unaryOperation = unaryOperation;
            this.NumberOfOperands = 1;
        }

        /// <summary>
        /// Prevents a default instance of the <see cref="Operation"/> class from being created.
        /// </summary>
        /// <param name="precedence">The precedence.</param>
        /// <param name="operation">The operation.</param>
        /// <param name="name">The name.</param>
        private Operation(int precedence, Func<Expression, Expression, Expression> operation, string name)
            : this(precedence, name)
        {
            this.operation = operation;
            this.NumberOfOperands = 2;
        }

        /// <summary>
        /// Gets the name.
        /// </summary>
        public string Name
        {
            get; private set;
        }

        /// <summary>
        /// Gets the number of operands.
        /// </summary>
        public int NumberOfOperands
        {
            get; private set;
        }

        /// <summary>
        /// Gets the precedence.
        /// </summary>
        public int Precedence
        {
            get; private set;
        }

        public static explicit operator Operation(char operation)
        {
            // Operation result;

            if (Operations.TryGetValue(operation, out Operation? result))
            {
                return result;
            }
            else
            {
                throw new InvalidCastException();
            }
        }

        /// <summary>
        /// Checks if is defined.
        /// </summary>
        /// <param name="operation">The operation.</param>
        /// <returns>A bool.</returns>
        public static bool IsDefined(char operation)
        {
            return Operations.ContainsKey(operation);
        }

        /// <summary>
        /// Applies the <see cref="Expression"/>.
        /// </summary>
        /// <param name="expressions">The expressions.</param>
        /// <returns>An Expression.</returns>
        public Expression Apply(params Expression[] expressions)
        {
            if (expressions.Length == 1)
            {
                return this.Apply(expressions[0]);
            }

            if (expressions.Length == 2)
            {
                return this.Apply(expressions[0], expressions[1]);
            }

            throw new NotImplementedException();
        }

        /// <summary>
        /// Applies the <see cref="Expression"/>.
        /// </summary>
        /// <param name="expression">The expression.</param>
        /// <returns>An Expression.</returns>
        private Expression Apply(Expression expression)
        {
            return this.unaryOperation(expression);
        }

        /// <summary>
        /// Applies the <see cref="Expression"/>.
        /// </summary>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns>An Expression.</returns>
        private Expression Apply(Expression left, Expression right)
        {
            return this.operation(left, right);
        }
    }
}