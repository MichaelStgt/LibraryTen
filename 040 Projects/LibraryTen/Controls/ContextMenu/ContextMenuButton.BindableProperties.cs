namespace LibraryTen.Controls
{
    public partial class ContextMenuButton
    {

        #region ContentPaddingProperty

        /// <summary>
        /// Defines the ContentPaddingProperty.
        /// </summary>
        public static readonly BindableProperty ContentPaddingProperty =
            BindableProperty.Create(
            nameof(ContentPadding),
            typeof(Thickness),
            typeof(ContextMenuButton),
            defaultValue: default,
            propertyChanged: OnContentPaddingPropertyChanged);

        /// <summary>
        /// Gets or sets the ContentPadding.
        /// </summary>
        public Thickness ContentPadding
        {
            get
            {
                return (Thickness)this.GetValue(ContentPaddingProperty);
            }

            set
            {
                this.SetValue(ContentPaddingProperty, value);
            }
        }

        /// <summary>
        /// The OnContentPaddingPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnContentPaddingPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuButton declaringType = (ContextMenuButton)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnContentPaddingPropertyChanged((Thickness)oldValue, (Thickness)newValue);
                }
            }
        }

        /// <summary>
        /// The OnContentPaddingPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Thickness" /></param>
        /// <param name="newValue">The newValue<see cref="Thickness" /></param>
        private void OnContentPaddingPropertyChanged(Thickness oldValue, Thickness newValue)
        {
        }

        #endregion ContentPadding


        #region BorderBrushProperty

        /// <summary>
        /// Defines the FlyoutBorderColorProperty.
        /// </summary>
        public static readonly BindableProperty FlyoutBorderColorProperty =
            BindableProperty.Create(
            nameof(FlyoutBorderColor),
            typeof(Brush),
            typeof(ContextMenuButton),
            defaultValue: default);

        /// <summary>
        /// Gets or sets the FlyoutBorderColor.
        /// </summary>
        public Brush FlyoutBorderColor
        {
            get
            {
                return (Brush)this.GetValue(FlyoutBorderColorProperty);
            }

            set
            {
                this.SetValue(FlyoutBorderColorProperty, value);
            }
        }

        #endregion BorderBrush

        /// <summary>
        /// Defines the MenuItemsProperty.
        /// </summary>
        public static readonly BindableProperty MenuItemsProperty = BindableProperty.Create(
            nameof(MenuItems),
            typeof(ICollection<ContextMenuItem>),
            typeof(ContextMenuButton),
            defaultValue: null,
            propertyChanged: OnMenuItemsPropertyChanged);

        #region FlyoutBackgroundProperty

        /// <summary>
        /// Defines the FlyoutBackgroundProperty.
        /// </summary>
        public static readonly BindableProperty FlyoutBackgroundProperty =
            BindableProperty.Create(
            nameof(FlyoutBackground),
            typeof(Color),
            typeof(ContextMenuButton),
            defaultValue: default,
            propertyChanged: OnFlyoutBackgroundPropertyChanged);

        /// <summary>
        /// Gets or sets the FlyoutBackground.
        /// </summary>
        public Color FlyoutBackground
        {
            get
            {
                return (Color)this.GetValue(FlyoutBackgroundProperty);
            }

            set
            {
                this.SetValue(FlyoutBackgroundProperty, value);
            }
        }

        /// <summary>
        /// The OnFlyoutBackgroundPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnFlyoutBackgroundPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ContextMenuButton declaringType = (ContextMenuButton)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnFlyoutBackgroundPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnFlyoutBackgroundPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnFlyoutBackgroundPropertyChanged(Color oldValue, Color newValue)
        {
        }

        #endregion FlyoutBackground

    }
}
