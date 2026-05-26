// <copyright file="RoundConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System.Globalization;

/// <summary>
/// Converts <see cref="double"/> to <see cref="int"/> and vice versa.
/// </summary>
[AcceptEmptyServiceProvider]
[ContentProperty(nameof(DecimalPlaces))]
[ConverterInfo("Rounding converters", "Different Converter to Round double values.")]
[Obsolete("This converter can only convert double values, so use one of the other Round Converters")]
public partial class RoundConverter : BaseConverterOneWay<double, double, object?>
{
    /// <inheritdoc/>
    public override double DefaultConvertReturnValue { get; set; } = 0;

    /// <summary>
    /// Multiplier / Denominator (Equals 1 by default).
    /// </summary>
    public int DecimalPlaces { get; set; } = 2;

    /// <summary>
    /// Converts <see cref="double"/> to <see cref="int"/>.
    /// </summary>
    /// <param name="value"><see cref="double"/> value.</param>
    /// <param name="parameter">Multiplier (Equals 1 by default).</param>
    /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
    /// <returns><see cref="int"/> value.</returns>
    public override double ConvertFrom(double value, object? parameter = null, CultureInfo? culture = null)
    {
        return Math.Round(value, (int)this.GetParameter(parameter));
    }

    int GetParameter(object? parameter)
    {
        if (parameter is null)
        {
            return this.DecimalPlaces;
        }

        if (parameter is double d)
        {
            return (int)d;
        }

        if (parameter is int i)
        {
            return i;
        }

        if (parameter is string s)
        {
            if (int.TryParse(s, out var result))
            {
                return result;
            }

            throw new ArgumentException("Cannot parse number from the string.", nameof(parameter));
        }

        throw new ArgumentException("Parameter must be a valid number.");
    }
}