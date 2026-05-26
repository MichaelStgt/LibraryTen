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
    public class DateToStringConverter : IValueConverter, IMarkupExtension
    {
        #region Fields

        /// <summary>
        /// Defines the cultureInfo.
        /// </summary>
        private CultureInfo cultureInfo;

        /// <summary>
        /// Defines the dateFormat.
        /// </summary>
        private string dateFormat = string.Empty;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the DateFormat.
        /// </summary>
        public string DateFormat
        {
            get
            {
                return this.dateFormat;
            }
            set
            {
                this.dateFormat = value;
            }
        }

        /// <summary>
        /// Gets the CultureInfo.
        /// </summary>
        private CultureInfo CultureInfo
        {
            get
            {
                if (this.cultureInfo == null)
                {
                    this.cultureInfo = Thread.CurrentThread.CurrentUICulture;
                    // Thread.CurrentThread.CurrentUICulture = CultureInfo.CurrentUICulture;
                    // this.cultureInfo = new CultureInfo(Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName);
                }

                return this.cultureInfo;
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
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is DateTime dateTime)
            {
                // DateTime dateTime = (DateTime)value;

                // DateTime dateTime = DateTime.MinValue + timeSpan;

                //// acknowledgement: based on some code from
                //// http://stackoverflow.com/questions/1292246/why-doesnt-datetime-toshorttimestring-respect-the-short-time-format-in-regio
                string returnValue = string.Empty;

                if (this.DateFormat == string.Empty)
                {
                    DateTimeFormatInfo dateTimeFormat = this.CultureInfo.DateTimeFormat;
                    returnValue = dateTime.ToString(dateTimeFormat.ShortDatePattern);
                }
                else
                {
                    DateTimeFormatInfo dateTimeFormat = this.CultureInfo.DateTimeFormat;
                    returnValue = dateTime.ToString(dateTimeFormat.ShortDatePattern);
                    var x = Thread.CurrentThread.CurrentUICulture;
                    var y = Thread.CurrentThread.CurrentCulture;
                    returnValue = dateTime.ToString(this.DateFormat);
                }

                return returnValue;
            }
            else if (value is DateTimeOffset dateTimeOffset)
            {
                DateTimeFormatInfo dateTimeFormat = this.CultureInfo.DateTimeFormat;
                return dateTimeOffset.ToString(dateTimeFormat.ShortDatePattern);
            }
            else
            {
                return null;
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
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return value;
        }

        /// <summary>
        /// The ProvideValue.
        /// </summary>
        /// <param name="serviceProvider">The serviceProvider<see cref="IServiceProvider"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        public object ProvideValue(IServiceProvider serviceProvider)
        {
            return this;
        }

        #endregion
    }
}