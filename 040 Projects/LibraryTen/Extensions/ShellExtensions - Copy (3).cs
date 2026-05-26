// <copyright file="ShellExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Microsoft.Maui.Controls
{
    using System;
    using System.Linq;

    #region Interfaces

    /// <summary>
    /// Defines the <see cref="IShellNavigationTarget" />.
    /// </summary>
    public interface IShellNavigationTarget
    {
    }

    #endregion

    /// <summary>
    /// Defines the <see cref="ShellExtensions" />.
    /// </summary>
    public static class ShellExtensions
    {
        #region Methods

        /// <summary>
        /// The RegisterRoutes.
        /// </summary>
        /// <param name="shell">The shell<see cref="Shell"/>.</param>
        /// <param name="page">The page<see cref="Type"/>.</param>
        public static void RegisterRoutes(this Shell shell, Type page)
        {
            var assembly = shell.GetType().Assembly;

            var viewTypes = assembly.GetTypes()
                .Where(t => page.IsAssignableFrom(t)
                         && !t.IsInterface
                         && !t.IsAbstract)
                .GroupBy(t => t.Name);

            foreach (var viewTypeGroup in viewTypes)
            {
                var type = SelectRouteType(viewTypeGroup);
                Routing.RegisterRoute(viewTypeGroup.Key, type);
            }
        }

        private static Type SelectRouteType(IEnumerable<Type> viewTypes)
        {
            var deviceIdiom = DeviceInfo.Current.Idiom;

            return viewTypes
                .OrderByDescending(type => GetRoutePriority(type, deviceIdiom))
                .ThenBy(type => type.FullName, StringComparer.Ordinal)
                .First();
        }

        private static int GetRoutePriority(Type type, DeviceIdiom deviceIdiom)
        {
            var @namespace = type.Namespace ?? string.Empty;
            var idiomNamespace = GetPreferredNamespaceSegment(deviceIdiom);

            if (idiomNamespace is not null && IsInNamespace(@namespace, idiomNamespace))
            {
                return 4;
            }

            if (deviceIdiom == DeviceIdiom.Tablet && IsInNamespace(@namespace, "Phone"))
            {
                return 3;
            }

            if (!IsInNamespace(@namespace, "Desktop")
                && !IsInNamespace(@namespace, "Phone")
                && !IsInNamespace(@namespace, "Tablet"))
            {
                return 2;
            }

            return 1;
        }

        private static string? GetPreferredNamespaceSegment(DeviceIdiom deviceIdiom)
        {
            if (deviceIdiom == DeviceIdiom.Desktop)
            {
                return "Desktop";
            }

            if (deviceIdiom == DeviceIdiom.Tablet)
            {
                return "Tablet";
            }

            if (deviceIdiom == DeviceIdiom.Phone)
            {
                return "Phone";
            }

            return null;
        }

        private static bool IsInNamespace(string @namespace, string segment)
        {
            return @namespace.Split('.')
                .Any(part => string.Equals(part, segment, StringComparison.OrdinalIgnoreCase));
        }

        #endregion
    }
}
