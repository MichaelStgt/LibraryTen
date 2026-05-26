// <copyright file="Enum.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    /// <summary>
    /// Defines the <see cref="Enum{T}" />.
    /// This is a helper class cause C# does not allow to write Extension Methods
    /// for the <see cref="Enum"/> Type.
    /// </summary>
    /// <typeparam name="T">.</typeparam>
    [Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1618:Generic type parameters should be documented", Justification = "<Pending>")]
    public class Enum<T>
        where T
        : struct, IConvertible
    {
        #region Properties

        /// <summary>
        /// Gets the Count.
        /// </summary>
        public static int Count
        {
            get
            {
                if (!typeof(T).IsEnum)
                {
                    throw new ArgumentException("T must be an enumerated type");
                }

                return Enum.GetNames(typeof(T)).Length;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The ToValue.
        /// </summary>
        /// <param name="intValue">The intValue<see cref="int"/>.</param>
        /// <returns>The .</returns>
        public static T ToEnum(int intValue)
        {
            Type enumType = typeof(T);

            if (!enumType.IsEnum)
            {
                throw new Exception("<T> must be an Enumeration type.");
            }

            return (T)Enum.ToObject(enumType, intValue);
        }

        /// <summary>
        /// Converts to the enum.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>A T</returns>
        public static T ToEnum(string value)
        {
            if (value.Contains(","))
            {
                throw new InvalidOperationException(
                    $"{value} should not contain a \",\""
                );
            }

            return (T)Enum.Parse(typeof(T), value, true);
        }

        #endregion
    }
}