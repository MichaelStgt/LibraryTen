// <copyright file="ShellEvents.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.ViewModel
{
    using System;

    /// <summary>
    /// Defines the <see cref="ShellEvents" />.
    /// </summary>
    public static class ShellEvents
    {
        #region Events

        /// <summary>
        /// Defines the ShellUpdated.
        /// </summary>
        public static event Action? FlyoutStateChanged;

        /// <summary>
        /// Defines the ShellUpdated.
        /// </summary>
        public static event Action? ShellUpdated;

        /// <summary>
        /// Defines the ShellUpdated.
        /// </summary>
        public static event Action<Page>? PageUpdated;

        #endregion

        #region Methods

        /// <summary>
        /// The RaiseShellUpdated.
        /// </summary>
        public static void RaiseShellUpdated() =>
            ShellUpdated?.Invoke();

        public static void RaisePageUpdated(Page page) =>
            PageUpdated?.Invoke(page);

        public static void FlyoutBehaviorUpdated()
        {
            FlyoutStateChanged?.Invoke();
        }

        #endregion
    }
}
