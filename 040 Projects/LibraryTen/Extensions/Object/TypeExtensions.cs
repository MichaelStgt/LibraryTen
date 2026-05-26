// <copyright file="TypeExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    /// <summary>
    /// Defines the <see cref="TypeExtensions" />.
    /// </summary>
    public static class TypeExtensions
    {
        #region Methods

        /// <summary>
        /// The GetAllDeclaredProperties.
        /// </summary>
        /// <param name="type">The type<see cref="Type"/>.</param>
        /// <returns>The <see cref="IEnumerable{PropertyInfo}"/>.</returns>
        public static IEnumerable<PropertyInfo> GetAllDeclaredProperties(this Type type)
        {
            // .NET Core did not add Type.GetProperties until 1.5, so we need a recursive function
            // to return a list of this properties DeclareProperties, and its base type's DeclaredProperties.

            var info = type.GetTypeInfo();
            var props = info.DeclaredProperties.ToList();

            if (info.BaseType != null)
            {
                props.AddRange(info.BaseType.GetAllDeclaredProperties());
            }

            return props;
        }

        #endregion Methods
    }
}