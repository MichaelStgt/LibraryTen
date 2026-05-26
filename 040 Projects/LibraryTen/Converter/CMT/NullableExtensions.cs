// <copyright file="NullableExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions;

static class NullableExtensions
{
    public static bool IsNullable(this Type type)
    {
        if (!type.IsValueType)
        {
            return true; // ref-type
        }

        if (Nullable.GetUnderlyingType(type) is not null)
        {
            return true; // Nullable<T>
        }

        return false; // value-type
    }
}