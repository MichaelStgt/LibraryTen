// <copyright file="TabItem.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="TabItem" />.
    /// </summary>
    public partial class TabItem : View
    {
        /// <summary>
        /// Defines the TitleProperty.
        /// </summary>
        public static readonly BindableProperty TitleProperty =
            BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(TabItem),
            defaultValue: default,
            propertyChanged: OnTitlePropertyChanged);

        /// <summary>
        /// Gets or sets the Title.
        /// </summary>
        public string Title
        {
            get
            {
                return (string)this.GetValue(TitleProperty);
            }

            set
            {
                this.SetValue(TitleProperty, value);
            }
        }

        /// <summary>
        /// The OnTitlePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTitlePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabItem declaringType = (TabItem)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTitlePropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTitlePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private void OnTitlePropertyChanged(string oldValue, string newValue)
        {
            // this.TabItemLabel = new TabItemLabel();
            this.TabItemLabel.Text = newValue;
            if (string.IsNullOrEmpty(newValue))
            {
                this.TabItemLabel.IsVisible = false;
            }
            else
            {
                this.TabItemLabel.IsVisible = true;
            }
            // this.headerContainer.Add(this.TabItemLabel, 1, 0);
        }

        #region ImageSourceProperty

        /// <summary>
        /// Defines the ImageSourceProperty.
        /// </summary>
        public static readonly BindableProperty ImageSourceProperty =
            BindableProperty.Create(
            nameof(ImageSource),
            typeof(ImageSource),
            typeof(TabItem),
            defaultValue: default,
            propertyChanged: OnImageSourcePropertyChanged);

        /// <summary>
        /// Gets or sets the ImageSource.
        /// </summary>
        [System.ComponentModel.TypeConverter(typeof(ImageSourceConverter))]
        public ImageSource ImageSource
        {
            get
            {
                return (ImageSource)this.GetValue(ImageSourceProperty);
            }

            set
            {
                this.SetValue(ImageSourceProperty, value);
            }
        }

        /// <summary>
        /// The OnImageSourcePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnImageSourcePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            TabItem declaringType = (TabItem)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnImageSourcePropertyChanged((ImageSource)oldValue, (ImageSource)newValue);
                }
            }
        }

        /// <summary>
        /// The OnImageSourcePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ImageSource" /></param>
        /// <param name="newValue">The newValue<see cref="ImageSource" /></param>
        private void OnImageSourcePropertyChanged(ImageSource oldValue, ImageSource newValue)
        {
            this.TabImage = new Image
            {
                Aspect = Aspect.AspectFit,
                Source = newValue,
                HeightRequest = 24,
                WidthRequest = 24,
                Margin = new Thickness(4)
            };

            this.headerContainer.Add(this.TabImage, 0, 0);
        }

        #endregion ImageSource


        #region Fields

        /// <summary>
        /// Defines the IndicatorColorProperty.
        /// </summary>
        public static readonly BindableProperty IndicatorColorProperty =
            BindableProperty.Create(
            nameof(IndicatorColor),
            typeof(Color),
            typeof(TabItem),
            defaultValue: default,
            propertyChanged: OnIndicatorColorPropertyChanged);

        #endregion

        #region Properties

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

        #endregion

        #region Methods

        /// <summary>
        /// The OnIndicatorColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnIndicatorColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            if (bindable is TabItemIndicator tii)
            {
                tii.OnIndicatorColorPropertyChanged((Color)oldValue, (Color)newValue);
                return;
            }

            TabItem declaringType = (TabItem)bindable;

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
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnIndicatorColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.TabItemIndicator.IndicatorColor = newValue;
        }

        #endregion
    }
}
