// <copyright file="ContextMenuItemCollection.cs" company="Behr, Michael">
// Copyright Behr, Michael 2018-2025.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace Library.Controls
{
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;
    using System.Windows.Input;

    /// <summary>
    /// The context menu item collection
    /// </summary>
    [ContentProperty("MenuItems")]
    public class ContextMenuItemCollection : BindableObject // : ObservableCollection<IView>
    {
        #region Fields

        /// <summary>
        /// Defines the CommandParameterProperty
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty =
            BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(ContextMenuItemCollection),
            defaultValue: default,
            propertyChanged: OnCommandParameterPropertyChanged);

        /// <summary>
        /// Defines the CommandProperty
        /// </summary>
        public static readonly BindableProperty CommandProperty =
            BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(ContextMenuItemCollection),
            defaultValue: default,
            propertyChanged: OnCommandPropertyChanged);

        /// <summary>
        /// The menu items property
        /// </summary>
        public static readonly BindableProperty MenuItemsProperty =
            BindableProperty.Create(
            nameof(MenuItems),
            typeof(ICollection<IView>),
            typeof(ContextMenuItemCollection),
            defaultValue: null,
            propertyChanged: OnMenuItemsPropertyChanged);

        /// <summary>
        /// Defines the SetBindingContextToAnchorProperty
        /// </summary>
        public static readonly BindableProperty SetBindingContextToAnchorProperty =
            BindableProperty.Create(
            nameof(SetBindingContextToAnchor),
            typeof(bool),
            typeof(ContextMenuItemCollection),
            defaultValue: default,
            propertyChanged: OnSetBindingContextToAnchorPropertyChanged);

        /// <summary>
        /// Defines the contextMenuButtonPopup
        /// </summary>
        // private ContextMenuButtonPopup contextMenuButtonPopup = new ContextMenuButtonPopup();

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextMenuItemCollection"/> class.
        /// </summary>
        public ContextMenuItemCollection()
        {
            this.MenuItems = new ObservableCollection<IView>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Command
        /// </summary>
        public ICommand Command
        {
            get
            {
                return (ICommand)this.GetValue(CommandProperty);
            }

            set
            {
                this.SetValue(CommandProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the CommandParameter
        /// </summary>
        public object CommandParameter
        {
            get
            {
                return (object)this.GetValue(CommandParameterProperty);
            }

            set
            {
                this.SetValue(CommandParameterProperty, value);
            }
        }

        ///// <summary>
        ///// Gets the ContextMenuButtonPopup
        ///// </summary>
        //public ContextMenuButtonPopup ContextMenuButtonPopup
        //{
        //    get { return this.contextMenuButtonPopup; }
        //}

        // public ObservableCollection<IView> MenuItems

        /// <summary>
        /// Gets or sets the menu items
        /// </summary>
        public ICollection<IView> MenuItems
        {
            get
            {
                return (ICollection<IView>)this.GetValue(
                    MenuItemsProperty);
            }
            set
            {
                this.SetValue(MenuItemsProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether SetBindingContextToAnchor
        /// Gets or sets the SetBindingContextToAnchor.
        /// </summary>
        public bool SetBindingContextToAnchor
        {
            get
            {
                return (bool)this.GetValue(SetBindingContextToAnchorProperty);
            }

            set
            {
                this.SetValue(SetBindingContextToAnchorProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnCommandParameterPropertyChanged
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCommandParameterPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItemCollection declaringType = (ContextMenuItemCollection)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandParameterPropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCommandPropertyChanged
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItemCollection declaringType = (ContextMenuItemCollection)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }

        /// <summary>
        /// On menu items property changed
        /// </summary>
        /// <param name="bindable">The bindable</param>
        /// <param name="oldValue">The old value</param>
        /// <param name="newValue">The new value</param>
        private static void OnMenuItemsPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItemCollection declaringType = (ContextMenuItemCollection)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnMenuItemsPropertyChanged((System.Collections.ICollection)oldValue, (System.Collections.ICollection)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSetBindingContextToAnchorPropertyChanged
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnSetBindingContextToAnchorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuItemCollection declaringType = (ContextMenuItemCollection)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSetBindingContextToAnchorPropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The ContextMenuItemCollection_BindingContextChanged
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/></param>
        /// <param name="e">The e<see cref="EventArgs"/></param>
        private void ContextMenuItemCollection_BindingContextChanged(object? sender, EventArgs e)
        {
        }

        /// <summary>
        /// The OnCommandParameterPropertyChanged
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private void OnCommandParameterPropertyChanged(object oldValue, object newValue)
        {
        }

        /// <summary>
        /// The OnCommandPropertyChanged
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ICommandMapper" /></param>
        /// <param name="newValue">The newValue<see cref="ICommandMapper" /></param>
        private void OnCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {
        }

        /// <summary>
        /// On menu items collection changed
        /// </summary>
        /// <param name="sender">The sender</param>
        /// <param name="e">The E</param>
        private void OnMenuItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Reset:
                    break;

                case NotifyCollectionChangedAction.Add:

                    foreach (View item in e.NewItems)
                    {
                        Debug.WriteLine("Newly added View: " + item.GetType().Name);

                        // item.BindingContext = this.BindingContext;

                        // Todo: reactivate this, if everything is working like expexted
                        // this.ContextMenuButtonPopup.AddMenuItem(item);

                        // item.BindingContext = this.BindingContext;
                        // this.contextMenuButtonPopup.AddMenuItem(item);
                        // this.contextMenuButtonPopup.verticalStackLayout.Children.Add(item);
                    }

                    // this.AddItems(e.NewItems);
                    break;

                case NotifyCollectionChangedAction.Remove:
                    // this.RemoveItems(e.OldItems);
                    foreach (IView item in e.OldItems)
                    {
                        Debug.WriteLine("Newly added View: " + item.GetType().Name);
                        // this.contextMenuButtonPopup.verticalStackLayout.Children.Remove(item);
                    }

                    break;
            }
        }

        /// <summary>
        /// On menu items property changed
        /// </summary>
        /// <param name="oldValue">The old value</param>
        /// <param name="newValue">The new value</param>
        private void OnMenuItemsPropertyChanged(System.Collections.ICollection oldValue, System.Collections.ICollection newValue)
        {
            if (oldValue != null)
            {
                if (oldValue is INotifyCollectionChanged observableCollection)
                {
                    observableCollection.CollectionChanged -= this.OnMenuItemsCollectionChanged;
                }
            }

            if (newValue != null)
            {
                if (newValue is INotifyCollectionChanged observableCollection)
                {
                    observableCollection.CollectionChanged += this.OnMenuItemsCollectionChanged;
                }
            }
        }

        /// <summary>
        /// The OnSetBindingContextToAnchorPropertyChanged
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" /></param>
        /// <param name="newValue">The newValue<see cref="bool" /></param>
        private void OnSetBindingContextToAnchorPropertyChanged(bool oldValue, bool newValue)
        {
            // this.ContextMenuButtonPopup.SetBindingContextToAnchor = newValue;
        }

        #endregion
    }
}
