// <copyright file="RollerView.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Collections;

    /// <summary>
    /// The roller view.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.MaintainabilityRules", "SA1400:Access modifier should be declared", Justification = "<Resolved>")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1124:Do not use regions", Justification = "<Resolved>")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1202:Elements should be ordered by access", Justification = "<Resolved>")]
    public partial class RollerView
    {
        #region Fields

        /// <summary>
        /// The item background color property.
        /// </summary>
        public static readonly BindableProperty ItemBackgroundColorProperty =
            BindableProperty.Create(
            nameof(ItemBackgroundColor),
            typeof(Color),
            typeof(RollerView),
            defaultValue: Colors.Transparent,
            propertyChanged: OnItemBackgroundColorPropertyChanged);

        /// <summary>
        /// The item font size property.
        /// </summary>
        public static readonly BindableProperty ItemFontSizeProperty =
    BindableProperty.Create(
    nameof(ItemFontSize),
    typeof(double),
    typeof(RollerView),
    defaultValue: 14.0,
    propertyChanged: OnItemFontSizePropertyChanged);

        /// <summary>
        /// The items source property.
        /// </summary>
        public static readonly BindableProperty ItemsSourceProperty =
    BindableProperty.Create(
    nameof(ItemsSource),
    typeof(IList),
    typeof(RollerView),
    defaultValue: default,
    propertyChanged: OnItemsSourcePropertyChanged);

        /// <summary>
        /// The item text color property.
        /// </summary>
        public static readonly BindableProperty ItemTextColorProperty =
    BindableProperty.Create(
    nameof(ItemTextColor),
    typeof(Color),
    typeof(RollerView),
    defaultValue: Colors.Black,
    propertyChanged: OnItemTextColorPropertyChanged);

        /// <summary>
        /// The selected item property.
        /// </summary>
        public static readonly BindableProperty SelectedItemProperty =
    BindableProperty.Create(
    nameof(SelectedItem),
    typeof(object),
    typeof(RollerView),
    defaultValue: null,
    propertyChanged: OnSelectedItemPropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the item background color.
        /// </summary>
        /// <value>A Color.</value>
        public Color ItemBackgroundColor
        {
            get
            {
                return (Color)this.GetValue(ItemBackgroundColorProperty);
            }

            set
            {
                this.SetValue(ItemBackgroundColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the item font size.
        /// </summary>
        /// <value>A double.</value>
        public double ItemFontSize
        {
            get
            {
                return (double)this.GetValue(ItemFontSizeProperty);
            }

            set
            {
                this.SetValue(ItemFontSizeProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the items source.
        /// </summary>
        /// <value>An IList.</value>
        public IList ItemsSource
        {
            get
            {
                return (IList)this.GetValue(ItemsSourceProperty);
            }

            set
            {
                this.SetValue(ItemsSourceProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the item text color.
        /// </summary>
        /// <value>A Color.</value>
        public Color ItemTextColor
        {
            get
            {
                return (Color)this.GetValue(ItemTextColorProperty);
            }

            set
            {
                this.SetValue(ItemTextColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the selected item.
        /// </summary>
        /// <value>An object.</value>
        public object SelectedItem
        {
            get
            {
                return (object)this.GetValue(SelectedItemProperty);
            }

            set
            {
                this.SetValue(SelectedItemProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// On item background color property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnItemBackgroundColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RollerView declaringType = (RollerView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnItemBackgroundColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// On item font size property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnItemFontSizePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RollerView declaringType = (RollerView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnItemFontSizePropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// On items changed.
        /// </summary>
        /// <param name="b">The B.</param>
        /// <param name="oldVal">The old val.</param>
        /// <param name="newVal">The new val.</param>
        private static void OnItemsChanged(BindableObject b, object oldVal, object newVal)
        {
            if (b is RollerView rv && newVal is IList newList)
            {
                rv.looped.Clear();
                for (int i = 0; i < rv.RepeatCount; i++)
                {
                    foreach (var item in newList)
                    {
                        rv.looped.Add(item);
                    }
                }

                rv.collection.ItemsSource = rv.looped;
                var middleIndex = rv.looped.Count / 2;
                rv.collection.ScrollTo(middleIndex, position: ScrollToPosition.Center, animate: false);
                if (rv.SelectedItem != rv.looped[middleIndex])
                {
                    rv.SelectedItem = rv.looped[middleIndex];
                }
            }
        }

        /// <summary>
        /// On items source property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnItemsSourcePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RollerView declaringType = (RollerView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnItemsSourcePropertyChanged((IList)oldValue, (IList)newValue);
                }
            }
        }

        /// <summary>
        /// On item text color property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnItemTextColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RollerView declaringType = (RollerView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnItemTextColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// On selected item property changed.
        /// </summary>
        /// <param name="bindable">The bindable.</param>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private static void OnSelectedItemPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RollerView declaringType = (RollerView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSelectedItemPropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// On item background color property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnItemBackgroundColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        /// <summary>
        /// On item font size property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnItemFontSizePropertyChanged(double oldValue, double newValue)
        {
        }

        /// <summary>
        /// On items source property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnItemsSourcePropertyChanged(IList oldValue, IList newValue)
        {
            this.looped.Clear();

            for (int i = 0; i < this.RepeatCount; i++)
            {
                foreach (var item in newValue)
                {
                    this.looped.Add(item);
                }
            }

            this.collection.ChildAdded += (s, e) =>
            {
                if (e.Element is VisualElement visualElement)
                {
                    this.CollectionChildren.Add(visualElement);
                }
            };

            // this.collection.SelectionChanged += (s, e) =>
            // {
            //    if (this.collection.SelectedItem != null)
            //    {
            //        var item = this.CollectionChildren.FirstOrDefault(fod => fod.BindingContext.Equals(e.CurrentSelection.FirstOrDefault()));
            //        if (item is View v)
            //        {
            //            v.Color = Colors.Red;
            //        }
            //    }
            // };

            this.collection.ItemsSource = this.looped;
            var middleIndex = this.looped.Count / 2;
            this.collection.ScrollTo(middleIndex, position: ScrollToPosition.Center, animate: false);

            if (this.SelectedItem != this.looped[middleIndex])
            {
                this.SelectedItem = this.looped[middleIndex];
            }
        }

        /// <summary>
        /// On item text color property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnItemTextColorPropertyChanged(Color oldValue, Color newValue)
        {
        }


        #region SelectionBackgroundColorProperty

        /// <summary>
        /// Defines the SelectionBackgroundColorProperty.
        /// </summary>
        public static readonly BindableProperty SelectionBackgroundColorProperty =
            BindableProperty.Create(
            nameof(SelectionBackgroundColor),
            typeof(Color),
            typeof(RollerView),
            defaultValue: Colors.Transparent,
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
            RollerView declaringType = (RollerView)bindable;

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


        /// <summary>
        /// On selected item property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnSelectedItemPropertyChanged(object oldValue, object newValue)
        {
            if (oldValue != null)
            {
                var item = this.CollectionChildren.FirstOrDefault(fod => fod.BindingContext.Equals(oldValue));

                if (item is View v)
                {
                    v.BackgroundColor = this.ItemBackgroundColor;
                }
            }

            if (newValue != null)
            {
                var item = this.CollectionChildren.FirstOrDefault(fod => fod.BindingContext.Equals(newValue));
                if (item is View v)
                {
                    // v.Color = Colors.Red;
                    v.BackgroundColor = this.SelectionBackgroundColor;
                }
            }

            if (!this.isScrolling && newValue != null && this.looped.IndexOf(newValue) != 0)
            {
                this.Dispatcher.Dispatch(() =>
                {
                    int middleIndex = this.looped.IndexOfMiddle(newValue);

                    // var xxx = this.looped.MiddleIndexOf(newVal, EqualityComparer<object>.Default);
                    this.collection.ScrollTo(middleIndex, position: ScrollToPosition.Center, animate: false);
                });
            }

            // The old Version. Check, if this works correctly
            throw new Exception("Check, if this works correctly");
            /*
            if (!this.isScrolling && this.looped.IndexOf(newValue) != 0)
            {
                this.Dispatcher.Dispatch(() =>
                {
                    int middleIndex = this.looped.IndexOfMiddle(newValue);

                    // var xxx = this.looped.MiddleIndexOf(newVal, EqualityComparer<object>.Default);
                    this.collection.ScrollTo(middleIndex, position: ScrollToPosition.Center, animate: false);
                });
            }
            */
        }

        #endregion
    }
}