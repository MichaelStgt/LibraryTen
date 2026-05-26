// <copyright file="GeneralRoundConverter2.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter;

using System.Globalization;

/// <summary>
/// A generalized RoundConverter that handles any input type and respects the TargetType.
/// <para>
/// - Convert (Source -> View): Rounds numbers. If Target is String, formats it.
/// - ConvertBack (View -> Source): "Smart Parses" string inputs (handling '.' vs ',') 
///   and returns a valid numeric type (decimal/double) so ViewModel bindings don't break.
/// </para>
/// </summary>
[AcceptEmptyServiceProvider]
[ContentProperty(nameof(DecimalPlaces))]
[ConverterInfo("General Round Converter 2", "This is a TwoWay Converter can handle any type of Input and rounds the value with the given number of decimal plases.")]
public partial class GeneralRoundConverter2 : IValueConverter
{
    public int DecimalPlaces { get; set; } = 2;

    public object DefaultConvertReturnValue { get; set; } = 0.0d;

    /// <summary>
    /// Handles ViewModel -> View (Display)
    /// </summary>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null) {
            return this.DefaultConvertReturnValue;
        }

        int places = this.GetParameter(parameter);

        // 1. Calculate the rounded value
        decimal roundedValue;
        try
        {
            // Convert any input number to decimal for processing
            roundedValue = System.Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            roundedValue = Math.Round(roundedValue, places);
        }
        catch
        {
            return this.DefaultConvertReturnValue;
        }

        // 2. Return based on what the View expects (TargetType)

        // If the View expects a String (e.g. Label.Text), format it nicely.
        if (targetType == typeof(string))
        {
            return roundedValue.ToString($"N{places}", culture ?? CultureInfo.CurrentCulture);
        }

        // If the View expects a Number (e.g. Entry bound to a Double), return the number.
        // We try to convert the decimal back to the specific numeric type requested.
        return this.ChangeType(roundedValue, targetType);
    }

    /// <summary>
    /// Handles View -> ViewModel (User Input)
    /// </summary>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // If value is null or empty string, decide what to return (usually 0 or null)
        if (value is null || (value is string s && string.IsNullOrWhiteSpace(s))) {
            return 0;
        }

        int places = this.GetParameter(parameter);

        if (value is string inputString)
        {
            // --- SMART PARSING LOGIC ---
            // The user might type "12.5" or "12,5". Both should be treated as 12.5.
            // We normalize the string to invariant format before parsing.

            var normalizedString = this.NormalizeInput(inputString);

            if (decimal.TryParse(normalizedString, NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
            {
                var rounded = Math.Round(result, places);

                // CRITICAL: Return a Number, not a String.
                // The ViewModel expects 'decimal' or 'double', not 'string'.
                return this.ChangeType(rounded, targetType);
            }
        }

        // Fallback: If it's already a number, just round it.
        try
        {
            var decimalVal = System.Convert.ToDecimal(value);
            var rounded = Math.Round(decimalVal, places);
            return this.ChangeType(rounded, targetType);
        }
        catch
        {
            return 0; // Or throw, depending on preference
        }
    }

    /// <summary>
    /// Heuristic to handle Dot vs Comma confusion (e.g. German user typing '.' for decimal).
    /// </summary>
    private string NormalizeInput(string input)
    {
        string clean = input.Trim();

        // If the string has BOTH '.' and ',', we assume standard locale logic applies 
        // (e.g. 1,234.56 or 1.234,56). We don't touch it, let TryParse handle it if possible, 
        // or simplistic logic: remove the 'thousands' separator.
        if (clean.Contains('.') && clean.Contains(','))
        {
            int lastDot = clean.LastIndexOf('.');
            int lastComma = clean.LastIndexOf(',');

            // If Dot is last (1,234.56), remove commas.
            if (lastDot > lastComma) {
                return clean.Replace(",", "");
            }

            // If Comma is last (1.234,56), remove dots, replace comma with dot.
            return clean.Replace(".", "").Replace(",", ".");
        }

        // If ONLY Comma (12,5), replace with Dot -> 12.5 (Invariant)
        if (clean.Contains(',')) {
            return clean.Replace(',', '.');
        }

        // If ONLY Dot (12.5), keep as is -> 12.5 (Invariant)
        return clean;
    }

    /// <summary>
    /// Helper to cast the decimal back to the ViewModel's expected type (double, float, etc).
    /// </summary>
    private object ChangeType(decimal value, Type targetType)
    {
        // Handle Nullable types (e.g. decimal?)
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

        // Fallback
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