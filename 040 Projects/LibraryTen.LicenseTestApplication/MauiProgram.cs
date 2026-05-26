// <copyright file="MauiProgram.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication
{
    using CommunityToolkit.Maui;
    using LibraryTen.LicenseTestApplication.View;
    using LibraryTen.LicenseTestApplication.ViewModel;
    using Microsoft.Extensions.Logging;
    using Microsoft.Maui.LifecycleEvents;

    /// <summary>
    /// The maui program.
    /// </summary>
    public static class MauiProgram
    {
        /// <summary>
        /// Creates maui app.
        /// </summary>
        /// <returns>A MauiApp</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0039:Use local function", Justification = "<Pending>")]
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .UseMauiCommunityToolkit();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddTransient<LicenseSetupViewModel>();
            builder.Services.AddTransient<LicenseSetupPage>();

            builder.Services.AddTransient<LicenseDetailsViewModel>();
            builder.Services.AddTransient<LicenseDetailsPage>();

            //            builder.ConfigureLifecycleEvents(events =>
            //            {
            //#if WINDOWS
            //                events.AddWindows(windows =>
            //                {
            //                    windows.OnWindowCreated(window =>
            //                    {
            //                        // Attach to CoreWindow's CloseRequested event
            //                        window.AppWindow.Closing += (s, e) =>
            //                        {
            //                            // Cancel the close operation
            //                            e.Cancel = true;
            //                        };
            //                    });
            //                });
            //#endif
            //            });

            builder.ConfigureLifecycleEvents(events =>
            {
#if WINDOWS
                events.AddWindows(windows =>
                {
                    windows.OnWindowCreated(window =>
                    {
                        //window.AppWindow.Closing += (s, e) =>
                        //{
                        //    // Suspend closing by default
                        //    e.Cancel = true;

                        //    // Run async dialog on UI thread
                        //    _ = window.DispatcherQueue.TryEnqueue(async () =>
                        //    {
                        //        var result = await App.Current.MainPage.DisplayAlert(
                        //            "Confirm Exit",
                        //            "Do you really want to close this app?",
                        //            "OK",
                        //            "Cancel");

                        //        if (result)
                        //        {
                        //            // User confirmed: allow app to close
                        //            // Remove the Closing handler to prevent loop
                        //            window.AppWindow.Closing -= null; // We'll fix in a sec
                        //            App.Current.Quit();
                        //        }
                        //        // else do nothing, leave e.Cancel = true
                        //    });
                        //};

                        Windows.Foundation.TypedEventHandler<Microsoft.UI.Windowing.AppWindow, Microsoft.UI.Windowing.AppWindowClosingEventArgs> handler = null;
                        handler = (s, e) =>
                        {
                            e.Cancel = true;

                            _ = window.DispatcherQueue.TryEnqueue(async () =>
                            {
                                if (App.Current!.MainPage != null)
                                {
                                    var result = await App.Current!.MainPage.DisplayAlert(
                                        "Confirm Exit",
                                        "Do you really want to close this app?",
                                        "OK",
                                        "Cancel");

                                    if (result)
                                    {
                                        window.AppWindow.Closing -= handler;
                                        App.Current.Quit();
                                    }
                                }
                            });
                        };

                        window.AppWindow.Closing += handler;
                    });
                });
#endif
            });

            return builder.Build();
        }
    }
}