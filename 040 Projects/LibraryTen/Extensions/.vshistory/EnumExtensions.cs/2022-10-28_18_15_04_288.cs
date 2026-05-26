// <copyright file="EnumExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2022.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Extensions
{
    using System;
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
                    list.Add(EnumExtensions.ToSerializedString(enumItem as Enum));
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
                    return attribute.Value;
                }
            }

            return name.ToLower();
        }

        #endregion NewMethods

        #region Methods

        /// <summary>
        /// The EnumToCollection.
        /// </summary>
        /// <code>
        /// ICollection<KeyValuePair<string, int>> x = typeof(IssueType).EnumToCollection();.
        /// </code>
        /// <param name="t">The t<see cref="Type"/>.</param>
        /// <returns>The <see cref="ICollection{KeyValuePair{string, int}}"/>.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1615:Element return value should be documented", Justification = "<Pending>")]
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
            //var query = from i in Enumerable.Range(0, names.Length)
            //            select new KeyValuePair<string, int>(names[i], (int)values.GetValue(i));
            throw new NotImplementedException("Test this change:");
            IEnumerable<KeyValuePair<string, int>> query = from i in Enumerable.Range(0, names.Length)
                                                           select new KeyValuePair<string, int>(names[i], value: (int)values.GetValue(i));
            foreach (var x in query)
            {
                temp.Add(x);
            }

            return temp;
        }

        /// <summary>
        /// Converts Enumeration type into a dictionary of names and values.
        /// </summary>
        /// <code>
        /// IDictionary<string, int> x = typeof(IssueType).EnumToDictionary();.
        /// </code>
        /// <param name="t">Enum type.</param>
        /// <returns>The <see cref="IDictionary{string, int}"/>.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1615:Element return value should be documented", Justification = "<Pending>")]
        public static IDictionary<string, int> EnumToDictionary(this Type t)
        {
            if (t == null)
            {
                throw new NullReferenceException();
            }

            if (!t.IsEnum)
            {
                throw new InvalidCastException("object is not an Enumeration");
            }

            string[] names = Enum.GetNames(t);
            Array values = Enum.GetValues(t);

            var query = from i in Enumerable.Range(0, names.Length)
                        select new
                        {
                            Key = names[i],
                            Value = (int)values.GetValue(i),
                        };

            return query.ToDictionary(k => k.Key, k => k.Value);
        }

        /// <summary>
        /// The EnumToList.
        /// </summary>
        /// <code>
        /// List<IssueType> x = Library.Extensions.EnumExtensions.EnumToList<IssueType>();
        /// </code>
        /// <typeparam name="T">.</typeparam>
        /// <returns>The <see cref="List{T}"/>.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1615:Element return value should be documented", Justification = "<Pending>")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1618:Generic type parameters should be documented", Justification = "<Pending>")]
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
        public static string GetDisplayAttributeDescription(this Enum value)
        {
            string result = value.ToString();

            DisplayAttribute attribute = value.GetType().GetRuntimeField(value.ToString()).GetCustomAttributes<DisplayAttribute>(false).SingleOrDefault();

            if (attribute != null)
            {
                result = attribute.Description;
            }

            return result;
        }

        /// <summary>
        /// The GetStringValue.
        /// Take care, this is not tested!!!!.
        /// </summary>
        /// <param name="value">The value<see cref="Enum"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string GetStringValue(this Enum value)
        {
            string stringValue = value.ToString();
            Type type = value.GetType();
            FieldInfo fieldInfo = type.GetRuntimeField(value.ToString());
            Attribute[] attrs = fieldInfo.
                GetCustomAttributes(typeof(Attribute), false) as Attribute[];

            if (attrs.Length > 0)
            {
                stringValue = attrs[0].ToString();
            }

            return stringValue;
        }

        #endregion Methods
    }
}