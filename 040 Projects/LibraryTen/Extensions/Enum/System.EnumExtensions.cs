// <copyright file="System.EnumExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    /// <summary>
    /// The enum extensions.
    /// </summary>
    [Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1649:File name should match first type name", Justification = "<Pending>")]
    public static partial class EnumExtensions
    {
        // public static object? GetEnumValue(this string s, Type type)
        // {
        //    bool b = Enum.TryParse(type, s, true, out object enumValue);
        //    if (b)
        //    {
        //        return enumValue;
        //    }
        //    return default;
        // }

        ///// <summary>
        ///// Enums from integer.
        ///// </summary>
        ///// <typeparam name="T"/>
        ///// <param name="e">The E.</param>
        ///// <param name="numericValue">The numeric value.</param>
        ///// <returns>An object</returns>
        // public static object EnumFromInt<T>(this Enum e, int numericValue)
        // {
        //    if (Enum.IsDefined(typeof(T), numericValue))
        //    {
        //        T boxedEnumValue = (T)Enum.ToObject(typeof(T), numericValue);
        //        return boxedEnumValue;
        //    }

        // return default(T);
        // }
    }
}