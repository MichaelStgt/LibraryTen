// <copyright file="ExtendedEntryAppHostBuilderExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Handler
{
    using Library.Controls;
    using Microsoft.Maui.Hosting;
    /// <summary>
    /// The Borderless entry app host builder extensions.
    /// </summary>
    public static class ExtendedEntryAppHostBuilderExtensions
    {
        /// <summary>
        /// Uses the Borderless entry.
        /// </summary>
        /// <param name="builder">The builder.</param>
        /// <returns>A MauiAppBuilder.</returns>
        public static MauiAppBuilder UseExtendedEntry(this MauiAppBuilder builder)
        {
            builder.ConfigureMauiHandlers(h =>
            {
                //// h.AddHandler<DrawingView, DrawingViewHandler>();
                //// h.AddHandler<Popup, PopupHandler>();
                h.AddHandler(typeof(ExtendedEntry), typeof(ExtendedEntryHandler));
                // h.AddHandler(typeof(BorderlessEditor), typeof(BorderlessEditorHandler));

                //// Do not Add the DefaultEntryHandler by default. Use the AddDefaultEntryHandler static method instead.
                //// h.AddHandler(typeof(Entry), typeof(Handler.DefaultEntry.DefaultEntryHandler));
                // h.AddHandler(typeof(CustomEntryBox), typeof(CustomEntryBoxHandler));

                //// h.AddLibraryHandlers();
                //// Behr, Michael: 2022.11.18 removed after upgrade to Net 7.0
                //// h.AddTransient(typeof(CustomEntry), h => new CustomEntryHandler());
            });

            // builder.Services.TryAddSingleton<IMauiInitializeService, ExtendedEntryInitializer>();

            // if (configureDelegate != null)
            // {
            //    builder.Services.AddSingleton(new ExtendedEntryRegistration(configureDelegate));
            // }

            return builder;
        }
    }
}
