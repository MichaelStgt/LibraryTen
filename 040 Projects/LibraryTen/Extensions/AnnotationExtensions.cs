// <copyright file="AnnotationExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.ComponentModel;
    using System.Reflection;

    /// <summary>
    /// The annotation extensions.
    /// </summary>
    public static class AnnotationExtensions
    {
        /// <summary>
        /// The HasAttributes.
        /// </summary>
        /// <param name="pd">The pd<see cref="PropertyDescriptor"/>.</param>
        /// <param name="attributes">The attributes<see cref="Type"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool HasAttributes(this PropertyDescriptor pd, Type[]? attributes)
        {
            if (attributes == default || attributes.Length == 0)
            {
                return false;
            }

            IList<Attribute> x = pd.Attributes.ToList<Attribute>();

            foreach (Type type in attributes)
            {
                if (x.Any(a => a.GetType().Equals(type)))
                {
                    return true;
                }
            }

            return false;
        }

        #region Methods

        /// <summary>
        /// Has attribute.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="instance">The instance.</param>
        /// <param name="propertyName">The property name.</param>
        /// <returns>A bool</returns>
        public static bool HasAttribute<T>(this T instance, string propertyName)
        {
            if (instance == null || string.IsNullOrEmpty(propertyName))
            {
                return false;
            }

            PropertyInfo? pi = instance.GetType()
                .GetProperty(propertyName);

            bool hasAttribute = pi?
                .GetCustomAttributes(typeof(T), false)
                .Length != 0;

            return hasAttribute;
        }

        ///// <summary>
        ///// Get the has json ignore attribute.
        ///// </summary>
        ///// <typeparam name="T">.</typeparam>
        ///// <param name="instance">The instance.</param>
        ///// <param name="propertyName">The property name.</param>
        ///// <returns>A bool.</returns>
        // public static bool HasAttribute<T>(this T instance, string propertyName, Type attribute)
        // {
        //    PropertyInfo? pi = instance.GetType()
        //        .GetProperty(propertyName);

        //    bool hasAttribute = pi?
        //    .GetCustomAttributes(attribute, false)
        //    .Length != 0;

        //    return hasAttribute;
        // }

        /// <summary>
        /// The HasAttribute.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="instance">The instance<see cref="PropertyInfo"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool HasAttribute<T>(this PropertyInfo? instance)
        {
            bool hasAttribute = instance?
                .GetCustomAttributes(typeof(T), false)
                .Length != 0;
            // .Any();

            return hasAttribute;
        }

        /// <summary>
        /// The HasAttribute.
        /// </summary>
        /// <param name="instance">The instance<see cref="PropertyInfo"/>.</param>
        /// <param name="attribute">The attribute<see cref="Type"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool HasAttribute(this PropertyInfo? instance, Type attribute)
        {
            bool hasAttribute = instance?
                .GetCustomAttributes(attribute, false)
                .Length != 0;

            return hasAttribute;
        }

        #endregion
    }
}