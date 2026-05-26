// <copyright file="TabViewV1.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Collections.Generic;
    using System.Collections.Specialized;

    public partial class TabView : ContentView
    {
        #region TitleMarginProperty

        /// <summary>
        /// Defines the TitleMarginProperty.
        /// </summary>
        public static readonly BindableProperty TitleMarginProperty =
            BindableProperty.Create(
            nameof(TitleMargin),
            typeof(Thickness),
            typeof(TabView),
            defaultValue: default,
            propertyChanged: OnTitleMarginPropertyChanged);

        /// <summary>
        /// Gets or sets the TitleMargin.
        /// </summary>
        public Thickness TitleMargin
        {
            get
            {
                return (Thickness)this.GetValue(TitleMarginProperty);
            }

            set
            {
                this.SetValue(TitleMarginProperty, value);
            }
        }

        /// <summary>
        /// The OnTitleMarginPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnTitleMarginPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTitleMarginPropertyChanged((Thickness)oldValue, (Thickness)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTitleMarginPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Thickness" /></param>
        /// <param name="newValue">The newValue<see cref="Thickness" /></param>
        private void OnTitleMarginPropertyChanged(Thickness oldValue, Thickness newValue)
        {
            if (this.isRendered)
            {
                this.TabItemCollection.ForEach(fe => fe.TabItemLabel.Margin = newValue);
            }
        }

        #endregion TitleMargin

        #region IndicatorHeightRequestProperty

        /// <summary>
        /// Defines the IndicatorHeightRequestProperty.
        /// </summary>
        public static readonly BindableProperty IndicatorHeightRequestProperty =
            BindableProperty.Create(
            nameof(IndicatorHeightRequest),
            typeof(double),
            typeof(TabView),
            defaultValue: 2.0d,
            propertyChanged: OnIndicatorHeightRequestPropertyChanged);

        /// <summary>
        /// Gets or sets the IndicatorHeightRequest.
        /// </summary>
        public double IndicatorHeightRequest
        {
            get
            {
                return (double)this.GetValue(IndicatorHeightRequestProperty);
            }

            set
            {
                this.SetValue(IndicatorHeightRequestProperty, value);
            }
        }

        /// <summary>
        /// The OnIndicatorHeightRequestPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnIndicatorHeightRequestPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIndicatorHeightRequestPropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIndicatorHeightRequestPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnIndicatorHeightRequestPropertyChanged(double oldValue, double newValue)
        {
            if (this.isRendered)
            {
                this.TabItemCollection.ForEach(fe => this.UpdateIndicatorVisual(fe));
            }
        }

        #endregion IndicatorHeightRequest

        #region IsUnselectedIndicatorOpacityProperty

        /// <summary>
        /// Defines the IsUnselectedIndicatorOpacityProperty.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "<Pending>")]
        public static readonly BindableProperty IsUnselectedIndicatorOpacityProperty =
            BindableProperty.Create(
            nameof(IsUnselectedIndicatorOpacity),
            typeof(double),
            typeof(TabView),
            defaultValue: 0.25,
            propertyChanged: OnIsUnselectedIndicatorOpacityPropertyChanged);

        /// <summary>
        /// Gets or sets the IsUnselectedIndicatorOpacity.
        /// </summary>
        public double IsUnselectedIndicatorOpacity
        {
            get
            {
                return (double)this.GetValue(IsUnselectedIndicatorOpacityProperty);
            }

            set
            {
                this.SetValue(IsUnselectedIndicatorOpacityProperty, value);
            }
        }

        /// <summary>
        /// The OnIsUnselectedIndicatorOpacityPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnIsUnselectedIndicatorOpacityPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsUnselectedIndicatorOpacityPropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIsUnselectedIndicatorOpacityPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnIsUnselectedIndicatorOpacityPropertyChanged(double oldValue, double newValue)
        {
            if (this.isRendered)
            {
                this.TabItemCollection.Where(w => w.IsSelected == false).ForEach(fe => fe.TabItemIndicator.Opacity = newValue);
                this.TabItemCollection.Where(w => w.IsSelected == false).ForEach(fe => fe?.TabItemLabel.Opacity = newValue);
            }
        }

        #endregion IsUnselectedIndicatorOpacity

        #region IsSelectedIndicatorOpacityProperty

        /// <summary>
        /// Defines the IsSelectedIndicatorOpacityProperty.
        /// </summary>
        public static readonly BindableProperty IsSelectedIndicatorOpacityProperty =
            BindableProperty.Create(
            nameof(IsSelectedIndicatorOpacity),
            typeof(double),
            typeof(TabView),
            defaultValue: 1.0d,
            propertyChanged: OnIsSelectedIndicatorOpacityPropertyChanged);

        /// <summary>
        /// Gets or sets the IsSelectedIndicatorOpacity.
        /// </summary>
        public double IsSelectedIndicatorOpacity
        {
            get
            {
                return (double)this.GetValue(IsSelectedIndicatorOpacityProperty);
            }

            set
            {
                this.SetValue(IsSelectedIndicatorOpacityProperty, value);
            }
        }

        /// <summary>
        /// The OnIsSelectedIndicatorOpacityPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnIsSelectedIndicatorOpacityPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsSelectedIndicatorOpacityPropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIsSelectedIndicatorOpacityPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnIsSelectedIndicatorOpacityPropertyChanged(double oldValue, double newValue)
        {
            if (this.isRendered)
            {
                this.TabItemCollection.Where(w => w.IsSelected).ForEach(fe => fe.TabItemIndicator.Opacity = newValue);
            }
        }

        #endregion IsSelectedIndicatorOpacity

        #region SelectionBackgroundColorProperty

        /// <summary>
        /// Defines the SelectionBackgroundColorProperty.
        /// </summary>
        public static readonly BindableProperty SelectionBackgroundColorProperty =
            BindableProperty.Create(
            nameof(SelectionBackgroundColor),
            typeof(Color),
            typeof(TabView),
            defaultValue: default,
            propertyChanged: OnSelectionBackgroundColorPropertyChanged);

        /// <summary>
        /// Gets or sets the SelectionBackgroundColor.
        /// </summary>
        public Color SelectionBackgroundColor
        {
            get
            {
                return (Color)this.GetValue(SelectionBackgroundColorProperty);
            }

            set
            {
                this.SetValue(SelectionBackgroundColorProperty, value);
            }
        }

        /// <summary>
        /// The OnSelectionBackgroundColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnSelectionBackgroundColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSelectionBackgroundColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSelectionBackgroundColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnSelectionBackgroundColorPropertyChanged(Color oldValue, Color newValue)
        {

        }

        #endregion SelectionBackgroundColor

        #region IndicatorColorProperty

        /// <summary>
        /// Defines the IndicatorColorProperty.
        /// </summary>
        public static readonly BindableProperty IndicatorColorProperty =
            BindableProperty.Create(
            nameof(IndicatorColor),
            typeof(Color),
            typeof(TabView),
            defaultValue: default,
            propertyChanged: OnIndicatorColorPropertyChanged);

        /// <summary>
        /// Gets or sets the IndicatorColor.
        /// </summary>
        public Color IndicatorColor
        {
            get
            {
                return (Color)this.GetValue(IndicatorColorProperty);
            }

            set
            {
                this.SetValue(IndicatorColorProperty, value);
            }
        }

        /// <summary>
        /// The OnIndicatorColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnIndicatorColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIndicatorColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIndicatorColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnIndicatorColorPropertyChanged(Color oldValue, Color newValue)
        {
            if (this.isRendered)
            {
                this.TabItemCollection.ForEach(fe => this.UpdateIndicatorVisual(fe));
                // var items = this.TabItemCollection;
                // foreach (var tabItem in items.Where(w => w.IndicatorColor == default))
                // {
                //    this.UpdateIndicatorVisual(tabItem);
                //    // tabItem.IndicatorColor = newValue;
                // }
            }
        }

        #endregion IndicatorColor

        #region IndicatorCornerRadiusProperty

        /// <summary>
        /// Defines the IndicatorCornerRadiusProperty.
        /// </summary>
        public static readonly BindableProperty IndicatorCornerRadiusProperty =
            BindableProperty.Create(
            nameof(IndicatorCornerRadius),
            typeof(CornerRadius),
            typeof(TabView),
            defaultValue: new CornerRadius(8),
            propertyChanged: OnIndicatorCornerRadiusPropertyChanged);

        /// <summary>
        /// Gets or sets the IndicatorCornerRadius.
        /// </summary>
        public CornerRadius IndicatorCornerRadius
        {
            get
            {
                return (CornerRadius)this.GetValue(IndicatorCornerRadiusProperty);
            }

            set
            {
                this.SetValue(IndicatorCornerRadiusProperty, value);
            }
        }

        /// <summary>
        /// The OnIndicatorCornerRadiusPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnIndicatorCornerRadiusPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIndicatorCornerRadiusPropertyChanged((CornerRadius)oldValue, (CornerRadius)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIndicatorCornerRadiusPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="CornerRadius" /></param>
        /// <param name="newValue">The newValue<see cref="CornerRadius" /></param>
        private void OnIndicatorCornerRadiusPropertyChanged(CornerRadius oldValue, CornerRadius newValue)
        {
            if (this.isRendered)
            {
                this.TabItemCollection.ForEach(fe => this.UpdateIndicatorVisual(fe));
            }
        }

        #endregion IndicatorCornerRadius

        #region Fields

        public static readonly BindableProperty SelectedIndexProperty =
            BindableProperty.Create(
            nameof(SelectedIndex),
            typeof(int),
            typeof(TabView),
            defaultValue: 0,
            propertyChanged: OnSelectedIndexPropertyChanged);

        public static readonly BindableProperty TabItemCollectionProperty =
            BindableProperty.Create(
            nameof(TabItemCollection),
            typeof(ICollection<TabItem>),
            typeof(TabView),
            defaultValue: default,
            propertyChanged: OnTabItemCollectionPropertyChanged);

        #endregion

        #region Properties

        public int SelectedIndex
        {
            get
            {
                return (int)this.GetValue(SelectedIndexProperty);
            }

            set
            {
                this.SetValue(SelectedIndexProperty, value);
            }
        }

        public ICollection<TabItem> TabItemCollection
        {
            get
            {
                return (ICollection<TabItem>)this.GetValue(TabItemCollectionProperty);
            }

            set
            {
                this.SetValue(TabItemCollectionProperty, value);
            }
        }

        #endregion

        #region Methods

        private static void OnSelectedIndexPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSelectedIndexPropertyChanged((int)oldValue, (int)newValue);
                }
            }
        }

        private static void OnTabItemCollectionPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabView declaringType = (TabView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTabItemCollectionPropertyChanged((ICollection<TabItem?>)oldValue, (ICollection<TabItem?>)newValue);
                }
            }
        }

        private void OnSelectedIndexPropertyChanged(int oldValue, int newValue)
        {
            if (this.isRendered)
            {
                var oldSelection = this.TabItemCollection.At<TabItem>(oldValue);

                if (oldSelection != null)
                {
                    oldSelection.IsSelected = false;
                    this.UpdateVisualState(oldSelection);
                }

                var newSelection = this.TabItemCollection.At<TabItem>(newValue);

                if (newSelection != null)
                {
                    newSelection.IsSelected = true;
                    this.UpdateVisualState(newSelection);
                }
            }

            return;
        }

        private async void OnTabItemCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Reset:
                    await this.RenderTabItems();
                    break;

                case NotifyCollectionChangedAction.Add:
                    if (this.isRendered)
                    {
                        var x = e.NewItems?.OfType<TabItem>().FirstOrDefault();
                        if (x != null)
                        {
                            this.AddItem(x);
                        }
                    }

                    break;

                case NotifyCollectionChangedAction.Remove:
                    // this.RemoveItems(e.OldItems);
                    break;
            }
        }

        private void OnTabItemCollectionPropertyChanged(ICollection<TabItem?> oldValue, ICollection<TabItem?> newValue)
        {
            if (oldValue != null)
            {
                if (oldValue is INotifyCollectionChanged observableCollection)
                {
                    observableCollection.CollectionChanged -= this.OnTabItemCollectionChanged;
                }
            }

            if (newValue != null)
            {
                if (newValue is INotifyCollectionChanged observableCollection)
                {
                    observableCollection.CollectionChanged += this.OnTabItemCollectionChanged;
                }
            }
        }

        #endregion
    }
}
