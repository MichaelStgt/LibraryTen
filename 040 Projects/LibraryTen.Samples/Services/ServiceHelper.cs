// <copyright file="ServiceHelper.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Services
{
    /// <summary>
    /// Defines the <see cref="ServiceHelper" />.
    /// <code>
    ///     Add this to the MauiProgram.cs while building the app:
    ///     var app = builder.Build();
    ///     ServiceHelper.Initialize(app.Services);
    ///     return app;
    /// </code>
    /// </summary>
    public static class ServiceHelper
    {
        #region Properties

        /// <summary>
        /// Gets the Services.
        /// </summary>
        public static IServiceProvider? Services { get; private set; }

        #endregion

        #region Methods

        /// <summary>
        /// The GetService.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <returns>The <see cref="T"/>.</returns>
        public static T? GetService<T>()
        {
            if (Services != null)
            {
                return Services.GetService<T>();
            }

            throw new NotImplementedException("Service Provider not Initialized");
            // return Services.GetService<T>();
        }

        /// <summary>
        /// The Initialize.
        /// </summary>
        /// <param name="serviceProvider">The serviceProvider<see cref="IServiceProvider"/>.</param>
        public static void Initialize(IServiceProvider serviceProvider)
        {
            Services = serviceProvider;
        }
        #endregion
    }
}
