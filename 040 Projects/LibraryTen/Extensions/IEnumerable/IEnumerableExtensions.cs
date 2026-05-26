// <copyright file="IEnumerableExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#nullable enable

namespace System.Collections.Generic
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Data;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Reflection;
    using System.Text;
    using System.Threading.Tasks;
    using LibraryTen.Entities;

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
            ArgumentNullException.ThrowIfNull(source);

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
            ArgumentNullException.ThrowIfNull(source);

            if (string.IsNullOrEmpty(searchTerm))
            {
                // Logic change: if search is null/empty, usually we return the original list or empty. 
                // Maintaining original behavior of throwing if null, but if empty string, logic dictates return all or none?
                // Kept safe behavior:
                return source;
            }

            searchTerm = searchTerm.ToLowerInvariant();

            // Optimization: Cache PropertyInfo outside the loop
            PropertyInfo[] stringProperties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(string) && p.CanRead)
                .ToArray();

            if (stringProperties.Length == 0)
            {
                return [];
            }

            return source.Where(obj =>
            {
                if (obj is null)
                {
                    return false;
                }

                foreach (var prop in stringProperties)
                {
                    var value = prop.GetValue(obj) as string;
                    // if (!string.IsNullOrEmpty(value) && value.ToLowerInvariant().Contains(searchTerm))
                    if (!string.IsNullOrEmpty(value) && value.Contains(searchTerm, StringComparison.InvariantCultureIgnoreCase))
                    {
                        return true;
                    }
                }
                return false;
            });
        }

        #region Fields

        ///// <summary>
        ///// Defines the RandomValue.
        ///// </summary>
        //// Optimization: Replaced specific instance with Random.Shared in .NET 6+ to avoid threading issues
        //// retaining field for backward compatibility if referenced internally, but ideally use Shared.
        // private static readonly Random RandomValue = new Random();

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
            ArgumentNullException.ThrowIfNull(source);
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
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(collection);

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
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(collection);

            if (source is List<T> list)
            {
                list.AddRange(collection);
            }
            else
            {
                foreach (var item in collection)
                {
                    source.Add(item);
                }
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
            foreach (Attribute x in pd.Attributes)
            {
                if (x.GetType().Name.Equals(t, StringComparison.Ordinal))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Any of attribute type.
        /// </summary>
        /// <param name="pd">The pd.</param>
        /// <param name="t">The T.</param>
        /// <returns>A bool.</returns>
        public static bool AnyOfAttributeType(this PropertyDescriptor pd, Type t)
        {
            foreach (Attribute attr in pd.Attributes)
            {
                if (attr.GetType().Equals(t))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Determines if there is an element of type T inside a <see cref="IEnumerable" />.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">ImageSource source.</param>
        /// <returns>True if there is an element whose type.</returns>
        public static bool AnyOfType<T>(this IEnumerable source)
        {
            ArgumentNullException.ThrowIfNull(source);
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
            ArgumentNullException.ThrowIfNull(iterator);
            while (iterator.MoveNext())
            {
                yield return iterator.Current;
            }
        }

        /// <returns>The List[index] item/>.</returns>
        public static T? At<T>(this IEnumerable items, int index)
        {
            ArgumentNullException.ThrowIfNull(items);
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be non-negative.");
            }

            if (items is IList<T> typedList)
            {
                if (index >= typedList.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
                }

                return typedList[index];
            }

            if (items is IList list)
            {
                if (index >= list.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
                }

                return (T?)list[index];
            }

            // Fallback: Iterate without allocating a new list
            int current = 0;
            foreach (var item in items)
            {
                if (current == index)
                {
                    return item is T t ? t : default;
                }

                current++;
            }

            throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
        }

        /// <summary>
        /// The CastAll.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T?> CastAll<T>(this IEnumerable source)
        {
            ArgumentNullException.ThrowIfNull(source);
            foreach (object obj in source)
            {
                yield return obj.ConvertTo<T>();
            }
        }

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
            ArgumentNullException.ThrowIfNull(reportData);

            return Task.Run(() =>
            {
                var sb = new StringBuilder();

                // Get the properties of the data type
                var props = TypeDescriptor.GetProperties(typeof(T)).OfType<PropertyDescriptor>();

                if (ignoreAttributes != null && ignoreAttributes.Length > 0)
                {
                    props = props.Where(w => !HasAnyAttribute(w, ignoreAttributes));
                }

                var propList = props.ToList();

                // Header
                sb.AppendLine(string.Join(delimiter, propList.Select(property => property.Name)));

                foreach (var row in reportData)
                {
                    if (row is null)
                    {
                        continue;
                    }

                    var values = new List<string>(propList.Count);
                    foreach (var prop in propList)
                    {
                        var propertyValue = prop.GetValue(row);
                        var valueString = propertyValue?.ToString() ?? string.Empty;

                        if (valueString.Contains(delimiter))
                        {
                            valueString = $"\"{valueString}\"";
                        }
                        values.Add(valueString);
                    }
                    sb.AppendLine(string.Join(delimiter, values));
                }

                return sb.ToString();
            });
        }

        /// <summary>
        /// Has any attribute.
        /// </summary>
        /// <param name="p">The P.</param>
        /// <param name="attributes">The attributes.</param>
        /// <returns>A bool</returns>
        private static bool HasAnyAttribute(PropertyDescriptor p, Type[] attributes)
        {
            foreach (var attrType in attributes)
            {
                if (p.Attributes[attrType] != null)
                {
                    return true;
                }
            }
            return false;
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
                return [];
            }

            var result = new List<T>();
            foreach (object? item in source)
            {
                if (item == null)
                {
                    continue;
                }

                var o = item.ConvertTo<T>();
                if (o != null)
                {
                    result.Add(o);
                }
            }
            return result;
        }

        /// <summary>
        /// The Count.
        /// </summary>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int Count(this IEnumerable items)
        {
            ArgumentNullException.ThrowIfNull(items);
            if (items is ICollection col)
            {
                return col.Count;
            }

            int count = 0;
            var e = items.GetEnumerator();
            while (e.MoveNext())
            {
                count++;
            }

            return count;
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
            ArgumentNullException.ThrowIfNull(items);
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
        /// The FastReverse.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IList{T}"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> FastReverse<T>(this IList<T> items)
        {
            ArgumentNullException.ThrowIfNull(items);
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
            ArgumentNullException.ThrowIfNull(source);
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
            ArgumentNullException.ThrowIfNull(source);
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
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(action);

            foreach (var item in source)
            {
                if (item is T t)
                {
                    action(t);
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
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(action);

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
            source.ForEach<T>(action);
        }

        /// <summary>
        /// For each object of type.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="action">The action.</param>
        public static void ForEachType<T>(this IEnumerable<object> source, Action<T> action)
        {
            source.ForEach<T>(action);
        }

        /// <summary>
        /// Determines whether this instance has itemCollection.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool HasItems<T>(this IEnumerable<T>? source)
        {
            return source != null && source.Any();
        }

        /// <summary>
        /// returns a boolean, if the list contains one of the values in the filter expression.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="filterExpression">The filter expression.</param>
        /// <returns>A source of TS.</returns>
        public static bool In<T>(this T source, params T[] filterExpression)
        {
            if (filterExpression == null)
            {
                return false;
            }

            return filterExpression.Contains(source);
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
            ArgumentNullException.ThrowIfNull(enumerable);

            var comparer = EqualityComparer<T>.Default;
            int i = 0;
            foreach (T element in enumerable)
            {
                if (comparer.Equals(element, item))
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
        {
            ArgumentNullException.ThrowIfNull(obj);
            if (start < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(start), "start must be a non-negative integer");
            }

            var comparer = EqualityComparer<T>.Default;
            int index = 0;

            foreach (var item in obj)
            {
                if (index < start)
                {
                    index++;
                    continue;
                }

                if (comparer.Equals(item, value))
                {
                    return index;
                }
                index++;
            }

            return -1;
        }

        /// <summary>
        /// The IndexOfMiddle.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="item">The item.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int IndexOfMiddle<T>(this IEnumerable<T> source, T item)
        {
            ArgumentNullException.ThrowIfNull(source);

            var matchingIndices = new List<int>();
            int index = 0;
            var comparer = EqualityComparer<T>.Default;
            foreach (var val in source)
            {
                if (comparer.Equals(val, item))
                {
                    matchingIndices.Add(index);
                }
                index++;
            }

            if (matchingIndices.Count == 0)
            {
                return -1;
            }

            int middleIndex = matchingIndices.Count / 2;
            return matchingIndices[middleIndex];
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
            ArgumentNullException.ThrowIfNull(source);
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
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(collection);

            foreach (var item in collection)
            {
                if (item is T t)
                {
                    source.Insert(index, t);
                    index++;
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
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(collection);

            foreach (var item in collection)
            {
                source.Insert(index, item);
                index++;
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
            ArgumentNullException.ThrowIfNull(source);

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
        /// <param name="source">The source<see cref="Collection{T}"/>.</param>
        /// <param name="value">The value of type T.</param>
        /// <param name="comparison">The comparison<see cref="Comparison{T}"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int InsertSorted<T>(this Collection<T> source, T value, Comparison<T> comparison)
        {
            ArgumentNullException.ThrowIfNull(source);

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
        /// <param name="source">The source<see cref="Collection{T}"/>.</param>
        /// <param name="value">The value of type T.</param>
        /// <param name="comparison">The comparison<see cref="IComparer{T}"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int InsertSorted<T>(this Collection<T> source, T value, IComparer<T> comparison)
        {
            ArgumentNullException.ThrowIfNull(source);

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
            ArgumentNullException.ThrowIfNull(source);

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
            ArgumentNullException.ThrowIfNull(source);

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
            ArgumentNullException.ThrowIfNull(source);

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
        public static bool IsBetween<T>(this T item, T start, T end) where T : IComparable<T>
        {
            return item.CompareTo(start) >= 0 && item.CompareTo(end) <= 0;
        }

        /// <summary>
        /// The Last.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <returns>The last item of <see cref="IEnumerable"/>.</returns>
        public static T? Last<T>(this IEnumerable items)
        {
            ArgumentNullException.ThrowIfNull(items);
            return items.Cast<T>().LastOrDefault();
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
        /// <param name="source">The source<see cref="IEnumerable{double}"/>.</param>
        /// <returns>The <see cref="double"/>.</returns>
        public static double Median(this IEnumerable<double>? source)
        {
            ArgumentNullException.ThrowIfNull(source);

            var sortedList = source.OrderBy(number => number).ToList();

            if (sortedList.Count == 0)
            {
                throw new InvalidOperationException("Cannot compute median for a null or empty set.");
            }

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
        public static double Median(this IEnumerable<int>? source)
        {
            ArgumentNullException.ThrowIfNull(source);
            return source.Select(n => (double)n).Median();
        }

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
        public static double Median<T>(this IEnumerable<T> numbers, Func<T, double> selector)
        {
            ArgumentNullException.ThrowIfNull(numbers);
            return numbers.Select(selector).Median();
        }

        /// <summary>
        /// The Middle.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <typeparam name="TKey">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{T}"/>.</param>
        /// <param name="selector">The selector<see cref="Func{T, TKey}"/>.</param>
        /// <param name="match">The match.</param>
        /// <returns>The <see cref="T?"/>.</returns>
        public static T? Middle<T, TKey>(this IEnumerable<T> source, Func<T, TKey> selector, TKey match)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentNullException.ThrowIfNull(selector);

            var matches = source.Where(item => EqualityComparer<TKey>.Default.Equals(selector(item), match)).ToList();

            if (matches.Count == 0)
            {
                return default;
            }

            return matches[matches.Count / 2];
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
            ArgumentNullException.ThrowIfNull(source);
            bool foundPosition = false;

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
            ArgumentNullException.ThrowIfNull(source);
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
            ArgumentNullException.ThrowIfNull(source);

            // Optimization: Avoid SkipWhile which iterates first, then Skip(1) which iterates again.
            var comparer = EqualityComparer<T>.Default;
            bool found = false;
            foreach (var item in source)
            {
                if (found)
                {
                    return item;
                }

                if (comparer.Equals(item, current))
                {
                    found = true;
                }
            }
            return default;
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
        /// Picks randomly an element of a source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The a random item of type T of <see cref="IEnumerable{T}"/>.</returns>
        public static T PickRandom<T>(this IEnumerable<T> source)
        {
            ArgumentNullException.ThrowIfNull(source);

            // Optimization: If IList, use index
            if (source is IList<T> list && list.Count > 0)
            {
                return list[System.Random.Shared.Next(list.Count)];
            }

            var array = source.ToArray();
            if (array.Length == 0)
            {
                throw new InvalidOperationException("Sequence is empty");
            }

            return array[System.Random.Shared.Next(array.Length)];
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
            return source.Shuffle().Take(count);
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
            ArgumentNullException.ThrowIfNull(source);
            return source.Reverse().Next(current, predicate);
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
            ArgumentNullException.ThrowIfNull(source);
            return source.Reverse().Next(predicate);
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
            ArgumentNullException.ThrowIfNull(source);
            return source.Reverse().Next(current);
        }

        /// <summary>
        /// The Random.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <returns>A random item of type <see cref="{T}"/> from <see cref="IEnumerable"/> itemCollection.</returns>
        public static T? Random<T>(this IEnumerable items)
        {
            ArgumentNullException.ThrowIfNull(items);
            var list = items.Cast<T>().ToList();
            var count = list.Count;
            if (count > 0)
            {
                return list[System.Random.Shared.Next(count)];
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
            return items.PickRandom();
        }

        /// <summary>
        /// The Randomize.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="target">The target<see cref="IEnumerable{t}"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> Randomize<T>(this IEnumerable<T> target)
        {
            return target.Shuffle();
        }

        /// <summary>
        /// Non-optimized method that shuffles the specified source.
        /// </summary>
        /// <typeparam name="T">Type of displayList shuffled.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>Returns the randomly shuffled IEnumerable<typeparamref name="T"/>.</returns>
        public static List<T> Shuffle<T>(this IEnumerable<T> source)
        {
            ArgumentNullException.ThrowIfNull(source);

            // Optimization: Switched to Fisher-Yates (O(n)) instead of RemoveAt (O(n^2))
            var list = source.ToList();
            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = System.Random.Shared.Next(n + 1);
                (list[k], list[n]) = (list[n], list[k]);
            }
            return list;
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
        /// Sorts IEnumerable by specified sort definition.
        /// </summary>
        /// <param name="items">The itemCollection<see cref="IEnumerable"/>.</param>
        /// <param name="sort">The sort<see cref="SortDefinition"/>.</param>
        /// <returns>The <see cref="IEnumerable"/>.</returns>
        public static IEnumerable<T> SortBy<T>(this IEnumerable<T> items, SortDefinition sort)
        {
            ArgumentNullException.ThrowIfNull(sort);

            if (string.IsNullOrEmpty(sort.PropertyName))
            {
                throw new ArgumentException("PropertyName cannot be null or empty.", nameof(sort));
            }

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
        public static IOrderedEnumerable<T> SortByExpression<T, TKey>(this IEnumerable<T> items, Func<T, TKey> keyExpression, SortDirection? sortDirection = SortDirection.Ascending)
        {
            switch (sortDirection)
            {
                case SortDirection.Ascending:
                    return items.OrderBy(keyExpression);

                case SortDirection.Descending:
                    return items.OrderByDescending(keyExpression);
                default:
                    throw new ArgumentException("Unknown SortDirection: " + sortDirection);
            }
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
                default:
                    break;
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

            // Re-using generic sort logic via reflection on first item
            if (list.Count == 0)
            {
                return list;
            }

            var item = list[0];
            var type = item.GetType();
            var propInfo = type.GetProperty(propertyName) ?? throw new ArgumentException($"Sorting failed because '{propertyName}' property does not exist in object of {type} type");

            return sortDirection == SortDirection.Ascending
                ? list.OrderBy(x => propInfo.GetValue(x, null))
                : list.OrderByDescending(x => propInfo.GetValue(x, null));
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
            if (list.Count == 0)
            {
                return list;
            }

            var item = list[0];
            var type = item.GetType();
            var p1 = type.GetProperty(propertyName1) ?? throw new ArgumentException($"Property {propertyName1} not found");
            var p2 = type.GetProperty(propertyName2) ?? throw new ArgumentException($"Property {propertyName2} not found");

            if (sortDirection == SortDirection.Ascending)
            {
                return list.OrderBy(x => p1.GetValue(x, null)).ThenBy(x => p2.GetValue(x, null));
            }
            else
            {
                return list.OrderByDescending(x => p1.GetValue(x, null)).ThenByDescending(x => p2.GetValue(x, null));
            }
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

            var item = items.FirstOrDefault();
            if (item == null)
            {
                return items.OrderBy(x => 0); // Empty list
            }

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
            if (string.IsNullOrEmpty(propertyName1) || string.IsNullOrEmpty(propertyName2))
            {
                throw new ArgumentException("Cannot sort by null or EmptyList property name");
            }

            var item = items.FirstOrDefault();
            if (item == null)
            {
                return items.OrderBy(x => 0);
            }

            var type = item.GetType();
            var propInfo1 = type.GetProperty(propertyName1) ?? throw new ArgumentException("Sorting failed because '" + propertyName1 + "' property " +
                                            "does not exist in an object of " + type + " type");
            var propInfo2 = type.GetProperty(propertyName2) ?? throw new ArgumentException("Sorting failed because '" + propertyName2 + "' property " +
                                            "does not exist in an object of " + type + " type");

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
            ArgumentNullException.ThrowIfNull(source);

            foreach (var item in source)
            {
                yield return item;
                if (predicate(item))
                {
                    yield break;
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
            return new ObservableCollection<TSource>(source ?? Enumerable.Empty<TSource>());
        }

        /// <summary>
        /// The ToCollectionAsync.
        /// </summary>
        /// <typeparam name="TSource">.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable{TSource}"/>.</param>
        /// <returns>The <see cref="Task{ObservableCollection{object}}"/>.</returns>
        public static Task<ObservableCollection<TSource>> ToCollectionAsync<TSource>(this IEnumerable<TSource> source)
        {
            return Task.FromResult(new ObservableCollection<TSource>(source ?? Enumerable.Empty<TSource>()));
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
            ArgumentNullException.ThrowIfNull(dataReader);

            List<string> csvRows = [];
            StringBuilder sb = new StringBuilder();

            if (includeHeaderAsFirstRow)
            {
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
                sb.Clear();
                for (int index = 0; index < dataReader.FieldCount; index++)
                {
                    if (!dataReader.IsDBNull(index))
                    {
                        string value = dataReader.GetValue(index).ToString() ?? "";
                        if (dataReader.GetFieldType(index) == typeof(string))
                        {
                            if (value.Contains('"'))
                            {
                                value = value.Replace("\"", "\"\"");
                            }

                            if (value.Contains(separator))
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
                csvRows.Add(sb.ToString());
            }

            dataReader.Close();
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
            if (instance == null)
            {
                return string.Empty;
            }

            return string.Join(separator, instance);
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
        public static IDictionary<TKey, TElement> ToDistinctDictionary<TSource, TKey, TElement>(
            this IEnumerable<TSource> source,
            Func<TSource, TKey> keySelector,
            Func<TSource, TElement> elementSelector)
                where TKey : notnull
        {
            ArgumentNullException.ThrowIfNull(source, "The 'source' cannot be null.");
            ArgumentNullException.ThrowIfNull(keySelector);
            ArgumentNullException.ThrowIfNull(elementSelector);

            var dictionary = new Dictionary<TKey, TElement>();

            foreach (TSource current in source)
            {
                // Optimization: using TryAdd or check helps avoid exceptions on duplicate keys, 
                // but standard dictionary[key] = val simply overwrites. 
                // The original method seemed to imply "Distinct" might mean first-win or last-win.
                // Original implementation: dictionary[keySelector(current)] = elementSelector(current); (Last wins)

                // If "ToDistinctDictionary" implies unique keys, we should check:
                var key = keySelector(current);
                if (!dictionary.ContainsKey(key))
                {
                    dictionary[key] = elementSelector(current);
                }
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
            ArgumentNullException.ThrowIfNull(source, "The 'source' cannot be null.");
            ArgumentNullException.ThrowIfNull(keySelector);

            var seenKeys = new HashSet<TKey>();

            foreach (TSource current in source)
            {
                if (seenKeys.Add(keySelector(current)))
                {
                    yield return current;
                }
            }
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
            ArgumentNullException.ThrowIfNull(source, "The 'source' cannot be null.");
            ArgumentNullException.ThrowIfNull(keySelector);
            ArgumentNullException.ThrowIfNull(elementSelector);

            var seenKeys = new HashSet<TKey>();

            foreach (TSource current in source)
            {
                if (seenKeys.Add(keySelector(current)))
                {
                    yield return elementSelector(current);
                }
            }
        }

        /// <summary>
        /// The ToList.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source<see cref="IEnumerable"/>.</param>
        /// <returns>The <see cref="List{T}"/>.</returns>
        public static List<T> ToList<T>(this IEnumerable source)
        {
            ArgumentNullException.ThrowIfNull(source, "The 'source' cannot be null.");

            return source.Cast<T>().ToList();
            // return source == null ? [] : new List<T>(source.Cast<T>());
        }

        /// <summary>
        /// Converts an <c>IEnumerable</c> to an observable source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The <see cref="ObservableCollection{T}"/>.</returns>
        public static ObservableCollection<T> ToObservableCollection<T>(this IEnumerable<T> source)
        {
            return new ObservableCollection<T>(source ?? Enumerable.Empty<T>());
        }

        /// <summary>
        /// Converts an <c>IEnumerable</c> to an observable source.
        /// </summary>
        /// <typeparam name="T">The type.</typeparam>
        /// <param name="source">The source.</param>
        /// <returns>The <see cref="ObservableCollection{T}"/>.</returns>
        public static ObservableCollection<T> ToObservableCollection<T>(this IReadOnlyList<T> source)
        {
            return new ObservableCollection<T>(source ?? Enumerable.Empty<T>());
        }

        #endregion
    }
}