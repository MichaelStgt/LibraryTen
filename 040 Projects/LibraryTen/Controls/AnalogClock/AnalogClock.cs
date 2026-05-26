// <copyright file="AnalogClock.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="AnalogClock" />.
    /// We assume that the min/max value is always 0/100.
    /// </summary>
    public class AnalogClock : GraphicsView
    {
        /// <summary>
        /// The OnParentChanged.
        /// </summary>
        protected override void OnParentChanged()
        {
            base.OnParentChanged();

            if (this.Parent != null)
            {
                this.AnalogClockDrawable.Color = this.Color;
                this.AnalogClockDrawable.HourHandColor = this.HourHandColor;
                this.AnalogClockDrawable.MinuteHandColor = this.MinuteHandColor;
                this.AnalogClockDrawable.SecondHandColor = this.SecondHandColor;
                this.AnalogClockDrawable.StrokeSize = this.StrokeSize;
                this.AnalogClockDrawable.FontSize = (float)this.FontSize;
                this.AnalogClockDrawable.IndexLength = (float)this.IndexLength;
                // Colors.Silver;
                //    // this.AnalogClockDrawable.Clockwise = this.Clockwise;
                //    // this.AnalogClockDrawable.ProgressColor = this.ProgressColor;
                //    // this.AnalogClockDrawable.Text = Math.Round(this.Value, 2).ToString();
                //    // this.AnalogClockDrawable.TextColor = this.TextColor;
                //    // this.AnalogClockDrawable.FontSize = this.FontSize;
                //    // this.AnalogClockDrawable.TrackColor = this.TrackColor;
                //    // this.AnalogClockDrawable.TrackOpacity = this.TrackOpacity;
                //    // this.AnalogClockDrawable.StrokeWidth = this.StrokeWidth;

                this.Drawable = this.AnalogClockDrawable;
            }
        }


        #region HourHandColorProperty

        /// <summary>
        /// Defines the HourHandColorProperty.
        /// </summary>
        public static readonly BindableProperty HourHandColorProperty =
            BindableProperty.Create(
            nameof(HourHandColor),
            typeof(Color),
            typeof(AnalogClock),
            defaultValue: Colors.Red,
            propertyChanged: OnHourHandColorPropertyChanged);

        /// <summary>
        /// Gets or sets the HourHandColor.
        /// </summary>
        public Color HourHandColor
        {
            get
            {
                return (Color)this.GetValue(HourHandColorProperty);
            }

            set
            {
                this.SetValue(HourHandColorProperty, value);
            }
        }

        /// <summary>
        /// The OnHourHandColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnHourHandColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            AnalogClock declaringType = (AnalogClock)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnHourHandColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnHourHandColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnHourHandColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        #endregion HourHandColor


        #region SecondHandColorProperty

        /// <summary>
        /// Defines the SecondHandColorProperty.
        /// </summary>
        public static readonly BindableProperty SecondHandColorProperty =
            BindableProperty.Create(
            nameof(SecondHandColor),
            typeof(Color),
            typeof(AnalogClock),
            defaultValue: Colors.Red,
            propertyChanged: OnSecondHandColorPropertyChanged);

        /// <summary>
        /// Gets or sets the SecondHandColor.
        /// </summary>
        public Color SecondHandColor
        {
            get
            {
                return (Color)this.GetValue(SecondHandColorProperty);
            }

            set
            {
                this.SetValue(SecondHandColorProperty, value);
            }
        }

        /// <summary>
        /// The OnSecondHandColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnSecondHandColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            AnalogClock declaringType = (AnalogClock)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSecondHandColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSecondHandColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnSecondHandColorPropertyChanged(Color oldValue, Color newValue)
        {
        }

        #endregion SecondHandColor


        /// <summary>
        /// Defines the MinuteHandColorProperty.
        /// </summary>
        public static readonly BindableProperty MinuteHandColorProperty =
            BindableProperty.Create(
            nameof(MinuteHandColor),
            typeof(Color),
            typeof(AnalogClock),
            defaultValue: Colors.Red,
            propertyChanged: OnMinuteHandColorPropertyChanged);

        /// <summary>
        /// Gets or sets the MinuteHandColor.
        /// </summary>
        public Color MinuteHandColor
        {
            get
            {
                return (Color)this.GetValue(MinuteHandColorProperty);
            }

            set
            {
                this.SetValue(MinuteHandColorProperty, value);
            }
        }

        /// <summary>
        /// The OnMinuteHandColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnMinuteHandColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            AnalogClock declaringType = (AnalogClock)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnMinuteHandColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnMinuteHandColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" /></param>
        /// <param name="newValue">The newValue<see cref="Color" /></param>
        private void OnMinuteHandColorPropertyChanged(Color oldValue, Color newValue)
        {
        }


        #region IndexLengthProperty

        /// <summary>
        /// Defines the IndexLengthProperty.
        /// </summary>
        public static readonly BindableProperty IndexLengthProperty =
            BindableProperty.Create(
            nameof(IndexLength),
            typeof(double),
            typeof(AnalogClock),
            defaultValue: 24.0d,
            propertyChanged: OnIndexLengthPropertyChanged);

        /// <summary>
        /// Gets or sets the IndexLength.
        /// </summary>
        public double IndexLength
        {
            get
            {
                return (double)this.GetValue(IndexLengthProperty);
            }

            set
            {
                this.SetValue(IndexLengthProperty, value);
            }
        }

        /// <summary>
        /// The OnIndexLengthPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnIndexLengthPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            AnalogClock declaringType = (AnalogClock)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIndexLengthPropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIndexLengthPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnIndexLengthPropertyChanged(double oldValue, double newValue)
        {
        }

        #endregion IndexLength

        #region FontSizeProperty

        /// <summary>
        /// Defines the FontSizeProperty.
        /// </summary>
        public static readonly BindableProperty FontSizeProperty =
            BindableProperty.Create(
            nameof(FontSize),
            typeof(double),
            typeof(AnalogClock),
            defaultValue: 24.0d,
            propertyChanged: OnFontSizePropertyChanged);

        /// <summary>
        /// Gets or sets the FontSize.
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
        /// The OnFontSizePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnFontSizePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            AnalogClock declaringType = (AnalogClock)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnFontSizePropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnFontSizePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnFontSizePropertyChanged(double oldValue, double newValue)
        {
        }

        #endregion FontSize

        #region StrokeSizeProperty

        /// <summary>
        /// Defines the StrokeSizeProperty.
        /// </summary>
        public static readonly BindableProperty StrokeSizeProperty =
            BindableProperty.Create(
            nameof(StrokeSize),
            typeof(float),
            typeof(AnalogClock),
            defaultValue: 4.0f,
            propertyChanged: OnStrokeSizePropertyChanged);

        /// <summary>
        /// Gets or sets the StrokeSize.
        /// </summary>
        public float StrokeSize
        {
            get
            {
                return (float)this.GetValue(StrokeSizeProperty);
            }

            set
            {
                this.SetValue(StrokeSizeProperty, value);
            }
        }

        /// <summary>
        /// The OnStrokeSizePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnStrokeSizePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            AnalogClock declaringType = (AnalogClock)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnStrokeSizePropertyChanged((float)oldValue, (float)newValue);
                }
            }
        }

        /// <summary>
        /// The OnStrokeSizePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnStrokeSizePropertyChanged(float oldValue, float newValue)
        {
        }

        #endregion StrokeSize

        #region Fields

        /// <summary>
        /// Defines the timer.
        /// </summary>
        private IDispatcherTimer? timer;

        /// <summary>
        /// Defines the ColorProperty.
        /// </summary>
        public static readonly BindableProperty ColorProperty =
            BindableProperty.Create(
            nameof(Color),
            typeof(Color),
            typeof(AnalogClock),
            // defaultValue: Colors.Red,
            defaultValue: Colors.Black,
            propertyChanged: OnColorPropertyChanged);



        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AnalogClock"/> class.
        /// </summary>
        public AnalogClock()
        {
            this.AnalogClockDrawable = new AnalogClockDrawable();

            this.Loaded += this.AnalogClock_Loaded;
            this.Unloaded += this.AnalogClock_Unloaded;
            this.SizeChanged += this.AnalogClock_SizeChanged;
        }

        /// <summary>
        /// Finalizes an instance of the <see cref="AnalogClock"/> class.
        /// </summary>
        ~AnalogClock()
        {
            // this.timer = null;

            if (this.timer != null)
            {
                this.AnalogClockDrawable.IsRunning = false;
                this.timer.Stop();
                this.timer = null;
            }
        }

        #endregion Constructors

        #region Properties



        /// <summary>
        /// Gets or sets the AnalogClockDrawable.
        /// </summary>
        public AnalogClockDrawable AnalogClockDrawable
        {
            get; set;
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

        #endregion Properties

        #region Methods


        /// <summary>
        /// The AnalogClock_SizeChanged.
        /// </summary>
        private void AnalogClock_SizeChanged(object? sender, EventArgs e)
        {
            if (this.timer != null && this.timer.IsRunning)
            {
                this.AnalogClockDrawable.Redraw();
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
            AnalogClock declaringType = (AnalogClock)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.Dispatcher?.Dispatch(() =>
                    {
                        if (declaringType.timer != null && declaringType.timer.IsRunning)
                        {
                            declaringType.AnalogClockDrawable.Color = (Color)newValue;
                            declaringType.Invalidate();
                        }
                    });

                    // declaringType.OnColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The AnalogClock_Loaded.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void AnalogClock_Loaded(object? sender, EventArgs e)
        {
            this.timer = this.Dispatcher.CreateTimer();
            this.timer.Interval = TimeSpan.FromMilliseconds(1000);
            this.timer.Tick += (s, e) =>
            {
                this.Dispatcher?.Dispatch(() =>
                {
                    if (this.timer.IsRunning)
                    {
                        this.Invalidate();
                    }
                });
            };

            this.timer.Start();
        }

        /// <summary>
        /// The AnalogClock_Unloaded.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void AnalogClock_Unloaded(object? sender, EventArgs e)
        {
            if (this.timer != null)
            {
                this.AnalogClockDrawable.IsRunning = false;
                this.timer.Stop();
                this.timer = null;
            }
        }

        #endregion Methods
    }
}