// <copyright file="MeterDrawable.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#pragma warning disable CS8602 // Dereference of a possibly null reference.

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Graphics;

    /// <summary>
    /// The meter drawable.
    /// </summary>
    public class MeterDrawable : IDrawable
    {
        #region Fields

        /// <summary>
        /// Defines the canvas.
        /// </summary>
        private ICanvas? canvas;

        /// <summary>
        /// Defines the height.
        /// </summary>
        private float height;

        /// <summary>
        /// Defines the meterRect.
        /// </summary>
        private Rect meterRect;

        /// <summary>
        /// Defines the width.
        /// </summary>
        private float width;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MeterDrawable"/> class.
        /// </summary>
        public MeterDrawable()
        {
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets or sets the meter border color...
        /// </summary>
        public Color? BorderColor
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the meter color...
        /// </summary>
        public Color Color { get; set; } = Colors.Black;

        /// <summary>
        /// Gets or sets the fillable color....
        /// </summary>
        public Color? FillColor
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the max value....
        /// </summary>
        public int MaxValue
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Orientation.
        /// </summary>
        public MeterOrientation Orientation { get; set; } = MeterOrientation.Vertical;

        /// <summary>
        /// Gets or sets a value indicating whether show series....
        /// </summary>
        public bool ShowSeries
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Steps.
        /// </summary>
        public int Steps { get; set; } = 20;

        /// <summary>
        /// Gets or sets the base tick size....
        /// </summary>
        public int TickSize
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the fill value....
        /// </summary>
        public int Value
        {
            get; set;
        }

        /// <summary>
        /// Gets the SeriesOffset.
        /// </summary>
        private double SeriesOffset
        {
            get
            {
                if (this.ShowSeries)
                {
                    return 10;
                }
                else
                {
                    return 0;
                }
            }
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// Draws the.
        /// </summary>
        /// <param name="canvas">The canvas.</param>
        /// <param name="dirtyRect">The dirty rect.</param>
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            this.canvas = canvas;

            this.canvas.StrokeColor = this.Color;
            this.canvas.StrokeSize = 1;

            // It doesn't seem to respect this, but putting it here anyways
            //  I just drew in the order I wanted to make sure the tick marks were on top of the fill area
            // canvas.BlendMode = BlendMode.DestinationOver;

            this.height = dirtyRect.Height;
            this.width = dirtyRect.Width;

            // Just going to take up the whole GraphicsView, makes it easier to adjust
            // the size. Though, you can change the size of the meter here as well.
            // Rect meterRect = new(dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height);
            this.meterRect = new(dirtyRect.X, dirtyRect.Y, dirtyRect.Width, dirtyRect.Height);

            if (this.Value > this.MaxValue)
            {
                this.Value = this.MaxValue;
            }

            if (this.Value < 0)
            {
                this.Value = 0;
            }

            this.FillMeter();

            this.AddTickMarks();

            this.DrawBorder();
        }

        /// <summary>
        /// Adds the tick marks.
        /// </summary>
        private void AddTickMarks()
        {
            if (this.canvas == null)
            {
                return;
            }

            for (int i = 0; i < this.Steps; i++)
            {
                var stepScale = (double)i / this.Steps;

                Point nextLine;

                if (this.Orientation == MeterOrientation.Horizontal)
                {
                    // nextLine = new Point(meter.X + (meter.Width * stepScale), meter.Height);
                    nextLine = new Point(this.meterRect.X + (this.meterRect.Width * stepScale), this.meterRect.Height - (this.SeriesOffset * 2));
                    // nextLine = new Point(this.meterRect.X + (this.meterRect.Width * stepScale), this.meterRect.Height - this.SeriesOffset);
                }
                else
                {
                    // nextLine = new Point(this.meterRect.X, this.meterRect.Y + (this.meterRect.Height * stepScale));
                    nextLine = new Point(this.meterRect.X + (this.SeriesOffset * 2), this.meterRect.Y + (this.meterRect.Height * stepScale));
                }

                var tickSize = this.TickSize;
                if (i != 0)
                {
                    if (i == (this.Steps / 2))
                    {
                        tickSize = this.TickSize * 2;
                    }
                    else if (i % (this.Steps / 4) == 0)
                    {
                        tickSize = (int)(this.TickSize * 1.5);
                    }

                    if (this.Orientation == MeterOrientation.Horizontal)
                    {
                        this.canvas.DrawLine(nextLine, nextLine.Offset(0, -tickSize));
                    }
                    else
                    {
                        this.canvas.DrawLine(nextLine, nextLine.Offset(tickSize, 0));
                    }

                    if (this.ShowSeries)
                    {
                        this.canvas.Font = Microsoft.Maui.Graphics.Font.Default;
                        this.canvas.FontColor = Colors.Lime;
                        var scaleDir = this.Orientation == MeterOrientation.Horizontal ? i : (this.Steps - i);
                        var percentOfMax = (int)(((double)this.MaxValue / this.Steps) * scaleDir);
                        PointF stringPoint;

                        if (this.Orientation == MeterOrientation.Horizontal)
                        {
                            // stringPoint = nextLine.Offset(0, 20);
                            stringPoint = nextLine.Offset(0, this.SeriesOffset);
                            this.canvas.DrawString(percentOfMax.ToString(), stringPoint.X, stringPoint.Y, HorizontalAlignment.Center);
                        }
                        else
                        {
                            // stringPoint = nextLine.Offset(-10, 0);
                            stringPoint = nextLine.Offset(-(this.SeriesOffset * 2), 0);
                            this.canvas.DrawString(percentOfMax.ToString(), stringPoint.X, stringPoint.Y, HorizontalAlignment.Left);
                        }

                        // this.canvas.DrawString(percentOfMax.ToString(), stringPoint.X, stringPoint.Y, HorizontalAlignment.Center);
                    }
                }
            }
        }

        /// <summary>
        /// Draws Border around the meter.
        /// </summary>
        private void DrawBorder()
        {
            if (this.BorderColor != default)
            {
                this.canvas.StrokeColor = this.BorderColor;
                if (this.Orientation == MeterOrientation.Horizontal)
                {
                    this.canvas.DrawRectangle(0, 0, (float)this.meterRect.Width, (float)(this.meterRect.Height - (this.SeriesOffset * 2)));
                }
                else
                {
                    this.canvas.DrawRectangle((float)this.SeriesOffset * 2, 0, (float)(this.meterRect.Width - (this.SeriesOffset * 2)), (float)this.meterRect.Height);
                }

                // this.canvas.DrawRectangle(this.meterRect);
            }
        }

        /// <summary>
        /// Fills the meter.
        /// </summary>
        private void FillMeter()
        {
            var percentFill = (double)this.Value / this.MaxValue;

            Rect fillRect;

            this.canvas.FillColor = this.FillColor;

            if (this.Orientation == MeterOrientation.Horizontal)
            {
                var fillWidth = this.meterRect.Width * percentFill;

                fillRect = new Rect(this.meterRect.X, this.meterRect.Y, fillWidth, this.meterRect.Height);
                this.canvas.FillRectangle(0, 0, (float)fillWidth, (float)(this.meterRect.Height - (this.SeriesOffset * 2)));
            }
            else
            {
                var fillHeight = this.meterRect.Height * percentFill;
                var fillHeightY = this.meterRect.Y + this.meterRect.Height - fillHeight;
                fillRect = new Rect(this.meterRect.X, fillHeightY, this.meterRect.Width, fillHeight);
                this.canvas.FillRectangle((float)this.SeriesOffset * 2, (float)fillHeightY, (float)(this.meterRect.Width - (this.SeriesOffset * 2)), (float)fillHeight);
            }
        }

        #endregion Methods
    }
}
#pragma warning restore CS8602 // Dereference of a possibly null reference.