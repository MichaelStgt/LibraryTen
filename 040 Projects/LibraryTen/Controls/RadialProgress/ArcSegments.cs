// <copyright file="ArcSegments.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// The arc.
    /// </summary>
    public class ArcSegments : GraphicsView
    {
        #region StrokeSizeProperty

        /// <summary>
        /// Defines the StrokeSizeProperty.
        /// </summary>
        public static readonly BindableProperty StrokeSizeProperty =
            BindableProperty.Create(
            nameof(StrokeSize),
            typeof(double),
            typeof(ArcSegments),
            defaultValue: default,
            propertyChanged: OnStrokeSizePropertyChanged);

        /// <summary>
        /// Gets or sets the StrokeSize.
        /// </summary>
        public double StrokeSize
        {
            get
            {
                return (double)this.GetValue(StrokeSizeProperty);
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
            ArcSegments declaringType = (ArcSegments)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnStrokeSizePropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnStrokeSizePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="float" /></param>
        /// <param name="newValue">The newValue<see cref="float" /></param>
        private void OnStrokeSizePropertyChanged(double oldValue, double newValue)
        {
            // this.ArcSegmentDrawable.StrokeSize = newValue;
        }

        #endregion StrokeSize

        #region SegmentsProperty

        /// <summary>
        /// Defines the SegmentsProperty.
        /// </summary>
        public static readonly BindableProperty SegmentsProperty =
            BindableProperty.Create(
            nameof(Segments),
            typeof(IEnumerable<ArcSegement>),
            typeof(ArcSegments),
            defaultValue: default,
            propertyChanged: OnSegmentsPropertyChanged);

        /// <summary>
        /// Gets or sets the Segments.
        /// </summary>
        public IEnumerable<ArcSegement> Segments
        {
            get
            {
                return (IEnumerable<ArcSegement>)this.GetValue(SegmentsProperty);
            }

            set
            {
                this.SetValue(SegmentsProperty, value);
            }
        }

        /// <summary>
        /// The OnSegmentsPropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnSegmentsPropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ArcSegments declaringType = (ArcSegments)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnSegmentsPropertyChanged((IEnumerable<ArcSegement>)oldValue, (IEnumerable<ArcSegement>)newValue);
                }
            }
        }

        /// <summary>
        /// The OnSegmentsPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="IEnumerable<ArcSegement>" /></param>
        /// <param name="newValue">The newValue<see cref="IEnumerable<ArcSegement>" /></param>
        private void OnSegmentsPropertyChanged(IEnumerable<ArcSegement> oldValue, IEnumerable<ArcSegement> newValue)
        {
            // this.ArcSegmentDrawable.Segments = newValue;
            this.Invalidate();
        }

        #endregion Segments

        #region ValueProperty

        /// <summary>
        /// Defines the ValueProperty.
        /// </summary>
        public static readonly BindableProperty ValueProperty =
            BindableProperty.Create(
            nameof(Value),
            typeof(double),
            typeof(ArcSegments),
            defaultValue: default,
            propertyChanged: OnValuePropertyChanged);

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

        /// <summary>
        /// The OnValuePropertyChanged.
        /// </summary>
        /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
        /// <param name="oldValue">The oldValue<see cref="object" /></param>
        /// <param name="newValue">The newValue<see cref="object" /></param>
        private static void OnValuePropertyChanged(BindableObject bindable, object oldValue, object newValue)
        {
            ArcSegments declaringType = (ArcSegments)bindable;

            if (declaringType != null)
            {
                if (newValue != oldValue)
                {
                    declaringType.OnValuePropertyChanged((double)oldValue, (double)newValue);
                }
            }
        }

        /// <summary>
        /// The OnValuePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="double" /></param>
        /// <param name="newValue">The newValue<see cref="double" /></param>
        private void OnValuePropertyChanged(double oldValue, double newValue)
        {
            this.Invalidate();
        }

        #endregion Value

        /// <summary>
        /// Initializes a new instance of the <see cref="ArcSegments"/> class.
        /// </summary>
        public ArcSegments()
        {
            this.ArcSegmentDrawable = new ArcSegmentDrawable(this);
            this.Drawable = this.ArcSegmentDrawable;
            this.Invalidate();
        }

        /// <summary>
        /// Gets or sets the arc drawable.
        /// </summary>
        public ArcSegmentDrawable ArcSegmentDrawable
        {
            get;
            set;
        }
    }
}