// <copyright file="GeneralRoundConverter3.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System.Globalization;

/// <summary>
/// A generalized RoundConverter that handles numeric rounding, smart string parsing, and formatting.
/// </summary>
[AcceptEmptyServiceProvider]
[ContentProperty(nameof(DecimalPlaces))]
[ConverterInfo("General Round Converter 3", "This is a TwoWay Converter can handle any type of Input and rounds the value with the given number of decimal plases.")]
public partial class GeneralRoundConverter3 : IValueConverter
{
    /// <summary>
    /// The number of fractional digits in the return value. Default is 2.
    /// </summary>
    public int DecimalPlaces { get; set; } = 2;

    /// <summary>
    /// If true, the output string will include thousands separators (e.g., "1,000.00").
    /// If false, it will be a raw number string (e.g., "1000.00").
    /// Default is false.
    /// </summary>
    public bool UseGroupSeparator { get; set; } = false;

    /// <summary>
    /// Value to return if the input is null.
    /// </summary>
    public object DefaultConvertReturnValue { get; set; } = 0.0d;

    /// <summary>
    /// ViewModel -> View (Display Logic)
    /// </summary>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null) {
            return this.DefaultConvertReturnValue;
        }

        int places = this.GetParameter(parameter);

        // 1. Calculate the rounded value as a decimal
        decimal roundedValue;
        try
        {
            roundedValue = System.Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            roundedValue = Math.Round(roundedValue, places);
        }
        catch
        {
            return this.DefaultConvertReturnValue;
        }

        // 2. Format based on TargetType

        // Scenario A: Binding to a Label (String output needed)
        if (targetType == typeof(string))
        {
            var usedCulture = culture ?? CultureInfo.CurrentCulture;

            // "N" format specifier adds group separators (1,234.56)
            // "F" format specifier is fixed point only (1234.56)
            string formatSpecifier = this.UseGroupSeparator ? "N" : "F";

            return roundedValue.ToString($"{formatSpecifier}{places}", usedCulture);
        }

        // Scenario B: Binding to another numeric control (e.g. ProgressBar, Slider)
        // We return the raw number, casting it to the target type.
        return this.ChangeType(roundedValue, targetType);
    }

    /// <summary>
    /// View -> ViewModel (Input Logic)
    /// </summary>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null || (value is string s && string.IsNullOrWhiteSpace(s))) {
            return 0;
        }

        int places = this.GetParameter(parameter);

        if (value is string inputString)
        {
            // "Smart Parse": Normalize input to Invariant "1234.56" format 
            // regardless of whether the user typed dots, commas, or thousands separators.
            var normalizedString = this.NormalizeInput(inputString);

            if (decimal.TryParse(normalizedString, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
            {
                var rounded = Math.Round(result, places);
                return this.ChangeType(rounded, targetType);
            }
        }

        // Fallback for non-string inputs (e.g. numeric bindings)
        try
        {
            var decimalVal = System.Convert.ToDecimal(value);
            var rounded = Math.Round(decimalVal, places);
            return this.ChangeType(rounded, targetType);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// Analyzes the string to detect intended decimal separators vs group separators.
    /// Converts everything to a plain "1234.56" format for safe parsing.
    /// </summary>
    private string NormalizeInput(string input)
    {
        string clean = input.Trim();

        // Detect mixed separators (e.g. "1,234.56" or "1.234,56")
        if (clean.Contains('.') && clean.Contains(','))
        {
            int lastDot = clean.LastIndexOf('.');
            int lastComma = clean.LastIndexOf(',');

            // Assume the LAST separator is the decimal separator.
            if (lastDot > lastComma)
            {
                // US Style (1,234.56) -> Strip commas
                return clean.Replace(",", "");
            }
            else
            {
                // EU Style (1.234,56) -> Strip dots, swap comma to dot
                return clean.Replace(".", "").Replace(",", ".");
            }
        }

        // Detect single separator ambiguity
        // If we only have commas (12,5), force to Dot for Invariant parsing.
        if (clean.Contains(',')) {
            return clean.Replace(',', '.');
        }

        // If we only have dots (12.5), keep as is.
        // Note: This logic purposefully ignores "1.234" (thousands only) ambiguity 
        // and treats it as "1.234" (small decimal), which is standard behavior for simple converters.
        return clean;
    }

    private object ChangeType(decimal value, Type targetType)
    {
        Type safeType = Nullable.GetUnderlyingType(targetType) ?? targetType;

        if (safeType == typeof(double)) {
            return (double)value;
        }

        if (safeType == typeof(float)) {
            return (float)value;
        }

        if (safeType == typeof(int)) {
            return (int)value;
        }

        if (safeType == typeof(long)) {
            return (long)value;
        }

        if (safeType == typeof(decimal)) {
            return value;
        }

        return value;
    }

    private int GetParameter(object? parameter)
    {
        if (parameter is int i) {
            return i;
        }

        if (parameter is string s && int.TryParse(s, out var result)) {
            return result;
        }

        return this.DecimalPlaces;
    }
}