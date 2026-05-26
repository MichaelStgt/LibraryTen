// <copyright file="DateTimeExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace System
{
    using System.Globalization;
    using System.Threading;

    /// <summary>
    /// Defines the <see cref="DateTimeExtensions" />.
    /// </summary>
    public static class DateTimeExtensions
    {
        #region Methods

        public static DateTime SetTimeOfDay(this DateTime date, TimeSpan timeOfDay)
        {
            DateTime returnValue = new DateTime(date.Year, date.Month, date.Day, timeOfDay.Hours, timeOfDay.Minutes, timeOfDay.Seconds);
            return returnValue;
        }

        /// <summary>
        /// Returns a closest date of DayOfWeek that is after or on specified date.
        /// </summary>
        /// <param name="targetDay">The targetDay<see cref="DayOfWeek"/>.</param>
        /// <param name="date">The date<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime AfterOr(this DayOfWeek targetDay, DateTime date)
        {
            var dayOfWeek = date.DayOfWeek;
            while (dayOfWeek != targetDay)
            {
                date = date.AddDays(1);
                dayOfWeek = date.DayOfWeek;
            }

            return date;
        }

        /// <summary>
        /// Returns a closest date of DayOfWeek that is before or on specified date.
        /// </summary>
        /// <param name="targetDay">The targetDay<see cref="DayOfWeek"/>.</param>
        /// <param name="date">The date<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime BeforeOr(this DayOfWeek targetDay, DateTime date)
        {
            var dayOfWeek = date.DayOfWeek;
            while (dayOfWeek != targetDay)
            {
                date = date.AddDays(-1);
                dayOfWeek = date.DayOfWeek;
            }

            return date;
        }

        /// <summary>
        /// Elapsed time from now.
        /// </summary>
        /// <param name="datetime">The datetime.</param>
        /// <returns>The elapsed timespan from now.</returns>
        public static TimeSpan Elapsed(this DateTime datetime)
        {
            return DateTime.Now - datetime;
        }

        /// <summary>
        /// The GetFirstOfMonth.
        /// </summary>
        /// <param name="dateTime">The dateTime<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime GetFirstOfMonth(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, 1);
        }

        /// <summary>
        /// The GetFirstOfMonth.
        /// </summary>
        /// <param name="dateTime">The dateTime<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime GetFirstOfYear(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, 1, 1);
        }

        /// <summary>
        /// The GetLastOfYear.
        /// </summary>
        /// <param name="dateTime">The dateTime<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime GetLastOfYear(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, 12, 31);
        }

        /// <summary>
        /// The GetFirstOfWeek.
        /// </summary>
        /// <param name="dateTime">The dateTime<see cref="DateTime"/>.</param>
        /// <param name="startOnWeekDay">The startOnWeekDay<see cref="DayOfWeek"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime GetFirstOfWeek(this DateTime dateTime, DayOfWeek startOnWeekDay = DayOfWeek.Monday)
        {
            DateTime input = dateTime;
            int delta = startOnWeekDay - input.DayOfWeek;
            if (delta > 0)
            {
                delta -= 7;
            }

            DateTime monday = input.AddDays(delta);
            return monday;
        }

        /// <summary>
        /// Gets the start of the given day.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns>A DateTime.</returns>
        public static DateTime GetStartOfDay(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 0, 0, 0);
        }

        /// <summary>
        /// Gets the end of day.
        /// </summary>
        /// <param name="dateTime">The date time.</param>
        /// <returns>A DateTime.</returns>
        public static DateTime GetEndOfDay(this DateTime dateTime)
        {
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 23, 59, 59);
        }

        /// <summary>
        /// The GetLastOfMonth.
        /// Take care about this: time will be 12:00 AM
        /// </summary>
        /// <param name="dateTime">The dateTime<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime GetLastOfMonth(this DateTime dateTime)
        {
            // DateTime dt = new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month)).Date;
            return new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month)).Date;
        }

        /// <summary>
        /// The GetLocalizedAbbreviatedDayName.
        /// </summary>
        /// <param name="dayOfweek">The dayOfweek<see cref="DayOfWeek"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string GetLocalizedAbbreviatedDayName(this DayOfWeek dayOfweek)
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            var format = culture.DateTimeFormat;
            return format.GetAbbreviatedDayName(dayOfweek);
        }

        /// <summary>
        /// The GetLocalizedAbbreviatedMonthName.
        /// </summary>
        /// <param name="month">The month<see cref="int"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string GetLocalizedAbbreviatedMonthName(int month)
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            var format = culture.DateTimeFormat;
            return format.GetAbbreviatedMonthName(month);
        }

        /// <summary>
        /// Gets the localized abbreviated month name.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>A string.</returns>
        public static string GetLocalizedAbbreviatedMonthName(this DateTime date)
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            var format = culture.DateTimeFormat;
            return format.GetAbbreviatedMonthName(date.Date.Month);
        }

        /// <summary>
        /// The GetLocalizedDayOfWeek.
        /// </summary>
        /// <param name="dayOfweek">The dayOfweek<see cref="DayOfWeek"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string GetLocalizedDayName(this DayOfWeek dayOfweek)
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            var format = culture.DateTimeFormat;
            return format.GetDayName(dayOfweek);
        }

        /// <summary>
        /// The GetLocalizedMonthName.
        /// </summary>
        /// <param name="month">The month<see cref="int"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string GetLocalizedMonthName(int month)
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            var format = culture.DateTimeFormat;
            return format.GetMonthName(month);
        }

        /// <summary>
        /// Gets the localized month name.
        /// </summary>
        /// <param name="date">The date.</param>
        /// <returns>A string.</returns>
        public static string GetLocalizedMonthName(this DateTime date)
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            var format = culture.DateTimeFormat;
            return format.GetMonthName(date.Date.Month);
        }

        /// <summary>
        /// The GetLocalizedShortestDayName.
        /// </summary>
        /// <param name="dayOfweek">The dayOfweek<see cref="DayOfWeek"/>.</param>
        /// <returns>The <see cref="string"/>.</returns>
        public static string GetLocalizedShortestDayName(this DayOfWeek dayOfweek)
        {
            var culture = Thread.CurrentThread.CurrentUICulture;
            var format = culture.DateTimeFormat;
            return format.GetShortestDayName(dayOfweek);
        }

        /// <summary>
        /// Returns a work date (M through F) for the current holiday.
        /// </summary>
        /// <param name="holiday">The holiday<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime GetWorkday(this DateTime holiday)
        {
            if (holiday.DayOfWeek == DayOfWeek.Saturday)
            {
                return holiday.AddDays(-1);
            }
            else if (holiday.DayOfWeek == DayOfWeek.Sunday)
            {
                return holiday.AddDays(1);
            }
            else
            {
                return holiday;
            }
        }

        /// <summary>
        /// Indicates whether the date is older than now.
        /// </summary>
        /// <param name="datetime">The datetime.</param>
        /// <returns>True if the date is older than now.</returns>
        public static bool HasPassed(this DateTime datetime)
        {
            return datetime.Elapsed() > TimeSpan.Zero;
        }

        /// <summary>
        /// The IsWeekend.
        /// </summary>
        /// <param name="date">The date<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool IsWeekend(this DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Saturday
                    || date.DayOfWeek == DayOfWeek.Sunday;
        }

        /// <summary>
        /// The IsWorkday.
        /// </summary>
        /// <param name="date">The date<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool IsWorkday(this DateTime date)
        {
            return !date.IsWeekend();
        }

        /// <summary>
        /// The SetDate.
        /// </summary>
        /// <param name="current">The current<see cref="DateTime"/>.</param>
        /// <param name="newDate">The newDate<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime SetDate(this DateTime current, DateTime newDate)
        {
            var date = new DateTime(newDate.Year, newDate.Month, newDate.Day, current.TimeOfDay.Hours, current.TimeOfDay.Minutes, current.TimeOfDay.Seconds);
            return date;
        }

        /// <summary>
        /// The SetDate.
        /// </summary>
        /// <param name="current">The current<see cref="DateTime"/>.</param>
        /// <param name="year">The year<see cref="int"/>.</param>
        /// <param name="month">The month<see cref="int"/>.</param>
        /// <param name="day">The day<see cref="int"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime SetDate(this DateTime current, int year, int month, int day)
        {
            var date = new DateTime(year, month, day, current.TimeOfDay.Hours, current.TimeOfDay.Minutes, current.TimeOfDay.Seconds);
            return date;
        }

        /// <summary>
        /// The SetTime.
        /// </summary>
        /// <param name="current">The current<see cref="DateTime"/>.</param>
        /// <param name="hours">The hours<see cref="int"/>.</param>
        /// <param name="minutes">The minutes<see cref="int"/>.</param>
        /// <param name="seconds">The seconds<see cref="int"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime SetTime(this DateTime current, int hours, int minutes, int seconds)
        {
            var date = new DateTime(current.Year, current.Month, current.Day, hours, minutes, seconds);
            return date;
        }

        /// <summary>
        /// The SetTime.
        /// </summary>
        /// <param name="current">The current<see cref="DateTime"/>.</param>
        /// <param name="time">The time<see cref="TimeSpan"/>.</param>
        /// <returns>The <see cref="DateTime"/>.</returns>
        public static DateTime SetTime(this DateTime current, TimeSpan time)
        {
            var date = new DateTime(current.Year, current.Month, current.Day, time.Hours, time.Minutes, time.Seconds);
            return date;
        }

        /// <summary>
        /// The ToWeekNumber.
        /// </summary>
        /// <param name="date">The date<see cref="DateTime"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        public static int ToWeekNumber(this DateTime date)
        {
            CultureInfo ciCurr = CultureInfo.CurrentCulture;
            int weekNum = ciCurr.Calendar.GetWeekOfYear(date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            return weekNum;
        }

        #endregion Methods
    }
}