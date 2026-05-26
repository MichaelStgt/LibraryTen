// <copyright file="ApplicationExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>


namespace LibraryTen.Extensions
{
    using Microsoft.Maui;
    using System.Threading.Tasks;

    /// <summary>
    /// Defines the <see cref="ApplicationExtensions" />.
    /// </summary>
    public static class ApplicationExtensions
    {

        #region Methods

        /// <summary>
        /// Apps theme color.
        /// </summary>
        /// <param name="light">The light.</param>
        /// <param name="dark">The dark.</param>
        /// <returns>A Color.</returns>
        public static Color? AppThemeColor(Color? light = default, Color? dark = default)
        {
            AppTheme appTheme = AppInfo.RequestedTheme;

            switch (appTheme)
            {
                case AppTheme.Unspecified:
                    return default;
                case AppTheme.Light:
                    return light != default ? light : default;
                case AppTheme.Dark:
                    return dark != default ? dark : default;
                default:
                    return default;
            }
        }

        /// <summary>
        /// The AppThemeColor.
        /// </summary>
        /// <param name="app">The app<see cref="Application"/>.</param>
        /// <param name="light">The light<see cref="Color"/>.</param>
        /// <param name="dark">The dark<see cref="Color"/>.</param>
        /// <returns>The <see cref="Task{Color}"/>.</returns>
        public static object? AppThemeColor(this Application? app, Color? light = default, Color? dark = default)
        {
            AppTheme appTheme;

            if (app == null)
            {
                appTheme = AppInfo.RequestedTheme;
            }
            else
            {
                appTheme = app.RequestedTheme;
            }

            switch (appTheme)
            {
                case AppTheme.Unspecified:
                    return default;
                case AppTheme.Light:
                    return light != default ? light : default;
                case AppTheme.Dark:
                    return dark != default ? dark : default;
                default:
                    return default;
            }
        }

        /// <summary>
        /// The DisplayActionSheetAsync.
        /// Todo: Implement DisplayActionSheetAsync.
        /// </summary>
        /// <returns>The <see cref="Task{TResult}"/>.</returns>
        public static async Task<string> DisplayActionSheetAsync()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// The DisplayAlert.
        /// </summary>
        /// <param name="app">The app<see cref="Application"/>.</param>
        /// <param name="title">The title<see cref="string"/>.</param>
        /// <param name="message">The message<see cref="string"/>.</param>
        /// <param name="accept">The accept<see cref="string"/>.</param>
        /// <param name="cancel">The cancel<see cref="string"/>.</param>
        /// <param name="flowDirection">The flowDirection<see cref="FlowDirection"/>.</param>
        /// <returns>The <see cref="Task{TResult}"/> of <see cref="bool"/>.</returns>
        public static async Task<bool?> DisplayAlert(this Application? app, string? title = "Message", string? message = "Application Message", string? accept = "", string? cancel = "Cancel", FlowDirection flowDirection = FlowDirection.MatchParent)
        {
            if (app == null)
            {
                throw new ArgumentException("Application is null");
            }

            // var mainPage = app.Windows.FirstOrDefault().Page;
            // var mainPage = app.Windows.FirstOrDefault().Page;
            var mainPage = app.Windows[0].Page;
            if (mainPage != null)
            {
                bool? result = await mainPage.DisplayAlertAsync(title, message, accept == string.Empty ? null : accept, cancel, flowDirection);
                return result;
            }

            throw new ArgumentException("Application.Current are null");
        }

        /// <summary>
        /// The DisplayPromptAsync.
        /// </summary>
        /// <param name="app">The app<see cref="Application"/>.</param>
        /// <param name="title">The title<see cref="string"/>.</param>
        /// <param name="message">The message<see cref="string"/>.</param>
        /// <param name="accept">The accept<see cref="string"/>.</param>
        /// <param name="cancel">The cancel<see cref="string"/>.</param>
        /// <param name="placeholder">The placeholder<see cref="string"/>.</param>
        /// <param name="maxLength">The maxLength<see cref="int"/>.</param>
        /// <param name="keyboard">The keyboard<see cref="Keyboard"/>.</param>
        /// <param name="initialValue">The initialValue<see cref="string"/>.</param>
        /// <returns>The <see cref="Task{TResult}"/> of <see cref="string"/>.</returns>
        public static async Task<string?> DisplayPromptAsync(this Application? app, string title, string message, string accept = "OK", string cancel = "Cancel", string? placeholder = null, int maxLength = -1, Keyboard? keyboard = default, string initialValue = "")
        {
            if (app == null)
            {
                throw new ArgumentException("Application is null");
            }

            var mainPage = app.Windows[0].Page;
            if (mainPage != null)
            {
                string? result = await mainPage.DisplayPromptAsync(title, message, accept, cancel, placeholder, maxLength, keyboard, initialValue);
                return result;
            }

            throw new ArgumentException("Application.Current is null");
        }

        /// <summary>
        /// Get color for theme.
        /// </summary>
        /// <param name="lightResourceKey">The light resource key.</param>
        /// <param name="darkResourceKey">The dark resource key.</param>
        /// <returns>A Color?.</returns>
        public static Color? GetColorForTheme(string lightResourceKey, string darkResourceKey)
        {
            // 1. Determine which key to look for based on the current requested theme
            var theme = Application.Current!.RequestedTheme;
            string keyToUse = (theme == AppTheme.Dark) ? darkResourceKey : lightResourceKey;

            // 2. Look up the color in the MAUI Global Resources (Colors.xaml)
            if (Application.Current.Resources.TryGetValue(keyToUse, out var value) && value is Color color)
            {
                return color;
            }

            // 3. Return null if not found (caller can decide fallback)
            Debug.WriteLine($"[App.xaml.cs] Could not find Color resource: {keyToUse}");
            return null;
        }

        /// <summary>
        /// Get resource value for theme.
        /// </summary>
        /// <param name="lightResourceKey">The light resource key.</param>
        /// <param name="darkResourceKey">The dark resource key.</param>
        /// <returns>An object?.</returns>
        public static object? GetResourceValueForTheme(string lightResourceKey, string darkResourceKey)
        {
            // 1. Determine which key to look for based on the current requested theme
            var theme = Application.Current!.RequestedTheme;
            string keyToUse = (theme == AppTheme.Dark) ? darkResourceKey : lightResourceKey;

            // 2. Look up the color in the MAUI Global Resources (Colors.xaml)
            if (Application.Current.Resources.TryGetValue(keyToUse, out var value))
            {
                return value;
            }

            // 3. Return null if not found (caller can decide fallback)
            Debug.WriteLine($"[App.xaml.cs] Could not find resource: {keyToUse}");
            return null;
        }

        #endregion
    }
}