// <copyright file="LabeledContentView.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.ComponentModel;

    // using Microsoft.Maui.Controls;

    /// <summary>
    /// The labeled content view2.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "<Pending>")]
    public partial class LabeledContentView : ContentView
    {
        #region ValidationProperties

        /// <summary>
        /// Identifies the PropertyName bindable property.
        /// </summary>
        public static readonly BindableProperty PropertyNameProperty =
            BindableProperty.Create(
                nameof(PropertyName),
                typeof(string),
                typeof(LabeledContentView),
                default(string),
                propertyChanged: OnPropertyNamePropertyChanged);

        /// <summary>
        /// Identifies the ErrorColor bindable property.
        /// </summary>
        public static readonly BindableProperty ErrorColorProperty =
            BindableProperty.Create(
                nameof(ErrorColor),
                typeof(Brush),
                typeof(LabeledContentView),
                defaultValue: null);
        // new SolidColorBrush(Color.FromArgb("#FFF2F2")));
        // new SolidColorBrush(Colors.Transparent));

        /// <summary>
        /// Gets or sets the PropertyName to validate.
        /// </summary>
        public string PropertyName
        {
            get => (string)this.GetValue(PropertyNameProperty);
            set => this.SetValue(PropertyNameProperty, value);
        }

        /// <summary>
        /// Gets or sets the ErrorColor brush used for background highlighting.
        /// </summary>
        public Brush ErrorColor
        {
            get => (Brush)this.GetValue(ErrorColorProperty);
            set => this.SetValue(ErrorColorProperty, value);
        }

        /// <summary>
        /// Identifies the ValidationErrorFontSize bindable property.
        /// </summary>
        public static readonly BindableProperty ValidationErrorFontSizeProperty =
            BindableProperty.Create(
                nameof(ValidationErrorFontSize),
                typeof(double),
                typeof(LabeledContentView),
                12.0);

        /// <summary>
        /// Identifies the ValidationErrorTextColor bindable property.
        /// </summary>
        public static readonly BindableProperty ValidationErrorTextColorProperty =
            BindableProperty.Create(
                nameof(ValidationErrorTextColor),
                typeof(Color),
                typeof(LabeledContentView),
                Colors.Red);

        /// <summary>
        /// Gets or sets the font size of the validation error label.
        /// </summary>
        public double ValidationErrorFontSize
        {
            get => (double)this.GetValue(ValidationErrorFontSizeProperty);
            set => this.SetValue(ValidationErrorFontSizeProperty, value);
        }

        /// <summary>
        /// Gets or sets the text color of the validation error label.
        /// </summary>
        public Color ValidationErrorTextColor
        {
            get => (Color)this.GetValue(ValidationErrorTextColorProperty);
            set => this.SetValue(ValidationErrorTextColorProperty, value);
        }

        /// <summary>
        /// The OnPropertyNamePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        private static void OnPropertyNamePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnPropertyNamePropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnPropertyNamePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string"/>.</param>
        /// <param name="newValue">The newValue<see cref="string"/>.</param>
        private void OnPropertyNamePropertyChanged(string oldValue, string newValue)
        {
            if (string.IsNullOrWhiteSpace(newValue) || newValue == oldValue)
            {
                return;
            }

            // this.ApplyDisplayName();
        }

        #endregion

        #region ContentBackgroundProperty

        /// <summary>
        /// Defines the ContentBackgroundProperty.
        /// </summary>
        public static readonly BindableProperty ContentBackgroundProperty =
            BindableProperty.Create(
            nameof(ContentBackground),
            typeof(Brush),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnContentBackgroundPropertyChanged);

        /// <summary>
        /// Gets or sets the ContentBackground.
        /// </summary>
        [TypeConverter(typeof(BrushTypeConverter))]
        public Brush ContentBackground
        {
            get
            {
                return (Brush)this.GetValue(ContentBackgroundProperty);
            }

            set
            {
                this.SetValue(ContentBackgroundProperty, value);
            }
        }

        /// <summary>
        /// The OnContentBackgroundPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnContentBackgroundPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnContentBackgroundPropertyChanged((Brush)oldValue, (Brush)newValue);
                }
            }
        }

        /// <summary>
        /// The OnContentBackgroundPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Brush" /></param>
        /// <param name="newValue">The newValue<see cref="Brush" /></param>
        private void OnContentBackgroundPropertyChanged(Brush oldValue, Brush newValue)
        {
            this.ContentBorder.Background = newValue;
        }

        #endregion ContentBackground

        /// <summary>
        /// The OnTitleMarginPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Thickness" /></param>
        /// <param name="newValue">The newValue<see cref="Thickness" /></param>
        private void OnTitleMarginPropertyChanged(Thickness oldValue, Thickness newValue)
        {
            this.TitleLabel.Margin = newValue;
            this.MaxLengthHintLabel.Margin = newValue;
        }

        #region FocusedStrokeProperty

        /// <summary>
        /// Defines the FocusedStrokeProperty.
        /// </summary>
        public static readonly BindableProperty FocusedStrokeProperty =
            BindableProperty.Create(
            nameof(FocusedStroke),
            typeof(Brush),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnFocusedStrokePropertyChanged);

        /// <summary>
        /// Gets or sets the FocusedStroke.
        /// </summary>
        public Brush? FocusedStroke
        {
            get
            {
                return (Brush?)this.GetValue(FocusedStrokeProperty);
            }

            set
            {
                this.SetValue(FocusedStrokeProperty, value);
            }
        }

        /// <summary>
        /// The OnFocusedStrokePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnFocusedStrokePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnFocusedStrokePropertyChanged((Brush)oldValue, (Brush)newValue);
                }
            }
        }

        /// <summary>
        /// The OnFocusedStrokePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Brush" /></param>
        /// <param name="newValue">The newValue<see cref="Brush" /></param>
        private void OnFocusedStrokePropertyChanged(Brush oldValue, Brush newValue)
        {
        }

        #endregion FocusedStroke


        #region TitleMarginProperty

        /// <summary>
        /// Defines the TitleMarginProperty.
        /// </summary>
        public static readonly BindableProperty TitleMarginProperty =
            BindableProperty.Create(
            nameof(TitleMargin),
            typeof(Thickness),
            typeof(LabeledContentView),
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
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTitleMarginPropertyChanged((Thickness)oldValue, (Thickness)newValue);
                }
            }
        }



        #endregion TitleMargin

        #region Fields

        /// <summary>
        /// Defines the ContentProperty.
        /// </summary>
        public static new readonly BindableProperty ContentProperty =
            BindableProperty.Create(
            nameof(Content),
            typeof(View),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnContentPropertyChanged);

        /// <summary>
        /// Defines the LineBreakModeProperty.
        /// </summary>
        public static readonly BindableProperty LineBreakModeProperty =
            BindableProperty.Create(
            nameof(LineBreakMode),
            typeof(LineBreakMode),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnLineBreakModePropertyChanged);

        /// <summary>
        /// Defines the MaxLinesProperty.
        /// </summary>
        public static readonly BindableProperty MaxLinesProperty =
            BindableProperty.Create(
            nameof(MaxLines),
            typeof(int),
            typeof(LabeledContentView),
            defaultValue: int.MaxValue,
            propertyChanged: OnMaxLinesPropertyChanged);

        /// <summary>
        /// Defines the ResetContentMarginProperty.
        /// </summary>
        public static readonly BindableProperty ResetContentMarginProperty =
            BindableProperty.Create(
            nameof(ResetContentMargin),
            typeof(bool),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnResetContentMarginPropertyChanged);

        /// <summary>
        /// Defines the TitleProperty.
        /// </summary>
        public static readonly BindableProperty TitleProperty =
            BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(LabeledContentView),
            defaultValue: default,
            propertyChanged: OnTitlePropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Content.
        /// </summary>
        public new View? Content
        {
            get
            {
                return (View?)this.GetValue(ContentProperty);
            }
            set
            {
                this.SetValue(ContentProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the LineBreakMode.
        /// </summary>
        public LineBreakMode LineBreakMode
        {
            get
            {
                return (LineBreakMode)this.GetValue(LineBreakModeProperty);
            }

            set
            {
                this.SetValue(LineBreakModeProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the MaxLines.
        /// </summary>
        public int MaxLines
        {
            get
            {
                return (int)this.GetValue(MaxLinesProperty);
            }

            set
            {
                this.SetValue(MaxLinesProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether ResetContentMargin. Gets or sets the ResetContentMargin.
        /// </summary>
        public bool ResetContentMargin
        {
            get
            {
                return (bool)this.GetValue(ResetContentMarginProperty);
            }

            set
            {
                this.SetValue(ResetContentMarginProperty, value);
            }
        }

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

        #endregion

        #region Methods

        /// <summary>
        /// The OnContentPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnContentPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnContentPropertyChanged((View?)oldValue, (View?)newValue);
                }
            }
        }

        /// <summary>
        /// The OnLineBreakModePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnLineBreakModePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnLineBreakModePropertyChanged((LineBreakMode)oldValue, (LineBreakMode)newValue);
                }
            }
        }

        /// <summary>
        /// The OnMaxLinesPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnMaxLinesPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnMaxLinesPropertyChanged((int)oldValue, (int)newValue);
                }
            }
        }

        /// <summary>
        /// The OnResetContentMarginPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnResetContentMarginPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnResetContentMarginPropertyChanged((bool)oldValue, (bool)newValue);
                }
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
            LabeledContentView declaringType = (LabeledContentView)bindable;

            if (declaringType != null)
            {
                if (!Equals(newValue, oldValue))
                {
                    declaringType.TitleLabel.Text = newValue as string;
                    declaringType.TitleLabel.IsVisible = newValue != null ? true : false;
                    // Todo: Fix nullability warning
                    declaringType.OnTitlePropertyChanged(oldValue as string ?? string.Empty, newValue as string ?? string.Empty);
                }
            }
        }



        /// <summary>
        /// The OnLineBreakModePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="LineBreakMode" />.</param>
        /// <param name="newValue">The newValue<see cref="LineBreakMode" />.</param>
        private void OnLineBreakModePropertyChanged(LineBreakMode oldValue, LineBreakMode newValue)
        {
            this.TitleLabel.LineBreakMode = newValue;
        }

        /// <summary>
        /// The OnMaxLinesPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="int" />.</param>
        /// <param name="newValue">The newValue<see cref="int" />.</param>
        private void OnMaxLinesPropertyChanged(int oldValue, int newValue)
        {
            this.TitleLabel.MaxLines = newValue;
        }

        /// <summary>
        /// The OnResetContentMarginPropertyChanged. This is called when the ResetContentMargin property changes. Should
        /// happen only if changed during runtime.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnResetContentMarginPropertyChanged(bool oldValue, bool newValue)
        {
            if (this.OriginalContent != null)
            {
                if (newValue)
                {
                    this.OriginalContent.Margin = new Thickness(0);
                }
                else
                {
                    this.OriginalContent.Margin = this.originalMargin;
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
            this.TitleLabel.Text = newValue;
        }
        #endregion
    }
}