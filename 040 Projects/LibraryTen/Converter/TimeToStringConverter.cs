// <copyright file="TimeToStringConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.Diagnostics;
    using System.Globalization;

    #region Enums

    /// <summary>
    /// Defines the TimePattern.
    /// </summary>
    public enum TimePattern
    {
        /// <summary>
        /// Defines the Unset.
        /// </summary>
        Unset,

        /// <summary>
        /// Defines the LongTimePattern.
        /// </summary>
        LongTimePattern,

        /// <summary>
        /// Defines the ShortTimePattern.
        /// </summary>
        ShortTimePattern,
    }

    #endregion

    /// <summary>
    /// Defines the <see cref="TimeToStringConverter" />.
    /// It's fail save no matter what kind of TimeFormat is set, even if the format set isn't a valid one.
    /// </summary>
    [AcceptEmptyServiceProvider]
    [ConverterInfo("TimeToString Converter", "A converter that can be bound to an TimeSpan and returns string depending on CultureInfo and/or TimeFormat.")]
    public class TimeToStringConverter : BaseConverterOneWay<TimeSpan?, string?>
    {
        #region Fields

        /// <summary>
        /// Defines the CultureInfoProperty.
        /// </summary>
        public static readonly BindableProperty CultureInfoProperty =
            BindableProperty.Create(
            nameof(CultureInfo),
            typeof(CultureInfo),
            typeof(TimeToStringConverter),
            defaultValue: default);

        /// <summary>
        /// Defines the TimeFormatProperty.
        /// </summary>
        public static readonly BindableProperty TimeFormatProperty =
            BindableProperty.Create(
            nameof(TimeFormat),
            typeof(string),
            typeof(TimeToStringConverter),
            defaultValue: default);

        /// <summary>
        /// Defines the TimePatternFormatProperty.
        /// </summary>
        public static readonly BindableProperty TimePatternFormatProperty =
            BindableProperty.Create(
            nameof(TimePatternFormat),
            typeof(TimePattern?),
            typeof(TimeToStringConverter),
            defaultValue: default);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the CultureInfo.
        /// </summary>
        public CultureInfo? CultureInfo
        {
            get
            {
                return (CultureInfo?)this.GetValue(CultureInfoProperty);
            }

            set
            {
                this.SetValue(CultureInfoProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the DefaultConvertReturnValue.
        /// </summary>
        public override string? DefaultConvertReturnValue { get; set; } = default;

        /// <summary>
        /// Gets or sets the TimeFormat.
        /// </summary>
        public string? TimeFormat
        {
            get
            {
                return (string?)this.GetValue(TimeFormatProperty);
            }

            set
            {
                this.SetValue(TimeFormatProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TimePatternFormat.
        /// </summary>
        public TimePattern? TimePatternFormat
        {
            get
            {
                return (TimePattern?)this.GetValue(TimePatternFormatProperty);
            }

            set
            {
                this.SetValue(TimePatternFormatProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Converts a <see cref="TimeSpan"/> to a string using CultureInfo and/or TimeFormat.
        /// </summary>
        /// <param name="value">The value<see cref="TimeSpan?"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo?"/>.</param>
        /// <returns>The <see cref="string?"/>.</returns>
        public override string? ConvertFrom(TimeSpan? value, CultureInfo? culture)
        {
            if (value is not TimeSpan time)
            {
                return this.DefaultConvertReturnValue;
            }

            CultureInfo ci = culture
                             ?? this.CultureInfo
                             ?? CultureInfo.CurrentCulture;

            if (string.IsNullOrEmpty(this.TimeFormat))
            {
                try
                {
                    DateTime anchor = DateTime.Today.Add(time);
                    string? format;

                    if (this.TimePatternFormat == default || this.TimePatternFormat == TimePattern.ShortTimePattern)
                    {
                        format = ci.DateTimeFormat.ShortTimePattern;
                    }
                    else
                    {
                        format = ci.DateTimeFormat.LongTimePattern;
                    }
                    //// this.TimePatternFormat == TimePatternFormat.ShortTimePattern ? ci.DateTimeFormat.ShortTimePattern : ci.DateTimeFormat.LongTimePattern;
                    string result = anchor.ToString(format, ci);

                    // string result = anchor.ToString(ci.DateTimeFormat.ShortTimePattern, ci);

                    // Debug.WriteLine(result);
                    return result;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[TimeToStringConverter] Error using ShortTimePattern: {ex}");
                    return this.DefaultConvertReturnValue;
                }
            }

            // If TimeFormat looks like a composite format string (e.g. "{0:hh\\:mm}")
            if (this.TimeFormat.Contains('{'))
            {
                try
                {
                    string fmt = this.TimeFormat;

                    // Your normalization (needed because of how you must write XAML)
                    fmt = fmt.Replace(@"\\", @"\").ToLower();

                    string result = string.Format(ci, fmt, time);
                    // Debug.WriteLine($"[TimeToStringConverter] Composite \"{fmt}\" -> \"{result}\"");
                    return result;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[TimeToStringConverter] Error in composite format \"{this.TimeFormat}\": {ex}");
                    return this.DefaultConvertReturnValue;
                }
            }

            // Otherwise treat TimeFormat as a DateTime pattern (e.g. "HH:mm", "t", "T")
            try
            {
                DateTime anchor = DateTime.Today.Add(time);
                string result = anchor.ToString(this.TimeFormat, ci);
                // Debug.WriteLine($"[TimeToStringConverter] Pattern \"{this.TimeFormat}\" -> \"{result}\"");
                return result;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[TimeToStringConverter] Error in DateTime pattern \"{this.TimeFormat}\": {ex}");
                return this.DefaultConvertReturnValue;
            }
        }

        #endregion
    }

}
