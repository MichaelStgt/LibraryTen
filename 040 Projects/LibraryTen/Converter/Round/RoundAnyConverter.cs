// <copyright file="RoundAnyConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.Globalization;
    using Microsoft.Maui.Controls;

    /// <summary>
    /// Rounds any numeric input to the requested number of decimal places and converts to the target type.
    /// Supports source types: string, int, long, float, double, decimal and nullable variants.
    /// The number of decimals can be supplied via the converter parameter (int or string) or via the DecimalPlaces property.
    /// </summary>
    [AcceptEmptyServiceProvider]
    [ContentProperty(nameof(DecimalPlaces))]
    [ConverterInfo("Round any converter", "A Converter to Round strings and number values.")]
    public sealed class RoundAnyConverter : BindableObject, IValueConverter
    {
        #region Fields

        /// <summary>
        /// Defines the DecimalsProperty.
        /// </summary>
        public static readonly BindableProperty DecimalsProperty = BindableProperty.Create(nameof(DecimalPlaces), typeof(int), typeof(RoundAnyConverter), 2);

        /// <summary>
        /// Defines the FillDecimalsProperty.
        /// </summary>
        public static readonly BindableProperty FillDecimalsProperty =
            BindableProperty.Create(
            nameof(FillDecimals),
            typeof(bool),
            typeof(RoundAnyConverter),
            defaultValue: default);

        /// <summary>
        /// Defines the StringFormatProperty.
        /// </summary>
        public static readonly BindableProperty StringFormatProperty =
            BindableProperty.Create(
            nameof(StringFormat),
            typeof(string),
            typeof(RoundAnyConverter),
            defaultValue: default);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the DecimalPlaces.
        /// </summary>
        public int DecimalPlaces
        {
            get => (int)this.GetValue(DecimalsProperty); set => this.SetValue(DecimalsProperty, value);
        }

        /// <summary>
        /// Gets or sets a value indicating whether FillDecimals.
        /// Gets or sets the FillDecimals.
        /// </summary>
        public bool FillDecimals
        {
            get
            {
                return (bool)this.GetValue(FillDecimalsProperty);
            }

            set
            {
                this.SetValue(FillDecimalsProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the StringFormat.
        /// </summary>
        public string StringFormat
        {
            get
            {
                return (string)this.GetValue(StringFormatProperty);
            }

            set
            {
                this.SetValue(StringFormatProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The Convert.
        /// </summary>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <param name="targetType">The targetType<see cref="Type"/>.</param>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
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
                decimals = GetDecimalsFromParameter(parameter) ?? this.DecimalPlaces;
            }
            catch
            {
                return Binding.DoNothing;
            }

            try
            {
                var dec = ConvertToDecimal(value, culture);
                var rounded = decimal.Round(dec, decimals);

                var actualTarget = Nullable.GetUnderlyingType(targetType) ?? targetType;
                if (actualTarget == typeof(string))
                {
                    if (this.StringFormat is not null)
                    {
                        return rounded.ToString(this.StringFormat, culture);
                    }

                    if (this.FillDecimals)
                    {
                        return rounded.ToString("F" + decimals, culture);
                    }
                    else
                    {
                        return rounded.ToString(culture);
                    }

                }

                return global::System.Convert.ChangeType(rounded, actualTarget, culture);
            }
            catch
            {
                return "Catched Error in the ConvertAnyConverter.ConvertFrom";
                // return Binding.DoNothing;
            }
        }

        /// <summary>
        /// The ConvertBack.
        /// </summary>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <param name="targetType">The targetType<see cref="Type"/>.</param>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            culture ??= CultureInfo.CurrentCulture;

            if (value is null)
            {
                return null;
            }

            try
            {
                // Convert back to the expected numeric type
                var dec = ConvertToDecimal(value, culture);
                var actualTarget = Nullable.GetUnderlyingType(targetType) ?? targetType;

                if (actualTarget == typeof(string))
                {
                    return dec.ToString(culture);
                }

                return global::System.Convert.ChangeType(dec, actualTarget, culture);
            }
            catch
            {
                return "Catched Error in the ConvertAnyConverter.ConvertBack";
                // return Binding.DoNothing;
            }
        }

        /// <summary>
        /// The ConvertToDecimal.
        /// </summary>
        /// <param name="value">The value<see cref="object"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="decimal"/>.</returns>
        static decimal ConvertToDecimal(object? value, CultureInfo culture)
        {
            if (value is decimal d)
            {
                return d;
            }

            if (value is double db)
            {
                return (decimal)db;
            }

            if (value is float f)
            {
                return (decimal)f;
            }

            if (value is long l)
            {
                return l;
            }

            if (value is int i)
            {
                return i;
            }

            if (value is short s)
            {
                return s;
            }

            if (value is byte b)
            {
                return b;
            }

            if (value is string str)
            {
                // First try parsing with the provided culture
                if (decimal.TryParse(str, NumberStyles.Number, culture, out var parsed))
                {
                    return parsed;
                }

                // Normalize decimal separator to invariant and remove group separators, then try parsing with invariant
                var normalized = NormalizeDecimalString(str, culture);
                if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out parsed))
                {
                    return parsed;
                }

                throw new FormatException("Cannot parse string to decimal.");
            }

            return global::System.Convert.ToDecimal(value, culture);
        }

        /// <summary>
        /// The GetDecimalsFromParameter.
        /// </summary>
        /// <param name="parameter">The parameter<see cref="object"/>.</param>
        /// <returns>The <see cref="int?"/>.</returns>
        static int? GetDecimalsFromParameter(object? parameter)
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

        /// <summary>
        /// The NormalizeDecimalString.
        /// </summary>
        /// <param name="s">The s<see cref="string"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        static string NormalizeDecimalString(string s, CultureInfo culture)
        {
            if (s is null)
            {
                return s!;
            }

            var inv = CultureInfo.InvariantCulture.NumberFormat.NumberDecimalSeparator;
            var cur = (culture ?? CultureInfo.CurrentCulture).NumberFormat.NumberDecimalSeparator;
            var groupCur = (culture ?? CultureInfo.CurrentCulture).NumberFormat.NumberGroupSeparator;

            // Replace current culture decimal separator with invariant decimal separator
            if (!string.IsNullOrEmpty(cur) && cur != inv)
            {
                s = s.Replace(cur, inv);
            }

            // Remove group separators for parsing with invariant
            if (!string.IsNullOrEmpty(groupCur))
            {
                s = s.Replace(groupCur, string.Empty);
            }

            // Also remove common group separators if present (comma or dot) but only if different from decimal
            if (inv == ".")
            {
                // If the string contains both comma and dot, assume the last one is decimal sep; remove other group separators
                if (s.Contains(',') && s.Contains('.'))
                {
                    // remove commas (group separators)
                    s = s.Replace(",", string.Empty);
                }
                else
                {
                    // if only commas present, treat comma as decimal separator
                    if (s.Contains(',') && !s.Contains('.'))
                    {
                        s = s.Replace(',', '.');
                    }
                }
            }

            return s;
        }

        #endregion
    }
}
