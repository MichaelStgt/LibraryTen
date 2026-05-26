// <copyright file="LicensingEvents.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.ViewModel
{
    using System;

    /// <summary>
    /// Defines the <see cref="LicensingEvents" />.
    /// </summary>
    public static class LicensingEvents
    {
        #region Events

        /// <summary>
        /// Defines the LicenseUpdated.
        /// </summary>
        public static event Action? LicenseUpdated;

        #endregion

        #region Methods

        /// <summary>
        /// The RaiseLicenseUpdated.
        /// </summary>
        public static void RaiseLicenseUpdated() =>
            LicenseUpdated?.Invoke();

        #endregion
    }
}
