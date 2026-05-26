// <copyright file="ShellExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Microsoft.Maui.Controls
{
    using System;
    using System.Collections.Generic;
    using System.Text;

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
            // Here, we do not want to register all types that implement IShellNavigationTarget, but only those that are actually pages (i.e., subclasses of Microsoft.Maui.Controls.Page). This is because Shell navigation is typically based on pages, and we want to ensure that we are only registering valid navigation targets.
            // var services = AppDomain.CurrentDomain.GetAssemblies()
            //    .SelectMany(x => x.GetTypes())
            //    .Where(t =>
            //            page
            //            .IsAssignableFrom(t) &&
            //            !t.IsInterface &&
            //            !t.IsAbstract).ToList();

            // foreach (var xxx in services)
            // {
            //    Routing.RegisterRoute(xxx.Name, xxx);
            // }

            // return;

            var assembly = shell.GetType().Assembly;

            // var viewTypes = assembly.GetTypes()
            //    .Where(t => typeof(MVVMBaseTen.ViewModel.IShellNavigationTarget).IsAssignableFrom(t)
            //             && !t.IsInterface
            //             && !t.IsAbstract);

            var viewTypes = assembly.GetTypes()
                .Where(t => page.IsAssignableFrom(t)
                         && !t.IsInterface
                         && !t.IsAbstract);

            // Iterate and register each dynamically
            foreach (var type in viewTypes)
            {
                Routing.RegisterRoute(type.Name, type);
            }
        }

        #endregion
    }
}
