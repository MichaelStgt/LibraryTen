// <copyright file="WeekDays.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Samples.ViewModel
{
    #region Enums

    /// <summary>
    /// Defines the WeekDays.
    /// https://code-corner.dev/2023/11/04/Understanding-Flag-Enums-in-C/
    /// </summary>
    [Flags]
    public enum WeekDays
    {
        /// <summary>
        /// Defines the None.
        /// </summary>
        None = 0,

        /// <summary>
        /// Defines the Monday.
        /// </summary>
        Monday = 1 << 0, // 0b_00000001 // 1

        /// <summary>
        /// Defines the Tuesday.
        /// </summary>
        Tuesday = 1 << 1, // 0b_00000010 // 2

        /// <summary>
        /// Defines the Wednesday.
        /// </summary>
        Wednesday = 1 << 2, // 0b_00000100 // 4

        /// <summary>
        /// Defines the Thursday.
        /// </summary>
        Thursday = 1 << 3, // // 0b_00001000 // 8

        /// <summary>
        /// Defines the Friday.
        /// </summary>
        Friday = 1 << 4, // 0b_00010000 // 16

        /// <summary>
        /// Defines the Saturday.
        /// </summary>
        Saturday = 1 << 5, // 0b_00100000 // 32

        /// <summary>
        /// Defines the Sunday.
        /// </summary>
        Sunday = 1 << 6, // // 0b_01000000 // 64

        /// <summary>
        /// Defines the Weekdays.
        /// </summary>
        Weekdays = Monday | Tuesday | Wednesday | Thursday | Friday,

        /// <summary>
        /// Defines the Weekend.
        /// </summary>
        Weekend = Saturday | Sunday,

        /// <summary>
        /// Defines the AllWeek.
        /// </summary>
        AllWeek = Sunday | Monday | Tuesday | Wednesday | Thursday | Friday | Saturday,
    }

    #endregion
}
