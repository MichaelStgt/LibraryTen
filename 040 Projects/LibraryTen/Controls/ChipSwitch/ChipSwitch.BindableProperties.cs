// <copyright file="ChipSwitch.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls.Shapes;
    using System.Windows.Input;

    /// <summary>
    /// Defines the <see cref="ChipSwitch" />.
    /// </summary>
    public partial class ChipSwitch : ContentView
    {
        #region CommandProperty

        /// <summary>
        /// Defines the CommandProperty.
        /// </summary>
        public static readonly BindableProperty CommandProperty =
            BindableProperty.Create(
            nameof(Command),
            typeof(ICommand),
            typeof(ChipSwitch),
            defaultValue: default,
            propertyChanged: OnCommandPropertyChanged);

        /// <summary>
        /// Gets or sets the Command.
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
        /// The OnCommandPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCommandPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="ICommand" /></param>
        /// <param name="newValue">The newValue<see cref="ICommand" /></param>
        private void OnCommandPropertyChanged(ICommand oldValue, ICommand newValue)
        {
        }


        #region CommandParameterProperty

        /// <summary>
        /// Defines the CommandParameterProperty.
        /// </summary>
        public static readonly BindableProperty CommandParameterProperty =
            BindableProperty.Create(
            nameof(CommandParameter),
            typeof(object),
            typeof(ChipSwitch),
            defaultValue: default,
            propertyChanged: OnCommandParameterPropertyChanged);

        /// <summary>
        /// Gets or sets the CommandParameter.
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

        /// <summary>
        /// The OnCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCommandParameterPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCommandParameterPropertyChanged((object)oldValue, (object)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCommandParameterPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private void OnCommandParameterPropertyChanged(object oldValue, object newValue)
        {
        }

        #endregion CommandParameter


        #endregion Command




        #region Fields

        /// <summary>
        /// Defines the BackgroundColorProperty.
        /// </summary>
        public static new readonly BindableProperty BackgroundColorProperty =
            BindableProperty.Create(
            nameof(BackgroundColor),
            typeof(Color),
            typeof(ChipSwitch),
            defaultValue: Colors.Transparent,
            propertyChanged: OnBackgroundColorPropertyChanged);

        /// <summary>
        /// Defines the CornerRadiusProperty.
        /// </summary>
        public static readonly BindableProperty CornerRadiusProperty =
            BindableProperty.Create(
            nameof(CornerRadius),
            typeof(double),
            typeof(ChipSwitch),
            defaultValue: 32.0d,
            propertyChanged: OnCornerRadiusPropertyChanged);

        /// <summary>
        /// Defines the IsToggledProperty.
        /// </summary>
        public static readonly BindableProperty IsToggledProperty =
            BindableProperty.Create(
            nameof(IsToggled),
            typeof(bool),
            typeof(ChipSwitch),
            defaultValue: default,
            propertyChanged: OnIsToggledPropertyChanged);

        /// <summary>
        /// Defines the OffTextProperty.
        /// </summary>
        public static readonly BindableProperty OffTextProperty =
            BindableProperty.Create(
            nameof(OffText),
            typeof(string),
            typeof(ChipSwitch),
            defaultValue: "Off",
            propertyChanged: OnOffTextPropertyChanged);

        /// <summary>
        /// Defines the OnTextProperty.
        /// </summary>
        public static readonly BindableProperty OnTextProperty =
            BindableProperty.Create(
            nameof(OnText),
            typeof(string),
            typeof(ChipSwitch),
            defaultValue: "On",
            propertyChanged: OnOnTextPropertyChanged);

        /// <summary>
        /// Defines the ToggleColorProperty.
        /// </summary>
        public static readonly BindableProperty ToggleColorProperty =
            BindableProperty.Create(
            nameof(ToggleColor),
            typeof(Color),
            typeof(ChipSwitch),
            defaultValue: Colors.Silver,
            propertyChanged: OnToggleColorPropertyChanged);

        /// <summary>
        /// Defines the ToggledTextColorProperty.
        /// </summary>
        public static readonly BindableProperty ToggledTextColorProperty =
            BindableProperty.Create(
            nameof(ToggledTextColor),
            typeof(Color),
            typeof(ChipSwitch),
            defaultValue: default,
            propertyChanged: OnToggledTextColorPropertyChanged);

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the BackgroundColor.
        /// </summary>
        public new Color BackgroundColor
        {
            get
            {
                return (Color)this.GetValue(BackgroundColorProperty);
            }

            set
            {
                this.SetValue(BackgroundColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the CornerRadius.
        /// </summary>
        public double CornerRadius
        {
            get
            {
                return (double)this.GetValue(CornerRadiusProperty);
            }

            set
            {
                this.SetValue(CornerRadiusProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether IsToggled. Gets or sets the IsToggled.
        /// </summary>
        public bool IsToggled
        {
            get
            {
                return (bool)this.GetValue(IsToggledProperty);
            }

            set
            {
                this.SetValue(IsToggledProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the OffText.
        /// </summary>
        public string OffText
        {
            get
            {
                return (string)this.GetValue(OffTextProperty);
            }

            set
            {
                this.SetValue(OffTextProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the OnText.
        /// </summary>
        public string OnText
        {
            get
            {
                return (string)this.GetValue(OnTextProperty);
            }

            set
            {
                this.SetValue(OnTextProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the ToggleColor.
        /// </summary>
        public Color ToggleColor
        {
            get
            {
                return (Color)this.GetValue(ToggleColorProperty);
            }

            set
            {
                this.SetValue(ToggleColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the ToggledTextColor.
        /// </summary>
        public Color ToggledTextColor
        {
            get
            {
                return (Color)this.GetValue(ToggledTextColorProperty);
            }

            set
            {
                this.SetValue(ToggledTextColorProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnBackgroundColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnBackgroundColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBackgroundColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCornerRadiusPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnCornerRadiusPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCornerRadiusPropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIsToggledPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnIsToggledPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsToggledPropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnOffTextPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnOffTextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnOffTextPropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnOnTextPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnOnTextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnOnTextPropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnToggleColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnToggleColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnToggleColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnToggledTextColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnToggledTextColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ChipSwitch declaringType = (ChipSwitch)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnToggledTextColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnBackgroundColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnBackgroundColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.ContentBorder.BackgroundColor = newValue;
        }

        /// <summary>
        /// The OnCornerRadiusPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" />.</param>
        /// <param name="newValue">The newValue<see cref="double" />.</param>
        private void OnCornerRadiusPropertyChanged(double oldValue, double newValue)
        {
            if (this.ContentBorder.StrokeShape is RoundRectangle contentBorderShape)
            {
                contentBorderShape.CornerRadius = newValue;
            }

            if (this.ToggleBorder.StrokeShape is RoundRectangle toggleBorderShape)
            {
                toggleBorderShape.CornerRadius = newValue;
            }

            var x = this.ContentContainer.ColumnDefinitions[1].Width;
            this.ContentContainer.ColumnDefinitions[1].Width = new GridLength(newValue, x.GridUnitType);
        }

        /// <summary>
        /// The OnIsToggledPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnIsToggledPropertyChanged(bool oldValue, bool newValue)
        {
            this.Toggled?.Invoke(this, new ToggledEventArgs((bool)newValue));

            this.ChangeVisualState();

            this.OffLabel.SetValue(Grid.ColumnSpanProperty, newValue ? 1 : 2);
            this.OnLabel.SetValue(Grid.ColumnProperty, newValue ? 1 : 2);
            this.OnLabel.SetValue(Grid.ColumnSpanProperty, newValue ? 2 : 1);

            if (newValue)
            {
                this.ToggleBorder.SetValue(Grid.ColumnProperty, 1);
            }
            else
            {
                this.ToggleBorder.SetValue(Grid.ColumnProperty, 0);
            }

            this.SetTextColor();
        }

        /// <summary>
        /// The OnOffTextPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private void OnOffTextPropertyChanged(string oldValue, string newValue)
        {
            this.OffLabel.Text = newValue;
        }

        /// <summary>
        /// The OnOnTextPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private void OnOnTextPropertyChanged(string oldValue, string newValue)
        {
            this.OnLabel.Text = newValue;
        }

        /// <summary>
        /// The OnToggleColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnToggleColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.ToggleBorder.BackgroundColor = newValue;
        }

        /// <summary>
        /// The OnToggledTextColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnToggledTextColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.SetTextColor();
        }

        #endregion
    }
}
