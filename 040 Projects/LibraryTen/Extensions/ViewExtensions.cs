// <copyright file="ViewExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

#nullable enable

namespace LibraryTen.Extensions
{
    /// <summary>
    /// Defines the <see cref="ViewExtensions" />.
    /// </summary>
    internal static class ViewExtensions
    {
        internal static T? FindParentOfType<T>(this Element element, bool includeThis = false)
            where T : Microsoft.Maui.IElement
        {
            if (includeThis && element is T view)
            {
                return view;
            }

            foreach (var parent in element.GetParentsPath())
            {
                if (parent is T parentView)
                {
                    return parentView;
                }
            }

            return default;
        }

        /// <summary>
        /// The IsApplicationOrNullXX.
        /// </summary>
        /// <param name="app">The app<see cref="Element"/>.</param>
        /// <param name="element">The element<see cref="object"/>.</param>
        /// <returns>The <see cref="bool"/>.</returns>
        public static bool IsApplicationOrNull(this Element app, object? element) =>
            element == null || element is IApplication;

        /// <summary>
        /// The FindMauiContext.
        /// </summary>
        /// <param name="element">The element<see cref="Element"/>.</param>
        /// <param name="fallbackToAppMauiContext">The fallbackToAppMauiContext<see cref="bool"/>.</param>
        /// <returns>The <see cref="IMauiContext"/>.</returns>
        internal static IMauiContext? FindMauiContext(this Element element, bool fallbackToAppMauiContext = false)
        {
            if (element is IElement fe && fe.Handler?.MauiContext != null)
            {
                return fe.Handler.MauiContext;
            }

            foreach (var parent in element.GetParentsPath())
            {
                if (parent is IElement parentView && parentView.Handler?.MauiContext != null)
                {
                    return parentView.Handler.MauiContext;
                }
            }

            return fallbackToAppMauiContext ? Application.Current?.FindMauiContext() : default;
        }

        /// <summary>
        /// The GetParentsPath.
        /// </summary>
        /// <param name="self">The self<see cref="Element"/>.</param>
        /// <returns>The <see cref="IEnumerable{Element}"/>.</returns>
        internal static IEnumerable<Element> GetParentsPath(this Element self)
        {
            Element current = self;

            // Fix: Ensure Application.Current is not null before calling IsApplicationOrNull
            while (Application.Current != null && !Application.Current.IsApplicationOrNull(current.RealParent))
            {
                current = current.RealParent;
                yield return current;
            }
        }

        /// <summary>
        /// The GetDefaultFontSize.
        /// </summary>
        /// <param name="element">The element<see cref="Element"/>.</param>
        /// <returns>The <see cref="double"/>.</returns>
        public static double GetDefaultFontSize(this Element element)
        {
            IFontManager? ifm = element?.FindMauiContext(true)?.Services?.GetService<IFontManager>();
            var fontSize = ifm?.DefaultFontSize ?? 0d;
            return fontSize;
        }

        /// <summary>
        /// Get type of.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="element">The element.</param>
        /// <returns>A T?</returns>
        public static T? GetTypeOf<T>(this IView element)
        {
            if (element is T)
            {
                return (T)element;
            }

            return default;
        }

        /// <summary>
        /// Checks if is view of type.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="element">The element.</param>
        /// <returns>A bool</returns>
        public static bool IsViewOfType<T>(this IView element)
        {
            if (element is T)
            {
                return true;
            }

            return true;
        }

        #region Methods

        /// <summary>
        /// Gets the page to which an element belongs.
        /// </summary>
        /// <param name="element">Element.</param>
        /// <returns>The page.</returns>
        public static Page? GetParentPage(this VisualElement element)
        {
            if (element != null)
            {
                var parent = element.Parent;
                while (parent != null)
                {
                    if (parent is Page)
                    {
                        return (Page)parent;
                    }

                    parent = parent.Parent;
                }
            }

            return null;
        }

        /// <summary>
        /// Get parent page.
        /// </summary>
        /// <typeparam name="T"/>
        /// <param name="element">The element.</param>
        /// <returns>A T?</returns>
        public static T? GetParentPage<T>(this VisualElement element)
        {
            if (element != null)
            {
                var parent = element.Parent;
                while (parent != null)
                {
                    if (parent is T x)
                    {
                        return x;
                    }

                    parent = parent.Parent;
                }
            }

            // This should never occur except when called from the very first element
            // inside the visual hierarchy
            return default;
        }

        // public static T GetTemplatedChild<T>(this TemplatedView tView, string name)
        // {
        //    if (tView is TemplatedView tv)
        //    {
        //        return (T)tView.GetTemplateChild(name);
        //    }

        // }









        #endregion Methods
    }
}