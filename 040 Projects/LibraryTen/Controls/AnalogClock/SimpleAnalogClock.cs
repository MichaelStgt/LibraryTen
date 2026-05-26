// <copyright file="SimpleAnalogClock.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using System.Timers;

    /// <summary>
    /// Defines the <see cref="SimpleAnalogClock" />.
    /// We assume that the min/max value is always 0/100.
    /// </summary>
    public class SimpleAnalogClock : GraphicsView
    {
        #region IndexLengthProperty

        /// <summary>
        /// Defines the IndexLengthProperty.
        /// </summary>
        public static readonly BindableProperty IndexLengthProperty =
            BindableProperty.Create(
            nameof(IndexLength),
            typeof(double),
            typeof(SimpleAnalogClock),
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
            SimpleAnalogClock declaringType = (SimpleAnalogClock)bindable;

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
            typeof(SimpleAnalogClock),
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
            SimpleAnalogClock declaringType = (SimpleAnalogClock)bindable;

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
            typeof(SimpleAnalogClock),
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
            SimpleAnalogClock declaringType = (SimpleAnalogClock)bindable;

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
            typeof(SimpleAnalogClock),
            // defaultValue: Colors.Red,
            defaultValue: Colors.Black,
            propertyChanged: OnColorPropertyChanged);

        /// <summary>
        /// Defines the MinuteHandColorProperty.
        /// </summary>
        public static readonly BindableProperty MinuteHandColorProperty =
            BindableProperty.Create(
            nameof(MinuteHandColor),
            typeof(Color),
            typeof(SimpleAnalogClock),
            defaultValue: Colors.Red,
            propertyChanged: OnMinuteHandColorPropertyChanged);

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="SimpleAnalogClock"/> class.
        /// </summary>
        public SimpleAnalogClock()
        {
            this.SimpleAnalogClockDrawable = new SimpleAnalogClockDrawable();

            this.Loaded += this.SimpleAnalogClock_Loaded;
            this.Unloaded += this.SimpleAnalogClock_Unloaded;
            this.SizeChanged += this.SimpleAnalogClock_SizeChanged;
        }

        /// <summary>
        /// Finalizes an instance of the <see cref="SimpleAnalogClock"/> class.
        /// </summary>
        ~SimpleAnalogClock()
        {
            // this.timer = null;

            if (this.timer != null)
            {
                this.SimpleAnalogClockDrawable.IsRunning = false;
                this.timer.Stop();
                this.timer = null;
            }
        }

        #endregion Constructors

        #region Properties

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
        /// Gets or sets the SimpleAnalogClockDrawable.
        /// </summary>
        public SimpleAnalogClockDrawable SimpleAnalogClockDrawable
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
        /// The OnMinuteHandColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnMinuteHandColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            SimpleAnalogClock declaringType = (SimpleAnalogClock)bindable;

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

        /// <summary>
        /// The SimpleAnalogClock_SizeChanged.
        /// </summary>
        private void SimpleAnalogClock_SizeChanged(object? sender, EventArgs e)
        {
            if (this.timer != null && this.timer.IsRunning)
            {
                this.SimpleAnalogClockDrawable.Redraw();
            }
        }

        /// <summary>
        /// The OnParentChanged.
        /// </summary>
        protected override void OnParentChanged()
        {
            base.OnParentChanged();

            if (this.Parent != null)
            {
                this.SimpleAnalogClockDrawable.Color = this.Color;
                this.SimpleAnalogClockDrawable.MinuteHandColor = this.MinuteHandColor;
                this.SimpleAnalogClockDrawable.StrokeSize = this.StrokeSize;
                this.SimpleAnalogClockDrawable.FontSize = (float)this.FontSize;
                this.SimpleAnalogClockDrawable.IndexLength = (float)this.IndexLength;
                // Colors.Silver;
                //    // this.SimpleAnalogClockDrawable.Clockwise = this.Clockwise;
                //    // this.SimpleAnalogClockDrawable.ProgressColor = this.ProgressColor;
                //    // this.SimpleAnalogClockDrawable.Text = Math.Round(this.Value, 2).ToString();
                //    // this.SimpleAnalogClockDrawable.TextColor = this.TextColor;
                //    // this.SimpleAnalogClockDrawable.FontSize = this.FontSize;
                //    // this.SimpleAnalogClockDrawable.TrackColor = this.TrackColor;
                //    // this.SimpleAnalogClockDrawable.TrackOpacity = this.TrackOpacity;
                //    // this.SimpleAnalogClockDrawable.StrokeWidth = this.StrokeWidth;

                this.Drawable = this.SimpleAnalogClockDrawable;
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
            SimpleAnalogClock declaringType = (SimpleAnalogClock)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.Dispatcher?.Dispatch(() =>
                    {
                        if (declaringType.timer != null && declaringType.timer.IsRunning)
                        {
                            declaringType.SimpleAnalogClockDrawable.Color = (Color)newValue;
                            declaringType.Invalidate();
                        }
                    });

                    // declaringType.OnColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The SimpleAnalogClock_Loaded.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void SimpleAnalogClock_Loaded(object sender, EventArgs e)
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
        /// The SimpleAnalogClock_Unloaded.
        /// </summary>
        /// <param name="sender">The sender<see cref="object"/>.</param>
        /// <param name="e">The e<see cref="EventArgs"/>.</param>
        private void SimpleAnalogClock_Unloaded(object sender, EventArgs e)
        {
            if (this.timer != null)
            {
                this.SimpleAnalogClockDrawable.IsRunning = false;
                this.timer.Stop();
                this.timer = null;
            }
        }

        #endregion Methods
    }
}