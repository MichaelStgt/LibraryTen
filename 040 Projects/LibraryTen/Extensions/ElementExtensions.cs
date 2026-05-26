// <copyright file="ElementExtensions.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    // using Microsoft.Maui.Controls;
    // using Microsoft.Maui.Controls.Compatibility;
    using Microsoft.Maui.Controls.Internals;

    /// <summary>
    /// Defines the <see cref="ElementExtensions" />.
    /// </summary>
    public static class ElementExtensions
    {
        /// <summary>
        /// invalidate the measure internal.
        /// </summary>
        /// <param name="ve">the visual element.</param>
        /// <param name="trigger">the invalidation trigger.</param>
        public static void InvalidateMeasureInternal(this VisualElement ve, InvalidationTrigger trigger)
        {
            // _measureCache.Clear();

            // TODO ezhart Once we get InvalidateArrange sorted, HorizontalOptionsChanged and
            // VerticalOptionsChanged will need to call ParentView.InvalidateArrange() instead

            switch (trigger)
            {
                case InvalidationTrigger.MarginChanged:
                case InvalidationTrigger.HorizontalOptionsChanged:
                case InvalidationTrigger.VerticalOptionsChanged:
                    ((IView)ve.Parent)?.InvalidateMeasure();
                    // ve.Parent?.InvalidateMeasure();
                    break;
                default:
                    (ve as IView)?.InvalidateMeasure();
                    // ve?.InvalidateMeasure();
                    break;
            }

            // MeasureInvalidated?.Invoke(this, new InvalidationEventArgs(trigger));
        }

        // public static void Add(this ICollection<IView> target, IView view, int column = 0, int row = 0, int columnSpan = 1, int rowSpan = 1)
        // {
        //    View v = (View)view;

        // v.SetValue(Grid.ColumnProperty, column);
        //    v.SetValue(Grid.RowProperty, row);
        //    v.SetValue(Grid.ColumnSpanProperty, columnSpan);
        //    v.SetValue(Grid.RowSpanProperty, rowSpan);
        //    target.Add(v);
        // }

        // public static void Add(this IList<IView> target, IView view, int column = 0, int row = 0, int columnSpan = 1, int rowSpan = 1)
        // {
        //    View v = (View)view;

        // v.SetValue(Grid.ColumnProperty, column);
        //    v.SetValue(Grid.RowProperty, row);
        //    v.SetValue(Grid.ColumnSpanProperty, columnSpan);
        //    v.SetValue(Grid.RowSpanProperty, rowSpan);
        //    target.Add(v);
        // }

        #region Methods

        /// <summary>
        /// The Descendants.
        /// </summary>
        /// <param name="item">The item<see cref="View"/>.</param>
        /// <param name="includeParent">The includeParent<see cref="bool"/>.</param>
        /// <returns>The <see cref="IEnumerable{View}"/>.</returns>
        public static IEnumerable<Microsoft.Maui.Controls.View> Descendants(this Microsoft.Maui.Controls.View item, bool includeParent = false)
        {
            // if (includeParent && item.GetType().BaseType == typeof(Microsoft.Maui.Controls.Compatibility.Layout<Microsoft.Maui.Controls.View>))
            if (includeParent && item.GetType().BaseType == typeof(Microsoft.Maui.Controls.Layout))
            {
                yield return item;
            }

            // if (item.GetType().BaseType == typeof(Microsoft.Maui.Controls.Compatibility.Layout<Microsoft.Maui.Controls.View>))
            if (item.GetType().BaseType == typeof(Microsoft.Maui.Controls.Layout))
            {
                // Microsoft.Maui.Controls.Compatibility.Layout<Microsoft.Maui.Controls.View> adapter = item as Microsoft.Maui.Controls.Compatibility.Layout<Microsoft.Maui.Controls.View>;
                Microsoft.Maui.Controls.Layout? adapter = item as Microsoft.Maui.Controls.Layout;

                foreach (Microsoft.Maui.Controls.View child in adapter!.Children)
                {
                    yield return child;

                    // if (child.GetType().BaseType == typeof(Microsoft.Maui.Controls.Compatibility.Layout<Microsoft.Maui.Controls.View>))
                    if (child.GetType().BaseType == typeof(Microsoft.Maui.Controls.Layout))
                    {
                        // Microsoft.Maui.Controls.Compatibility.Layout<Microsoft.Maui.Controls.View> children = child as Microsoft.Maui.Controls.Compatibility.Layout<Microsoft.Maui.Controls.View>;
                        Microsoft.Maui.Controls.Layout? children = child as Microsoft.Maui.Controls.Layout;
                    }

                    foreach (Microsoft.Maui.Controls.View grandChild in child.Descendants())
                    {
                        yield return grandChild;
                    }
                }
            }
        }

        /// <summary>
        /// This walks the Xamarin.Forms logical tree and enumerates an object and any content/visualChildren.
        /// </summary>
        /// <param name="parentElement">Starting element.</param>
        /// <returns>Enumerated list of element + visualChildren/content.</returns>
        public static IEnumerable<Element> EnumerateLogicalTree(this Element parentElement)
        {
            if (parentElement == null)
            {
                yield break;
            }

            // Return the current value.
            yield return parentElement;

            System.Type parentType = parentElement.GetType();
            var props = parentType.GetRuntimeProperties();

            string contentProperty;
            var cpa = parentType.GetTypeInfo().GetCustomAttribute<ContentPropertyAttribute>();
            if (cpa != null)
            {
                contentProperty = cpa.Name;
            }
            else
            {
                contentProperty = nameof(ContentPage.Content);
            }

            var contProp = props.SingleOrDefault(w => w.Name == contentProperty);
            if (contProp != null)
            {
                var result = contProp.GetValue(parentElement);
                if (result is Element elementResult)
                {
                    foreach (var vi in EnumerateLogicalTree(elementResult))
                    {
                        yield return vi;
                    }
                }
                else
                {
                    if (result is IEnumerable enumResult)
                    {
                        foreach (var item in enumResult)
                        {
                            if (item is Element element)
                            {
                                foreach (var vi in EnumerateLogicalTree(element))
                                {
                                    yield return vi;
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// The FindClickableElementChildren.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="element">The element<see cref="Element"/>.</param>
        /// <param name="recursive">The recursive<see cref="bool"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> FindClickableElementChildren<T>(this Element element, bool recursive = true)
            where T : Element
        {
            if (element != null && element is Layout)
            {
                //PropertyInfo? childrenProperty = element.GetType().GetProperty("InternalChildren", BindingFlags.Instance | BindingFlags.NonPublic);
                //if (childrenProperty != null)
                //{
                //    IEnumerable<Element> children = (IEnumerable<Element>)childrenProperty.GetValue(element)!;
                //    foreach (Element child in children)
                //    {
                //        // ... rest of the code remains unchanged
                //    }
                //}
                PropertyInfo? childrenProperty = element.GetType().GetProperty("InternalChildren", BindingFlags.Instance | BindingFlags.NonPublic);
                if (childrenProperty != null)
                {
                    IEnumerable<Element>? children = childrenProperty.GetValue(element) as IEnumerable<Element>;
                    if (children != null)
                    {
                        foreach (Element child in children)
                        {
                            PropertyInfo? ispressedProperty = child.GetType().GetProperty("IsPressed");

                            // The Element has the IsPressed property, it should be one of the clickable
                            if (ispressedProperty != null)
                            {
                                if (child != null && child is T t)
                                {
                                    yield return t;
                                }
                            }

                            if (recursive)
                            {
                                foreach (T childOfChild in FindClickableElementChildren<T>(child!))
                                {
                                    yield return childOfChild;
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// The FindElementChildren.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="element">The element<see cref="Element"/>.</param>
        /// <param name="recursive">The recursive<see cref="bool"/>.</param>
        /// <returns>The <see cref="IEnumerable{T}"/>.</returns>
        public static IEnumerable<T> FindElementChildren<T>(this Element? element, bool recursive = true)
            where T : Element
        {
            if (element != null && element is T)
            {
                // Type? type1 = element.GetType();
                PropertyInfo? childrenProperty = element.GetType().GetProperty("InternalChildren", BindingFlags.Instance | BindingFlags.NonPublic);

                // PropertyInfo? childrenProperty = type1!.GetProperty("InternalChildren", BindingFlags.Instance | BindingFlags.NonPublic);
                if (childrenProperty == null)
                {
                    // PropertyInfo[] popOver = element.GetType().GetProperties();
                    Type? type = element.GetType();
                    PropertyInfo? childPropertyInfo = type.GetProperty("MenuItems", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static);
                    childrenProperty = childPropertyInfo; // element.GetType().GetProperty("MenuItems", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static);
                    // childrenProperty = element.GetType().GetProperty("MenuItems", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static);
                }

                // Only use childrenProperty if it is not null
                if (childrenProperty != null)
                {
                    IEnumerable<Element>? children = (IEnumerable<Element>?)childrenProperty.GetValue(element);
                    // IEnumerable<Element>? children = ieNumerable; // (IEnumerable<Element>)childrenProperty.GetValue(element);
                    // IEnumerable<Element>? children = (IEnumerable<Element>?)childrenProperty.GetValue(element);
                    if (children != null)
                    {
                        foreach (Element? child in children)
                        {
                            if (child != null && child is T t)
                            {
                                yield return t;
                            }

                            if (recursive)
                            {
                                foreach (T childOfChild in FindElementChildren<T>(child))
                                {
                                    yield return childOfChild;
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Find a visual ancestor from a point in our tree.
        /// </summary>
        /// <typeparam name="T">The 1st type parameter.</typeparam>
        /// <param name="view">View.</param>
        /// <returns>The owner.</returns>
        public static T? FindOwner<T>(this Element view)
            where T : Element
        {
            do
            {
                if (view is T t)
                {
                    return t;
                }

                view = view.Parent;
            }
            while (view != null);

            return default;
        }

        /// <summary>
        /// The FindOwningPage.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="view">The view<see cref="Element"/>.</param>
        /// <typeparamref>The .</typeparamref>
        /// <returns>Returns the page containing the <see cref="Element"/>View.</returns>
        public static T? FindOwningPage<T>(this Element view)
            where T : Page
        {
            do
            {
                if (view is T t)
                {
                    return t;
                }

                view = view.Parent;
            }
            while (view != null);

            return default;
        }

        /// <summary>
        /// The GetParentPage.
        /// </summary>
        /// <param name="element">The element<see cref="VisualElement"/>.</param>
        /// <returns>The <see cref="Page"/>.</returns>
        public static Page? GetParentPage(this VisualElement element)
        {
            if (element != null)
            {
                var parent = element.Parent;

                while (parent != null)
                {
                    if (parent is Page)
                    {
                        return parent as Page;
                    }

                    parent = parent.Parent;
                }
            }

            return null;
        }

        public static Page? GetParentPage(this View element)
        {
            if (element != null)
            {
                var parent = element.Parent;

                while (parent != null)
                {
                    if (parent is Page)
                    {
                        return parent as Page;
                    }

                    parent = parent.Parent;
                }
            }

            return null;
        }

        /// <summary>
        /// Find resource from a given visual element.
        /// Throws an exception if the named resource does not exist.
        /// </summary>
        /// <typeparam name="T">Type of resource being retrieved.</typeparam>
        /// <param name="view">View.</param>
        /// <param name="name">Name of the resource to locate.</param>
        /// <returns>The owner.</returns>
        public static T? FindResource<T>(this VisualElement view, string name)
        {
            if (!TryFindResource(view, name, out T? resource) == true)
            {
                throw new System.Exception("Resource '" + name + "' not found.");
            }

            return resource;
        }

        /// <summary>
        /// The GetElementChild.
        /// </summary>
        /// <param name="parent">The parent<see cref="Element"/>.</param>
        /// <param name="name">The name<see cref="string"/>.</param>
        /// <returns>The <see cref="Element"/>.</returns>
        public static Element? GetElementChild(this Element parent, string name)
        {
            if (parent == null)
            {
                return null;
            }

            object? templateChild = parent.FindByName(name);

            if (templateChild != null)
            {
                return (Element)templateChild;
            }

            foreach (Element child in FindElementChildren<Element>(parent, false))
            {
                templateChild = GetElementChild(child, name);
                if (templateChild != null)
                {
                    return (Element)templateChild;
                }
            }

            return null;
        }

        /// <summary>
        /// The GetElementChild.
        /// M. Behr, 23.01.2019: renamed from GetTemplateChild to GetElementChild.
        /// </summary>
        /// <typeparam name="T">.</typeparam>
        /// <param name="parent">The parent<see cref="Element"/>.</param>
        /// <param name="name">The name<see cref="string"/>.</param>
        /// <returns>The <see cref="Element"/> of Type T with given name<see cref="string"/>.</returns>
        public static T? GetElementChild<T>(this Element parent, string name)
            where T : Element
        {
            if (parent == null)
            {
                return null;
            }

            T? templateChild = parent.FindByName<T>(name);

            if (templateChild != null)
            {
                return templateChild;
            }

            foreach (Element child in FindElementChildren<Element>(parent, false))
            {
                templateChild = GetElementChild<T>(child, name);
                if (templateChild != null)
                {
                    return templateChild;
                }
            }

            return null;
        }

        /// <summary>
        /// Find resource from a given visual element.
        /// Returns true if the resource is found, false if not.
        /// </summary>
        /// <typeparam name="T">The 1st type parameter.</typeparam>
        /// <param name="view">View.</param>
        /// <param name="name">Name of the resource we are looking for.</param>
        /// <param name="resource">Returned resource.</param>
        /// <returns>The owner.</returns>
        public static bool? TryFindResource<T>(this VisualElement view, string name, out T? resource)
        {
            if (view == null)
            {
                var rd = Application.Current?.Resources;

                if (rd?.ContainsKey(name) == true)
                {
                    resource = (T)rd[name];
                    return true;
                }

                resource = default;
                return false;
            }

            if (view.Resources?.ContainsKey(name) == true)
            {
                resource = (T)view.Resources[name];
                return true;
            }

            return TryFindResource<T>((VisualElement)view.Parent, name, out resource);
        }

        #endregion Methods
    }
}