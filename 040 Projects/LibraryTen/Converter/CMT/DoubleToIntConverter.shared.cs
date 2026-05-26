// <copyright file="DoubleToIntConverter.shared.cs" company="Behr, Michael">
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
[ContentProperty(nameof(Ratio)), AcceptEmptyServiceProvider]
[ConverterInfo("Double to Integer", "A converter that allows users to convert an incoming double value to an int.")]
public partial class DoubleToIntConverter : BaseConverter<double, int, object?>
{
    public override int DefaultConvertReturnValue { get; set; } = 0;

    public override double DefaultConvertBackReturnValue { get; set; } = 0.0d;

    /// <summary>
    /// Multiplier / Denominator (Equals 1 by default).
    /// </summary>
    public double Ratio { get; set; } = 1;

    /// <summary>
    /// Converts <see cref="double"/> to <see cref="int"/>.
    /// </summary>
    /// <param name="value"><see cref="double"/> value.</param>
    /// <param name="parameter">Multiplier (Equals 1 by default).</param>
    /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
    /// <returns><see cref="int"/> value.</returns>
    public override int ConvertFrom(double value, object? parameter = null, CultureInfo? culture = null)
    {
        return (int)Math.Round(value * this.GetParameter(parameter));
    }

    /// <summary>
    /// Converts back <see cref="int"/> to <see cref="double"/>.
    /// </summary>
    /// <param name="value">Integer value.</param>
    /// <param name="parameter">Denominator (Equals 1 by default).</param>
    /// <param name="culture">The culture to use in the converter. This is not implemented.</param>
    /// <returns><see cref="double"/> value.</returns>
    public override double ConvertBackTo(int value, object? parameter = null, CultureInfo? culture = null)
    {
        return value / this.GetParameter(parameter);
    }

    double GetParameter(object? parameter)
    {
        return parameter switch
        {
            null => this.Ratio,
            double d => d,
            int i => i,
            string s => double.TryParse(s, out var result) ? result : throw new ArgumentException("Cannot parse number from the string.", nameof(parameter)),
            _ => throw new ArgumentException("Parameter must be a valid number.")
        };
    }
}