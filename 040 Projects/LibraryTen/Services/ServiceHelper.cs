// <copyright file="ServiceHelper.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

// namespace LibraryTen.Services

namespace Microsoft.Maui.Hosting
{
    /// <summary>
    /// Defines the <see cref="ServiceHelper" />.
    /// <code>
    ///     Add this to the MauiProgram.cs while building the app:
    ///     var app = builder.Build();
    ///     ServiceHelper.Initialize(app.Services);
    ///     return app;
    /// </code>.
    /// </summary>
    public static class ServiceHelper
    {
        #region Properties

        /// <summary>
        /// Gets the ServiceCollection.
        /// </summary>
        internal static IServiceCollection? ServiceCollection
        {
            get; private set;
        }

        /// <summary>
        /// Gets the Services.
        /// </summary>
        internal static IServiceProvider? Services
        {
            get; private set;
        }

        #endregion

        #region Methods

        /// <summary>
        /// The GetService.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <returns>Returns the requested Service of Type T.</returns>
        public static T? GetService<T>()
        {
            if (Services == null && ServiceCollection != null)
            {
                var serviceProvider = ServiceCollection.BuildServiceProvider();
                Services = serviceProvider;
                // Initialize(serviceProvider);
            }
            if (Services != null)
            {
                return Services.GetService<T>();
            }
            var message = $"Service of type {typeof(T).FullName} not found.";
            message += Environment.NewLine;
            message += $"Add this to mauiprogram.cs: builder.Services.AddSingleton<{typeof(T).Name}>();";
            throw new NotImplementedException(message);
        }

        /// <summary>
        /// The Initialize.
        /// </summary>
        /// <param name="c">The c<see cref="IServiceCollection"/>.</param>
        public static void Initialize(IServiceCollection c)
        {
            ServiceCollection = c;
        }

        /// <summary>
        /// The Initialize.
        /// </summary>
        /// <param name="serviceProvider">The serviceProvider<see cref="IServiceProvider"/>.</param>
        public static void Initialize(IServiceProvider serviceProvider) =>
            Services = serviceProvider;

        /// <summary>
        /// The InitializeServiceHelper.
        /// </summary>
        /// <param name="builder">The builder<see cref="MauiAppBuilder"/>.</param>
        public static void InitializeServiceHelper(this MauiAppBuilder builder)
        {
            if (builder?.Services != null)
            {
                ServiceCollection = builder.Services;
                //var serviceProvider = builder?.Services.BuildServiceProvider();
                //Services = serviceProvider;
                //// Initialize(serviceProvider);
            }
        }

        ///// <summary>
        ///// The SetService.
        ///// </summary>
        ///// <typeparam name="TView">.</typeparam>
        ///// <param name="route">The route<see cref="string?"/>.</param>
        ///// <param name="factory">The factory<see cref="RouteFactory?"/>.</param>
        //public static void SetService<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TView>
        //    (string? route = null, RouteFactory? factory = null)
        //    where TView : NavigableElement
        //{
        //    if (Services == null && ServiceCollection != null)
        //    {
        //        var serviceProvider = ServiceCollection.BuildServiceProvider();
        //        Services = serviceProvider;
        //    }
        //    if (Services != null)
        //    {
        //        var popOver = Services.GetService<TView>();
        //        if (popOver is null)
        //        {
        //            ServiceCollection?.AddTransient<TView>();
        //        }
        //    }
        //}

        #endregion
    }
}
