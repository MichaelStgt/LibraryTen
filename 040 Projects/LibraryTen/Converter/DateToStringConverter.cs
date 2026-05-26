// <copyright file="DateToStringConverter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Converter
{
    using System;
    using System.Globalization;
    using System.Threading;

    /// <summary>
    /// Defines the <see cref="DateToStringConverter" />.
    /// </summary>
    [AcceptEmptyServiceProvider]
    [ConverterInfo("DateToString Converter", "A converter that can be bound to an DateTime and returns string depending on CultureInfo and/or DateFormat.")]
    public class DateToStringConverter : BaseConverterOneWay<DateTime?, string?>
    {
        #region Fields

        /// <summary>
        /// Defines the CultureInfoProperty.
        /// </summary>
        public static readonly BindableProperty CultureInfoProperty =
            BindableProperty.Create(
            nameof(CultureInfo),
            typeof(CultureInfo),
            typeof(DateToStringConverter),
            defaultValue: default);

        /// <summary>
        /// Defines the DateFormatProperty.
        /// </summary>
        public static readonly BindableProperty DateFormatProperty =
            BindableProperty.Create(
            nameof(DateFormat),
            typeof(string),
            typeof(DateToStringConverter),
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
        /// Gets or sets the DateFormat.
        /// </summary>
        public string? DateFormat
        {
            get
            {
                return (string?)this.GetValue(DateFormatProperty);
            }

            set
            {
                this.SetValue(DateFormatProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the DefaultConvertReturnValue.
        /// </summary>
        public override string? DefaultConvertReturnValue { get; set; } = default;

        #endregion

        #region Methods

        /// <summary>
        /// The ConvertFrom.
        /// </summary>
        /// <param name="value">The value<see cref="string"/>.</param>
        /// <param name="culture">The culture<see cref="CultureInfo"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public override string? ConvertFrom(DateTime? value, CultureInfo? culture)
        {
            // this is to check for null values
            if (value is DateTime dateTime)
            {
                string returnValue = string.Empty;

                if (this.DateFormat == string.Empty)
                {
                    DateTimeFormatInfo? dateTimeFormat =
                        this.CultureInfo == default
                            ? culture?.DateTimeFormat
                            : this.CultureInfo?.DateTimeFormat;
                    returnValue = dateTime.ToString(dateTimeFormat?.ShortDatePattern);
                }
                else
                {
                    returnValue = dateTime.ToString(this.DateFormat, Thread.CurrentThread.CurrentCulture);
                }

                return returnValue;
            }
            else
            {
                return this.DefaultConvertReturnValue;
            }
        }
        #endregion
    }
}
