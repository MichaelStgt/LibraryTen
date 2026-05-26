// <copyright file="RadialGauge.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="RadialGauge" />.
    /// We assume that the min/max value is always 0/100.
    /// </summary>
    public class RadialGauge : GraphicsView
    {
        #region Fields

        /// <summary>
        /// Defines the ColorProperty.
        /// </summary>
        public static readonly BindableProperty ColorProperty =
            BindableProperty.Create(
            nameof(Color),
            typeof(Color),
            typeof(RadialGauge),
            defaultValue: Colors.Lime,
            propertyChanged: OnColorPropertyChanged);

        /// <summary>
        /// Defines the MaximumProperty.
        /// </summary>
        public static readonly BindableProperty MaxValueProperty =
            BindableProperty.Create(
            nameof(MaxValue),
            typeof(int),
            typeof(RadialGauge),
            defaultValue: 100,
            propertyChanged: OnMaxValuePropertyChanged);

        /// <summary>
        /// Defines the StrokeWidthProperty.
        /// </summary>
        public static readonly BindableProperty StrokeWidthProperty =
            BindableProperty.Create(
            nameof(StrokeWidth),
            typeof(float),
            typeof(RadialGauge),
            defaultValue: 1f,
            propertyChanged: OnStrokeWidthPropertyChanged);

        /// <summary>
        /// Defines the TrackWidthProperty.
        /// </summary>
        public static readonly BindableProperty TrackWidthProperty =
            BindableProperty.Create(
            nameof(TrackWidth),
            typeof(float),
            typeof(RadialGauge),
            defaultValue: 10f,
            propertyChanged: OnTrackWidthPropertyChanged);

        /// <summary>
        /// Defines the ValueHandColorProperty.
        /// </summary>
        public static readonly BindableProperty ValueHandColorProperty =
            BindableProperty.Create(
            nameof(ValueHandColor),
            typeof(Color),
            typeof(RadialGauge),
            defaultValue: Colors.Red,
            propertyChanged: OnValueHandColorPropertyChanged);

        /// <summary>
        /// Defines the ValueProperty.
        /// </summary>
        public static readonly BindableProperty ValueProperty =
            BindableProperty.Create(
            nameof(Value),
            typeof(int),
            typeof(RadialGauge),
            defaultValue: default,
            propertyChanged: OnValuePropertyChanged);

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RadialGauge"/> class.
        /// </summary>
        public RadialGauge()
        {
            this.RadialGaugeDrawable = new RadialGaugeDrawable();
        }

        #endregion Constructors

        #region Properties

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
        /// Gets or sets the RadialGaugeDrawable.
        /// </summary>
        public RadialGaugeDrawable RadialGaugeDrawable
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the StrokeWidth.
        /// </summary>
        public float StrokeWidth
        {
            get
            {
                return (float)this.GetValue(StrokeWidthProperty);
            }

            set
            {
                this.SetValue(StrokeWidthProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TrackWidth.
        /// </summary>
        public float TrackWidth
        {
            get
            {
                return (float)this.GetValue(TrackWidthProperty);
            }

            set
            {
                this.SetValue(TrackWidthProperty, value);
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

        /// <summary>
        /// Gets or sets the ValueHandColor.
        /// </summary>
        public Color ValueHandColor
        {
            get
            {
                return (Color)this.GetValue(ValueHandColorProperty);
            }

            set
            {
                this.SetValue(ValueHandColorProperty, value);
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
                this.RadialGaugeDrawable.Color = this.Color;
                this.RadialGaugeDrawable.MaxValue = this.MaxValue;
                this.RadialGaugeDrawable.StrokeWidth = this.StrokeWidth;
                this.RadialGaugeDrawable.TrackWidth = this.TrackWidth;
                this.RadialGaugeDrawable.Value = this.Value;

                this.Drawable = this.RadialGaugeDrawable;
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
            RadialGauge declaringType = (RadialGauge)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    // declaringType.RadialGaugeDrawable.Color = (Color)newValue;
                    // declaringType.Invalidate();

                    declaringType.OnColorPropertyChanged((Color)oldValue, (Color)newValue);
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
            RadialGauge declaringType = (RadialGauge)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnMaxValuePropertyChanged((int)oldValue, (int)newValue);
                }
            }
        }

        /// <summary>
        /// The OnStrokeWidthPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnStrokeWidthPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialGauge declaringType = (RadialGauge)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnStrokeWidthPropertyChanged((float)oldValue, (float)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTrackWidthPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTrackWidthPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialGauge declaringType = (RadialGauge)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTrackWidthPropertyChanged((float)oldValue, (float)newValue);
                }
            }
        }

        /// <summary>
        /// The OnValueHandColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnValueHandColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialGauge declaringType = (RadialGauge)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnValueHandColorPropertyChanged((Color)oldValue, (Color)newValue);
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
            RadialGauge declaringType = (RadialGauge)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnValuePropertyChanged((int)oldValue, (int)newValue);
                }
            }
        }

        /// <summary>
        /// Ons the color property changed.
        /// </summary>
        /// <param name="oldValue">The old value.</param>
        /// <param name="newValue">The new value.</param>
        private void OnColorPropertyChanged(object oldValue, object newValue)
        {
            this.RadialGaugeDrawable.Color = (Color)newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnMaxValuePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="int" />.</param>
        /// <param name="newValue">The newValue<see cref="int" />.</param>
        private void OnMaxValuePropertyChanged(int oldValue, int newValue)
        {
            this.RadialGaugeDrawable.MaxValue = (int)newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnStrokeWidthPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="float" />.</param>
        /// <param name="newValue">The newValue<see cref="float" />.</param>
        private void OnStrokeWidthPropertyChanged(float oldValue, float newValue)
        {
            this.RadialGaugeDrawable.StrokeWidth = newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnTrackWidthPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="float" />.</param>
        /// <param name="newValue">The newValue<see cref="float" />.</param>
        private void OnTrackWidthPropertyChanged(float oldValue, float newValue)
        {
            this.RadialGaugeDrawable.TrackWidth = newValue;
            this.Invalidate();
        }

        /// <summary>
        /// The OnValueHandColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnValueHandColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.RadialGaugeDrawable.ValueHandColor = newValue;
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
                this.RadialGaugeDrawable.Value = (int)newValue;
                this.Invalidate();
            }
        }

        #endregion Methods
    }
}