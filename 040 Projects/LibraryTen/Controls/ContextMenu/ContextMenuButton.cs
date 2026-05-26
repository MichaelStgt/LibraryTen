// <copyright file="ContextMenuButton.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Collections;
    using System.Collections.ObjectModel;
    using System.Collections.Specialized;
    using LibraryTen.Controls;
    // using CommunityToolkit.Maui.Views;
    using Microsoft.Maui.Controls.Shapes;

    /// <summary>
    /// Defines the <see cref="ContextMenuButton" />
    /// look at 
    /// https://github.com/the49ltd/The49.Maui.ContextMenu
    /// and
    /// C:\Repos\040 MauiNet9\Library\030 Samples\The49.Maui.ContextMenu-main\sample
    /// for an Example how to add Actions as Content.
    /// </summary>
    [ContentProperty(nameof(MenuItems))]
    public partial class ContextMenuButton : Button
    {
        #region Fields

        /// <summary>
        /// Defines the width.
        /// </summary>
        private double width = 0.0;

        #endregion

        #region Constructors

        Popover popOver = new Popover();

        /// <summary>
        /// Initializes a new instance of the <see cref="ContextMenuButton"/> class.
        /// </summary>
        public ContextMenuButton()
        {
            this.BindingContextChanged += this.ContextMenuButton_BindingContextChanged;
            this.MenuItems = new ObservableCollection<ContextMenuItem>();

            //this.contentContainer = new Grid();
            //// this.ContentBorder = new Border();
            //// this.ContentBorder.Content = this.contentContainer;

            //this.contentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            // this.contentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            //this.ContentBorder.Stroke = Colors.Red;
            //this.ContentBorder.StrokeShape = new RoundRectangle { CornerRadius = 4 };
            //this.ContentBorder.StrokeThickness = 2.0;

            this.Command = new Command(async () =>
            {
                this.popOver.Content = this.InitializeMenuContent(/*popOver*/);
                Popover.SetAttachedPopover(this, this.popOver);
                this.popOver.PlacementOptions = PlacementOptions.Auto;
                this.popOver.Show(this);
                // popOver.SetPropertyValue("AttachedPopover", this.FlyoutBackground);
                // popOver.AttachedPopover = this;

                //ContextMenuButtonPopup cmb = new ContextMenuButtonPopup();
                //cmb.Color = Colors.Transparent;
                ////if (this.FlyoutBackground != default)
                ////{
                ////    cmb.Color = this.FlyoutBackground;
                ////}

                //cmb.Content = this.InitializeMenuContent(cmb);
                //cmb.HorizontalOptions = Microsoft.Maui.Primitives.LayoutAlignment.Start;
                //// cmb.Size = new Size(this.width, 200);
                //cmb.Anchor = this;
                //cmb.CanBeDismissedByTappingOutsideOfPopup = true;
                //var result2 = await Application.Current.MainPage.ShowPopupAsync(cmb);
            });
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the MenuItems.
        /// </summary>
        public ObservableCollection<ContextMenuItem> MenuItems
        {
            get
            {
                // return (ObservableCollection<IView>)this.GetValue(MenuItemsProperty);
                return (ObservableCollection<ContextMenuItem>)this.GetValue(MenuItemsProperty);
            }
            set
            {
                this.SetValue(MenuItemsProperty, value);
            }
        }

        #endregion

        #region Methods

        ///// <summary>
        ///// Defines the contextMenuButtonPopup
        ///// </summary>
        // private ContextMenuButtonPopup contextMenuButtonPopup = new ContextMenuButtonPopup();

        // public Grid contentContainer = new Grid(); // { HorizontalOptions = LayoutOptions.Fill, VerticalOptions = LayoutOptions.Fill };
        // public Border ContentBorder = new Border();

        // ContextMenuButtonPopup cmb;

        /// <summary>
        /// The InitializeMenuContent.
        /// </summary>
        /// <param name="popUp">The popUp<see cref="ContextMenuButtonPopup"/>.</param>
        /// <returns>The <see cref="Grid"/>.</returns>
        internal View InitializeMenuContent(/*ContextMenuButtonPopup popUp*/)
        {
            Border contentBorder = new Border();
            Grid contentContainer = new Grid();

            contentBorder.Content = contentContainer;

            contentBorder.Stroke = this.FlyoutBorderColor;
            contentBorder.StrokeShape = new RoundRectangle { CornerRadius = 4 };
            contentBorder.StrokeThickness = 0.5;

            if (this.FlyoutBackground != default)
            {
                contentBorder.BackgroundColor = this.FlyoutBackground;
            }

            // contentContainer.Children.Add(contentBorder);
            // contentContainer.Padding = new Thickness(4);
            if (this.ContentPadding != default)
            {
                // this does not make any sense as the Border is inside the contentcontainer;
                contentBorder.Padding = this.ContentPadding;
                contentContainer.Margin = this.ContentPadding;
            }

            contentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            // Label? l = null;

            // Todo: Add a ImageSource to the ContextMenuItem
            foreach (ContextMenuItem view in this.MenuItems)
            {
                Label? l = new Label();
                l.HorizontalOptions = LayoutOptions.Fill;
                l.VerticalOptions = LayoutOptions.Fill;
                l.VerticalTextAlignment = TextAlignment.Center;
                l.HorizontalTextAlignment = TextAlignment.Start;

                if (view.BackgroundColor != default)
                {
                    l.BackgroundColor = view.BackgroundColor;
                }

                if (view.TextColor != default)
                {
                    l.TextColor = view.TextColor;
                }

                l.Text = view.Text;
                TapGestureRecognizer tgr2 = new TapGestureRecognizer();
                tgr2.Command = new Command(() =>
                {
                    if (view.Command != null)
                    {
                        if (view.Command.CanExecute(view.CommandParameter))
                        {
                            view.Command.Execute(view.CommandParameter);
                        }
                    }

                    // popUp.Close();
                    this.popOver.Hide();
                });

                l.GestureRecognizers.Add(tgr2);

                contentContainer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                l.Margin = new Thickness(12);
#if ANDROID
                l.Margin = new Thickness(12);
#endif
                l.SetValue(Grid.RowProperty, contentContainer.RowDefinitions.Count - 1);
                l.SetValue(Grid.ColumnProperty, 0);
                l.SetValue(Grid.ColumnSpanProperty, 1);
                contentContainer.Children.Add(l);
                l.InvalidateMeasure();
                contentContainer.InvalidateMeasure();
            }

            // contentBorder.Padding = new Thickness(12);
#if ANDROID
            // contentBorder.Padding = new Thickness(12);
#endif
            // contentBorder.SetValue(Grid.RowSpanProperty, contentContainer.RowDefinitions.Count);
            // popUp.Size = new Size(200, 200);
            // popUp.HorizontalOptions = Microsoft.Maui.Primitives.LayoutAlignment.Start;
            return contentBorder;

            // return contentContainer;
        }

        /// <summary>
        /// The OnMenuItemsPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnMenuItemsPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuButton declaringType = (ContextMenuButton)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnMenuItemsPropertyChanged((ICollection)oldValue, (ICollection)newValue);
                }
            }
        }

        /// <summary>
        /// The ContextMenuButton_BindingContextChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void ContextMenuButton_BindingContextChanged(object? sender, EventArgs e)
        {
            foreach (ContextMenuItem view in this.MenuItems)
            {
                if (this.BindingContext != null)
                {
                    view.BindingContext = this.BindingContext;
                }
            }
        }

        /// <summary>
        /// The L_SizeChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object?"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void L_SizeChanged(object? sender, EventArgs e)
        {
            Label? l = sender as Label;
            if (l != null)
            {
                if (l.Width != double.NaN)
                {
                    if (this.width < l.Width)
                    {
                        this.width = l.Width;
                    }
                }
            }
        }

        /// <summary>
        /// The OnMenuItemsCollectionChanged.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="NotifyCollectionChangedEventArgs"/>.</param>
        private void OnMenuItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Reset:
                    // this.contextMenuButtonPopup.VerticalStackLayout.Children.Clear();
                    // this.contextMenuButtonPopup.contentContainer.Children.Clear();
                    break;

                case NotifyCollectionChangedAction.Add:

                    if (e.NewItems != null)
                    {
                        foreach (ContextMenuItem cmi in e.NewItems)
                        {
                            cmi.BindingContext = this.BindingContext;
                        }
                    }
                    //foreach (View item in e.NewItems)
                    //{
                    //    // Debug.WriteLine("Newly added View: " + item.GetType().Name);
                    //    // this.AddMenuItem(item);

                    //    // this.contextMenuButtonPopup.verticalStackLayout.Children.Add(item);
                    //}

                    // this.AddItems(e.NewItems);
                    break;

                case NotifyCollectionChangedAction.Remove:
                    // this.RemoveItems(e.OldItems);
                    if (e.OldItems != null)
                    {
                        foreach (ContextMenuItem cmi in e.OldItems)
                        {
                            Debug.WriteLine("Removed items View: " + cmi.GetType().Name);
                            // this.contextMenuButtonPopup.VerticalStackLayout.Children.Remove(item);
                            // this.contextMenuButtonPopup.contentContainer.Children.Remove(item);
                        }
                    }
                    break;
            }
        }

        /// <summary>
        /// The OnMenuItemsPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ICollection"/>.</param>
        /// <param name="newValue">The newValue<see cref="ICollection"/>.</param>
        private void OnMenuItemsPropertyChanged(ICollection oldValue, ICollection newValue)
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

        #endregion
    }
}
