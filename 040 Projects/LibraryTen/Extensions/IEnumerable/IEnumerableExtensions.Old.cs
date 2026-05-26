// <copyright file="IEnumerableExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System.Collections.Generic
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Data;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using Library.Entities;

    /// <summary>
    /// Defines the <see cref="IEnumerableExtensions" />.
    /// </summary>
    [Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1615:Element return value should be documented", Justification = "<Pending>")]
    [Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1618:Generic type parameters should be documented", Justification = "<Pending>")]
    public static partial class IEnumerableExtensions
    {
        /// <summary>
        /// Alternates the elements.
        /// </summary>
        /// <code>
        /// string[] strings = ["a", "b", "c", "d", "e"];
        /// var query5 = strings.AlternateElements();
        /// foreach (var element in query5)
        /// {
        ///     Console.WriteLine(element);
        /// }
        /// // This code produces the following output:
        /// //     a
        /// //     c
        /// //     e
        /// </code>
        /// <typeparam name="T"/>
        /// <param name="source">The source.</param>
        /// <returns><![CDATA[IEnumerable<T>]]></returns>
        public static IEnumerable<T> AlternateElements<T>(this IEnumerable<T> source)
        {
            int index = 0;

            foreach (T element in source)
            {
                if (index % 2 == 0)
                {
                    yield return element;
                }

                index++;
            }
        }

        /// <summary>
        /// Identifies all string fields in a collection of objects and filters the collection
        /// based on whether any of these string fields contain the specified search term.
        /// </summary>
        /// <code>
        /// filteredItems = items.WhereStringFieldsContain(search);
        /// </code>
        /// <typeparam name="T">The type of the objects in the collection.</typeparam>
        /// <param name="source">The collection of objects to filter.</param>
        /// <param name="searchTerm">The string to search for within the string fields (case-insensitive).</param>
        /// <returns>A new collection containing only the objects where at least one string field contains the search term.</returns>
        public static IEnumerable<T> WhereStringFieldsContain<T>(this IEnumerable<T> source, string searchTerm)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (searchTerm == null)
            {
                throw new ArgumentNullException(nameof(searchTerm));
            }

            searchTerm = searchTerm.ToLowerInvariant();
            PropertyInfo[] stringProperties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(string) && p.CanRead)
                .ToArray();

            if (!stringProperties.Any())
            {
                return Enumerable.Empty<T>(); // No string properties, so no matches possible
            }

            return source.Where(obj =>
                stringProperties.Any(prop =>
                {
                    string value = prop.GetValue(obj) as string;
                    return !string.IsNullOrEmpty(value) && value.ToLowerInvariant().Contains(searchTerm);
                }));
        }

        #region Fields

        /// <summary>
        /// Defines the RandomValue.
        /// </summary>
        private static readonly Random RandomValue = new Random();

        #endregion

        #region Methods

        /// <summary>
        /// The Add.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IList{T}"/>.</param>
        /// <param name="item">The item<see cref="object"/>.</param>
        public static void Add<T>(this IList<T> source, object item)
        {
            // foreach (var item in collection)
            // {
            if (item is T t)
            {
                source.Add(t);
            }
        }

        /// <summary>
        /// Add the range.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="collection">The collection.</param>
        public static void AddRange<T>(this IList<T> source, IEnumerable<object> collection)
        {
            foreach (var item in collection)
            {
                if (item is T t)
                {
                    source.Add(t);
                }
            }
        }

        /// <summary>
        /// Adds a range to a source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="collection">The source.</param>
        public static void AddRange<T>(this IList<T> source, IEnumerable<T> collection)
        {
            foreach (var item in collection)
            {
                source.Add(item);
            }
        }

        /// <summary>
        /// Any of attribute type.
        /// </summary>
        /// <param name="pd">The pd.</param>
        /// <param name="t">The T.</param>
        /// <returns>A bool.</returns>
        public static bool AnyOfAttributeType(this PropertyDescriptor pd, string t)
        {
            foreach (var x in pd.Attributes)
            {
                if (x.GetType().Name.Equals(t))
                {
                    return true;
                }
                else
                {
                    Debug.WriteLine(x.GetType().Name);
                }
            }

            return true;
        }

        /// <summary>
        /// Any of attribute type.
        /// </summary>
        /// <param name="pd">The pd.</param>
        /// <param name="t">The T.</param>
        /// <returns>A bool.</returns>
        public static bool AnyOfAttributeType(this PropertyDescriptor pd, Type t)
        {
            var temp = pd.Attributes.ToList<Attribute>();

            bool b = temp.Any(w => w.GetType().Equals(t));
            return b;
        }

        /// <summary>
        /// Determines if there is an element of type T inside a <see cref="IEnumerable" />.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">ImageSource source.</param>
        /// <returns>True if there is an element whose type.</returns>
        public static bool AnyOfType<T>(this IEnumerable source)
        {
            foreach (var obj in source)
            {
                if (obj is T)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The AsEnumerable.
        /// </summary>
        /// <typeparam name="TSource">The type.</typeparam>
        /// <param name="iterator">The iterator<see cref="IEnumerator{TSource}"/>.</param>
        /// <returns>The <see cref="IEnumerable{TSource}"/>.</returns>
        public static IEnumerable<TSource> AsEnumerable<TSource>(this IEnumerator<TSource> iterator)
        {
            while (iterator.MoveNext())
            {
                yield return iterator.Current;
            }
        }

        /// <returns>The List[index] item/>.</returns>
        public static T? At<T>(this IEnumerable items, int index)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be non-negative.");
            }

            // If already an IList<T>, use it directly to avoid extra allocation.
            if (items is IList<T> typedList)
            {
                if (index >= typedList.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
                }

                return typedList[index];
            }

            // Fallback: materialize to a list once and index it.
            var list = items.Cast<T>().ToList();

            if (index >= list.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }

            return list[index];
        }

        /// <summary>
        /// The CastAll.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> CastAll<T>(this IEnumerable source)
        {
            foreach (object obj in source)
            {
                yield return obj.ConvertTo<T>();
            }
        }

        /*
        /// <summary>
        /// Saves a list of data displayList to a CSV file.
        /// https://stackoverflow.com/questions/25683161/fastest-way-to-convert-a-list-of-displayList-to-csv-with-each-object-values-in-a-new.
        /// </summary>
        /// <typeparam name="T">The type of the data displayList.</typeparam>
        /// <param name="reportData">The list of data displayList.</param>
        /// <param name="saverProgress">The saverProgress<see cref="Action{double?}"/>.</param>
        /// <param name="delimiter">The delimiter<see cref="char"/>.</param>
        /// <param name="ignoreFields">The ignoreFields<see cref="bool"/>.</param>
        /// <param name="ignoreAttributes">The ignoreAttributes<see cref="Type[]"/>.</param>
        /// <returns>A string representation of the CSV file.</returns>
        [Obsolete("Use the version without the Saver progress")]
        public static Task<string> ConvertToCSV<T>(this IEnumerable<T> reportData, Action<double?> saverProgress, char delimiter = ';', bool ignoreFields = false, params Type[] ignoreAttributes)
        {
            throw new NotImplementedException("Use the version without the Saver progress");
            var lines = new List<string>();
            int numRows = reportData.Count();

            int? i = 0;

            // Get the properties of the data type
            IEnumerable<PropertyDescriptor> props = TypeDescriptor.GetProperties(typeof(T)).OfType<PropertyDescriptor>().OrderBy(ob => ob.Name);

            // Create the header line by joining the property names
            var header = string.Join(delimiter, props.Where(w => !w.HasAttributes(ignoreAttributes)).Select(property => property.Name));

            lines.Add(header);

            // Create value lines for each data object
            // for (int i = 0; i < 1000; i++)
            // {
            var valueLines = reportData.Select(row =>
            {
                // Get the property values and enclose them in quotes if they contain a comma
                // var values = header.Split(',').Select(propertyName =>
                var values = header.Split(delimiter).Select(propertyName =>
                {
                    var propertyValue = row.GetType().GetProperty(propertyName)?.GetValue(row, null);
                    var valueString = propertyValue?.ToString();

                    if (propertyName == "CurrencySymbol")
                    {
                        Debug.WriteLine(valueString);
                    }
                    // Add quotes if the value contains a character that represents the delimiter
                    if (valueString?.Contains(delimiter) == true)
                    {
                        valueString = $"\"{valueString}\"";
                    }

                    return valueString;
                });

                var line = string.Join(delimiter, values);
                return line;
            });

            // Add the value lines to the result

            foreach (var line in valueLines)
            {
                lines.Add(line);
                if (saverProgress != null)
                {
                    Application.Current.Dispatcher.DispatchAsync( () =>
                    {
                        i++;

                        double? progress = numRows / 100 * i;
                        // Debug.WriteLine($"Progress {progress}");
                        // await Task.Delay(100);
                        if (saverProgress != null)
                        {
                            saverProgress.Invoke((double?)progress);
                        }
                    });
                }
            }

            lines.AddRange(valueLines);
            // }
            return Task.FromResult(string.Join("\n", lines));
        }
        */

        /// <summary>
        /// Saves a list of data displayList to a CSV file.
        /// https://stackoverflow.com/questions/25683161/fastest-way-to-convert-a-list-of-displayList-to-csv-with-each-object-values-in-a-new.
        /// </summary>
        /// <typeparam name="T">The type of the data displayList.</typeparam>
        /// <param name="reportData">The list of data displayList.</param>
        /// <param name="ignoreAttributes">The ignoreAttributes<see cref="Type[]?"/>.</param>
        /// <param name="delimiter">The delimiter<see cref="char"/>.</param>
        /// <returns>A string representation of the CSV file.</returns>
        public static Task<string> ConvertToCSV<T>(this IEnumerable<T> reportData, Type[]? ignoreAttributes = default, char delimiter = ';')
        {
            var lines = new List<string>();
            int numRows = reportData.Count();
            string header = string.Empty;
            // int? i = 0;

            // Get the properties of the data type
            IEnumerable<PropertyDescriptor> props = TypeDescriptor.GetProperties(typeof(T)).OfType<PropertyDescriptor>()/*.OrderBy(ob => ob.Name)*/;

            // Create the header line by joining the property names
            if (ignoreAttributes == default)
            {
                header = string.Join(delimiter, props.Select(property => property.Name));
            }
            else
            {
                header = string.Join(delimiter, props.Where(w => !w.HasAttributes(ignoreAttributes)).Select(property => property.Name));
            }

            lines.Add(header);

            var valueLines = reportData.Select(row =>
            {
                // Get the property values and enclose them in quotes if they contain a comma
                var values = header.Split(delimiter).Select(propertyName =>
                {
                    var propertyValue = row?.GetType().GetProperty(propertyName)?.GetValue(row, null);
                    var valueString = propertyValue?.ToString();

                    // Add quotes if the value contains a character that represents the delimiter
                    if (valueString?.Contains(delimiter) == true)
                    {
                        valueString = $"\"{valueString}\"";
                    }

                    return valueString;
                });

                var line = string.Join(delimiter, values);

                return line;
            });

            // Add the value lines to the result

            foreach (var line in valueLines)
            {
                lines.Add(line);
            }

            lines.AddRange(valueLines);

            return Task.FromResult(string.Join("\n", lines));
        }

        /// <summary>
        /// Convert converts to CSV asynchronously.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="reportData">The report data.</param>
        /// <param name="saverProgress">The saver progress.</param>
        /// <param name="delimiter">The delimiter.</param>
        /// <param name="ignoreFields">If true, ignore fields.</param>
        /// <returns><![CDATA[Task<string>]]>.</returns>
        public static Task<string> ConvertToCSVAsync<T>(this IEnumerable<T> reportData, Action<double?> saverProgress, char delimiter = ';', bool ignoreFields = false)
        {
            double? progress = 70.0d;
            saverProgress.Invoke(progress);

            return Task.FromResult(string.Empty);
        }

        /// <summary>
        /// Convert converts to CSV asynchronously.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="reportData">The report data.</param>
        /// <param name="saverProgress">The saver progress.</param>
        /// <param name="delimiter">The delimiter.</param>
        /// <param name="ignoreFields">If true, ignore fields.</param>
        /// <returns><![CDATA[Task<string>]]>.</returns>
        public static Task<string> ConvertToCSVAsync<T>(this IEnumerable<T> reportData, double? saverProgress, char delimiter = ';', bool ignoreFields = false)
        {
            // saverProgress = 100.0d;
            saverProgress = 30.0d;

            return Task.FromResult(string.Empty);
        }

        /// <summary>
        /// The ToList.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable"/>.</param>
        /// <returns>The <see cref="List{T}"/>.</returns>
        public static List<T> ConvertToList<T>(this IEnumerable source)
        {
            if (source == null)
            {
                return new List<T>();
            }

            var result = new List<T>();
            foreach (object? item in source)
            {
                object? o = item.ConvertTo<T>();
                if (o != null)
                {
                    result.Add(o);
                }
            }

            // var result = new List<T>(source.ConvertTo<T>(null));
            return result;
        }

        /// <summary>
        /// The Count.
        /// </summary>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int Count(this IEnumerable items)
        {
            return Enumerable.Count(items.Cast<object>());
        }

        /// <summary>
        /// The Directional.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IList{T}"/>.</param>
        /// <param name="forwards">The forwards<see cref="bool"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> Directional<T>(this IList<T> items, bool forwards)
        {
            if (forwards)
            {
                foreach (T item in items)
                {
                    yield return item;
                }
            }
            else
            {
                for (int i = items.Count - 1; i >= 0; i--)
                {
                    yield return items[i];
                }
            }
        }

        /// <summary>
        /// The ElementAt.
        /// This is from the Microsoft Reference ImageSource and is just here as an Example. See
        /// ..\Learn\C#\040 Projects\referencesource-master\System.Core\System\Linq\Enumerable.cs
        /// for more.
        /// </summary>
        /// <typeparam name="TSource">The type.</typeparam>
        /// <param name="source">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <param name="index">The index<see cref="int"/>.</param>
        /// <returns>The <see cref="IEnumerable{TSource}"/>.</returns>
        public static TSource ElementAtXXX<TSource>(this IEnumerable<TSource> source, int index)
        {
            if (source == null)
            {
                throw new System.Exception("source");
            }

            if (source is IList<TSource> list)
            {
                return list[index];
            }

            if (index < 0)
            {
                throw new System.Exception("index");
            }

            using (IEnumerator<TSource> e = source.GetEnumerator())
            {
                while (true)
                {
                    if (!e.MoveNext())
                    {
                        throw new System.Exception("index");
                    }

                    if (index == 0)
                    {
                        return e.Current;
                    }

                    index--;
                }
            }
        }

        /// <summary>
        /// The FastReverse.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IList{T}"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> FastReverse<T>(this IList<T> items)
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                yield return items[i];
            }
        }

        /// <summary>
        /// The First.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <returns>The first item after casting from the <see cref="IEnumerable"/>.</returns>
        public static T First<T>(this IEnumerable source)
        {
            return source.Cast<T>().First();
        }

        /// <summary>
        /// The FirstOrDefault.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable"/>.</param>
        /// <returns>The .</returns>
        public static T? FirstOrDefault<T>(this IEnumerable source)
        {
            return source.Cast<T>().FirstOrDefault();
        }

        /// <summary>
        /// For the each Element if the Element is of Type T.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="action">The action.</param>
        public static void ForEach<T>(this IEnumerable source, Action<T> action)
        {
            if (action == null)
            {
                throw new Exception(string.Empty);
            }

            foreach (var item in source)
            {
                if (item is T t)
                {
                    action(t);
                }
                else
                {
                    Debug.WriteLine(item.GetType().Name);
                }
            }
        }

        /// <summary>
        /// The ForEach.
        /// Iterates through an IEnumerable and applies an Action.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="action">The action<see cref="Action{T}"/>.</param>
        public static void ForEach<T>(this IEnumerable<T> source, Action<T> action)
        {
            if (action == null)
            {
                throw new Exception(string.Empty);
            }

            foreach (var item in source)
            {
                action(item);
            }
        }

        /// <summary>
        /// For each type X.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="action">The action.</param>
        [Obsolete("Use the ForEach<T>(this IEnumerable source, Action<T> action) instead")]
        public static void ForEachType<T>(this IEnumerable source, Action<T> action)
        {
            if (action == null)
            {
                throw new Exception(string.Empty);
            }

            foreach (T item in source)
            {
                if (item is T t)
                {
                    action(t);
                }
            }
        }

        /// <summary>
        /// For each object of type.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="action">The action.</param>
        public static void ForEachType<T>(this IEnumerable<object> source, Action<T> action)
        {
            if (action == null)
            {
                throw new Exception(string.Empty);
            }

            foreach (var item in source)
            {
                if (item is T t)
                {
                    action(t);
                }
            }
        }

        /// <summary>
        /// Determines whether this instance has itemCollection.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool HasItems<T>(this IEnumerable<T> source)
        {
            return source != null && source.Any();
        }

        /// <summary>
        /// Ins the.
        /// </summary>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="list">The source.</param>
        /// <param name="objectToCompare">The object to compare.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns>An IQueryable.</returns>
        public static IQueryable<TElement> In<TElement>(
            this IQueryable<TElement> list,
            Expression<Func<TElement, DateTime>> objectToCompare,
            params DateTime[] parameters)
        {
            var userFilters = new List<Expression>();

            var p = objectToCompare.Parameters.Single();

            Expression member = p;

            Expression memberExpression = Expression.Property(member, ((MemberExpression)objectToCompare.Body).Member.Name);

            // Expression memberExpression = Expression.Property(member, (objectToCompare.Body as MemberExpression).Member.Name);
            // Expression memberExpression = Expression.Property(member);

            Expression body = memberExpression; // Expression<Func<TElement, DateTime>>();

            foreach (var o in parameters)
            {
                var after = Expression.Equal(
                    memberExpression,
                    Expression.Constant(o, o.GetType()));

                body = Expression.And(after, body);

                var x = Expression.Or(memberExpression, Expression.Constant(o, typeof(DateTime)));

                // var y = Expression(Expression.Constant(o, o.GetType()));

                // Expression xxx = Expression.And(memberExpression, after);

                // userFilters.Add(xxx);

                // if (body == null)
                // {
                // body = Expression.Or(memberExpression, after);
                // }
                // else
                // {

                // }
                userFilters.Add(after);
            }

            // foreach (var e in userFilters)
            // {
            //    Expression body = Expression.Add( e);
            // // body = Expression.Add(body, e);
            // }
            //
            // userFilters.Add(u => u.Name.StartsWith("A"));
            // userFilters.Add(u => u.Score >= 100);
            return list;
        }

        ///// <summary>
        ///// .
        ///// </summary>
        ///// <typeparam name="T">.</typeparam>
        ///// <param name="source">The source.</param>
        ///// <param name="expression">The expression.</param>
        ///// <param name="value">The value.</param>
        ///// <param name="value2">The value2.</param>
        ///// <returns>A source of TS.</returns>
        // public static IEnumerable<T> Between<T>(this IEnumerable<T> source, Expression<Func<T, object>> expression, object value, object value2)
        //// public static IEnumerable<T> Between<T>(this IEnumerable<T> source, Expression<Func<DateTime[], bool>> expression, object value, object value2)
        // {
        //    string property = value.GetType().Name;
        //    property = typeof(T).Name;
        //    // var checkBox = expression.comp;
        //    // Func<T, bool> predicate = ContentBorder => ContentBorder.;
        //    var checkBox = source.Where(w => w.GetPropertyValue(property) == value);
        //    return source;
        // }

        /// <summary>
        /// returns a boolean, if the list contains one of the values in the filter expression.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>A source of TS.</returns>
        public static bool In<T>(this T source, params T[] filterExpression)
        {
            return filterExpression.ToList().Contains(source);
        }

        /// <summary>
        /// Index of a Item.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="enumerable">The item.</param>
        /// <param name="item">The start.</param>
        /// <returns>A bool.</returns>
        public static int IndexOf<T>(this IEnumerable<T> enumerable, T item)
        {
            // if (enumerable == null)
            // {
            //    ArgumentNullException.ThrowIfNull("IEnumerable<T>");
            // }

            var i = 0;
            foreach (T element in enumerable)
            {
                if (Equals(element, item))
                {
                    return i;
                }

                i++;
            }

            return -1;
        }

        /// <summary>
        /// The IndexOf.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The obj<see cref="IEnumerable{T}"/>.</param>
        /// <param name="value">The value of Type T.</param>
        /// <param name="start">The start<see cref="int"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int IndexOf<T>(this IEnumerable<T> obj, T value, int start)
            where T : class
        {
            if (obj == null) throw new ArgumentNullException(nameof(obj));
            if (start < 0) throw new ArgumentOutOfRangeException(nameof(start), "start must be a non-negative integer");

            var comparer = EqualityComparer<T>.Default;
            int index = 0;

            foreach (var item in obj)
            {
                // Skip elements until we reach 'start'
                if (index < start)
                {
                    index++;
                    continue;
                }

                // Safe comparison
                if (comparer.Equals(item, value))
                {
                    return index;
                }
                index++;
            }

            return -1;
        }


        //public static int IndexOf<T>(this IEnumerable<T> obj, T value, int start)
        //{
        //    // Guard clause for null source
        //    if (obj == null) throw new ArgumentNullException(nameof(obj));

        //    // Performance optimization: convert to list/array only once if needed 
        //    // to avoid multiple enumerations by Count() and ElementAt().
        //    // However, staying true to your original logic flow first:

        //    int count = obj.Count(); // Note: This enumerates the whole list once.

        //    if (start >= count)
        //    {
        //        return -1;
        //    }

        //    if (start < 0)
        //    {
        //        throw new ArgumentOutOfRangeException(nameof(start), "start must be a non-negative integer");
        //    }

        //    // Use the default equality comparer to handle nulls safely
        //    var comparer = EqualityComparer<T>.Default;

        //    for (int i = start; i < count; ++i)
        //    {
        //        if (comparer.Equals(value, obj.ElementAt(i)))
        //        {
        //            return i;
        //        }
        //    }

        //    return -1;
        //}

        //public static int IndexOf<T>(this IEnumerable<T> obj, T value, int start)
        //{
        //    if (start >= obj.Count())
        //    {
        //        return -1;
        //    }

        //    if (start < 0)
        //    {
        //        throw new IndexOutOfRangeException("start must be a non-negative integer");
        //    }

        //    for (int i = start; i < obj.Count(); ++i)
        //    {
        //        if (value.Equals(obj.ElementAt(i)))
        //        {
        //            return i;
        //        }
        //    }

        //    return -1;
        //}

        /// <summary>
        /// The IndexOfMiddle.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="item">The item.</param>
        /// <returns>The <see cref="int"/>.</returns>
        [Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:Elements should be documented", Justification = "<Pending>")]
        public static int IndexOfMiddle<T>(this IEnumerable<T> source, T item)
        {
            var matchingIndices = source
                .Select((value, index) => new { value, index })
                .Where(x => EqualityComparer<T>.Default.Equals(x.value, item))
                .Select(x => x.index)
                .ToList();

            if (matchingIndices.Count == 0)
            {
                return -1; // Item not found
            }

            int middleIndex = matchingIndices.Count / 2;
            return matchingIndices[middleIndex];
        }

        /// <summary>
        /// The IndicesOf.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="obj">The obj<see cref="IEnumerable{T}"/>.</param>
        /// <param name="value">The value<see cref="IEnumerable{T}"/>.</param>
        /// <returns>The <see cref="IEnumerable{Int}"/>.</returns>
        public static IEnumerable<int> IndicesOf<T>(this IEnumerable<T> obj, IEnumerable<T> value)
        {
            return from i in Enumerable.Range(0, obj.Count())
                   where value.Contains(obj.ElementAt(i))
                   select i;
        }

        /// <summary>
        /// Ins the list.
        /// </summary>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="value">The value.</param>
        /// <param name="dateToCompare">The date to compare.</param>
        /// <returns>A list of TElements.</returns>
        public static IEnumerable<TElement> InList<TElement>(this IEnumerable<TElement> source, Expression<Func<int[], int>> value, Expression<Func<TElement, DateTime>> dateToCompare)
        {
            var p = dateToCompare.Parameters.Single();
            Expression member = p;

            // Expression memberExpression = Expression.Property(member, (dateToCompare.Body as MemberExpression).Member.Name);
            Expression memberExpression = Expression.Property(member, ((MemberExpression)dateToCompare.Body).Member.Name);
            // dynamic constant = Expression.Constant(value);

            // List<int> ids = constant.Value;

            // Expression<Func<TElement, bool>> test  = inv => ids.Contains(memberExpression);

            var parameterExpression = Expression.Parameter(value.GetType(), ((MemberExpression)value.Body).Member.Name);

            // var left = Expression.Call(memberExpression);

            _ = Expression.Call(
                typeof(Enumerable), "Any", new Type[] { typeof(TElement) },
                memberExpression, parameterExpression);
            // var x2 =  Expression.Call(typeof(Enumerable), "Any", new Type[] { }, constant, test);

            return source;
        }

        /// <summary>
        /// The Insert.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IList{T}"/>.</param>
        /// <param name="item">The item<see cref="object"/>.</param>
        /// <param name="index">The index<see cref="int"/>.</param>
        public static void Insert<T>(this IList<T> source, object item, int index)
        {
            if (item is T t)
            {
                source.Insert(index, t);
            }
        }

        /// <summary>
        /// Inserts the range.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="collection">The collection.</param>
        /// <param name="index">The index.</param>
        public static void InsertRange<T>(this IList<T> source, IEnumerable<object> collection, int index = 0)
        {
            foreach (var item in collection)
            {
                if (item is T t)
                {
                    source.Insert(index, t);
                }
            }
        }

        /// <summary>
        /// Inserts the range.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="collection">The collection.</param>
        /// <param name="index">The index.</param>
        public static void InsertRange<T>(this IList<T> source, IEnumerable<T> collection, int index = 0)
        {
            foreach (var item in collection)
            {
                source.Insert(index, item);
            }
        }

        /// <summary>
        /// The InsertSorted.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="Collection{T}"/>.</param>
        /// <param name="value">The value of type T.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int InsertSorted<T>(this Collection<T> source, T value)
            where T : IComparable<T>
        {
            // if (source is null)
            // {
            //    ArgumentNullException.ThrowIfNull(nameof(source));
            // }

            for (int i = 0; i < source?.Count; i++)
            {
                if (value.CompareTo(source[i]) < 0)
                {
                    source.Insert(i, value);
                    return i;
                }
            }

            source.Add(value);
            return source.Count - 1;
        }

        /// <summary>
        /// The InsertSorted.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="Collection{T}"/>.</param>
        /// <param name="value">The value of type T.</param>
        /// <param name="comparison">The comparison<see cref="Comparison{T}"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int InsertSorted<T>(this Collection<T> source, T value, Comparison<T> comparison)
        {
            // if (source is null)
            // {
            //    ArgumentNullException.ThrowIfNull(nameof(source));
            //    // ArgumentNullException.ThrowIfNull(nameof(source));
            // }

            for (int i = 0; i < source?.Count; i++)
            {
                if (comparison(value, source[i]) < 0)
                {
                    source.Insert(i, value);
                    return i;
                }
            }

            source!.Add(value);
            return source.Count - 1;
        }

        /// <summary>
        /// The InsertSorted.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="Collection{T}"/>.</param>
        /// <param name="value">The value of type T.</param>
        /// <param name="comparison">The comparison<see cref="IComparer{T}"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int InsertSorted<T>(this Collection<T> source, T value, IComparer<T> comparison)
        {
            //if (source is null)
            //{
            //    ArgumentNullException.ThrowIfNull(nameof(source));
            //}

            for (int i = 0; i < source.Count; i++)
            {
                if (comparison.Compare(value, source[i]) < 0)
                {
                    source.Insert(i, value);
                    return i;
                }
            }

            source.Add(value);
            return source.Count - 1;
        }

        /// <summary>
        /// The InsertSorted.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IList{T}"/>.</param>
        /// <param name="value">The value of type T.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int InsertSorted<T>(this IList<T> source, T value)
            where T : IComparable<T>
        {
            //if (source is null)
            //{
            //    ArgumentNullException.ThrowIfNull(nameof(source));
            //}

            for (int i = 0; i < source.Count; i++)
            {
                if (value.CompareTo(source[i]) < 0)
                {
                    source.Insert(i, value);
                    return i;
                }
            }

            source.Add(value);
            return source.Count - 1;
        }

        /// <summary>
        /// The InsertSorted.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IList{T}"/>.</param>
        /// <param name="value">The value of type T.</param>
        /// <param name="comparison">The comparison<see cref="Comparison{T}"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int InsertSorted<T>(this IList<T> source, T value, Comparison<T> comparison)
        {
            //if (source is null)
            //{
            //    ArgumentNullException.ThrowIfNull(nameof(source));
            //}

            for (int i = 0; i < source.Count; i++)
            {
                if (comparison(value, source[i]) < 0)
                {
                    source.Insert(i, value);
                    return i;
                }
            }

            source.Add(value);
            return source.Count - 1;
        }

        /// <summary>
        /// The InsertSorted.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IList{T}"/>.</param>
        /// <param name="value">The value of type T.</param>
        /// <param name="comparison">The comparison<see cref="IComparer{T}"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int InsertSorted<T>(this IList<T> source, T value, IComparer<T> comparison)
        {
            //if (source is null)
            //{
            //    ArgumentNullException.ThrowIfNull(nameof(source));
            //}

            for (int i = 0; i < source.Count; i++)
            {
                if (comparison.Compare(value, source[i]) < 0)
                {
                    source.Insert(i, value);
                    return i;
                }
            }

            source.Add(value);
            return source.Count - 1;
        }

        /// <summary>
        /// Are the values between.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="item">The item.</param>
        /// <param name="start">The start.</param>
        /// <param name="end">The end.</param>
        /// <returns>A bool.</returns>
        public static bool IsBetween<T>(this T item, T start, T end)
        {
            return Comparer<T>.Default.Compare(item, start) >= 0
                && Comparer<T>.Default.Compare(item, end) <= 0;
        }

        /// <summary>
        /// Finished, Tested
        /// Are the date IsDateBetween.
        /// </summary>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="list">The source.</param>
        /// <param name="fromDate">The from date.</param>
        /// <param name="toDate">The to date.</param>
        /// <param name="dateToCompare">The date to compare.</param>
        /// <returns>An IQueryable.</returns>
        public static IQueryable<TElement> IsDateBetween<TElement>(
                                                           this IEnumerable<TElement> list,
                                                           Expression<Func<TElement, DateTime>> fromDate,
                                                           Expression<Func<TElement, DateTime>> toDate,
                                                           Expression<Func<TElement, DateTime>> dateToCompare)
        {
            try
            {
                var p = fromDate.Parameters.Single();
                Expression member = p;

                MemberExpression fromBody = (MemberExpression)fromDate.Body;
                MemberExpression toBody = (MemberExpression)toDate.Body;
                MemberExpression dateToCompareBody = (MemberExpression)dateToCompare.Body;

                Expression fromExpression = Expression.Property(member, fromBody.Member.Name);
                Expression toExpression = Expression.Property(member, toBody.Member.Name);
                Expression compareToExpression = Expression.Property(member, dateToCompareBody.Member.Name);

                // var after = Expression.LessThanOrEqual(fromExpression, dateToCompare);
                // var after = Expression.LessThanOrEqual(fromExpression, compareToExpression);
                var after = Expression.LessThanOrEqual(fromExpression, compareToExpression);
                // var after = Expression.LessThanOrEqual(fromDate, dateToCompare);
                // Expression.Constant(date, typeof(DateTime)));

                // var before = Expression.GreaterThanOrEqual(toExpression, dateToCompare);
                // var before = Expression.GreaterThanOrEqual(toExpression, compareToExpression);
                var before = Expression.GreaterThanOrEqual(toExpression, compareToExpression);
                // Expression.Constant(date, typeof(DateTime))
                // toExpression, Expression.Constant(date, typeof(DateTime)));

                Expression body = Expression.And(after, before);

                var predicate = Expression.Lambda<Func<TElement, bool>>(body, p);
                var returnList = list.AsQueryable().Where(predicate);
                return returnList;
            }
            catch (InvalidCastException ice)
            {
                Debug.WriteLine(ice);
                throw;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                throw;
            }
        }

        /// <summary>
        /// The Last.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <returns>The last item of <see cref="IEnumerable"/>.</returns>
        public static T? Last<T>(this IEnumerable items)
        {
            T? x = items.Cast<T>().LastOrDefault();
            return x;
        }

        /// <summary>
        /// The Median.
        /// </summary>
        /// <code>
        /// double[] numbers = [1.9, 2, 8, 4, 5.7, 6, 7.2, 0];
        /// var query = numbers.Median();
        /// Console.WriteLine($"double: Median = {query}");
        /// // This code produces the following output:
        ///     double: Median = 4.85
        /// </code>
        /// <param name="source">The source<see cref="IEnumerable{double}?"/>.</param>
        /// <returns>The <see cref="double"/>.</returns>
        public static double Median(this IEnumerable<double>? source)
        {
            if (source is null || !source.Any())
            {
                throw new InvalidOperationException("Cannot compute median for a null or empty set.");
            }

            var sortedList =
                source.OrderBy(number => number).ToList();

            int itemIndex = sortedList.Count / 2;

            if (sortedList.Count % 2 == 0)
            {
                // Even number of items.
                double result = (sortedList[itemIndex] + sortedList[itemIndex - 1]) / 2;
                return result;
            }
            else
            {
                // Odd number of items.
                return sortedList[itemIndex];
            }
        }

        /// <summary>
        /// The Median (int overload).
        /// </summary>
        /// <code>
        /// int[] numbers = [1, 2, 3, 4, 5];
        /// var query = numbers.Median();
        /// Console.WriteLine($"int: Median = {query}");
        /// // This code produces the following output:
        ///     double: Median = 4.85
        /// </code>
        /// <param name="source">The source<see cref="IEnumerable{double}?"/>.</param>
        /// <returns>The <see cref="double"/>.</returns>
        public static double Median(this IEnumerable<int>? source) =>
            (from number in source select (double)number).Median();

        /// <summary>
        /// Median generic overload
        /// </summary>
        /// <code>
        ///  int[] numbers3 = [1, 2, 3, 4, 5];
        ///  /*
        ///      You can use the num => num lambda expression as a parameter for the Median method
        ///      so that the compiler will implicitly convert its value to double.
        ///      If there is no implicit conversion, the compiler will display an error message.
        ///  */
        ///  var query3 = numbers3.Median(num => num);
        ///  Console.WriteLine($"int: Median = {query3}");
        ///  string[] numbers4 = ["one", "two", "three", "four", "five"];
        ///  // With the generic overload, you can also use numeric properties of objects.
        ///  var query4 = numbers4.Median(str => str.Length);
        ///  Console.WriteLine($"string: Median = {query4}");
        /// // This code produces the following output:
        /// //     int: Median = 3
        /// //     string: Median = 4
        /// </code>
        /// <typeparam name="T"/>
        /// <param name="numbers">The numbers.</param>
        /// <param name="selector">The selector.</param>
        /// <returns>A double</returns>
        public static double Median<T>(
            this IEnumerable<T> numbers, Func<T, double> selector) =>
            (from num in numbers select selector(num)).Median();

        /// <summary>
        /// The Middle.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <typeparam name="TKey">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="selector">The selector<see cref="Func{T, TKey}"/>.</param>
        /// <param name="match">The match.</param>
        /// <returns>The <see cref="T?"/>.</returns>
        [Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1600:Elements should be documented", Justification = "<Pending>")]
        public static T? Middle<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, TKey match)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (selector == null)
            {
                throw new ArgumentNullException(nameof(selector));
            }

            var matches = source.Where(item => EqualityComparer<TKey>.Default.Equals(selector(item), match)).ToList();

            if (matches.Count == 0)
            {
                return default;
            }

            return matches[matches.Count / 2];
        }

        /// <summary>
        /// Example method.
        /// </summary>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="dateToCompare">The date to compare.</param>
        /// <param name="parameters">The parameters.</param>
        /// <returns>A source of TElements.</returns>
        public static IEnumerable<TElement> MyMethod<TElement>(this IEnumerable<TElement> source, Expression<Func<TElement, DateTime>> dateToCompare, params DateTime[] parameters)
        {
            var p = dateToCompare.Parameters.Single();
            Expression member = p;

            // Expression memberExpression = Expression.Property(member, (dateToCompare.Body as MemberExpression).Member.Name);
            Expression memberExpression = Expression.Property(member, (dateToCompare.Body as MemberExpression).Member.Name);
            // Expression condition = Expression.Constant(DateTime.Now, typeof(DateTime));

            // Expression ContentBorder = Expression.Convert(condition, typeof(DateTime));
            // ContentBorder = Expression.Add(memberExpression, condition);
            var predicate = Expression.Lambda<Func<TElement, bool>>(memberExpression, p);

            var q = source.AsQueryable().Where(predicate);

            foreach (TElement t in q)
            {
                Debug.WriteLine($"Found: {t}");
            }

            // IQueryable<TElement> q = source.AsQueryable();
            // var left = Expression.Equal(
            //    memberExpression,
            //    Expression.Constant(DateTime.Now, typeof(DateTime)));
            // Expression body = Expression.(left);
            ////var right = Expression.Equal(
            ////    memberExpression,
            ////    Expression.Constant(DateTime.Now, typeof(DateTime)));
            // var checkBox = source.Where(left);
            //// var checkBox = q.FirstOrDefault(after);
            // List<int> source = new List<int>() { 1, 2, 3, 4, 5, 6 };
            // List<int> evenNumbers = source.FindAll(checkBox => (checkBox % 2) == 0);
            // foreach (var num in evenNumbers)
            // {
            //    Console.Write("{0} ", num);
            // }
            // Console.WriteLine();
            // Console.Read();
            return source;
        }

        /// <summary>
        /// The Next
        /// This one gets the Next Item of the current item, that meets the condition in the predicate
        /// Its more like a "find the item after the current one".
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="current">The current<see cref="Func{T, Bool}"/>.</param>
        /// <param name="predicate">The predicate<see cref="Func{T, Bool}"/>.</param>
        /// <returns>The next item of type T after the current one.</returns>
        public static T? Next<T>(this IEnumerable<T> source, Func<T, bool> current, Func<T, bool> predicate)
        {
            bool foundPosition = false;

            // using (var enumerator = source.GetEnumerator())
            // {
            //    while (enumerator.MoveNext())
            //    {
            //        if (foundPosition)
            //        {
            //            if (predicate(enumerator.Current))
            //            {
            //                return enumerator.Current;
            //            }
            //        }

            // if (!foundPosition)
            //        {
            //            if (current(enumerator.Current))
            //            {
            //                foundPosition = true;
            //            }
            //        }
            //    }
            // }

            foreach (var item in source)
            {
                if (foundPosition)
                {
                    if (predicate(item))
                    {
                        return item;
                    }
                }

                if (!foundPosition)
                {
                    if (current(item))
                    {
                        foundPosition = true;
                    }
                }
            }

            return default;
        }

        /// <summary>
        /// The Next
        /// This one gets the Next Item of the item, that is found with the predicate, no matter how this item looks like.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="predicate">The predicate<see cref="Func{T, Bool}"/>.</param>
        /// <returns>The next item which equals the predicate.</returns>
        public static T? Next<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            bool flag = false;

            foreach (var item in source)
            {
                if (flag)
                {
                    return item;
                }

                if (predicate(item))
                {
                    flag = true;
                }
            }

            return default;
        }

        /// <summary>
        /// The Next
        /// This one gets the Next Item of the current item, that meets the condition in the predicate
        /// Its more like a "find the item after the current one".
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="current">The current item of type T.</param>
        /// <returns>The next item after the current with the Type <see cref="{T}"/>.</returns>
        public static T? Next<T>(this IEnumerable<T> source, T current)
        {
            var nextItem = source.SkipWhile(i => !i.Equals(current)).Skip(1).FirstOrDefault();
            return nextItem;
        }

        /// <summary>
        /// Order the by.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <typeparam name="TOrderBy">.</typeparam>
        /// <param name="queryable">The queryable.</param>
        /// <param name="keySelector">The key selector.</param>
        /// <param name="direction">The direction.</param>
        /// <returns><![CDATA[IQueryable<T>]]>.</returns>
        public static IQueryable<T> OrderBy<T, TOrderBy>(this IQueryable<T> queryable, Expression<Func<T, TOrderBy>> keySelector, OrderDirection direction)
        {
            if (direction == OrderDirection.Ascending)
            {
                return queryable.OrderBy(keySelector);
            }
            else
            {
                return queryable.OrderByDescending(keySelector);
            }
        }

        /// <summary>
        /// Orders the queryable by the specified order.
        /// </summary>
        /// <typeparam name="T">The type of the queryable.</typeparam>
        /// <typeparam name="TOrderBy">The type of the property to order by.</typeparam>
        /// <param name="queryable">The queryable to order.</param>
        /// <param name="order">The order to apply to the queryable.</param>
        /// <returns>The ordered queryable.</returns>
        public static IQueryable<T> OrderBy<T, TOrderBy>(this IQueryable<T> queryable, OrderDefinition<T, TOrderBy> order)
        {
            if (order.Direction == OrderDirection.Ascending)
            {
                return queryable.OrderBy(order.KeySelector);
            }
            else
            {
                return queryable.OrderByDescending(order.KeySelector);
            }
        }

        /// <summary>
        /// Orders the IEnumerable by a string.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="list">The source.</param>
        /// <param name="sortExpression">The sort expression.</param>
        /// <returns>A source of TS.</returns>
        public static IEnumerable<T> OrderByString<T>(this IEnumerable<T> list, string sortExpression)
        {
            sortExpression += string.Empty;
            string[] parts = sortExpression.Split(' ');
            bool descending = false;
            string property = string.Empty;

            if (parts.Length > 0 && parts[0] != string.Empty)
            {
                property = parts[0];

                if (parts.Length > 1)
                {
                    descending = string.Equals(parts[1], "desc", StringComparison.OrdinalIgnoreCase);
                }

                PropertyInfo prop = typeof(T).GetProperty(property) ?? throw new Exception("No property '" + property + "' in + " + typeof(T).Name + "'");
                if (descending)
                {
                    return list.OrderByDescending(x => prop.GetValue(x, null));
                }
                else
                {
                    return list.OrderBy(x => prop.GetValue(x, null));
                }
            }

            return list;
        }

        /// <summary>
        /// Picks randomly an element of a source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The a random item of type T of <see cref="IEnumerable{T}"/>.</returns>
        public static T PickRandom<T>(this IEnumerable<T> source)
        {
            return source.PickRandom(1).Single();
        }

        /// <summary>
        /// Picks randomly a specified amount of elements of a source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="count">The count.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> PickRandom<T>(this IEnumerable<T> source, int count)
        {
            return source.ShuffleByGuid().Take(count);
        }

        /// <summary>
        /// The Previous.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="current">The current<see cref="Func{T, bool}"/>.</param>
        /// <param name="predicate">The predicate<see cref="Func{T, bool}"/>.</param>
        /// <returns>returns the previous item before current of Type T from source <see cref="IEnumerable{T}"/>.</returns>
        public static T? Previous<T>(this IEnumerable<T> source, Func<T, bool> current, Func<T, bool> predicate)
        {
            bool foundPosition = false;

            foreach (var item in source.Reverse())
            {
                if (foundPosition)
                {
                    if (predicate(item))
                    {
                        return item;
                    }
                }

                if (!foundPosition)
                {
                    if (current(item))
                    {
                        foundPosition = true;
                    }
                }
            }

            return default;
        }

        /// <summary>
        /// The Previous.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="predicate">The predicate<see cref="Func{T, bool}"/>.</param>
        /// <returns>The previous item before which equals the predicate from <see cref="IEnumerable{T}"/> ./>.</returns>
        public static T? Previous<T>(this IEnumerable<T> source, Func<T, bool> predicate)
        {
            bool flag = false;

            foreach (var item in source.Reverse())
            {
                if (flag)
                {
                    return item;
                }

                if (predicate(item))
                {
                    flag = true;
                }
            }

            return default;
        }

        /// <summary>
        /// The Previous.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="current">The current<see cref="{T}"/>.</param>
        /// <returns>The previous item before the current with the Type <see cref="{T}"/>.</returns>
        public static T? Previous<T>(this IEnumerable<T> source, T current)
        {
            var previousItem = source.Reverse().SkipWhile(i => !i.Equals(current)).Skip(1).FirstOrDefault();
            return previousItem;
        }

        /// <summary>
        /// The Random.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <returns>A random item of type <see cref="{T}"/> from <see cref="IEnumerable"/> itemCollection.</returns>
        public static T? Random<T>(this IEnumerable items)
        {
            var count = items.Count();
            if (count > 0)
            {
                return items.At<T>(RandomValue.Next(0, count - 1));
            }

            return default;
        }

        /// <summary>
        /// The Random.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable{T}"/>.</param>
        /// <returns>A random item of type <see cref="{T}"/> from <see cref="IEnumerable{T}"/> itemCollection.</returns>
        public static T Random<T>(this IEnumerable<T> items)
        {
            if (items.Count() == 0)
            {
                throw new Exception("Cannot get random item when IEnumerable is EmptyList");
            }

            var item = items.ElementAt<T>(RandomValue.Next(items.Count()));

            return item;
        }

        /// <summary>
        /// The Randomize.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="target">The target<see cref="IEnumerable{t}"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> Randomize<T>(this IEnumerable<T> target)
        {
            Random r = new Random();

            return target.OrderBy(x => r.Next());
        }

        /// <summary>
        /// The Reorder.
        /// </summary>
        /// <typeparam name="TSource">The type.</typeparam>
        /// <typeparam name="TKey">The key.</typeparam>
        /// <param name="source">The source<see cref="ObservableCollection{TSource}"/>.</param>
        /// <param name="keySelector">The keySelector<see cref="Func{TSource, TKey}"/>.</param>
        public static void Reorder<TSource, TKey>(this ObservableCollection<TSource> source, Func<TSource, TKey> keySelector)
        {
            var old = source.OrderBy(keySelector);
            source.Clear();
            foreach (var b in old)
            {
                source.Add(b);
            }
        }

        /// <summary>
        /// Non-optimized method that shuffles the specified source.
        /// </summary>
        /// <typeparam name="T">Type of displayList shuffled.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>Returns the randomly shuffled IEnumerable<typeparamref name="T"/>.</returns>
        public static List<T> Shuffle<T>(this IEnumerable<T> source)
        {
            // Debug.WriteLine($"Before Shuffle: {DateTime.Now.TimeOfDay.Milliseconds}");

            var copy = source.ToList();

            List<T> reorderedList = new List<T>(/*copy.Count*/);

            // IEnumerable<T> shuffledList = source.Select(checkBox => new { Number = RandomValue.Next(), Item = checkBox }).OrderBy(checkBox => checkBox.Number).Select(checkBox => checkBox.Item);

            // for (int i = 0; i < source.Count() - 1; i++)
            // {
            //    var r = RandomValue.Next(copy.Count);
            //    reorderedList.Add(copy[r]);
            //    copy.RemoveAt(r);
            // }

            while (copy.Count > 0)
            {
                var i = RandomValue.Next(copy.Count);
                reorderedList.Add(copy[i]);
                copy.RemoveAt(i);
            }

            // Debug.WriteLine($"After Shuffle: {DateTime.Now.TimeOfDay.Milliseconds}");

            return reorderedList;
        }

        /// <summary>
        /// Shuffles the specified source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> ShuffleByGuid<T>(this IEnumerable<T> source)
        {
            return source.OrderBy(_ => Guid.NewGuid());
        }

        /// <summary>
        /// Shuffle by ticks.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns><![CDATA[IEnumerable<T>]]>.</returns>
        public static IEnumerable<T> ShuffleByTicks<T>(this IEnumerable<T> source)
        {
            Debug.WriteLine($"Before ShuffleByTicks: {DateTime.Now.TimeOfDay.Milliseconds}");
            var r = new Random((int)DateTime.Now.Ticks);
            IEnumerable<T> shuffledList = source.Select(x => new { Number = r.Next(), Item = x }).OrderBy(x => x.Number).Select(x => x.Item);
            Debug.WriteLine($"After ShuffleByTicks: {DateTime.Now.TimeOfDay.Milliseconds}");

            return shuffledList;
        }

        /// <summary>
        /// Slices and return a list of ts.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="start">The start.</param>
        /// <param name="count">The count.</param>
        /// <returns><![CDATA[IEnumerable<T>]]>.</returns>
        public static IEnumerable<T> Slice<T>(this IEnumerable<T> source, int start, int count)
        {
            ArgumentNullException.ThrowIfNull(source);

            return source.Skip(start).Take(count);
        }

        /// <summary>
        /// Sorts IEnumerable by specified sort definition.
        /// </summary>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <param name="sort">The sort<see cref="SortDefinition"/>.</param>
        /// <returns>The <see cref="IEnumerable"/>.</returns>
        public static IEnumerable SortBy(this IEnumerable items, SortDefinition sort)
        {
            return items.SortByProperty(sort.PropertyName, sort.Direction);
        }

        /// <summary>
        /// The SortByExpression.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <typeparam name="TKey">The key.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable{T}"/>.</param>
        /// <param name="keyExpression">The keyExpression<see cref="Func{T, TKey}"/>.</param>
        /// <param name="sortDirection">The sortDirection<see cref="SortDirection"/>.</param>
        /// <returns>The <see cref="IOrderedEnumerable{T}"/>.</returns>
        public static IOrderedEnumerable<T> SortByExpression<T, TKey>(this IEnumerable<T> items, Func<T, TKey> keyExpression, SortDirection sortDirection = SortDirection.Ascending)
        {
            switch (sortDirection)
            {
                case SortDirection.Ascending:
                    return items.OrderBy(keyExpression);

                case SortDirection.Descending:
                    return items.OrderByDescending(keyExpression);
            }

            throw new ArgumentException("Unknown SortDirection: " + sortDirection);
        }

        /// <summary>
        /// The SortByExpression.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <typeparam name="TKey">The key.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable{T}"/>.</param>
        /// <param name="keyExpression1">The keyExpression1<see cref="Func{T, TKey}"/>.</param>
        /// <param name="keyExpression2">The keyExpression2<see cref="Func{T, TKey}"/>.</param>
        /// <param name="sortDirection">The sortDirection<see cref="SortDirection"/>.</param>
        /// <returns>The <see cref="IOrderedEnumerable{T}"/>.</returns>
        public static IOrderedEnumerable<T> SortByExpression<T, TKey>(this IEnumerable<T> items, Func<T, TKey> keyExpression1, Func<T, TKey> keyExpression2, SortDirection sortDirection = SortDirection.Ascending)
        {
            switch (sortDirection)
            {
                case SortDirection.Ascending:
                    return items.OrderBy(keyExpression1).ThenBy(keyExpression2);

                case SortDirection.Descending:
                    return items.OrderByDescending(keyExpression1).ThenBy(keyExpression2);
            }

            throw new ArgumentException("Unknown SortDirection: " + sortDirection);
        }

        /// <summary>
        /// Sorts IEnumerable by specified property name and optional sort direction.
        /// </summary>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        /// <param name="sortDirection">The sortDirection<see cref="SortDirection"/>.</param>
        /// <returns>The <see cref="IEnumerable"/>.</returns>
        public static IEnumerable SortByProperty(this IEnumerable items, string propertyName, SortDirection sortDirection = SortDirection.Descending)
        {
            var list = items as IList<object> ?? items.Cast<object>().ToList();
            return list.SortByProperty(propertyName, sortDirection);
        }

        /// <summary>
        /// The SortByProperty.
        /// </summary>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <param name="propertyName1">The propertyName1<see cref="string"/>.</param>
        /// <param name="propertyName2">The propertyName2<see cref="string"/>.</param>
        /// <param name="sortDirection">The sortDirection<see cref="SortDirection"/>.</param>
        /// <returns>The <see cref="IEnumerable"/>.</returns>
        public static IEnumerable SortByProperty(this IEnumerable items, string propertyName1, string propertyName2, SortDirection sortDirection = SortDirection.Descending)
        {
            var list = items as IList<object> ?? items.Cast<object>().ToList();
            return list.SortByProperty(propertyName1, propertyName2, sortDirection);
        }

        /// <summary>
        /// Sorts IEnumerable by specified property name and optional sort direction.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable{T}"/>.</param>
        /// <param name="propertyName">The propertyName<see cref="string"/>.</param>
        /// <param name="sortDirection">The sortDirection<see cref="SortDirection"/>.</param>
        /// <returns>The <see cref="IOrderedEnumerable{T}"/>.</returns>
        public static IOrderedEnumerable<T> SortByProperty<T>(this IEnumerable<T> items, string propertyName, SortDirection sortDirection = SortDirection.Descending)
        {
            if (string.IsNullOrEmpty(propertyName))
            {
                throw new ArgumentException("Cannot sort by null or EmptyList property name");
            }

            // var enumerable = itemCollection as IList<T> ?? itemCollection.ToList();
            var item = items.First<T>();
            var type = item.GetType();

            var propInfo = type.GetProperty(propertyName) ?? throw new ArgumentException("Sorting failed because '" + propertyName + "' property " +
                                            "does not exist in an object of " + type + " type");
            return items.SortByExpression(x => propInfo.GetValue(x, null), sortDirection);
        }

        /// <summary>
        /// The SortByProperty.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable{T}"/>.</param>
        /// <param name="propertyName1">The propertyName1<see cref="string"/>.</param>
        /// <param name="propertyName2">The propertyName2<see cref="string"/>.</param>
        /// <param name="sortDirection">The sortDirection<see cref="SortDirection"/>.</param>
        /// <returns>The <see cref="IOrderedEnumerable{T}"/>.</returns>
        public static IOrderedEnumerable<T> SortByProperty<T>(this IEnumerable<T> items, string propertyName1, string propertyName2, SortDirection sortDirection = SortDirection.Descending)
        {
            if (string.IsNullOrEmpty(propertyName1))
            {
                throw new ArgumentException("Cannot sort by null or EmptyList property name");
            }

            if (string.IsNullOrEmpty(propertyName2))
            {
                throw new ArgumentException("Cannot sort by null or EmptyList property name");
            }

            T? item = items.First<T>();
            //if (item != null)
            //{
            Type? type = item?.GetType();

            var propInfo1 = type?.GetProperty(propertyName1) ?? throw new ArgumentException("Sorting failed because '" + propertyName1 + "' property " +
                                            "does not exist in an object of " + type + " type");
            var propInfo2 = type?.GetProperty(propertyName2) ?? throw new ArgumentException("Sorting failed because '" + propertyName2 + "' property " +
                                            "does not exist in an object of " + type + " type");

            // }
            return items.SortByExpression(
                x => propInfo1.GetValue(x, null), x => propInfo2.GetValue(x, null), sortDirection);
        }

        /// <summary>
        /// The TakeUntil.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="predicate">The predicate<see cref="Func{T, bool}"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> TakeUntil<T>(
            this IEnumerable<T> source,
            Func<T, bool> predicate)
        {
            bool flag = true;

            using (var enumerator = source.GetEnumerator())
            {
                // M. Behr: changed this. When the break conditions is found, exit the while
                while (enumerator.MoveNext() && !flag)
                {
                    if (predicate(enumerator.Current))
                    {
                        flag = false;
                    }

                    if (flag)
                    {
                        yield return enumerator.Current;
                    }
                }
            }
        }

        /// <summary>
        /// Converts IEnumerable to ObservableCollection.
        /// </summary>
        /// <typeparam name="TSource">Type of displayList in source.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{TSource}"/>.</param>
        /// <returns>The <see cref="ObservableCollection{TSource}"/>.</returns>
        public static ObservableCollection<TSource> ToCollection<TSource>(this IEnumerable<TSource> source)
        {
            try
            {
                var ret = new ObservableCollection<TSource>();
                foreach (var item in source)
                {
                    ret.Add(item);
                }

                return ret;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// The ToCollectionAsync.
        /// </summary>
        /// <typeparam name="TSource">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{TSource}"/>.</param>
        /// <returns>The <see cref="Task{ObservableCollection{object}}"/>.</returns>
        public static Task<ObservableCollection<TSource>> ToCollectionAsync<TSource>(this IEnumerable<TSource> source)
        {
            var ret = new ObservableCollection<TSource>();

            foreach (var item in source)
            {
                ret.Add(item);
            }

            return Task.FromResult(ret);
        }

        /// <summary>
        /// Converts to the CSV.
        /// Todo: Rewrite this to a generalised object to CSV Extension
        /// </summary>
        /// <param name="dataReader">The data reader.</param>
        /// <param name="includeHeaderAsFirstRow">If true, include header as first row.</param>
        /// <param name="separator">The separator.</param>
        /// <returns><![CDATA[List<string>]]>.</returns>
        public static List<string> ToCSV(this IDataReader dataReader, bool includeHeaderAsFirstRow, string separator)
        {
            List<string> csvRows = new List<string>();
            StringBuilder sb = null;

            if (includeHeaderAsFirstRow)
            {
                sb = new StringBuilder();

                for (int index = 0; index < dataReader.FieldCount; index++)
                {
                    if (dataReader.GetName(index) != null)
                    {
                        sb.Append(dataReader.GetName(index));
                    }

                    if (index < dataReader.FieldCount - 1)
                    {
                        sb.Append(separator);
                    }
                }

                csvRows.Add(sb.ToString());
            }

            while (dataReader.Read())
            {
                sb = new StringBuilder();
                for (int index = 0; index < dataReader.FieldCount - 1; index++)
                {
                    if (!dataReader.IsDBNull(index))
                    {
                        string value = dataReader.GetValue(index).ToString();
                        if (dataReader.GetFieldType(index) == typeof(string))
                        {
                            // If double quotes are used in value, ensure each are replaced but 2.
                            if (value.IndexOf("\"") >= 0)
                            {
                                value = value.Replace("\"", "\"\"");
                            }

                            // If separtor are is in value, ensure it is put in double quotes.
                            if (value.IndexOf(separator) >= 0)
                            {
                                value = "\"" + value + "\"";
                            }
                        }

                        sb.Append(value);
                    }

                    if (index < dataReader.FieldCount - 1)
                    {
                        sb.Append(separator);
                    }
                }

                if (!dataReader.IsDBNull(dataReader.FieldCount - 1))
                {
                    sb.Append(dataReader.GetValue(dataReader.FieldCount - 1).ToString().Replace(separator, " "));
                }

                csvRows.Add(sb.ToString());
            }

            dataReader.Close();
            sb = null;
            return csvRows;
        }

        /// <summary>
        /// Converts to the CSV.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="instance">The instance.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>A string.</returns>
        public static string ToCSV<T>(this IEnumerable<T> instance, string separator = ";")
        {
            StringBuilder csv;

            //if (instance != null)
            //{
            csv = new StringBuilder();
            instance.ForEach(value => csv.AppendFormat("{0}{1}", value, separator));
            return csv.ToString(0, csv.Length - 1);
            //}

            // return null;
        }

        /// <summary>
        /// Converts to the CSV.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="items">The items.</param>
        /// <param name="delimiter">The delimiter.</param>
        /// <param name="includeHeaderAsFirstRow">If true, include header as first row.</param>
        /// <returns><![CDATA[List<string>]]>.</returns>
        public static List<string> ToCSV<T>(this IEnumerable<T> items, char delimiter = ';', bool includeHeaderAsFirstRow = false)
        {
            List<string> csvRows = new List<string>();

            return csvRows; // new List<string>();
        }

        /// <summary>
        /// Converts an enumeration of groupings into a Dictionary of those groupings.
        /// Use
        /// query.ToDictionary(group => group.Key, group => group.source);
        /// where query is a grouped LINQ query
        /// or
        /// itemCollection.GroupBy(g => g.Name.Substring(0, 1)).ToDictionary(group => group.Key, group => group.ToList());
        /// where itemCollection is an ungrouped Enumerable.
        /// </summary>
        /// <typeparam name="TKey">.</typeparam>
        /// <typeparam name="TValue">.</typeparam>
        /// <param name="groupings">The groupings.</param>
        /// <returns><![CDATA[Dictionary<TKey, List<TValue>>]]>.</returns>
        [Obsolete("Use the Original Extension from Enumerable like described in the summary of this")]
        public static Dictionary<TKey, List<TValue>> ToDictionary<TKey, TValue>(this IEnumerable<IGrouping<TKey, TValue>> groupings)
            where TKey : notnull
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Creates a <see cref="T:System.Collections.Generic.Dictionary`2"/> from an
        /// <see cref="T:System.Collections.Generic.IEnumerable`1"/> according to a specified
        /// key selector function, and an element selector function.
        /// </summary>
        /// <typeparam name="TSource">.</typeparam>
        /// <typeparam name="TKey">.</typeparam>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{TSource}"/>.</param>
        /// <param name="keySelector">The keySelector<see cref="Func{TSource, TKey}"/>.</param>
        /// <param name="elementSelector">The elementSelector<see cref="Func{TSource, TElement}"/>.</param>
        /// <returns>The <see cref="IDictionary{TKey, TElement}"/>.</returns>
        public static IDictionary<TKey, TElement>
            ToDistinctDictionary<TSource, TKey, TElement>(
            this IEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector)
                where TKey : notnull
        {
            if (source == null)
            {
                throw new NullReferenceException("The 'source' cannot be null.");
            }

            ArgumentNullException.ThrowIfNull(keySelector);

            ArgumentNullException.ThrowIfNull(elementSelector);

            var dictionary = new Dictionary<TKey, TElement>();

            foreach (TSource current in source)
            {
                dictionary[keySelector(current)] = elementSelector(current);
            }

            return dictionary;
        }

        /// <summary>
        /// Converts to distinct enumerable.
        /// </summary>
        /// <typeparam name="TSource">.</typeparam>
        /// <typeparam name="TKey">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="keySelector">The key selector.</param>
        /// <returns><![CDATA[IEnumerable<TSource>]]>.</returns>
        public static IEnumerable<TSource> ToDistinctEnumerable<TSource, TKey>(
            this IEnumerable<TSource> source,
            Func<TSource, TKey> keySelector)
        {
            if (source == null)
            {
                throw new NullReferenceException("The 'source' cannot be null.");
            }

            ArgumentNullException.ThrowIfNull(keySelector);

            var keyEnumerable = new List<TKey>();
            var sourceEnumerable = new List<TSource>();

            foreach (TSource current in source)
            {
                if (!keyEnumerable.Contains(keySelector(current)))
                {
                    TKey? keyElement = keySelector(current);
                    keyEnumerable.Add(keyElement);
                    sourceEnumerable.Add(current);
                }
            }

            return sourceEnumerable;
        }

        /// <summary>
        /// Converts to distinct keyEnumerable.
        /// </summary>
        /// <typeparam name="TSource">.</typeparam>
        /// <typeparam name="TKey">.</typeparam>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="keySelector">The key selector.</param>
        /// <param name="elementSelector">The element selector.</param>
        /// <returns><![CDATA[IEnumerable<TKey>]]>.</returns>
        public static IEnumerable<TElement> ToDistinctEnumerable<TSource, TKey, TElement>(
            this IEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector)
        {
            if (source == null)
            {
                throw new NullReferenceException("The 'source' cannot be null.");
            }

            ArgumentNullException.ThrowIfNull(keySelector);

            ArgumentNullException.ThrowIfNull(elementSelector);

            var keyEnumerable = new List<TKey>();
            var elementEnumerable = new List<TElement>();
            // var sourceEnumerable = new List<TSource>();

            foreach (TSource current in source)
            {
                if (!keyEnumerable.Contains(keySelector(current)))
                {
                    TKey? keyElement = keySelector(current);
                    keyEnumerable.Add(keyElement);
                    TElement? sourceElement = elementSelector(current);
                    elementEnumerable.Add(sourceElement);
                }
            }

            return elementEnumerable;
        }

        /// <summary>
        /// The ToList.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable"/>.</param>
        /// <returns>The <see cref="List{T}"/>.</returns>
        public static List<T> ToList<T>(this IEnumerable source)
        {
            var result = source == null ? new List<T>() : new List<T>(source.Cast<T>());
            return result;
        }

        /// <summary>
        /// Converts an <c>IEnumerable</c> to an observable source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The <see cref="ObservableCollection{T}"/>.</returns>
        public static ObservableCollection<T> ToObservableCollection<T>(this IEnumerable<T> source)
        {
            return source == null ? new ObservableCollection<T>() : new ObservableCollection<T>(source);
        }

        /// <summary>
        /// Converts an <c>IEnumerable</c> to an observable source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The <see cref="ObservableCollection{T}"/>.</returns>
        public static ObservableCollection<T> ToObservableCollection<T>(this IReadOnlyList<T> source)
        {
            return source == null ? new ObservableCollection<T>() : new ObservableCollection<T>(source);
        }

        /// <summary>
        /// Are the date between.
        /// https://stackoverflow.com/questions/12496019/expression-tree-to-know-if-a-date-is-between-2-dates-in-c-sharp.
        /// </summary>
        /// <typeparam name="TElement">.</typeparam>
        /// <param name="queryable">The queryable.</param>
        /// <param name="fromDate">The from date.</param>
        /// <param name="toDate">The to date.</param>
        /// <param name="date">The date.</param>
        /// <returns>An IQueryable.</returns>
        public static IQueryable<TElement> WhereDateBetween<TElement>(
                                                           this IQueryable<TElement> queryable,
                                                           Expression<Func<TElement, DateTime>> fromDate,
                                                           Expression<Func<TElement, DateTime>> toDate,
                                                           DateTime date)
        {
            ParameterExpression? p = fromDate.Parameters.Single();
            Expression member = p;

            Expression fromExpression = Expression.Property(member, ((MemberExpression)fromDate.Body).Member.Name);
            Expression toExpression = Expression.Property(member, ((MemberExpression)toDate.Body).Member.Name);

            var after = Expression.LessThanOrEqual(
                fromExpression,
                Expression.Constant(date, typeof(DateTime)));

            var before = Expression.GreaterThanOrEqual(
                toExpression,
                Expression.Constant(date, typeof(DateTime)));

            Expression body = Expression.And(after, before);

            var predicate = Expression.Lambda<Func<TElement, bool>>(body, p);
            return queryable.Where(predicate);
        }

        #endregion
    }
}
