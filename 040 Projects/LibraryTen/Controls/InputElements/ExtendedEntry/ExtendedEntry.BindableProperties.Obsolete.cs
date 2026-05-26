namespace LibraryTen.Controls
{

    public partial class ExtendedEntry : Entry, IEntry
    {
        #region CornerRadiusProperty

        /// <summary>
        /// Defines the CornerRadiusProperty.
        /// </summary>
        public static readonly BindableProperty CornerRadiusProperty =
            BindableProperty.Create(
            nameof(CornerRadius),
            typeof(double),
            typeof(ExtendedEntry),
            defaultValue: -1d,
            propertyChanged: OnCornerRadiusPropertyChanged);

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
        /// The OnCornerRadiusPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnCornerRadiusPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnCornerRadiusPropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnCornerRadiusPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnCornerRadiusPropertyChanged(double oldValue, double newValue)
        {
        }

        #endregion CornerRadius

        /// <summary>
        /// Defines the BorderColorProperty.
        /// </summary>
        public static readonly BindableProperty BorderColorProperty =
            BindableProperty.Create(
            nameof(BorderColor),
            typeof(Color),
            typeof(ExtendedEntry),
            defaultValue: default,
            propertyChanged: OnBorderColorPropertyChanged);

        /// <summary>
        /// Gets or sets the BorderColor
        /// Gets or sets a value indicating whether gets or sets BorderColor...
        /// </summary>
        public Color BorderColor
        {
            get
            {
                return (Color)this.GetValue(BorderColorProperty);
            }

            set
            {
                this.SetValue(BorderColorProperty, value);
            }
        }

        /// <summary>
        /// The OnBorderColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnBorderColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBorderColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnBorderColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnBorderColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        /// <summary>
        /// Defines the BorderThicknessProperty.
        /// </summary>
        public static readonly BindableProperty BorderThicknessProperty =
            BindableProperty.Create(
            nameof(BorderThickness),
            typeof(Thickness),
            typeof(ExtendedEntry),
            defaultValue: default,
            propertyChanged: OnBorderThicknessPropertyChanged);
        /// <summary>
        /// Gets or sets the BorderThickness
        /// Gets or sets a value indicating whether gets or sets BorderThickness...
        /// </summary>
        public Thickness BorderThickness
        {
            get
            {
                return (Thickness)this.GetValue(BorderThicknessProperty);
            }

            set
            {
                this.SetValue(BorderThicknessProperty, value);
            }
        }

        /// <summary>
        /// The OnBorderThicknessPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnBorderThicknessPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ExtendedEntry declaringType = (ExtendedEntry)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBorderThicknessPropertyChanged((Thickness)oldValue, (Thickness)newValue);
                }
            }
        }

        /// <summary>
        /// The OnBorderThicknessPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Thickness" />.</param>
        /// <param name="newValue">The newValue<see cref="Thickness" />.</param>
        private void OnBorderThicknessPropertyChanged(Thickness oldValue, Thickness newValue)
        {
        }

    }
}
