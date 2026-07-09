// <copyright file="RadialProgress.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="RadialProgress" />. We assume that the min/max value is always 0/100.
    /// </summary>
    public class RadialProgress : GraphicsView
    {
        #region Fields

        /// <summary>
        /// Defines the AutoSizeProperty.
        /// </summary>
        public static readonly BindableProperty AutoSizeProperty =
            BindableProperty.Create(
            nameof(AutoSize),
            typeof(bool),
            typeof(RadialProgress),
            defaultValue: default,
            propertyChanged: OnAutoSizePropertyChanged);

        /// <summary>
        /// Defines the ClockwiseProperty.
        /// </summary>
        public static readonly BindableProperty ClockwiseProperty =
            BindableProperty.Create(
            nameof(Clockwise),
            typeof(bool),
            typeof(RadialProgress),
            defaultValue: true,
            propertyChanged: OnClockwisePropertyChanged);

        /// <summary>
        /// Defines the FontSizeProperty.
        /// </summary>
        public static readonly BindableProperty FontSizeProperty =
            BindableProperty.Create(
            nameof(FontSize),
            typeof(double),
            typeof(RadialProgress),
            defaultValue: 0d,
            propertyChanged: OnFontSizePropertyChanged);

        /// <summary>
        /// Defines the IsTextVisibleProperty.
        /// </summary>
        public static readonly BindableProperty IsTextVisibleProperty =
            BindableProperty.Create(
            nameof(IsTextVisible),
            typeof(bool),
            typeof(RadialProgress),
            defaultValue: default,
            propertyChanged: OnIsTextVisiblePropertyChanged);

        /// <summary>
        /// Defines the MaximumProperty.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "<Pending>")]
        public static readonly BindableProperty MaximumProperty =
            BindableProperty.Create(
            nameof(Maximum),
            typeof(double),
            typeof(RadialProgress),
            defaultValue: default,
            propertyChanged: OnMaximumPropertyChanged);

        /// <summary>
        /// Defines the ProgressColorProperty.
        /// </summary>
        public static readonly BindableProperty ProgressColorProperty =
            BindableProperty.Create(
            nameof(ProgressColor),
            typeof(Color),
            typeof(RadialProgress),
            defaultValue: Colors.Red,
            propertyChanged: OnProgressColorPropertyChanged);

        /// <summary>
        /// Defines the StrokeWidthProperty.
        /// </summary>
        public static readonly BindableProperty StrokeWidthProperty =
            BindableProperty.Create(
            nameof(StrokeWidth),
            typeof(float),
            typeof(RadialProgress),
            defaultValue: 8f,
            propertyChanged: OnStrokeWidthPropertyChanged);

        /// <summary>
        /// Defines the TextColorProperty.
        /// </summary>
        public static readonly BindableProperty TextColorProperty =
            BindableProperty.Create(
            nameof(TextColor),
            typeof(Color),
            typeof(RadialProgress),
            defaultValue: Colors.Black,
            propertyChanged: OnTextColorPropertyChanged);

        /// <summary>
        /// Defines the TrackColorProperty.
        /// </summary>
        public static readonly BindableProperty TrackColorProperty =
            BindableProperty.Create(
            nameof(TrackColor),
            typeof(Color),
            typeof(RadialProgress),
            defaultValue: Colors.Silver,
            propertyChanged: OnTrackColorPropertyChanged);

        /// <summary>
        /// Defines the TrackOpacityProperty.
        /// </summary>
        public static readonly BindableProperty TrackOpacityProperty =
            BindableProperty.Create(
            nameof(TrackOpacity),
            typeof(double),
            typeof(RadialProgress),
            defaultValue: 0.3d,
            propertyChanged: OnTrackOpacityPropertyChanged);

        /// <summary>
        /// Defines the ValueProperty.
        /// </summary>
        public static readonly BindableProperty ValueProperty =
            BindableProperty.Create(
            nameof(Value),
            typeof(double),
            typeof(RadialProgress),
            defaultValue: default,
            propertyChanged: OnValuePropertyChanged);

        /// <summary>
        /// Defines the lastSize.
        /// </summary>
        private Size lastSize = new Size(0, 0);

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RadialProgress"/> class.
        /// </summary>
        public RadialProgress()
        {
            this.ProgressDrawable = new RadialProgressDrawable();
            // this.SizeChanged += this.RadialProgress_SizeChanged;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether AutoSize. Gets or sets the AutoSize.
        /// </summary>
        public bool AutoSize
        {
            get
            {
                return (bool)this.GetValue(AutoSizeProperty);
            }

            set
            {
                this.SetValue(AutoSizeProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether Clockwise Gets or sets the Clockwise.
        /// </summary>
        public bool Clockwise
        {
            get
            {
                return (bool)this.GetValue(ClockwiseProperty);
            }

            set
            {
                this.SetValue(ClockwiseProperty, value);
            }
        }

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
        /// Gets or sets a value indicating whether IsTextVisible Gets or sets the IsTextVisible.
        /// </summary>
        public bool IsTextVisible
        {
            get
            {
                return (bool)this.GetValue(IsTextVisibleProperty);
            }

            set
            {
                this.SetValue(IsTextVisibleProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Maximum.
        /// </summary>
        public double Maximum
        {
            get
            {
                return (double)this.GetValue(MaximumProperty);
            }

            set
            {
                this.SetValue(MaximumProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the ProgressColor.
        /// </summary>
        public Color ProgressColor
        {
            get
            {
                return (Color)this.GetValue(ProgressColorProperty);
            }

            set
            {
                this.SetValue(ProgressColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the ProgressDrawable.
        /// </summary>
        public RadialProgressDrawable ProgressDrawable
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
        /// Gets or sets the TextColor.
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
        /// Gets or sets the TrackColor.
        /// </summary>
        public Color TrackColor
        {
            get
            {
                return (Color)this.GetValue(TrackColorProperty);
            }

            set
            {
                this.SetValue(TrackColorProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the TrackOpacity.
        /// </summary>
        public double TrackOpacity
        {
            get
            {
                return (double)this.GetValue(TrackOpacityProperty);
            }

            set
            {
                this.SetValue(TrackOpacityProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the Value.
        /// </summary>
        public double Value
        {
            get
            {
                return (double)this.GetValue(ValueProperty);
            }

            set
            {
                this.SetValue(ValueProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnParentChanged.
        /// </summary>
        protected override void OnParentChanged()
        {
            base.OnParentChanged();

            if (this.Parent != null)
            {
                this.ProgressDrawable.Clockwise = this.Clockwise;
                this.ProgressDrawable.ProgressColor = this.ProgressColor;
                this.ProgressDrawable.Text = Math.Round(this.Value, 2).ToString();
                this.ProgressDrawable.TextColor = this.TextColor;
                this.ProgressDrawable.FontSize = this.FontSize;
                this.ProgressDrawable.TrackColor = this.TrackColor;
                this.ProgressDrawable.TrackOpacity = this.TrackOpacity;
                this.ProgressDrawable.StrokeWidth = this.StrokeWidth;

                this.Drawable = this.ProgressDrawable;
            }
        }

        /// <summary>
        /// The OnAutoSizePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnAutoSizePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnAutoSizePropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnClockwisePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnClockwisePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnClockwisePropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnFontSizePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnFontSizePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnFontSizePropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnIsTextVisiblePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnIsTextVisiblePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnIsTextVisiblePropertyChanged((bool)oldValue, (bool)newValue);
                }
            }
        }

        /// <summary>
        /// The OnMaximumPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnMaximumPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnMaximumPropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnProgressColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnProgressColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnProgressColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnStrokeWidthDefaultValueCreator.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject"/>.</param>
        /// <returns>The <see cref="object"/>.</returns>
        private static object OnStrokeWidthDefaultValueCreator(BindableObject bindable)
        {
            float defaultValue = 8f;
            // InitializeDrawable(bindable);
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (declaringType.ProgressDrawable != null)
                {
                    declaringType.ProgressDrawable.StrokeWidth = defaultValue;
                }
            }

            return defaultValue;
        }

        /// <summary>
        /// The OnStrokeWidthPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnStrokeWidthPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnStrokeWidthPropertyChanged((float)oldValue, (float)newValue);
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
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTextColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTrackColorPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTrackColorPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTrackColorPropertyChanged((Color)oldValue, (Color)newValue);
                }
            }
        }

        /// <summary>
        /// The OnTrackOpacityPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" />.</param>
        /// <param name="oldValue">The oldValue<see cref="object" />.</param>
        /// <param name="newValue">The newValue<see cref="object" />.</param>
        private static void OnTrackOpacityPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnTrackOpacityPropertyChanged((double)oldValue, (double)newValue);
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
            RadialProgress declaringType = (RadialProgress)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnValuePropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnAutoSizePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnAutoSizePropertyChanged(bool oldValue, bool newValue)
        {
        }

        /// <summary>
        /// The OnClockwisePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnClockwisePropertyChanged(bool oldValue, bool newValue)
        {
            this.ProgressDrawable.Clockwise = newValue;
            this.Dispatcher.Dispatch(() =>
            {
                this.Invalidate();
            });
        }

        /// <summary>
        /// The OnFontSizePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" />.</param>
        /// <param name="newValue">The newValue<see cref="double" />.</param>
        private void OnFontSizePropertyChanged(double oldValue, double newValue)
        {
            this.ProgressDrawable.FontSize = newValue;
            this.Dispatcher.Dispatch(() =>
            {
                this.Invalidate();
            });
        }

        /// <summary>
        /// The OnIsTextVisiblePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="bool" />.</param>
        /// <param name="newValue">The newValue<see cref="bool" />.</param>
        private void OnIsTextVisiblePropertyChanged(bool oldValue, bool newValue)
        {
            this.ProgressDrawable.IsTextVisible = newValue;
            this.Dispatcher.Dispatch(() =>
            {
                this.Invalidate();
            });
        }

        /// <summary>
        /// The OnMaximumPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="int" />.</param>
        /// <param name="newValue">The newValue<see cref="int" />.</param>
        private void OnMaximumPropertyChanged(double oldValue, double newValue)
        {
        }

        /// <summary>
        /// The OnProgressColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnProgressColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.ProgressDrawable.ProgressColor = newValue;
            this.Dispatcher.Dispatch(() =>
            {
                this.Invalidate();
            });
        }

        /// <summary>
        /// The OnStrokeWidthPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="float" />.</param>
        /// <param name="newValue">The newValue<see cref="float" />.</param>
        private void OnStrokeWidthPropertyChanged(float oldValue, float newValue)
        {
            if (this.ProgressDrawable != null)
            {
                this.ProgressDrawable.StrokeWidth = newValue;
                this.Dispatcher.Dispatch(() =>
                {
                    this.Invalidate();
                });
            }
        }

        /// <summary>
        /// The OnTextColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnTextColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.ProgressDrawable.TextColor = newValue;
            this.Dispatcher.Dispatch(() =>
            {
                this.Invalidate();
            });
        }

        /// <summary>
        /// The OnTrackColorPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Color" />.</param>
        /// <param name="newValue">The newValue<see cref="Color" />.</param>
        private void OnTrackColorPropertyChanged(Color oldValue, Color newValue)
        {
            this.ProgressDrawable.TrackColor = newValue;
            this.Dispatcher.Dispatch(() =>
            {
                this.Invalidate();
            });
        }

        /// <summary>
        /// The OnTrackOpacityPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" />.</param>
        /// <param name="newValue">The newValue<see cref="double" />.</param>
        private void OnTrackOpacityPropertyChanged(double oldValue, double newValue)
        {
            this.ProgressDrawable.TrackOpacity = newValue;
            this.Dispatcher.Dispatch(() =>
            {
                this.Invalidate();
            });
        }

        /// <summary>
        /// The OnValuePropertyChanged. https://sciencing.com/convert-percentage-degree-8224583.html.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" />.</param>
        /// <param name="newValue">The newValue<see cref="double" />.</param>
        private void OnValuePropertyChanged(double oldValue, double newValue)
        {
            if (this.Maximum != default && newValue > this.Maximum)
            {
                return;
            }

            // if (newValue > this.Maximum)
            // {
            //    this.Maximum = newValue;
            // }

            int endAngle;

            if (this.Maximum != default)
            {
                endAngle = (int)((newValue * 360) / this.Maximum);
            }
            else
            {
                endAngle = (int)((newValue * 360) / 360);
            }

            //// recalculate the value depending on the Maximum

            ////if (newValue > 360)
            ////{
            // Debug.WriteLine(string.Empty);

            // double normalizedValue = newValue / (this.Maximum == 0 ? 360 : this.Maximum) * 360;

            // normalizedValue = newValue / (this.Maximum == 0 ? 360 : this.Maximum) * 360;

            // if (normalizedValue != default)
            // {
            //    // endAngle = (int)(normalizedValue / this.Maximum * 360);
            //    endAngle = (int)((newValue * 360) / this.Maximum);

            // Debug.WriteLine($"newValue: {newValue}, endAngle: {endAngle}");
            // }
            // else
            // {
            //    endAngle = (int)(newValue / 100 * 360);
            // }

            // Debug.WriteLine($"NewValue is {newValue}, EndAngle is {endAngle}");

            if (endAngle >= 0 && endAngle <= 360)
            {
                this.ProgressDrawable.StartAngle = 0F;
                // this.ProgressDrawable.StartAngle = (float)35;
                this.ProgressDrawable.EndAngle = (float)endAngle;
            }

            this.ProgressDrawable.Text = Math.Round((float)newValue, 2).ToString();
            // this.ProgressDrawable.Text = Math.Round((float)endAngle, 2).ToString();
            this.Dispatcher.Dispatch(() =>
            {
                this.Invalidate();
            });
        }

        ///// <summary>
        ///// The RadialProgress_SizeChanged.
        ///// </summary>
        ///// <param name="sender">The sender<see cref="object?"/>.</param>
        ///// <param name="e">The e<see cref="EventArgs"/>.</param>
        //private void RadialProgress_SizeChanged(object? sender, EventArgs e)
        //{
        //    return;

        //    if (this.AutoSize && this.lastSize == new Size(0, 0))
        //    {
        //        double x = Math.Truncate(Math.Max(this.Width, this.Height));

        //        if (this.lastSize == new Size(x, x))
        //        {
        //            return;
        //        }

        //        this.lastSize = new Size(x, x);

        //        if (this.lastSize != default)
        //        {
        //            this.WidthRequest = this.lastSize.Width;
        //            this.HeightRequest = this.lastSize.Height;
        //        }
        //    }
        //}

        #endregion
    }
}
