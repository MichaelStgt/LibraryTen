// <copyright file="DateTimeFormats.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Defines the <see cref="DateTimeFormats" />.
    /// </summary>
    public class DateTimeFormats
    {
        #region Fields

        /// <summary>
        /// Defines the current.
        /// </summary>
        private static DateTimeFormats? current;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="DateTimeFormats"/> class.
        /// </summary>
        public DateTimeFormats()
        {
            DateTimeFormatList = new List<DateTimeFormat>()
            {
                new DateTimeFormat("d", "Short date pattern", "The short date (\"d\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 (en-US)"),
                new DateTimeFormat("D", "Long date pattern", "The long date (\"D\") format specifier", "Monday, June 15, 2009 (en-US)"),
                new DateTimeFormat("f", "Full date/time pattern (short time)", "The short date (\"d\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 (en-US)"),
                new DateTimeFormat("F", "Full date/time pattern (long time)", string.Empty, "2009-06-15T13:45:30 -> Monday, June 15, 2009 1:45:30 PM (en-US)"),
                new DateTimeFormat("g", "General date/time pattern (short time)", "The general date short time (\"g\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 1:45 PM (en-US)"),
                new DateTimeFormat("G", "General date/time pattern (long time)", "The general date long time (\"G\") format specifier", "2009-06-15T13:45:30 -> 6/15/2009 1:45:30 PM (en-US)"),
                new DateTimeFormat("m", "Month/day pattern", "The month (\"M\", \"m\") format specifier", "2009-06-15T13:45:30 -> June 15 (en-US)"),
                new DateTimeFormat("M", "Month/day pattern", "The month (\"M\", \"m\") format specifier", "2009-06-15T13:45:30 -> June 15 (en-US)"),
                new DateTimeFormat("o", "round-trip date/time pattern", "The round-trip (\"O\", \"o\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) --> 2009-06-15T13:45:30.0000000-07:00"),
                new DateTimeFormat("O", "round-trip date/time pattern", "The round-trip (\"O\", \"o\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) --> 2009-06-15T13:45:30.0000000-07:00"),
                new DateTimeFormat("r", "RFC1123 pattern", "The RFC1123 (\"R\", \"r\") format specifier", "2009-06-15T13:45:30 -> Mon, 15 Jun 2009 20:45:30 GMT"),
                new DateTimeFormat("R", "RFC1123 pattern", "The RFC1123 (\"R\", \"r\") format specifier", "2009-06-15T13:45:30 -> Mon, 15 Jun 2009 20:45:30 GMT"),
                new DateTimeFormat("s", "Sortable date/time pattern", "The sortable (\"s\") format specifier", "2009-06-15T13:45:30 (DateTimeKind.Local) -> 2009-06-15T13:45:30, 2009-06-15T13:45:30 (DateTimeKind.Utc) -> 2009-06-15T13:45:30"),
                new DateTimeFormat("t", "Short time pattern.", "The short time (\"t\") format specifier", "2009-06-15T13:45:30 -> 1:45 PM (en-US), 2009-06-15T13:45:30 -> 13:45 (hr-HR)"),
                new DateTimeFormat("T", "Long time pattern", "The long time (\"T\") format specifier", "2009-06-15T13:45:30 -> 1:45:30 PM (en-US), 2009-06-15T13:45:30 -> 13:45:30 (hr-HR)"),
                new DateTimeFormat("u", "Universal sortable date/time pattern", "The universal sortable (\"u\") format specifier", "With a DateTime value: 2009-06-15T13:45:30 -> 2009-06-15 13:45:30Z, With a DateTimeOffset value: 2009-06-15T13:45:30 -> 2009-06-15 20:45:30Z"),
                new DateTimeFormat("U", "Universal full date/time pattern", "The universal full (\"U\") format specifier", "2009-06-15T13:45:30 -> Monday, June 15, 2009 8:45:30 PM (en-US), 2009-06-15T13:45:30 -> den 15 juni 2009 20:45:30 (sv-SE)"),
                new DateTimeFormat("y", "Year month pattern", "The year month (\"Y\") format specifier", "2009-06-15T13:45:30 -> June 2009 (en-US)"),
                new DateTimeFormat("Y", "Year month pattern", "The year month (\"Y\") format specifier", "2009-06-15T13:45:30 -> June 2009 (en-US)"),
                new DateTimeFormat("Unknown specifier", "Throws a run-time FormatException", string.Empty, "2009-06-15T13:45:30 -> June 2009 (en-US)"),
            };
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the Current.
        /// </summary>
        public static DateTimeFormats Current
        {
            get
            {
                if (current == null)
                {
                    current = new DateTimeFormats();
                }

                return current;
            }
        }

        /// <summary>
        /// Gets or sets the DateTimeFormatList.
        /// </summary>
        public static IReadOnlyList<DateTimeFormat>? DateTimeFormatList
        {
            get; set;
        }

        /// <summary>
        /// Gets the ShortDateFormat.
        /// </summary>
        public static DateTimeFormat? ShortDateFormat
        {
            get
            {
                return DateTimeFormatList?.FirstOrDefault(fod => fod.Identifier.Equals("d"));
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The GetFormat.
        /// </summary>
        /// <param name="identifier">The identifier<see cref="string"/>.</param>
        /// <returns>The <see cref="DateTimeFormat"/>.</returns>
        public DateTimeFormat? GetFormat(string identifier)
        {
            return DateTimeFormatList?.FirstOrDefault(fod => fod.Identifier.Equals(identifier));
        }

        #endregion
    }
}