// <copyright file="DictionaryExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System.Collections.Generic
{
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Defines the <see cref="DictionaryExtensions" />.
    /// </summary>
    public static class DictionaryExtensions
    {
        #region Methods

        /// <summary>
        /// The ContainsKey.
        /// </summary>
        /// <typeparam name="TKey">.</typeparam>
        /// <typeparam name="TValue">.</typeparam>
        /// <param name="query">The query<see cref="IDictionary{TKey, object}"/>.</param>
        /// <param name="keys">The keys.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool ContainsKey<TKey, TValue>(this IDictionary<TKey, TValue?> query, TKey[] keys)
            where TKey : notnull
        {
            foreach (TKey key in keys)
            {
                if (query.ContainsKey(key))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// The TryGetValue.
        /// </summary>
        /// <typeparam name="TKey">.</typeparam>
        /// <typeparam name="TValue">.</typeparam>
        /// <param name="query">The query<see cref="IDictionary{TKey, object?}"/>.</param>
        /// <param name="keys">The keys<see cref="TKey[]"/>.</param>
        /// <param name="value">The value.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool TryGetValue<TKey, TValue>(this IDictionary<TKey, object?> query, TKey[] keys, [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
        {
            foreach (var key in keys)
            {
                if (query.ContainsKey(key))
                {
                    if (query[key] is TValue type)
                    {
                        value = type;
                        return true;
                    }
                }
            }

            value = default;
            return false;
        }

        /// <summary>
        /// The TryGetValue.
        /// </summary>
        /// <typeparam name="TKey">.</typeparam>
        /// <typeparam name="TValue">.</typeparam>
        /// <param name="query">The query<see cref="IDictionary{TKey, TValue}"/>.</param>
        /// <param name="keys">The keys<see cref="IEnumerable{TKey}"/>.</param>
        /// <param name="value">The value.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool TryGetValueX<TKey, TValue>(this IDictionary<TKey, TValue> query, IEnumerable<TKey> keys, [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
        {
            foreach (var key in keys)
            {
                // KeyValuePair<TKey, TValue> kvp = key;

                if (query.ContainsKey(key))
                {
                    value = query[key];
                    return true;
                }
            }

            value = default;
            //ref TValue valRef = ref FindValue(key);
            //if (!Unsafe.IsNullRef(ref valRef))
            //{
            //    value = valRef;
            //    return true;
            //}

            //value = default;
            return false;
        }

        /// <summary>
        /// The TryGetValue.
        /// </summary>
        /// <typeparam name="TKey">.</typeparam>
        /// <typeparam name="TValue">.</typeparam>
        /// <param name="query">The query<see cref="IDictionary{TKey, TValue}"/>.</param>
        /// <param name="keys">The keys<see cref="TKey[]"/>.</param>
        /// <param name="value">The value.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool TryGetValueX<TKey, TValue>(this IDictionary<TKey, TValue> query, TKey[] keys, [MaybeNullWhen(false)] out TValue value)
            where TKey : notnull
        {
            foreach (var key in keys)
            {
                if (query.ContainsKey(key))
                {
                    value = query[key];
                    return true;
                }
            }

            value = default;
            return false;
        }

        #endregion
    }
}
