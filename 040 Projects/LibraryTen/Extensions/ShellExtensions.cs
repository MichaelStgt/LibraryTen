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

        /// <summary>
        /// The GetPreferredNamespaceSegment.
        /// </summary>
        /// <param name="deviceIdiom">The deviceIdiom<see cref="DeviceIdiom"/>.</param>
        /// <returns>The <see cref="string?"/>.</returns>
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

        /// <summary>
        /// The GetRoutePriority.
        /// </summary>
        /// <param name="type">The type<see cref="Type"/>.</param>
        /// <param name="deviceIdiom">The deviceIdiom<see cref="DeviceIdiom"/>.</param>
        /// <returns>The <see cref="int"/>.</returns>
        private static int GetRoutePriority(Type type, DeviceIdiom deviceIdiom)
        {
            var @namespace = type.Namespace ?? string.Empty;

            if (deviceIdiom == DeviceIdiom.Tablet)
            {
                if (IsInNamespace(@namespace, "Tablet"))
                {
                    return 5;
                }

                if (IsInNamespace(@namespace, "Desktop"))
                {
                    return 4;
                }
            }

            var idiomNamespace = GetPreferredNamespaceSegment(deviceIdiom);

            if (idiomNamespace is not null && IsInNamespace(@namespace, idiomNamespace))
            {
                return 5;
            }

            if (!IsInNamespace(@namespace, "Desktop")
                && !IsInNamespace(@namespace, "Phone")
                && !IsInNamespace(@namespace, "Tablet"))
            {
                return 3;
            }

            if (deviceIdiom == DeviceIdiom.Tablet && IsInNamespace(@namespace, "Phone"))
            {
                return 2;
            }

            return 1;
        }

        /// <summary>
        /// The IsInNamespace.
        /// </summary>
        /// <param name="@namespace">The namespace<see cref="string"/>.</param>
        /// <param name="segment">The segment<see cref="string"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        private static bool IsInNamespace(string @namespace, string segment)
        {
            return @namespace.Split('.')
                .Any(part => string.Equals(part, segment, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// The SelectRouteType.
        /// </summary>
        /// <param name="viewTypes">The viewTypes<see cref="IEnumerable{Type}"/>.</param>
        /// <returns>The <see cref="Type"/>.</returns>
        private static Type SelectRouteType(IEnumerable<Type> viewTypes)
        {
            var deviceIdiom = DeviceInfo.Current.Idiom;

            return viewTypes
                .OrderByDescending(type => GetRoutePriority(type, deviceIdiom))
                .ThenBy(type => type.FullName, StringComparer.Ordinal)
                .First();
        }

        #endregion
    }
}