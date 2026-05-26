// <copyright file="LabeledCheckbox.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="LabeledCheckBox" />.
    /// </summary>
    public partial class LabeledCheckBox
    {
        #region Fields

        /// <summary>
        /// Defines the ContentPositionProperty.
        /// </summary>
        public static readonly BindableProperty ContentPositionProperty =
            BindableProperty.Create(
            nameof(ContentPosition),
            typeof(ContentPosition),
            typeof(LabeledCheckBox),
            defaultValue: ContentPosition.Right,
            propertyChanged: OnContentPositionPropertyChanged);

        /// <summary>
        /// Defines the IsCheckedProperty.
        /// </summary>
        public static readonly BindableProperty IsCheckedProperty =
            BindableProperty.Create(
            nameof(IsChecked),
            typeof(bool),
            typeof(LabeledCheckBox),
            defaultValue: default,
            defaultBindingMode: BindingMode.TwoWay,
            propertyChanged: OnIsCheckedPropertyChanged);

        /// <summary>
        /// Defines the OffContentProperty.
        /// </summary>
        public static readonly BindableProperty OffContentProperty =
            BindableProperty.Create(
            nameof(OffContent),
            typeof(object),
            typeof(LabeledCheckBox),
            defaultValueCreator: OffContentPropertyDefaultValueCreator,
            propertyChanged: OnOffContentPropertyChanged);

        /// <summary>
        /// Defines the OnContentProperty.
        /// </summary>
        public static readonly BindableProperty OnContentProperty =
            BindableProperty.Create(
            nameof(OnContent),
            typeof(object),
            typeof(LabeledCheckBox),
            defaultValueCreator: OnContentPropertyDefaultValueCreator,
            propertyChanged: OnContentPropertyChanged);

        /// <summary>
        /// Defines the checkboxColumn.
        /// </summary>
        private int checkboxColumn = 0;

        /// <summary>
        /// Defines the contentColumn.
        /// </summary>
        private int contentColumn = 1;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the ContentPosition.
        /// </summary>
        public ContentPosition ContentPosition
        {
            get
            {
                return (ContentPosition)this.GetValue(ContentPositionProperty);
            }

            set
            {
                this.SetValue(ContentPositionProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsChecked.
        /// </summary>
        public bool IsChecked
        {
            get
            {
                return (bool)this.GetValue(IsCheckedProperty);
            }

            set
            {
                this.SetValue(IsCheckedProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the OffContent.
        /// </summary>
        public object? OffContent
        {
            get
            {
                return (object?)this.GetValue(OffContentProperty);
            }

            set
            {
                this.SetValue(OffContentProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the OnContent.
        /// </summary>
        public object? OnContent
        {
            get
            {
                return (object?)this.GetValue(OnContentProperty);
            }

            set
            {
                this.SetValue(OnContentProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OffContentPropertyDefaultValueCreator.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        private static object? OffContentPropertyDefaultValueCreator(BindableObject bindable)
        {
            if (bindable is LabeledCheckBox lcb)
            {
                lcb.OffLabel = new Label
                {
                    Margin = new Thickness(0),
                    Text = "Off",
                    // lcb.OffLabel.VerticalOptions = LayoutOptions.Center;
                    // lcb.OffLabel.VerticalOptions = LayoutOptions.End;
                    VerticalOptions = lcb.VerticalOptions,
                    VerticalTextAlignment = TextAlignment.Center,
                };
                return lcb.OffLabel;
            }

            return default;
        }

        /// <summary>
        /// The OnContentPositionPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnContentPositionPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledCheckBox declaringType = (LabeledCheckBox)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnContentPositionPropertyChanged((ContentPosition)oldValue, (ContentPosition)newValue);
                }
            }
        }

        /// <summary>
        /// The OnContentPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnContentPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledCheckBox declaringType = (LabeledCheckBox)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnContentPropertyChanged((object?)oldValue, (object?)newValue);
                }
            }
        }

        /// <summary>
        /// The OnContentPropertyDefaultValueCreator.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        private static object? OnContentPropertyDefaultValueCreator(BindableObject bindable)
        {
            if (bindable is LabeledCheckBox lcb)
            {
                lcb.OnLabel = new Label();
                lcb.OnLabel.Margin = new Thickness(0);
                lcb.OnLabel.Text = "On";
                // lcb.OnLabel.VerticalOptions = LayoutOptions.Center;
                // lcb.OnLabel.VerticalOptions = LayoutOptions.End;
                lcb.OnLabel.VerticalOptions = lcb.VerticalOptions;
                lcb.OnLabel.VerticalTextAlignment = TextAlignment.Center;
                return lcb.OnLabel;
            }

            return null;
        }

        /// <summary>
        /// The OnIsCheckedPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnIsCheckedPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledCheckBox declaringType = (LabeledCheckBox)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsCheckedPropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnOffContentPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnOffContentPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledCheckBox declaringType = (LabeledCheckBox)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnOffContentPropertyChanged((object?)oldValue, (object?)newValue);
                }
            }
        }

        /// <summary>
        /// The OnContentPositionPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Controls.ContentPosition" />.</param>
        /// <param name="newValue">The newValue<see cref="Controls.ContentPosition" />.</param>
        private void OnContentPositionPropertyChanged(ContentPosition oldValue, ContentPosition newValue)
        {
            // this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            // this.ContentContainer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });

            if (newValue.Equals(ContentPosition.Left))
            {
                this.checkboxColumn = 1;
                this.contentColumn = 0;
            }

            this.checkBox.SetValue(Grid.ColumnProperty, this.checkboxColumn);

            if (this.OnLabel != default && this.OffLabel != default)
            {
                this.OnLabel.SetValue(Grid.ColumnProperty, this.contentColumn);
                this.OffLabel.SetValue(Grid.ColumnProperty, this.contentColumn);
            }

            if (this.OnContent is View onView)
            {
                onView.SetValue(Grid.ColumnProperty, this.contentColumn);
            }

            if (this.OffContent is View offView)
            {
                offView.SetValue(Grid.ColumnProperty, this.contentColumn);
            }
        }

        /// <summary>
        /// The OnContentPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object?" />.</param>
        /// <param name="newValue">The newValue<see cref="object?" />.</param>
        private void OnContentPropertyChanged(object? oldValue, object? newValue)
        {
            if (newValue is string sx)
            {
                this.OnLabel?.Text = sx.ToString();
            }
        }

        /// <summary>
        /// The OnIsCheckedPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool"/>.</param>
        /// <param name="newValue">The newValue<see cref="bool"/>.</param>
        private async void OnIsCheckedPropertyChanged(bool oldValue, bool newValue)
        {
            await this.SetState();
        }

        /// <summary>
        /// The OnOffContentPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object?" />.</param>
        /// <param name="newValue">The newValue<see cref="object?" />.</param>
        private void OnOffContentPropertyChanged(object? oldValue, object? newValue)
        {
            if (newValue is string sx)
            {
                this.OffLabel?.Text = sx.ToString();
            }
        }

        #endregion
    }
}
