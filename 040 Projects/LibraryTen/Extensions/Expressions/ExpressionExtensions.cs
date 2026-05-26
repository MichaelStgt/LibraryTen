// <copyright file="ExpressionExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
// namespace LibraryTen.Extensions.IEnumerable
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq.Expressions;

    /// <summary>
    /// Extension methods related to <see cref="Expression" />.
    /// This is taken from a post on StackOverflow:
    /// https://stackoverflow.com/questions/65306059/how-can-i-create-a-linq-and-expression-in-c/65306246#65306246
    /// </summary>
    public static partial class ExpressionExtensions
    {
        #region Methods

        /// <summary>
        /// Func converts to expression.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="f">The F.</param>
        /// <returns><![CDATA[Expression<Func<T, bool>>]]></returns>
        public static Expression<Func<T, bool>> FuncToExpression<T>(Func<T, bool> f)
        {
            Expression<Func<T, bool>> value = x => f(x);
            return value;
        }

        /// <summary>
        /// Or and returns an expression.
        /// https://medium.com/@omermemes83/understanding-expression-func-t-bool-with-and-without-ef-core-70dc218e7a59
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="leftFunc">The left func.</param>
        /// <param name="rightFunc">The right func.</param>
        /// <returns><![CDATA[Expression<Func<T, bool>>]]></returns>
        public static Expression<Func<T, bool>> OrFunc<T>(this Func<T, bool> leftFunc, Func<T, bool> rightFunc)
        {
            var parameter = Expression.Parameter(typeof(T));
            var expr1 = FuncToExpression(leftFunc);
            var expr2 = FuncToExpression(rightFunc);
            var combined = Expression.Lambda<Func<T, bool>>(
                Expression.Or(
                    Expression.Invoke(expr1, parameter),
                    Expression.Invoke(expr2, parameter)
                ),
                parameter);

            return combined;
        }

        /// <summary>
        /// Or and returns an expression.
        /// https://medium.com/@omermemes83/understanding-expression-func-t-bool-with-and-without-ef-core-70dc218e7a59
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="expr1">The expr1.</param>
        /// <param name="func">The func.</param>
        /// <returns><![CDATA[Expression<Func<T, bool>>]]></returns>
        public static Expression<Func<T, bool>> OrFunc<T>(this Expression<Func<T, bool>> expr1, Func<T, bool> func)
        {
            var parameter = Expression.Parameter(typeof(T));
            var expr2 = FuncToExpression(func);
            var combined = Expression.Lambda<Func<T, bool>>(
                Expression.Or(
                    Expression.Invoke(expr1, parameter),
                    Expression.Invoke(expr2, parameter)
                ),
                parameter);

            return combined;
        }

        /// <summary>
        /// Ands and returns an expression.
        /// https://medium.com/@omermemes83/understanding-expression-func-t-bool-with-and-without-ef-core-70dc218e7a59
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="func1">The func1.</param>
        /// <param name="func2">The func2.</param>
        /// <returns><![CDATA[Expression<Func<T, bool>>]]></returns>
        public static Expression<Func<T, bool>> AndFunc<T>(this Func<T, bool> func1, Func<T, bool> func2)
        {
            var parameter = Expression.Parameter(typeof(T));
            var expr1 = FuncToExpression(func1);
            var expr2 = FuncToExpression(func2);
            var combined = Expression.Lambda<Func<T, bool>>(
                Expression.And(
                    Expression.Invoke(expr1, parameter),
                    Expression.Invoke(expr2, parameter)),
                parameter);

            return combined;
        }

        /// <summary>
        /// Ands and returns an expression.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="expr1">The expr1.</param>
        /// <param name="func">The func.</param>
        /// <returns><![CDATA[Expression<Func<T, bool>>]]></returns>
        public static Expression<Func<T, bool>> AndFunc<T>(this Expression<Func<T, bool>> expr1, Func<T, bool> func)
        {
            var parameter = Expression.Parameter(typeof(T));
            var expr2 = FuncToExpression(func);
            var combined = Expression.Lambda<Func<T, bool>>(
                Expression.And(
                    Expression.Invoke(expr1, parameter),
                    Expression.Invoke(expr2, parameter)),
                parameter);

            return combined;
        }

        /// <summary>
        /// Returns the conjunction of the two given predicate expressions, performing alpha renamings if necessary.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="e1">The e1<see cref="Expression{Func{T, bool}}"/>.</param>
        /// <param name="e2">The e2<see cref="Expression{Func{T, bool}}"/>.</param>
        /// <returns>.</returns>
        //public static Expression<Func<T, bool>> And<T>(
        //    this Expression<Func<T, bool>> e1,
        //    [NotNull] Expression<Func<T, bool>> e2)
        //{
        //    if (e1 == null)
        //    {
        //        if (e2 != null)
        //        {
        //            return e2;
        //        }
        //    }

        //    ArgumentNullException.ThrowIfNull(e2);

        //    return BinaryOperation(e1, e2, Expression.AndAlso);
        //}

        public static Expression<Func<T, bool>> And<T>(
            this Expression<Func<T, bool>>? e1,
            [NotNull] Expression<Func<T, bool>> e2)
        {
            if (e1 == null)
            {
                if (e2 != null)
                {
                    return e2;
                }
            }
            else
            {
                ArgumentNullException.ThrowIfNull(e2);
                return BinaryOperation(e1, e2, Expression.AndAlso);
                // Behr, Michael: 2025-11-26: Changed because of the "Possible null reference for parameter"
                // The old code can be found in the Net9.0 version of this project
                throw new Exception("Revert to the old code, if this does not work");


            }

            throw new ArgumentNullException(nameof(e1));
        }
        /// <summary>
        /// Returns the negation of the given predicate expression.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="e1">The e1<see cref="Expression{Func{T, bool}}"/>.</param>
        /// <returns>The <see cref="Expression{Func{T, bool}}"/>.</returns>
        public static Expression<Func<T, bool>> Not<T>([NotNull] this Expression<Func<T, bool>> e1)
        {
            ArgumentNullException.ThrowIfNull(e1);

            return Expression.Lambda<Func<T, bool>>(
                Expression.Not(e1.Body),
                e1.Parameters);
        }

        /// <summary>
        /// Returns the disjunction of the two given predicate expressions, performing alpha renamings if necessary.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="e1">The e1<see cref="Expression{Func{T, bool}}"/>.</param>
        /// <param name="e2">The e2<see cref="Expression{Func{T, bool}}"/>.</param>
        /// <returns>The <see cref="Expression{Func{T, bool}}"/>.</returns>
        public static Expression<Func<T, bool>> Or<T>(
            [NotNull] this Expression<Func<T, bool>> e1,
            [NotNull] Expression<Func<T, bool>> e2)
        {
            ArgumentNullException.ThrowIfNull(e1);

            ArgumentNullException.ThrowIfNull(e2);

            return BinaryOperation(e1, e2, Expression.OrElse);
        }

        /// <summary>
        /// Renames all parameter names equal to <paramref name="oldParameterName" /> in
        /// <paramref name="expression" /> to <paramref name="newParameter" />.
        /// </summary>
        /// <param name="expression">The expression<see cref="Expression"/>.</param>
        /// <param name="oldParameterName">The oldParameterName<see cref="string"/>.</param>
        /// <param name="newParameter">The newParameter<see cref="ParameterExpression"/>.</param>
        /// <returns>The <see cref="Expression"/>.</returns>
        public static Expression ReplaceParameter(
            [NotNull] this Expression expression,
            [NotNull] string oldParameterName,
            [NotNull] ParameterExpression newParameter)
        {
            ArgumentNullException.ThrowIfNull(expression);

            ArgumentNullException.ThrowIfNull(oldParameterName);

            ArgumentNullException.ThrowIfNull(newParameter);

            // ReplaceExpressionVisitor visitor = new ReplaceExpressionVisitor(oldParameterName, newParameter);
            // return visitor.Visit(expression);
            AlphaRenamingExpressionVisitor visitor =
                    new AlphaRenamingExpressionVisitor(oldParameterName, newParameter);
            return visitor.Visit(expression);
        }

        /// <summary>
        /// The BinaryOperation.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="e1">The e1<see cref="Expression{Func{T, bool}}"/>.</param>
        /// <param name="e2">The e2<see cref="Expression{Func{T, bool}}"/>.</param>
        /// <param name="binaryOperation">The binaryOperation<see cref="Func{Expression, Expression, Expression}"/>.</param>
        /// <returns>The <see cref="Expression{Func{T, bool}}"/>.</returns>
        private static Expression<Func<T, bool>> BinaryOperation<T>(
            [NotNull] Expression<Func<T, bool>> e1,
            [NotNull] Expression<Func<T, bool>> e2,
            [NotNull] Func<Expression, Expression, Expression> binaryOperation)
        {
            ArgumentNullException.ThrowIfNull(binaryOperation);

            if (e1.Parameters[0].Equals(e2.Parameters[0]))
            {
                return Expression.Lambda<Func<T, bool>>(binaryOperation(e1.Body, e2.Body), e1.Parameters[0]);
            }

            // ParameterExpression newParam2 = Expression.Parameter(typeof(T), "checkBox" + Guid.NewGuid().ToString("N"));
            ParameterExpression newParam = Expression.Parameter(typeof(T), typeof(T).Name.ToLower());
            /*
            Expression renamedBody1 = e1.Body.ReplaceParameter(e1.Parameters[0].Name, newParam);
            Expression renamedBody2 = e2.Body.ReplaceParameter(e2.Parameters[0].Name, newParam);
            */
            Expression renamedBody1 = e1.Body.ReplaceParameter(e1.Parameters[0].Name ?? string.Empty, newParam);
            Expression renamedBody2 = e2.Body.ReplaceParameter(e2.Parameters[0].Name ?? string.Empty, newParam);


            // if (renamedBody1 is MethodCallExpression mce1)
            // {
            //    renamedBody1 = mce1;
            // }

            // if (renamedBody2 is MethodCallExpression mce2)
            // {
            //    renamedBody2 = mce2;
            // }

            // if (renamedBody2 is MethodCallExpression mce)
            // {
            //    Expression<Func<T, bool>> renamedExpression2 = Expression.Lambda<Func<T, bool>>(
            //        binaryOperation(renamedBody1, mce),
            //        newParam);
            //    return renamedExpression2;
            // }

            try
            {
                Expression<Func<T, bool>> renamedExpression =
                    Expression.Lambda<Func<T, bool>>(
                        binaryOperation(renamedBody1, renamedBody2),
                        newParam);
                return renamedExpression;

                // Behr, Michael: 2025-11-26: Changed because of the "Possible null reference for parameter"
                // The old code can be found in the Net9.0 version of this project
                throw new Exception("Revert to the old code, if this does not work");
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}
