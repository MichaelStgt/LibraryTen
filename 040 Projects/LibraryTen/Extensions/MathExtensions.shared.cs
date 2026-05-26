// <copyright file="MathExtensions.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Extensions;
/// <summary>
/// Extension methods to help with Math.
/// </summary>
public static class MathExtensions
{
    /// <summary>
    /// The SwissRounding.
    /// https://www.csrheintal.ch/pc-tipps/excel-tipps/5er-rundung-in-excel.php
    /// or
    /// ..\020 Documents\Computerschule Rheintal 5er Rundung in Excel.docx
    /// </summary>
    /// <param name="value">The value<see cref="double"/>.</param>
    /// <returns>The <see cref="int"/>.</returns>
    public static double SwissRound(this double value, double minValue, int decimalPlaces = 0)
    {
        double result = 0;

        if (value < 1)
        {
            result = Math.Round(value * (100 * minValue), 0) / (100 / minValue);
        }
        else
        {
            result = Math.Round(value / minValue, 0) * minValue;
        }

        return Math.Round(result, minValue.DecimalDigits());
    }

    #region Obsolete

    /// <summary>
    /// The ThrowMinMaxException.
    /// </summary>
    /// <param name="value">The value<see cref="float"/>.</param>
    /// <param name="min">The min.</param>
    /// <param name="max">The max.</param>
    [Obsolete("Use the typed Function Clamp<Type>")]
    public static void Clamp(this float value, float min, float max)
    {
        if (min > max)
        {
            ExceptionExtensions.ThrowMinMaxException(min, max);
        }

        if (value < min)
        {
            value = min;
        }
        else if (value > max)
        {
            value = max;
        }
    }
    #endregion Obsolete

    /// <summary>
    /// The Round.
    /// </summary>
    /// <param name="source">The value<see cref="double"/>.</param>
    /// <returns>The <see cref="int"/>.</returns>
    [Obsolete("Use Double.Round() instead")]
    public static double Round(this double source, int digits)
    {
        var result = Math.Round(source, digits);
        return result;
    }

    /// <summary>
    ///   Limit a value to a certain range. When the value is smaller/bigger than the range, snap it to the range border.
    /// </summary>
    /// <typeparam name = "T">The type of the value to limit.</typeparam>
    /// <param name = "source">The source for this extension method.</param>
    /// <param name = "start">The start of the interval, included in the interval.</param>
    /// <param name = "end">The end of the interval, included in the interval.</param>
    /// <returns>A value that is either the value it self or the min/max of the value</returns>
    public static T Clamp<T>(this T source, T start, T end)
        where T : IComparable
    {
        bool isReversed = start.CompareTo(end) > 0;

        T smallest = isReversed ? end : start;
        T biggest = isReversed ? start : end;

        return source.CompareTo(smallest) < 0
            ? smallest
            : source.CompareTo(biggest) > 0
                ? biggest
                : source;
    }

    /// <summary>
    /// Check if the value is zero or NaN.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>A bool</returns>
    public static bool IsZeroOrNaN(this double value)
    {
        return value == 0 || double.IsNaN(value);
    }

    /// <summary>
    /// Check if the value is zero or NaN.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>A bool</returns>
    public static bool IsZeroOrNaN(this float value)
    {
        return value == 0 || double.IsNaN(value);
    }
}