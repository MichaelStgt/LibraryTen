// <copyright file="IEnumerable.Expression.Extensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System.Collections.Generic
{
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    using LibraryTen.Extensions;

    /// <summary>
    /// This file contains all Extensions on IEnumerable handling anything related to dynamic LINQ
    /// and Expressions.
    /// </summary>
    public static partial class IEnumerableExtensions
    {
        /// <summary>
        /// Checks if is the between.
        /// </summary>
        /// <typeparam name="TElement"/>
        /// <typeparam name="T"/>
        /// <param name="list">The list.</param>
        /// <param name="valueToCompare">The value converts to compare.</param>
        /// <param name="from">The from.</param>
        /// <param name="to">The converts to.</param>
        /// <returns><![CDATA[IEnumerable<TElement>]]></returns>
        public static IEnumerable<TElement> IsBetween<TElement, T>(
                                                   this IEnumerable<TElement> list,
                                                   Expression<Func<TElement, T>> valueToCompare,
                                                   T from,
                                                   T to)
        {
            var p = valueToCompare.Parameters.Single();
            Expression member = p;

            // Expression memberExpression = Expression.Property(member, (valueToCompare.Body as MemberExpression).Member.Name);
            // Expression memberExpression = Expression.Property(p, (valueToCompare.Body as MemberExpression).Member.Name);
            Expression memberExpression = Expression.Property(p, ((MemberExpression)valueToCompare.Body).Member.Name);

            var after = Expression.GreaterThanOrEqual(
                memberExpression,
                Expression.Constant(from, typeof(T)));

            var before = Expression.LessThanOrEqual(
                memberExpression,
                Expression.Constant(to, typeof(T)));

            Expression body = Expression.And(after, before);
            // var predicate = Expression.Lambda<Func<TElement, bool>>(body, p);
            try
            {
                var predicate = Expression.Lambda<Func<TElement, bool>>(body, p);
                Debug.WriteLine(predicate);
                Func<TElement, bool> func = predicate.Compile();

                Debug.WriteLine(func);

                var returnList = list.Where(func);

                return returnList;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Checks if is the between.
        /// </summary>
        /// <typeparam name="TElement"/>
        /// <typeparam name="T"/>
        /// <param name="list">The list.</param>
        /// <param name="fieldname">The fieldname.</param>
        /// <param name="from">The from.</param>
        /// <param name="to">The converts to.</param>
        /// <exception cref="ArgumentException"></exception>
        /// <returns><![CDATA[IEnumerable<TElement>]]></returns>
        public static IEnumerable<TElement> IsBetween<TElement, T>(
                                           this IEnumerable<TElement> list,
                                           string fieldname,
                                           T from,
                                           T to)
        {
            try
            {
                var p = Expression.Parameter(typeof(TElement), typeof(TElement).Name.ToLower());

                // var p = valueToCompare.Parameters.Single();
                Expression member = p; // new MemberExpression("", "");

                // Expression memberExpression = Expression.Property(member, (valueToCompare.Body as MemberExpression).Member.Name);
                // Type type = typeof(T);
                // string field = type.Name;

                Expression memberExpression = Expression.Property(p, fieldname);

                if (memberExpression.Type != typeof(T))
                {
                    throw new ArgumentException($"Exception: The Member {member} is not of Type {typeof(T)}");
                }

                var after = Expression.GreaterThanOrEqual(
                    memberExpression,
                    Expression.Constant(from, typeof(T)));

                var before = Expression.LessThanOrEqual(
                    memberExpression,
                    Expression.Constant(to, typeof(T)));

                Expression body = Expression.And(after, before);
                // var predicate = Expression.Lambda<Func<TElement, bool>>(body, p);

                var predicate = Expression.Lambda<Func<TElement, bool>>(body, p);
                Debug.WriteLine(predicate);
                Func<TElement, bool> func = predicate.Compile();

                Debug.WriteLine(func);

                var returnList = list.Where(func);

                return returnList;
            }
            catch (ArgumentException ae)
            {
                Debug.WriteLine(ae.Message);
            }
            catch (Exception)
            {
            }

            List<TElement> emptyList = [];

            return emptyList;
        }

        /// <summary>
        /// Are the date between.
        /// </summary>
        /// <typeparam name="TElement">.</typeparam>
        /// <returns>An IQueryable.</returns>
        /// <code>
        /// <![CDATA[
        ///     IEnumerable<TElement>.AsQueryable().IsDateBetween(idb => idb.Date, DateTime.Now.AddDays(-30), DateTime.Now.AddDays(30));
        /// or   
        ///     var resultTemp = TitleLabel.IsDateBetween(w => w.TransactionDate, this.FromDate, this.ThroughDate);
        /// ]]>
        /// </code>
        [Obsolete($"Use {nameof(IsDateBetween)}<TElement>(this IEnumerable... instead")]

        public static Expression<Func<TElement, bool>> AppendWhere<TElement>(
            this Expression<Func<TElement, bool>> expression,
            string columnName,
            object value,
            ExpressionType expressionType)
        {
            // if (filters == null && expression == null)
            // {
            //    throw new ArgumentException("Either filters or expression must contain a value");
            // }

            // Create the parameter expression for the input data
            // ParameterExpression parameter = Expression.Parameter(typeof(TElement), "note");
            ParameterExpression parameter = Expression.Parameter(typeof(TElement), typeof(TElement).Name.ToLower());
            Debug.WriteLine(parameter.ToString());

            // Build the filter expression dynamically

            // Expression filterExpression = null;

            Expression? filterExpression = null; // = expression?.Body;

            if (filterExpression != null)
            {
                Debug.WriteLine(filterExpression?.ToString());
            }

            // foreach (var filter in filters)
            // {
            // MemberExpression property = Expression.Property(parameter, filter.ColumnName);
            // ConstantExpression constant = Expression.Constant(filter.Value);

            MemberExpression property = Expression.Property(parameter, columnName);
            ConstantExpression constant = Expression.Constant(value);

            Expression? comparison;

            if (property.Type == typeof(string))
            {
                comparison = Expression.Call(property, "Contains", Type.EmptyTypes, constant);
                Debug.WriteLine($"Comparison: {comparison}");
            }

            // else if (property.Type == typeof(DateTime))
            // {
            //    comparison = GetExpressionByType(filter.ExpressionType, property, constant);
            //    Debug.WriteLine($"Comparison: {comparison}");
            // }
            else
            {
                // throw new NotImplementedException();
                // We need to convert value based on property type
                constant = Expression.Constant(value);

                // Make this a parameter
                comparison = GetExpressionByType(expressionType, property, constant);

                Debug.WriteLine($"Comparison: {comparison}");
            }

            // if (filterExpression == null)
            // {
            //    filterExpression = comparison;
            // }
            // else
            // {
            //    filterExpression = Expression.And(filterExpression, comparison);
            // }

            // expression = (Expression<Func<TElement, bool>>)expression.ReplaceParameter("w", parameter);

            filterExpression = Expression.And(expression.Body, comparison);

            Debug.WriteLine($"Filter Expression: {comparison}");
            // }

            // Create the lambda expression with the parameter and the filter expression
            Expression<Func<TElement, bool>> lambda = Expression.Lambda<Func<TElement, bool>>(filterExpression, parameter);

            // lambda.ToDebugWindow();

            Debug.WriteLine($"Lambda: {lambda}");

            return lambda;

            //// Compile the lambda expression to create a delegate
            // Func<TElement, bool> func = lambda.Compile();

            // Debug.WriteLine($"Func: {func.ToString()}");

            // return func;
            // Filter the input data
            // var filteredData = items.Where(func);

            // Output the filtered data
            // foreach (var record in filteredData)
            // {
            //    Debug.WriteLine($"Id: {record.Id}, Name: {record.Name}, Age: {record.Amount}");
            // }

            // return filteredData;
            // return items;
        }

        /// <summary>
        /// Build where Expression.
        /// The sample for this Function can be found here:
        /// https://github.com/MichaelStgt/DynamicLambdaExpression.
        /// and is described here:
        /// https://medium.com/@rashad_m/dynamically-building-and-filtering-lambda-expressions-in-c-b31a85e3a743.
        /// </summary>
        /// <typeparam name="TElement"/>
        /// <param name="filters">The filters.</param>
        /// <param name="expression">The expression.</param>
        /// <exception cref="NotImplementedException">Throws a Exception if the </exception>
        /// <returns><![CDATA[Expression<Func<TElement, bool>>]]></returns>
        public static Expression<Func<TElement, bool>> BuildWhere<TElement>(
            IEnumerable<LibraryTen.Extensions.Filter> filters,
            Expression<Func<TElement, bool>>? expression = default)
        {
            if (filters == null && expression == null)
            {
                throw new ArgumentException("Either filters or expression must contain a value");
            }

            // Create the parameter expression for the input data
            ParameterExpression parameter = Expression.Parameter(typeof(TElement), typeof(TElement).Name.ToLower());
            Debug.WriteLine(parameter.ToString());

            // Build the filter expression dynamically
            Expression? filterExpression = expression?.Body;

            if (filterExpression != null)
            {
                Debug.WriteLine(filterExpression?.ToString());
            }

            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    if (filter.ColumnName is null)
                    {
                        // Behr, Michael, 2025.12.01: Fix for CS8604: Add null check for filter.ColumnName before using it in Expression.Property
                        throw new ArgumentNullException(nameof(filter.ColumnName), "Filter.ColumnName cannot be null.");
                    }

                    MemberExpression property = Expression.Property(parameter, filter.ColumnName);
                    ConstantExpression constant = Expression.Constant(filter.Value);

                    Expression? comparison = null;

                    if (property.Type == typeof(string))
                    {
                        comparison = Expression.Call(property, "Contains", Type.EmptyTypes, constant);
                        Debug.WriteLine($"Comparison: {comparison}");
                    }
                    else if (property.Type == typeof(DateTime))
                    {
                        comparison = GetExpressionByType(filter.ExpressionType, property, constant);
                        Debug.WriteLine($"Comparison: {comparison}");
                    }
                    else
                    {
                        constant = Expression.Constant(filter.Value);
                        comparison = GetExpressionByType(filter.ExpressionType, property, constant);
                        Debug.WriteLine($"Comparison: {comparison}");
                    }

                    filterExpression = filterExpression == null
                        ? comparison
                        : Expression.And(filterExpression, comparison);

                    Debug.WriteLine($"Filter Expression: {comparison}");
                }
            }

            // Ensure filterExpression is not null before creating the lambda
            if (filterExpression is null)
            {
                throw new InvalidOperationException("No filter expression could be built. Please provide at least one filter or a valid expression.");
            }

            Expression<Func<TElement, bool>> lambda = Expression.Lambda<Func<TElement, bool>>(filterExpression, parameter);

            lambda.ToDebugWindow();

            Debug.WriteLine($"Lambda: {lambda}");

            return lambda;
        }

        // public static Expression<Func<TElement, bool>> CombineFunction<TElement>(this Expression<Func<TElement, bool>> left, Expression<Func<TElement, bool>> right)
        // {
        //    ParameterExpression p = left.Parameters.Single();
        //    ParameterExpression parameter = Expression.Parameter(typeof(TElement), typeof(TElement).Name.ToLower());

        // Expression? combined = Expression.And(left, right);

        // Expression<Func<TElement, bool>> lambda = Expression.Lambda<Func<TElement, bool>>(combined, parameter);
        //    var func = lambda.Compile();
        //    return lambda;
        // }

        // public static Expression<Func<TElement, bool>> AppendExpression<TElement>(this Expression<Func<TElement, bool>> originalExpression, Expression<Func<TElement, bool>> expression = null)
        // {
        //    ParameterExpression p = expression.Parameters.Single();
        //    Expression member = p;

        // // Expression andExpr = Expression.And(
        //    //    originalExpression?.Body,
        //    //    expression.Body);

        // Expression<Func<TElement, bool>> lambda2 = Expression.Lambda<Func<TElement, bool>>(expression?.Body, p);
        //    var checkBox = lambda2.Compile();

        // ParameterExpression parameter = Expression.Parameter(typeof(TElement), typeof(TElement).Name.ToLower());

        // Debug.WriteLine(parameter.ToString());

        // Expression filterExpression = null;

        // MemberExpression property = Expression.Property(parameter, "Amount");
        //    ConstantExpression constant = Expression.Constant(500.0m);

        // Expression? comparison = null;
        //    comparison = Expression.GreaterThan(property, constant);

        // filterExpression = filterExpression == null
        //    ? comparison
        //    : Expression.And(filterExpression, comparison);

        // Debug.WriteLine($"Filter Expression: {comparison}");

        // // Create the lambda expression with the parameter and the filter expression
        //    Expression<Func<TElement, bool>> lambda = Expression.Lambda<Func<TElement, bool>>(parameter, p);
        //    // Expression<Func<TElement, bool>> lambda = Expression.Lambda<Func<TElement, bool>>(originalExpression.Body, parameter);

        // lambda.ToDebugWindow();

        // Debug.WriteLine($"Lambda: {lambda}");
        //    Func<TElement, bool> func = lambda.Compile();
        //    return lambda;
        // }

        /// <summary>
        /// Applies the filter.
        /// </summary>
        /// <typeparam name="TElement"/>
        /// <param name="items">The items.</param>
        /// <param name="filters">The filters.</param>
        /// <exception cref="NotImplementedException">Bla.</exception>
        public static IEnumerable<TElement> ApplyFilter<TElement>(this IEnumerable<TElement> items, List<LibraryTen.Extensions.Filter> filters)
        {
            // Create the parameter expression for the input data
            ParameterExpression parameter = Expression.Parameter(typeof(TElement), "note");
            Debug.WriteLine(parameter.ToString());

            // Build the filter expression dynamically
            Expression? filterExpression = null;

            // Fix for CS8604: Add null check for filter.ColumnName before using it in Expression.Property
            foreach (var filter in filters)
            {
                if (filter.ColumnName is null)
                {
                    // Behr, Michael, 2025.12.01: Fix for CS8604: Add null check for filter.ColumnName before using it in Expression.Property
                    throw new ArgumentNullException(nameof(filter.ColumnName), "Filter.ColumnName cannot be null.");
                }

                MemberExpression property = Expression.Property(parameter, filter.ColumnName);
                ConstantExpression constant = Expression.Constant(filter.Value);

                Expression? comparison = null;

                if (property.Type == typeof(string))
                {
                    comparison = Expression.Call(property, "Contains", Type.EmptyTypes, constant);
                    Debug.WriteLine($"Comparison: {comparison}");
                }
                else if (property.Type == typeof(DateTime))
                {
                    comparison = GetExpressionByType(filter.ExpressionType, property, constant);

                    Debug.WriteLine($"Comparison: {comparison}");
                }
                else
                {
                    constant = Expression.Constant(filter.Value);
                    comparison = GetExpressionByType(filter.ExpressionType, property, constant);
                    Debug.WriteLine($"Comparison: {comparison}");
                }

                filterExpression = filterExpression == null
                    ? comparison
                    : Expression.And(filterExpression, comparison);

                Debug.WriteLine($"Filter Expression: {comparison}");
            }

            // Ensure filterExpression is not null before creating the lambda
            if (filterExpression is null)
            {
                throw new InvalidOperationException("No filter expression could be built. Please provide at least one filter or a valid expression.");
            }

            // Create the lambda expression with the parameter and the filter expression
            Expression<Func<TElement, bool>> lambda = Expression.Lambda<Func<TElement, bool>>(filterExpression, parameter);

            // Compile the lambda expression to create a delegate
            Func<TElement, bool> func = lambda.Compile();

            // Filter the input data
            items = items.Where(func);

            var filteredData = items.Where(func);

            return filteredData;
        }

        /// <summary>
        /// My the method.
        /// </summary>
        /// <typeparam name="TElement"/>
        /// <param name="items">The items.</param>
        /// <returns><![CDATA[IEnumerable<TElement>]]></returns>
        public static IEnumerable<TElement> MyMethodPlayground<TElement>
            (this IEnumerable<TElement> items)
        {
            var filters = new List<Filter>
            {
                new Filter { ColumnName = "Name", Value = "Note" },
                new Filter { ColumnName = "Amount", Value = "10" },
                // new Filter { ColumnName = nameof(Note), Value = "10" },
            };

            // Create the parameter expression for the input data
            var parameter = Expression.Parameter(typeof(TElement), "note");

            // Build the filter expression dynamically
            Expression? filterExpression = null;

            foreach (var filter in filters)
            {
                if (filter.ColumnName is null)
                {
                    // Behr, Michael, 2025.12.01: Fix for CS8604: Add null check for filter.ColumnName before using it in Expression.Property
                    throw new ArgumentNullException(nameof(filter.ColumnName), "Filter.ColumnName cannot be null.");
                }

                var property = Expression.Property(parameter, filter.ColumnName);
                var constant = Expression.Constant(filter.Value);

                Expression comparison;

                if (property.Type == typeof(string))
                {
                    comparison = Expression.Call(property, "Contains", Type.EmptyTypes, constant);
                    Debug.WriteLine($"Comparison: {comparison}");
                }
                else if (property.Type == typeof(decimal))
                {
                    // We need to convert value based on property type
                    constant = Expression.Constant(Convert.ToDecimal(filter.Value));
                    // comparison = Expression.Equal(property, constant);
                    comparison = Expression.GreaterThan(property, constant);
                    Debug.WriteLine($"Comparison: {comparison}");
                }
                else
                {
                    // We need to convert value based on property type
                    constant = Expression.Constant(Convert.ToInt32(filter.Value));
                    // comparison = Expression.Equal(property, constant);
                    comparison = Expression.GreaterThan(property, constant);

                    Debug.WriteLine($"Comparison: {comparison}");
                }

                filterExpression = filterExpression == null
                    ? comparison
                    : Expression.And(filterExpression, comparison);

                Debug.WriteLine($"Filter Expression: {comparison}");
            }

            // Ensure filterExpression is not null before creating the lambda
            if (filterExpression is null)
            {
                throw new InvalidOperationException("No filter expression could be built. Please provide at least one filter or a valid expression.");
            }

            // Create the lambda expression with the parameter and the filter expression
            var lambda = Expression.Lambda<Func<TElement, bool>>(filterExpression, parameter);

            lambda.ToDebugWindow();

            Debug.WriteLine($"Lambda: {lambda}");

            // Compile the lambda expression to create a delegate
            Func<TElement, bool> func = lambda.Compile();

            Debug.WriteLine($"Func: {func}");

            // Filter the input data
            var filteredData = items.Where(func);

            // Output the filtered data
            // foreach (var record in filteredData)
            // {
            //    Debug.WriteLine($"Id: {record.Id}, Name: {record.Name}, Age: {record.Amount}");
            // }

            return filteredData;
            // return items;
        }

        /// <summary>
        /// Get expression by type.
        /// </summary>
        /// <param name="expressionType">The expression type.</param>
        /// <param name="left">The left.</param>
        /// <param name="right">The right.</param>
        /// <exception cref="NotImplementedException">bla.</exception>
        /// <returns>An Expression</returns>
        /// Hack: Make this internal or private once we have removed any references to this
        public static Expression GetExpressionByType(ExpressionType? expressionType, Expression left, Expression? right = null)
        {
            Expression? expression = null;

            switch (expressionType)
            {
                case ExpressionType.LessThan:
                    expression = Expression.LessThan(left, right!);
                    break;
                case ExpressionType.GreaterThan:
                    expression = Expression.GreaterThan(left, right!);
                    break;
                case ExpressionType.LessThanOrEqual:
                    expression = Expression.LessThanOrEqual(left, right!);
                    break;
                case ExpressionType.GreaterThanOrEqual:
                    expression = Expression.GreaterThanOrEqual(left, right!);
                    break;
                case ExpressionType.Equal:
                    expression = Expression.Equal(left, right!);
                    break;
                case ExpressionType.IsFalse:
                    expression = Expression.IsFalse(left);
                    break;
                case ExpressionType.Negate:
                    expression = Expression.Negate(left);
                    break;
                case ExpressionType.Not:
                    expression = Expression.Not(left);
                    Debug.WriteLine(expression);
                    break;
                case ExpressionType.NotEqual:
                    expression = Expression.NotEqual(left, right!);
                    Debug.WriteLine(expression);
                    break;
                // ... rest of the cases unchanged ...
                case null:
                    break;
                default:
                    // throw new NotImplementedException();
                    expression = Expression.Equal(left, right!);
                    break;
            }

            if (expression != null)
            {
                return expression;
            }

            throw new Exception("Could not get any expression from the given values");
        }

        /// <summary>
        /// Are the date between.
        /// </summary>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="list">The list.</param>
        /// <param name="dateToCompare">The date to compare.</param>
        /// <param name="dateFrom">The date from.</param>
        /// <param name="dateTo">The date to.</param>
        /// <returns>An IQueryable.</returns>
        /// <code>
        /// <![CDATA[
        ///     IEnumerable<TElement>.AsQueryable().IsDateBetween(idb => idb.Date, DateTime.Now.AddDays(-30), DateTime.Now.AddDays(30));
        /// or    
        ///     var resultTemp = TitleLabel.IsDateBetween(w => w.TransactionDate, this.FromDate, this.ThroughDate);
        /// ]]>
        /// </code>
        public static IEnumerable<TElement> IsDateBetween<TElement>(
                                                   this IEnumerable<TElement> list,
                                                   Expression<Func<TElement, DateTime>> dateToCompare,
                                                   DateTime dateFrom,
                                                   DateTime dateTo)
        {
            var p = dateToCompare.Parameters.Single();
            Expression member = p;

            // Expression memberExpression = Expression.Property(member, (valueToCompare.Body as MemberExpression).Member.Name);
            Expression memberExpression = Expression.Property(p, ((MemberExpression)dateToCompare.Body).Member.Name);

            var after = Expression.GreaterThanOrEqual(
                memberExpression,
                Expression.Constant(dateFrom, typeof(DateTime)));

            var before = Expression.LessThanOrEqual(
                memberExpression,
                Expression.Constant(dateTo, typeof(DateTime)));

            Expression body = Expression.And(after, before);
            try
            {
                var predicate = Expression.Lambda<Func<TElement, bool>>(body, p);

                Func<TElement, bool> func = predicate.Compile();
                var returnList = list.Where(func);

                return returnList;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Are the date between.
        /// </summary>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="list">The list.</param>
        /// <param name="dateToCompare">The date to compare.</param>
        /// <param name="dateFrom">The date from.</param>
        /// <param name="dateTo">The date to.</param>
        /// <returns>An IQueryable.</returns>
        /// <code>
        /// <![CDATA[
        ///     IEnumerable<TElement>.AsQueryable().IsDateBetween(idb => idb.Date, DateTime.Now.AddDays(-30), DateTime.Now.AddDays(30));
        /// or    
        ///     var resultTemp = TitleLabel.IsDateBetween(w => w.TransactionDate, this.FromDate, this.ThroughDate);
        /// ]]>
        /// </code>
        [Obsolete($"Use {nameof(IsDateBetween)}<TElement>(this IEnumerable... instead")]
        public static IQueryable<TElement> IsDateBetween<TElement>(
                                                   this IQueryable<TElement> list,
                                                   Expression<Func<TElement, DateTime>> dateToCompare,
                                                   DateTime dateFrom,
                                                   DateTime dateTo)
        {
            var p = dateToCompare.Parameters.Single();
            Expression member = p;

            // Expression memberExpression = Expression.Property(member, (valueToCompare.Body as MemberExpression).Member.Name);
            Expression memberExpression = Expression.Property(member, ((MemberExpression)dateToCompare.Body).Member.Name);

            var after = Expression.GreaterThanOrEqual(
                memberExpression,
                Expression.Constant(dateFrom, typeof(DateTime)));

            var before = Expression.LessThanOrEqual(
                memberExpression,
                Expression.Constant(dateTo, typeof(DateTime)));

            Expression body = Expression.And(after, before);
            try
            {
                var predicate = Expression.Lambda<Func<TElement, bool>>(body, p);

                var returnList = list.Where(predicate);
                return returnList;
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
