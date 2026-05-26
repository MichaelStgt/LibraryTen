using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace LibraryTen.Converter
{
    /// <summary>
    /// Converts between a scaled integral value (long) and a textual/decimal representation.
    /// Use when the source stores values as a long that represents the value multiplied by 10^DecimalPlaces.
    /// Example: DecimalPlaces=2 -> stored long 230 represents 2.30
    /// Bind the Entry.Text TwoWay with this converter so user input with decimals is converted back to the scaled long.
    /// </summary>
    public sealed class ScaledLongConverter : BindableObject, IValueConverter
    {
        public static readonly BindableProperty DecimalsProperty =
            BindableProperty.Create(nameof(Decimals), typeof(int), typeof(ScaledLongConverter), 0);

        public int Decimals
        {
            get => (int)GetValue(DecimalsProperty);
            set => SetValue(DecimalsProperty, value);
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            culture ??= CultureInfo.CurrentCulture;

            var decimals = GetDecimals(parameter) ?? Decimals;
            var factor = GetScaleFactor(decimals);

            if (value is null)
                return null;

            try
            {
                // If incoming is already a string, try to normalize/format it
                if (value is string s)
                {
                    if (!TryParseDecimal(s, culture, out var parsed))
                        return Binding.DoNothing;

                    var rounded = decimal.Round(parsed, decimals);

                    var actualTargetType = Nullable.GetUnderlyingType(targetType) ?? targetType;
                    if (actualTargetType == typeof(string))
                    {
                        return rounded.ToString("F" + decimals, culture);
                    }

                    // Change to numeric types if requested
                    var converted = global::System.Convert.ChangeType(rounded, actualTargetType, culture);
                    return converted;
                }

                // If incoming is numeric, convert to decimal, then format or change type
                var decValue = global::System.Convert.ToDecimal(value, culture);
                var scaledValue = decValue / factor; // decValue already represents logical value * factor? handle both cases below

                // If the source is an integer type we expect it to be the stored scaled long
                if (value is long || value is int || value is short || value is byte || value is ulong)
                {
                    // treat as scaled integer: storedLong / factor -> logical value
                    var stored = global::System.Convert.ToDecimal(value, culture);
                    var logical = stored / factor;
                    var actualTargetType = Nullable.GetUnderlyingType(targetType) ?? targetType;

                    if (actualTargetType == typeof(string))
                        return decimal.Round(logical, decimals).ToString("F" + decimals, culture);

                    var converted = global::System.Convert.ChangeType(decimal.Round(logical, decimals), actualTargetType, culture);
                    return converted;
                }

                // For other numeric types (double/decimal) treat them as logical values
                var roundedOther = decimal.Round(decValue, decimals);
                var actualTarget = Nullable.GetUnderlyingType(targetType) ?? targetType;
                if (actualTarget == typeof(string))
                    return roundedOther.ToString("F" + decimals, culture);

                return global::System.Convert.ChangeType(roundedOther, actualTarget, culture);
            }
            catch
            {
                return Binding.DoNothing;
            }
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            culture ??= CultureInfo.CurrentCulture;

            var decimals = GetDecimals(parameter) ?? Decimals;
            var factor = GetScaleFactor(decimals);

            if (value is null)
                return null;

            try
            {
                decimal parsed;
                if (value is string s)
                {
                    if (!TryParseDecimal(s, culture, out parsed))
                        return Binding.DoNothing;
                }
                else
                {
                    parsed = global::System.Convert.ToDecimal(value, culture);
                }

                // Multiply logical value by scale factor and round to integer
                var scaled = decimal.Round(parsed * factor, 0);

                // Return the appropriate integral type requested by targetType
                var actualTarget = Nullable.GetUnderlyingType(targetType) ?? targetType;
                if (actualTarget == typeof(long))
                {
                    return global::System.Convert.ToInt64(scaled, culture);
                }

                if (actualTarget == typeof(int))
                {
                    return global::System.Convert.ToInt32(scaled, culture);
                }

                // default to long for integral storage
                return global::System.Convert.ToInt64(scaled, culture);
            }
            catch
            {
                return Binding.DoNothing;
            }
        }

        static int? GetDecimals(object? parameter)
        {
            if (parameter is null)
                return null;

            return parameter switch
            {
                int i => i,
                long l when l >= int.MinValue && l <= int.MaxValue => (int)l,
                string s when int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var invariant) => invariant,
                string s when int.TryParse(s, out var general) => general,
                _ => throw new ArgumentException("Parameter must be an integer number of decimals.", nameof(parameter))
            };
        }

        static decimal GetScaleFactor(int decimals)
        {
            if (decimals <= 0)
                return 1m;

            decimal f = 1m;
            for (var i = 0; i < decimals; i++)
                f *= 10m;
            return f;
        }

        static bool TryParseDecimal(string s, CultureInfo culture, out decimal result)
        {
            if (decimal.TryParse(s, NumberStyles.Number, culture, out result))
                return true;

            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out result))
                return true;

            result = 0m;
            return false;
        }
    }
}
