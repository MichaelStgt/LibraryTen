// <copyright file="GeneralRoundConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System.Globalization;

/// <summary>
/// Converts a value (double, decimal, float, or string) to a rounded version of itself.
/// <para>
/// - Numeric types return a rounded number of the same type. <br/>
/// - Strings are normalized ('.' and ',' both accepted as decimal separators), rounded, and returned as strings.
/// </para>
/// </summary>
[AcceptEmptyServiceProvider]
[ContentProperty(nameof(DecimalPlaces))]
[ConverterInfo("General Round Converter", "This is a OneWay Converter can handle any type of Input and rounds the value with the given number of decimal plases.")]
public partial class GeneralRoundConverter : BaseConverterOneWay<object, object, object?>
{
    public GeneralRoundConverter()
    {
        var x = this.BindingContext;

    }
    /// <inheritdoc/>
    public override object DefaultConvertReturnValue { get; set; } = 0.0d;

    /// <summary>
    /// The number of fractional digits in the return value. 
    /// Can be overridden by the ConverterParameter.
    /// </summary>
    public int DecimalPlaces { get; set; } = 2;

    public override object ConvertFrom(object value, object? parameter = null, CultureInfo? culture = null)
    {
        if (value is null)
        {
            return this.DefaultConvertReturnValue;
        }

        int places = this.GetParameter(parameter);

        return value switch
        {
            // Floating point types
            double d => Math.Round(d, places),
            decimal dec => Math.Round(dec, places),
            float f => (float)Math.Round((double)f, places),

            // Integer types (Pass through)
            int i => i,
            long l => l,

            // String logic
            string s => this.RoundString(s, places, culture),

            // Fallback
            _ => throw new ArgumentException($"Type {value.GetType()} is not supported by GeneralRoundConverter.")
        };
    }

    private string RoundString(string input, int places, CultureInfo? culture)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return input;
        }

        // 1. Normalize: Replace comma with dot.
        // This ensures "12,5" becomes "12.5", making it compatible with InvariantCulture.
        // NOTE: This assumes the input does not contain thousands separators (e.g. "1,000.00").
        var normalizedInput = input.Replace(',', '.');

        // 2. Parse using InvariantCulture (which relies on '.')
        if (decimal.TryParse(normalizedInput, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
        {
            var rounded = Math.Round(result, places);

            // 3. Output: Format back using the UI culture (or system default) 
            // so the user sees the separator they expect (e.g. back to comma for German users).
            return rounded.ToString(culture ?? CultureInfo.CurrentCulture);
        }

        // Return original if parsing fails (e.g. user typed text)
        return input;
    }

    int GetParameter(object? parameter)
    {
        if (parameter is null)
        {
            return this.DecimalPlaces;
        }

        if (parameter is int i)
        {
            return i;
        }

        if (parameter is double d)
        {
            return (int)d;
        }

        if (parameter is string s && int.TryParse(s, out var result))
        {
            return result;
        }

        throw new ArgumentException("Parameter must be a valid integer for DecimalPlaces.", nameof(parameter));
    }
}