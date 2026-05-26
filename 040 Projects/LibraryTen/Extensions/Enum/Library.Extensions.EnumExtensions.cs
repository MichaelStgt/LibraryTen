// <copyright file="LibraryTen.Extensions.EnumExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions
{
    // using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Reflection;
    using System.Runtime.Serialization;

    /// <summary>
    /// Defines the <see cref="EnumExtensions" />.
    /// See the original documentation:
    /// https://docs.microsoft.com/en-us/dotnet/api/system.enum.tryparse?view=netcore-3.1.
    /// </summary>
    public static class EnumExtensions
    {
        /// <summary>
        /// Converts to the enum.
        /// This is completely new to Replace the System.EnumExtensions.GetEnumValue(this string s, Type type)
        /// </summary>
        /// <param name="value">The value.</param>
        /// <param name="type">The type.</param>
        /// <returns>An object?</returns>
        public static object? ToEnum(this string value, Type type)
        {
            return Enum.Parse(type, value, true);
        }

        /// <summary>
        /// Converts to the enum.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="value">The integer value.</param>
        /// <exception cref="Exception"></exception>
        /// <returns>A <typeparamref name="T"/></returns>
        public static T ToEnum<T>(this int value)
            where T : struct, IConvertible
        {
            Type enumType = typeof(T);
            if (!enumType.IsEnum)
            {
                throw new Exception("<T> must be an Enumeration type.");
            }

            return (T)Enum.ToObject(enumType, value);
        }

        /// <summary>
        /// Get enum value.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="s">The S.</param>
        /// <param name="type">The type.</param>
        /// <returns>A T?</returns>
        public static object? ToEnum<T>(string s, Type type)
        {
            bool b = Enum.TryParse(type, s, true, out object? enumValue);

            if (b)
            {
                return enumValue;
            }

            return default(T);
        }

        /// <summary>
        /// Get enum value.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="s">The S.</param>
        /// <param name="type">The type.</param>
        /// <returns>A T?</returns>
        public static object? GetEnumValue<T>(string s, Type type)
        {
            bool b = Enum.TryParse(type, s, true, out object? enumValue);

            if (b)
            {
                return enumValue;
            }

            return default(T);
        }

        /// <summary>
        /// Get enum value.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="str">The str.</param>
        /// <exception cref="Exception"></exception>
        /// <returns>A <typeparamref name="T"/></returns>
        /// <code>
        /// <![CDATA[
        ///     enumValue = LibraryTen.Extensions.EnumExtensions.GetEnumValue<TransactionType>(r.Next(0, 1))
        /// ]]>
        /// </code>
        public static T GetEnumValue<T>(string str)
            where T : struct, IConvertible
        {
            Type enumType = typeof(T);

            if (!enumType.IsEnum)
            {
                throw new Exception("<T> must be an Enumeration type.");
            }

            return Enum.TryParse(str, true, out T val) ? val : default;
        }

        /// <summary>
        /// Get enum value.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="intValue">The integer value.</param>
        /// <exception cref="Exception"></exception>
        /// <returns>A <typeparamref name="T"/></returns>
        /// <code>
        /// <![CDATA[
        ///     enumValue = LibraryTen.Extensions.EnumExtensions.GetEnumValue<TransactionType>(r.Next(0, 1));
        /// ]]>
        /// </code>
        public static T GetEnumValue<T>(int intValue)
            where T : struct, IConvertible
        {
            Type enumType = typeof(T);

            if (!enumType.IsEnum)
            {
                throw new Exception("<T> must be an Enumeration type.");
            }

            return (T)Enum.ToObject(enumType, intValue);
        }

        /// <summary>
        /// Converts string to enum object
        /// </summary>
        /// <typeparam name="T">Type of enum</typeparam>
        /// <param name="value">String value to convert</param>
        /// <returns>A <typeparamref name="T"/>Returns enum object.</returns>
        /// <code>
        /// <![CDATA[
        ///     var myEnum = "Expenses".ToEnum<Status>();
        /// ]]>
        /// </code>
        public static T ToEnum<T>(this string value)
            where T : struct
        {
            return Enum.Parse<T>(value, true);

            // return (T)System.Enum.Parse(typeof(T), value, true);
        }

        #region NewMethods

        /// <summary>
        /// Convert list of Enums to a comma separated string.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="enumList">The enumList<see cref="IEnumerable{T}"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string EnumListToString<T>(IEnumerable<T> enumList)
        {
            var list = new List<string>();

            if (enumList != null && enumList.Any())
            {
                foreach (var enumItem in enumList)
                {
                    if (enumItem is Enum enumValue)
                    {
                        list.Add(EnumExtensions.ToSerializedString(enumValue));
                    }
                }
            }

            return string.Join(",", list);
        }

        /// <summary>
        /// Reads and uses the enum's <see cref="EnumMemberAttribute"/> for serialization.
        /// </summary>
        /// <param name="input">.</param>
        /// <returns>.</returns>
        public static string ToSerializedString(this Enum input)
        {
            string name = input.ToString();
            var info = input.GetType().GetTypeInfo().DeclaredMembers.Where(i => i.Name == name);

            if (info.Any())
            {
                var attribute = info.First().GetCustomAttribute<EnumMemberAttribute>();

                if (attribute != null)
                {
                    return attribute.Value!;
                }
            }

            return name.ToLower();
        }

        #endregion NewMethods

        #region Methods

        /// <summary>
        /// The EnumToCollection.
        /// </summary>
        /// <param name="t">The t <see cref="Type"/>.</param>
        /// <returns>
        /// <![CDATA[
        ///     ICollection{KeyValuePair{string, int}}
        /// ]]>
        /// </returns>
        /// <code>
        /// <![CDATA[
        ///     ICollection<KeyValuePair<string, int>> checkBox = typeof(IssueType).EnumToCollection();
        /// ]]>
        /// </code>
        public static ICollection<KeyValuePair<string, int>> EnumToCollection(this Type t)
        {
            if (t == null)
            {
                throw new NullReferenceException();
            }

            if (!t.IsEnum)
            {
                throw new InvalidCastException("object is not an Enum");
            }

            string[] names = Enum.GetNames(t);
            Array values = Enum.GetValues(t);
            ObservableCollection<KeyValuePair<string, int>> temp = new ObservableCollection<KeyValuePair<string, int>>();
            // var query = from i in Enumerable.Range(0, names.Length)
            //             select new KeyValuePair<string, int>(names[i], (int)values.GetValue(i));
            // Todo: Test this change:
            IEnumerable<KeyValuePair<string, int>> query = from i in Enumerable.Range(0, names.Length)
                                                           let valueObj = values.GetValue(i)
                                                           where valueObj != null
                                                           select new KeyValuePair<string, int>(names[i], value: (int)valueObj);
            foreach (var x in query)
            {
                temp.Add(x);
            }

            throw new NotImplementedException("Test this change:");

#pragma warning disable CS0162 // Unreachable code detected
            return temp;
#pragma warning restore CS0162 // Unreachable code detected

        }

        /// <summary>
        /// Converts Enumeration type into a dictionary of names and values.
        /// </summary>
        /// <param name="t">Enum type.</param>
        /// <returns>The <see cref="IDictionary{TKey, TValue}"/>.</returns>
        /// <code>
        /// <![CDATA[
        ///     IDictionary<string, int> checkBox = typeof(IssueType).EnumToDictionary();
        /// ]]>
        /// </code>
        public static IDictionary<string, int> EnumToDictionary(this Type t)
        {
            if (t == null)
            {
                throw new NullReferenceException();
            }

            if (!t.IsEnum)
            {
                throw new InvalidCastException("object is not an Enum");
            }

            string[] names = Enum.GetNames(t);
            Array values = Enum.GetValues(t);

            var query = from i in Enumerable.Range(0, names.Length)
                        let valueObj = values.GetValue(i)
                        where valueObj != null
                        select new
                        {
                            Key = names[i],
                            Value = (int)(valueObj ?? 0),
                        };

            return query.ToDictionary(k => k.Key, k => k.Value);
        }

        /// <summary>
        /// The EnumToList.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <returns>The <see cref="List{T}"/>.</returns>
        /// <code>
        /// <![CDATA[
        ///     List<IssueType> checkBox = LibraryTen.Extensions.EnumExtensions.EnumToList<IssueType>();
        /// ]]>
        /// </code>
        public static List<T> EnumToList<T>()
        {
            Type enumType = typeof(T);

            // Can't use type constraints on value types, so have to do check like this
            if (enumType.BaseType != typeof(Enum))
            {
                throw new ArgumentException("T must be of type System.Enum");
            }

            Array enumValArray = Enum.GetValues(enumType);

            List<T> enumValList = new List<T>(enumValArray.Length);

            foreach (int val in enumValArray)
            {
                enumValList.Add((T)Enum.Parse(enumType, val.ToString()));
            }

            return enumValList;
        }

        /// <summary>
        /// The GetDisplayAttributeDescription.
        /// </summary>
        /// <param name="value">The value<see cref="Enum"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string? GetDisplayAttributeDescription(this Enum value)
        {
            string? result = value.ToString();

            var fieldInfo = value.GetType().GetRuntimeField(value.ToString());
            if (fieldInfo != null)
            {
                DisplayAttribute? attribute = fieldInfo.GetCustomAttributes<DisplayAttribute>(false).SingleOrDefault();
                if (attribute != null)
                {
                    result = attribute.Description;
                }
            }

            return result;
        }

        /// <summary>
        /// The GetStringValue.
        /// Take care, this is not tested!!!!.
        /// </summary>
        /// <param name="value">The value<see cref="Enum"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string? GetStringValue(this Enum value)
        {
            string? stringValue = value.ToString();
            Type type = value.GetType();
            FieldInfo? fieldInfo = type.GetRuntimeField(value.ToString());
            if (fieldInfo != null)
            {
                Attribute[] attrs = fieldInfo.GetCustomAttributes(typeof(Attribute), false) as Attribute[] ?? Array.Empty<Attribute>();
                if (attrs.Length > 0)
                {
                    stringValue = attrs[0].ToString();
                }
            }
            return stringValue;
        }

        #endregion Methods
    }
}