// <copyright file="PagePlatformHeader.xaml.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Windows.Input;

    /// <summary>
    /// Defines the <see cref="PagePlatformHeader" />.
    /// </summary>
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PagePlatformHeader : ContentView
    {
        public ICommand HideContentCommand
        {
            get;
            set;
        }

        #region IsHiddenProperty

        /// <summary>
        /// Defines the IsHiddenProperty.
        /// </summary>
        public static readonly BindableProperty IsHiddenProperty =
            BindableProperty.Create(
            nameof(IsHidden),
            typeof(bool),
            typeof(PagePlatformHeader),
            defaultValue: true);

        /// <summary>
        /// Gets or sets the IsHidden.
        /// </summary>
        public bool IsHidden
        {
            get
            {
                return (bool)this.GetValue(IsHiddenProperty);
            }

            set
            {
                this.SetValue(IsHiddenProperty, value);
            }
        }

        #endregion IsHidden


        #region SymbolFontSizeProperty

        /// <summary>
        /// Defines the SymbolFontSizeProperty.
        /// </summary>
        public static readonly BindableProperty SymbolFontSizeProperty =
            BindableProperty.Create(
            nameof(SymbolFontSize),
            typeof(double),
            typeof(PagePlatformHeader),
            defaultValue: 18.0,
            propertyChanged: OnSymbolFontSizePropertyChanged);

        /// <summary>
        /// Gets or sets the SymbolFontSize.
        /// </summary>
        public double SymbolFontSize
        {
            get
            {
                return (double)this.GetValue(SymbolFontSizeProperty);
            }

            set
            {
                this.SetValue(SymbolFontSizeProperty, value);
            }
        }

        /// <summary>
        /// The OnSymbolFontSizePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnSymbolFontSizePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            PagePlatformHeader declaringType = (PagePlatformHeader)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSymbolFontSizePropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSymbolFontSizePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnSymbolFontSizePropertyChanged(double oldValue, double newValue)
        {
        }

        #endregion SymbolFontSize


        #region Fields

        /// <summary>
        /// Defines the FontSizeProperty.
        /// </summary>
        public static readonly BindableProperty FontSizeProperty =
            BindableProperty.Create(
            nameof(FontSize),
            typeof(double),
            typeof(PagePlatformHeader),
            defaultValue: 10.0d,
            propertyChanged: OnFontSizePropertyChanged);

        /// <summary>
        /// Defines the InfoNameProperty.
        /// </summary>
        public static readonly BindableProperty InfoNameProperty =
            BindableProperty.Create(
            nameof(InfoName),
            typeof(string),
            typeof(PagePlatformHeader),
            defaultValue: default,
            propertyChanged: OnInfoNamePropertyChanged);

        /// <summary>
        /// Defines the PlatformProperty.
        /// </summary>
        public static readonly BindableProperty PlatformProperty =
            BindableProperty.Create(
            nameof(Platform),
            typeof(string),
            typeof(PagePlatformHeader),
            defaultValue: InitializePlatformInfo,
            propertyChanged: OnPlatformPropertyChanged);

        /// <summary>
        /// Defines the TextColorProperty.
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
            BindableProperty.Create(
            nameof(TextColor),
            typeof(Color),
            typeof(PagePlatformHeader),
            defaultValue: default,
            propertyChanged: OnTextColorPropertyChanged);

        /// <summary>
        /// Defines the ValueProperty.
        /// </summary>
        public static readonly BindableProperty ValueProperty =
            BindableProperty.Create(
            nameof(Value),
            typeof(string),
            typeof(PagePlatformHeader),
            defaultValue: default,
            propertyChanged: OnValuePropertyChanged);

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="PagePlatformHeader"/> class.
        /// </summary>
        public PagePlatformHeader()
        {
            this.InitializeComponent();
            this.HideContentCommand = new Command(() =>
            {
                this.IsHidden = !this.IsHidden;
            });
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the FontSize
        /// Gets or sets a value indicating whether gets or sets FontSize.
        /// </summary>
        public double FontSize
        {
            get
            {
                return (double)this.GetValue(FontSizeProperty);
            }

            set
            {
                this.SetValue(FontSizeProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the InfoName
        /// Gets or sets a value indicating whether gets or sets InfoName.
        /// </summary>
        public string InfoName
        {
            get
            {
                return (string)this.GetValue(InfoNameProperty);
            }

            set
            {
                this.SetValue(InfoNameProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Platform
        /// Gets or sets a value indicating whether gets or sets Platform.
        /// </summary>
        public string Platform
        {
            get
            {
                return (string)this.GetValue(PlatformProperty);
            }

            set
            {
                this.SetValue(PlatformProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TextColor
        /// Gets or sets a value indicating whether gets or sets TextColor.
        /// </summary>
        public Color TextColor
        {
            get
            {
                return (Color)this.GetValue(TextColorProperty);
            }

            set
            {
                this.SetValue(TextColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Value
        /// Gets or sets a value indicating whether gets or sets Value.
        /// </summary>
        public string Value
        {
            get
            {
                return (string)this.GetValue(ValueProperty);
            }

            set
            {
                this.SetValue(ValueProperty, value);
            }
        }

        /// <summary>
        /// Gets the InitializePlatformInfo.
        /// </summary>
        internal static string InitializePlatformInfo
        {
            get
            {
                System.Text.StringBuilder sb = new System.Text.StringBuilder();

                if (DeviceInfo.Current.Idiom == DeviceIdiom.Desktop || DeviceInfo.Current.Idiom == DeviceIdiom.Desktop)
                {
                    sb.Append($"DeviceType: {DeviceInfo.Current.DeviceType}");
                    sb.Append(", ");
                    sb.Append($"Idiom: {DeviceInfo.Current.Idiom}");
                    sb.Append($", Platform: {DeviceInfo.Current.Platform}");
                }
                else
                {
                    sb.Append($"{DeviceInfo.Current.DeviceType}");
                    sb.Append(", ");
                    sb.Append($"{DeviceInfo.Current.Idiom}");
                    sb.Append(", ");
                    sb.Append($"{DeviceInfo.Current.Platform}");
                }


                return sb.ToString();
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnFontSizePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnFontSizePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            PagePlatformHeader declaringType = (PagePlatformHeader)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnFontSizePropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnInfoNamePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnInfoNamePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            PagePlatformHeader declaringType = (PagePlatformHeader)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnInfoNamePropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnPlatformPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnPlatformPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            PagePlatformHeader declaringType = (PagePlatformHeader)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnPlatformPropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTextColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTextColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            PagePlatformHeader declaringType = (PagePlatformHeader)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTextColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnValuePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnValuePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            PagePlatformHeader declaringType = (PagePlatformHeader)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnValuePropertyChanged((string)oldValue, (string)newValue);
                }
            }
        }

        /// <summary>
        /// The OnFontSizePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" />.</param>
        /// <param name="newValue">The newValue<see cref="double" />.</param>
        private void OnFontSizePropertyChanged(double oldValue, double newValue)
        {
        }

        /// <summary>
        /// The OnInfoNamePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private void OnInfoNamePropertyChanged(string oldValue, string newValue)
        {
        }

        /// <summary>
        /// The OnPlatformPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="string" />.</param>
        /// <param name="newValue">The newValue<see cref="string" />.</param>
        private void OnPlatformPropertyChanged(string oldValue, string newValue)
        {
        }

        /// <summary>
        /// The OnTextColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnTextColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        /// <summary>
        /// The OnValuePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private void OnValuePropertyChanged(string oldValue, string newValue)
        {
        }

        #endregion
    }
}
