// <copyright file="Meter.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="Meter" />.
    /// We assume that the min/max value is always 0/100.
    /// </summary>
    public class Meter : GraphicsView
    {
        #region Fields

        /// <summary>
        /// Defines the BorderColorProperty.
        /// </summary>
        public static readonly BindableProperty BorderColorProperty =
            BindableProperty.Create(
            nameof(BorderColor),
            typeof(Color),
            typeof(Meter),
            defaultValue: default,
            propertyChanged: OnBorderColorPropertyChanged);

        /// <summary>
        /// Defines the ColorProperty.
        /// </summary>
        public static readonly BindableProperty ColorProperty =
            BindableProperty.Create(
            nameof(Color),
            typeof(Color),
            typeof(Meter),
            defaultValue: Colors.Lime,
            propertyChanged: OnColorPropertyChanged);

        /// <summary>
        /// Defines the FillColorProperty.
        /// </summary>
        public static readonly BindableProperty FillColorProperty =
            BindableProperty.Create(
            nameof(FillColor),
            typeof(Color),
            typeof(Meter),
            defaultValue: Colors.Red,
            propertyChanged: OnFillColorPropertyChanged);

        /// <summary>
        /// Defines the MaximumProperty.
        /// </summary>
        public static readonly BindableProperty MaxValueProperty =
            BindableProperty.Create(
            nameof(MaxValue),
            typeof(int),
            typeof(Meter),
            defaultValue: 100,
            propertyChanged: OnMaxValuePropertyChanged);

        /// <summary>
        /// Defines the OrientationProperty.
        /// </summary>
        public static readonly BindableProperty OrientationProperty =
            BindableProperty.Create(
            nameof(Orientation),
            typeof(MeterOrientation),
            typeof(Meter),
            defaultValue: MeterOrientation.Vertical,
            propertyChanged: OnOrientationPropertyChanged);

        /// <summary>
        /// Defines the ShowSeriesProperty.
        /// </summary>
        public static readonly BindableProperty ShowSeriesProperty =
            BindableProperty.Create(
            nameof(ShowSeries),
            typeof(bool),
            typeof(Meter),
            defaultValue: false,
            propertyChanged: OnShowSeriesPropertyChanged);

        /// <summary>
        /// Defines the TickSizeProperty.
        /// </summary>
        public static readonly BindableProperty TickSizeProperty =
            BindableProperty.Create(
            nameof(TickSize),
            typeof(int),
            typeof(Meter),
            defaultValue: 10,
            propertyChanged: OnTickSizePropertyChanged);

        /// <summary>
        /// Defines the ValueProperty.
        /// </summary>
        public static readonly BindableProperty ValueProperty =
            BindableProperty.Create(
            nameof(Value),
            typeof(int),
            typeof(Meter),
            defaultValue: default,
            propertyChanged: OnValuePropertyChanged);

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="Meter"/> class.
        /// </summary>
        public Meter()
        {
            this.MeterDrawable = new MeterDrawable();
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets or sets the BorderColor.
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
        /// Gets or sets the Color.
        /// </summary>
        public Color Color
        {
            get
            {
                return (Color)this.GetValue(ColorProperty);
            }

            set
            {
                this.SetValue(ColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the FillColor.
        /// </summary>
        public Color FillColor
        {
            get
            {
                return (Color)this.GetValue(FillColorProperty);
            }

            set
            {
                this.SetValue(FillColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Maximium.
        /// </summary>
        public int MaxValue
        {
            get
            {
                return (int)this.GetValue(MaxValueProperty);
            }

            set
            {
                this.SetValue(MaxValueProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the MeterDrawable.
        /// </summary>
        public MeterDrawable MeterDrawable
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Orientation.
        /// </summary>
        public MeterOrientation Orientation
        {
            get
            {
                return (MeterOrientation)this.GetValue(OrientationProperty);
            }

            set
            {
                this.SetValue(OrientationProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether ShowSeries
        /// Gets or sets the ShowSeries..
        /// </summary>
        public bool ShowSeries
        {
            get
            {
                return (bool)this.GetValue(ShowSeriesProperty);
            }

            set
            {
                this.SetValue(ShowSeriesProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TickSize.
        /// </summary>
        public int TickSize
        {
            get
            {
                return (int)this.GetValue(TickSizeProperty);
            }

            set
            {
                this.SetValue(TickSizeProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        public int Value
        {
            get
            {
                return (int)this.GetValue(ValueProperty);
            }

            set
            {
                this.SetValue(ValueProperty, value);
            }
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// The OnParentChanged.
        /// </summary>
        protected override void OnParentChanged()
        {
            base.OnParentChanged();

            if (this.Parent != null)
            {
                this.MeterDrawable.BorderColor = this.BorderColor;
                this.MeterDrawable.Color = this.Color;
                this.MeterDrawable.FillColor = this.FillColor;
                this.MeterDrawable.MaxValue = this.MaxValue;
                this.MeterDrawable.ShowSeries = this.ShowSeries;
                this.MeterDrawable.TickSize = this.TickSize;
                this.MeterDrawable.Value = this.Value;

                this.Drawable = this.MeterDrawable;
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
            Meter declaringType = (Meter)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnBorderColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Meter declaringType = (Meter)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnFillColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnFillColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Meter declaringType = (Meter)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnFillColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnMaxValuePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnMaxValuePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Meter declaringType = (Meter)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnMaxValuePropertyChanged((int)oldValue, (int)newValue);
                }
            }
        }

        /// <summary>
        /// The OnOrientationPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnOrientationPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Meter declaringType = (Meter)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnOrientationPropertyChanged((MeterOrientation)oldValue, (MeterOrientation)newValue);
                }
            }
        }

        /// <summary>
        /// The OnShowSeriesPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnShowSeriesPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Meter declaringType = (Meter)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnShowSeriesPropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTickSizePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTickSizePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            Meter declaringType = (Meter)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTickSizePropertyChanged((int)oldValue, (int)newValue);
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
            Meter declaringType = (Meter)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnValuePropertyChanged((int)oldValue, (int)newValue);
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
            this.MeterDrawable.BorderColor = newValue;
            this.Invalidate();
        }

        /// <summary>
        /// Ons the color property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnColorPropertyChanged(object oldValue, object newValue)
        {
            this.MeterDrawable.Color = (Color)newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnFillColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnFillColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.MeterDrawable.FillColor = newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnMaxValuePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="int" />.</param>
        /// <param name="newValue">The newValue<see cref="int" />.</param>
        private void OnMaxValuePropertyChanged(int oldValue, int newValue)
        {
            this.MeterDrawable.MaxValue = newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnOrientationPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="MeterOrientation" />.</param>
        /// <param name="newValue">The newValue<see cref="MeterOrientation" />.</param>
        private void OnOrientationPropertyChanged(MeterOrientation oldValue, MeterOrientation newValue)
        {
            this.MeterDrawable.Orientation = newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnShowSeriesPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnShowSeriesPropertyChanged(bool oldValue, bool newValue)
        {
            this.MeterDrawable.ShowSeries = newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnTickSizePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="int" />.</param>
        /// <param name="newValue">The newValue<see cref="int" />.</param>
        private void OnTickSizePropertyChanged(int oldValue, int newValue)
        {
            this.MeterDrawable.TickSize = newValue;
            this.Invalidate();
        }

        /// <summary>
        /// Ons the value property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnValuePropertyChanged(int oldValue, int newValue)
        {
            if (newValue <= this.MaxValue)
            {
                this.MeterDrawable.Value = (int)newValue;
                this.Invalidate();
            }
        }

        #endregion Methods
    }
}