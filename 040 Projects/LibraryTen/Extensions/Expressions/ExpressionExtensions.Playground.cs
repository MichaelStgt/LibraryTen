// <copyright file="ExpressionExtensions.Playground.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
// namespace LibraryTen.Extensions.IEnumerable
{
    using System;
    using System.Collections.Generic;
    using System.Linq.Expressions;

    /// <summary>
    /// This file contains all Extensions on IEnumerable handling anything related to dynamic LINQ
    /// and Expressions.
    /// </summary>
    public static partial class ExpressionExtensions
    {
        /// <summary>
        /// Ands also.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="expr1">The expr1.</param>
        /// <param name="expr2">The expr2.</param>
        /// <returns><![CDATA[Expression<Func<T, bool>>]]></returns>
        public static Expression<Func<T, bool>> AndAlso<T>(
        this Expression<Func<T, bool>> expr1,
        Expression<Func<T, bool>> expr2)
        {
            var parameter = Expression.Parameter(typeof(T), typeof(T).Name.ToLower());

            var leftVisitor = new ReplaceExpressionVisitor(expr1.Parameters[0], parameter);
            var left = leftVisitor.Visit(expr1.Body);

            var rightVisitor = new ReplaceExpressionVisitor(expr2.Parameters[0], parameter);
            var right = rightVisitor.Visit(expr2.Body);

            if (left is null)
            {
                throw new ArgumentNullException(nameof(left), "The left expression body could not be visited and is null.");
            }

            if (right is null)
            {
                throw new ArgumentNullException(nameof(right), "The right expression body could not be visited and is null.");
            }

            var lambda =
                Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left, right), parameter);
            // Behr, Michael: 2025-11-26: Changed because of the "Possible null reference for parameter"
            // throw new Exception("Revert to the old code, if this does not work");
            // Debug.WriteLine(lambda);
            return lambda;
        }

        /// <summary>
        /// Ands also invoke.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <returns><![CDATA[Expression<Func<T, bool>>]]></returns>
        public static Expression<Func<T, bool>> AndAlsoInvoke<T>(
            this Expression<Func<T, bool>> left,
            Expression<Func<T, bool>> right)
        {
            var param = Expression.Parameter(typeof(T), "checkBox");
            var body = Expression.AndAlso(
                    Expression.Invoke(left, param),
                    Expression.Invoke(right, param));

            var lambda = Expression.Lambda<Func<T, bool>>(body, param);
            Debug.WriteLine(lambda);
            return lambda;
        }

        /// <summary>
        /// Dynamics lambda.
        /// </summary>
        /// <typeparam name="TElement"/>
        /// <typeparam name="T"/>
        /// <param name="valueToCompare">The value converts to compare.</param>
        /// <param name="compareTo">The compare converts to.</param>
        /// <param name="columnName">The column name.</param>
        /// <returns><![CDATA[Func<TElement, bool>]]></returns>
        public static Func<TElement, bool> DynamicLambda<TElement, T>(Expression<Func<TElement, T>> valueToCompare, T compareTo, string columnName, ExpressionType? expressionType = ExpressionType.Equal)
        {
            // var parameterExpression =
            //    Expression.Parameter(Type.GetType(
            //        "ExpressionTreeTests.Person"), "person");

            var parameterExpression = Expression.Parameter(typeof(TElement), typeof(TElement).Name.ToLower());
            // Expression property = Expression.Property(parameterExpression, "Name");
            MemberExpression memberExpression = Expression.Property(parameterExpression, columnName);
            // Expression memberExpression = Expression.Property(parameterExpression, (valueToCompare.Body as MemberExpression).Member.Name);

            // var constant = Expression.Constant("John");
            // var constant = Expression.Constant(compareTo);
            ConstantExpression constant = Expression.Constant(compareTo);
            Expression? expression;

            // var after = Expression.GreaterThanOrEqual(
            //    memberExpression,
            //    Expression.Constant(from, typeof(T)));
            // if (compareTo is string s)
            if (valueToCompare.Body.NodeType == ExpressionType.Call)
            {
                // var xxx = valueToCompare.Body.NodeType;

                expression = Expression.Call(memberExpression, "Contains", Type.EmptyTypes, constant);
                // expression = GetExpressionByType(ExpressionType, memberExpression, constant);
            }
            else
            {
                expression = IEnumerableExtensions.GetExpressionByType(expressionType, memberExpression, constant);
                Debug.WriteLine($"Comparison: {expression}");

                // expression = Expression.Equal(memberExpression, constant);
            }

            // var expression = Expression.Equal(memberExpression, constant);

            Expression<Func<TElement, bool>> lambda = Expression.Lambda<Func<TElement,
                bool>>(expression, parameterExpression);

            Func<TElement, bool> func = lambda.Compile();

            Debug.WriteLine(lambda.ToString());

            return func;
        }
    }
}
