// <copyright file="TabItemIndicator.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls.Shapes;

    public class TabItemIndicator : Border
    {
        public TabItemIndicator()
        {
            this.Margin = new Thickness(2, 0);
            this.StrokeShape = new RoundRectangle { CornerRadius = 1 };
            this.StrokeThickness = 0;
        }

        #region IndicatorColorProperty

        /// <summary>
        /// Defines the IndicatorColorProperty.
        /// </summary>
        public static readonly BindableProperty IndicatorColorProperty =
            BindableProperty.Create(
            nameof(IndicatorColor),
            typeof(Color),
            typeof(TabItemIndicator),
            defaultValue: default,
            defaultBindingMode: BindingMode.TwoWay,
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
        public static void OnIndicatorColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabItemIndicator declaringType = (TabItemIndicator)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIndicatorColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }

            //TabView tabItemType = bindable as TabView;

            //if (tabItemType != null)
            //{
            //    if (newValue != oldValue)
            //    {
            //        tabItemType.IndicatorColor = (Color)newValue;
            //        // tabItemType.OnIndicatorColorPropertyChanged((Color)oldValue, (Color)newValue);
            //    }
            //}
        }

        /// <summary>
        /// The OnIndicatorColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        public void OnIndicatorColorPropertyChanged(Color oldValue, Color newValue)
        {
            if (this.BackgroundColor == default)
            {
                this.BackgroundColor = newValue;
            }
            // Debug.WriteLine($"Set the IndicatorColor from TabItemIndicator.OnIndicatorColorPropertyChanged to {newValue.ToString()}");
        }

        #endregion IndicatorColor
    }
}
