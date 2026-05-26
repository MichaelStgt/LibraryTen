// <copyright file="AppTerminator.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.LicenseTestApplication.Common
{
#if ANDROID
    using Android.App;
    using Microsoft.Maui.Platform;
#endif

#if IOS || MACCATALYST
    using UIKit;
#endif

    public static class AppTerminator
    {
        /// <summary>
        /// Terminates the app immediately, using platform-appropriate method.
        /// </summary>
        public static void Terminate()
        {
#if WINDOWS
            // Windows: graceful quit
            Microsoft.Maui.Controls.Application.Current!.Quit();
#elif ANDROID
            // Android: finish all activities
            var activity = Platform.CurrentActivity;
            if (activity != null)
            {
                activity.FinishAffinity(); // closes all activities
            }
            else
            {
                // fallback: hard kill
                System.Diagnostics.Process.GetCurrentProcess().Kill();
            }
#elif IOS || MACCATALYST
            // iOS/macOS: no supported API for app exit, can force exit (not recommended)
            System.Environment.Exit(0);
#else
            // fallback for other platforms
            System.Environment.Exit(0);
#endif
        }
    }
}