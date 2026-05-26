// <copyright file="ContextMenuButton.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2023.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Controls
{
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;

    [ContentProperty("MenuItems")]
    public class AttachtedContextMenu
    {
        public AttachtedContextMenu()
        {
            this.SetPropertyValue("MenuItems", new ObservableCollection<IView>());
        }

        public static readonly BindableProperty MenuItemsProperty =
            BindableProperty.CreateAttached(
                "MenuItems",
                typeof(ICollection<IView>),
                typeof(View),
                // default(VisualElement),
                null,
                propertyChanged: OnNextElementChanged);

        /// <summary>
        /// Required <see cref="GetNextElement"/> accessor for <see cref="NextElementProperty"/> attached property.
        /// </summary>
        public static ICollection<IView> GetMenuItems(BindableObject view)
        {
            return (ICollection<IView>)view.GetValue(MenuItemsProperty);
        }

        /// <summary>
        /// Required <see cref="SetNextElement"/> accessor for <see cref="NextElementProperty"/> attached property.
        /// </summary>
        public static void SetMenuItems(BindableObject view, ICollection<IView> value)
        {
            view.SetValue(MenuItemsProperty, value);
        }

        static void OnNextElementChanged(BindableObject bindable, object oldValue, object newValue)
        {
            View entry = (View)bindable;

            if (entry != null)
            {
                if (oldValue != null)
                {
                    if (oldValue is INotifyCollectionChanged observableCollection)
                    {
                        // observableCollection.CollectionChanged -= OnMenuItemsCollectionChanged;
                    }
                }

                if (newValue != null)
                {
                    if (newValue is INotifyCollectionChanged observableCollection)
                    {
                        observableCollection.CollectionChanged += ObservableCollection_CollectionChanged;
                    }
                }
            }

            // var weakEntry = new WeakReference<Entry>(entry);
            // entry.Completed += CompletedHandler;

            // void CompletedHandler(object? sender, EventArgs e)
            // {
            //    if (weakEntry.TryGetTarget(out var origEntry))
            //    {
            //        GetNextElement(origEntry)?.Focus();
            //    }
            // }
        }

        private static void ObservableCollection_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Reset:
                    // this.ContentContainer.Children.Clear();
                    // this.contextMenuButtonPopup.hsl.Children.Clear();
                    break;

                case NotifyCollectionChangedAction.Add:

                    foreach (View item in e.NewItems)
                    {
                        Debug.WriteLine("Newly added View: " + item.GetType().Name);
                        // item.BindingContext = this.BindingContext;
                        // this.contextMenuButtonPopup.AddMenuItem(item);
                        // this.contextMenuButtonPopup.hsl.Children.Add(item);
                    }

                    // this.AddItems(e.NewItems);
                    break;

                case NotifyCollectionChangedAction.Remove:
                    // this.RemoveItems(e.OldItems);
                    foreach (IView item in e.OldItems)
                    {
                        Debug.WriteLine("Newly added View: " + item.GetType().Name);
                        // this.contextMenuButtonPopup.hsl.Children.Remove(item);
                    }

                    break;
            }
        }
    }
}
