// <copyright file="TabItem.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// The tab item v2.
    /// </summary>
    [ContentProperty(nameof(Content))]
    public partial class TabItem : View // BindableObject
    {
        #region Fields

        /// <summary>
        /// Defines the ContentProperty.
        /// </summary>
        public static readonly BindableProperty ContentProperty =
            BindableProperty.Create(
            nameof(Content),
            typeof(View),
            typeof(TabItem),
            defaultValue: default,
            propertyChanged: OnContentPropertyChanged);


        /// <summary>
        /// Defines the TabItemIndicator.
        /// </summary>
        public TabItemIndicator TabItemIndicator = new TabItemIndicator();// = new TabItemIndicator();

        /// <summary>
        /// Defines the TabItemLabel.
        /// </summary>
        public TabItemLabel TabItemLabel = new TabItemLabel { IsVisible = false };

        /// <summary>
        /// Defines the headerContainer.
        /// </summary>
        private Grid? headerContainer;

        /// <summary>
        /// Defines the isSelected.
        /// </summary>
        private bool isSelected = false;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="TabItem"/> class.
        /// </summary>
        public TabItem()
        {
            this.InitializeComponent();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Content.
        /// </summary>
        public View Content
        {
            get
            {
                return (View)this.GetValue(ContentProperty);
            }

            set
            {
                this.SetValue(ContentProperty, value);
            }
        }

        /// <summary>
        /// Gets the HeaderContent.
        /// </summary>
        public View? HeaderContent => this.headerContainer;

        /// <summary>
        /// Gets or sets a value indicating whether IsSelected.
        /// </summary>
        public bool IsSelected
        {
            get
            {
                return this.isSelected;
            }
            set
            {
                this.isSelected = value;
                this.Content.IsVisible = value;
                this.TabItemIndicator.Opacity = value ? 1 : 0.5;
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
            TabItem declaringType = (TabItem)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnContentPropertyChanged((View)oldValue, (View)newValue);
                }
            }
        }

        private Image? TabImage; // = new Image { HeightRequest = 20, WidthRequest = 20, Margin = new Thickness(5) };

        /// <summary>
        /// The InitializeComponent.
        /// </summary>
        private void InitializeComponent()
        {
            this.headerContainer = new Grid
            {
                ColumnSpacing = 0,
                RowSpacing = 0,
                RowDefinitions = new RowDefinitionCollection
                {
                    new RowDefinition(GridLength.Star),
                    new RowDefinition(GridLength.Auto),
                    //new RowDefinition(GridLength.Star),
                },
                ColumnDefinitions = new ColumnDefinitionCollection
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Auto),
                },
            };

            // this.TabItemLabel.SetBinding(Label.TextProperty, new Binding(nameof(this.Title), source: this));
            // this.TabImage.SetBinding(Image.SourceProperty, new Binding(nameof(this.ImageSource), source: this));

            //this.headerContainer.Add(this.TabItemLabel, 0, 0);
            //this.headerContainer.Add(this.TabItemIndicator, 0, 1);

            //var openEyeImageSource = new FontImageSource
            //{
            //    FontFamily = LibraryTen.Resources.MaterialDesignIcons.FontFamily, // Ensure this font family is defined in your project
            //    Glyph = LibraryTen.Resources.MaterialDesignIcons.Eye, // Unicode for eye icon in MaterialDesignIcons
            //    Size = 20,
            //    Color = Colors.WhiteSmoke
            //};

            //this.TabImage = new Image
            //{
            //    Source = openEyeImageSource,
            //    // Source = "eye_icon.png", // Ensure you have this in Resources/Images
            //    HeightRequest = 20,
            //    WidthRequest = 20,
            //    Margin = new Thickness(5, 0)
            //};

            this.headerContainer.Add(this.TabItemLabel, 1, 0);
            //if (this.ImageSource != default)
            //{
            // this.headerContainer.Add(this.TabImage, 0, 0);
            // }
            // this.headerContainer.Add(this.TabItemIndicator, 1, 1);
            this.headerContainer.AddWithSpan(this.TabItemIndicator, 1, 0, 1, 2);
        }

        /// <summary>
        /// The OnContentPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="View" />.</param>
        /// <param name="newValue">The newValue<see cref="View" />.</param>
        private void OnContentPropertyChanged(View oldValue, View newValue)
        {
            if (newValue != null)
            {
                // newValue.BindingContextChanged += NewValue_BindingContextChanged;
            }
        }



        #endregion
    }
}
