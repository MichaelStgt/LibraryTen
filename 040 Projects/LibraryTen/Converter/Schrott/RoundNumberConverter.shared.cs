using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace LibraryTen.Converter
{
    /// <summary>
    /// Rounds numeric values to a specified number of decimal places and converts the result
    /// to the same type as the binding target. The number of decimals can be set via the
    /// <see cref="Decimals"/> bindable property or overridden at call time via the converter parameter.
    /// </summary>
    public sealed /*partial*/ class RoundNumberConverter : BindableObject, IValueConverter
    {
        /// <summary>
        /// Bindable property for the number of decimal places to round to.
        /// Defaults to 0.
        /// </summary>
        public static readonly BindableProperty DecimalsProperty =
            BindableProperty.Create(
                nameof(Decimals),
                typeof(int),
                typeof(RoundNumberConverter),
                0);

        /// <summary>
        /// Number of decimal places to round to. Can be overridden by the converter parameter.
        /// </summary>
        public int Decimals
        {
            get => (int)GetValue(DecimalsProperty);
            set => SetValue(DecimalsProperty, value);
        }

        /// <summary>
        /// Converts an input numeric value to the type expected by the binding target,
        /// rounding to the configured number of decimal places.
        /// </summary>
        /// <param name="value">Input value (any numeric type or string representing a number).</param>
        /// <param name="targetType">The target binding type (may be Nullable&lt;T&gt;).</param>
        /// <param name="parameter">Optional override for decimals (int or parseable string).</param>
        /// <param name="culture">Culture to use for parsing/formatting.</param>
        /// <returns>Value converted to <paramref name="targetType"/> rounded to the requested decimals, or <see cref="Binding.DoNothing"/> on failure.</returns>
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            culture ??= CultureInfo.CurrentCulture;

            if (value is null)
            {
                return null;
            }

            int decimals;
            try
            {
                decimals = GetDecimalsFromParameter(parameter) ?? Decimals;
            }
            catch
            {
                return Binding.DoNothing;
            }

            try
            {
                // Convert incoming value to decimal for accurate rounding
                var decValue = ConvertToDecimal(value, culture);
                var rounded = decimal.Round(decValue, decimals);

                // Handle target nullable types
                var actualTargetType = Nullable.GetUnderlyingType(targetType) ?? targetType;

                if (actualTargetType == typeof(string))
                {
                    // Use fixed-point formatting to guarantee the number of decimal places requested
                    var format = "F" + decimals;
                    return rounded.ToString(format, culture);
                }

                // Fully qualify System.Convert to avoid calling this class's Convert method
                var converted = global::System.Convert.ChangeType(rounded, actualTargetType, culture);
                return converted;
            }
            catch
            {
                return Binding.DoNothing;
            }
        }

        /// <summary>
        /// Converts back a target value into a numeric value (double) suitable for source binding.
        /// The returned value will be of type double if possible.
        /// </summary>
        /// <param name="value">Target value (any numeric type or string representing a number).</param>
        /// <param name="targetType">Ignored; included to match interface.</param>
        /// <param name="parameter">Optional override for decimals (not used for ConvertBack).</param>
        /// <param name="culture">Culture to use for parsing.</param>
        /// <returns>A numeric value (double) representing the input, or <see cref="Binding.DoNothing"/> on failure.</returns>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            culture ??= CultureInfo.CurrentCulture;

            if (value is null)
            {
                return null;
            }

            try
            {
                // Convert back to decimal first then to double to provide a common numeric type for source
                var decValue = ConvertToDecimal(value, culture);
                return global::System.Convert.ToDouble(decValue, culture);
            }
            catch
            {
                return Binding.DoNothing;
            }
        }

        static int? GetDecimalsFromParameter(object parameter)
        {
            if (parameter is null)
            {
                return null;
            }

            return parameter switch
            {
                int i => i,
                long l when l >= int.MinValue && l <= int.MaxValue => (int)l,
                string s when int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var invariant) => invariant,
                string s when int.TryParse(s, out var general) => general,
                _ => throw new ArgumentException("Parameter must be an integer number of decimals.", nameof(parameter))
            };
        }

        static decimal ConvertToDecimal(object value, CultureInfo culture)
        {
            // If the value is a string, try parsing with the provided culture then invariant as fallback
            if (value is string s)
            {
                if (decimal.TryParse(s, NumberStyles.Number, culture, out var parsed))
                {
                    return parsed;
                }

                // Try invariant as fallback
                if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out parsed))
                {
                    return parsed;
                }

                throw new FormatException("Cannot parse string to a number.");
            }

            // Fully qualify System.Convert to avoid ambiguity with this class's Convert method
            return global::System.Convert.ToDecimal(value, culture);
        }
    }
}