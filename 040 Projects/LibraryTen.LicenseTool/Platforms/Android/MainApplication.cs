// <copyright file="MainApplication.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTool
{
    using Android.App;
    using Android.Runtime;

    /// <summary>
    /// Defines the <see cref="MainApplication" />.
    /// </summary>
    [Application]
    public class MainApplication : MauiApplication
    {
        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MainApplication"/> class.
        /// </summary>
        /// <param name="handle">The handle<see cref="IntPtr"/>.</param>
        /// <param name="ownership">The ownership<see cref="JniHandleOwnership"/>.</param>
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// The CreateMauiApp.
        /// </summary>
        /// <returns>The <see cref="MauiApp"/>.</returns>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

        #endregion
    }
}
