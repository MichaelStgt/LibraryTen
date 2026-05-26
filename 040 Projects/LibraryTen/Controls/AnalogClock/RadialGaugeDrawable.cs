// <copyright file="RadialGaugeDrawable.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Graphics;

    /// <summary>
    /// The clock drawable.
    /// </summary>
    public class RadialGaugeDrawable : IDrawable
    {
        #region Fields

        /// <summary>
        /// Defines the canvas.
        /// </summary>
        private ICanvas canvas;

        /// <summary>
        /// Defines the height.
        /// </summary>
        private float height;

        /// <summary>
        /// Defines the width.
        /// </summary>
        private float width;

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RadialGaugeDrawable"/> class.
        /// </summary>
        public RadialGaugeDrawable()
        {
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets or sets the Color.
        /// </summary>
        public Color Color
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Maximium
        /// Gets or sets defines the Maximium..
        /// </summary>
        public int MaxValue
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the StrokeWidth
        /// Gets or sets defines the StrokeWidth..
        /// </summary>
        public float StrokeWidth
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the TrackWidth
        /// Gets or sets defines the TrackWidth..
        /// </summary>
        public float TrackWidth
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Value
        /// Gets or sets defines the Value..
        /// </summary>
        public int Value
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the value hand color..
        /// </summary>
        public Color ValueHandColor
        {
            get; set;
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// Draws the graphic.
        /// </summary>
        /// <param name="canvas">The canvas.</param>
        /// <param name="dirtyRect">The dirty rectangle.</param>
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            this.width = dirtyRect.Width - (2 * this.StrokeWidth);
            this.height = dirtyRect.Height - (2 * this.StrokeWidth);

            this.canvas = canvas;

            var clockCenterPoint = new PointF(dirtyRect.Width / 2, dirtyRect.Height / 2);
            var circleRadius = (int)Math.Min(dirtyRect.Width / 2, dirtyRect.Height / 2) - 1;

            this.DrawProgress();

            canvas.StrokeSize = this.StrokeWidth;
            canvas.StrokeColor = this.Color;

            canvas.DrawCircle(clockCenterPoint, circleRadius);
            canvas.DrawCircle(clockCenterPoint, circleRadius - this.TrackWidth);

            canvas.StrokeSize = 1;

            canvas.StrokeColor = this.ValueHandColor;

            this.DrawValueHand(canvas, circleRadius, clockCenterPoint);
        }

        /// <summary>
        /// Draws the progress.
        /// </summary>
        internal void DrawProgress()
        {
            this.canvas.StrokeColor = Colors.Lime;
            this.canvas.StrokeSize = this.TrackWidth;
            var endAngle2 = ((this.Value * 360) / this.MaxValue) - 90;

            // canvas.DrawArc(this.TrackWidth, this.TrackWidth, this.width - (this.TrackWidth * 2), this.height - (this.TrackWidth * 2), -endAngle2, -(endAngle2 + 10) /*+ this.TrackWidth*/ /*endAngle*/, true, false);
            this.canvas.DrawArc(this.TrackWidth / 2, this.TrackWidth / 2, this.width - this.TrackWidth, this.height - this.TrackWidth, -(endAngle2 - (this.TrackWidth / 2)), -(endAngle2 + (this.TrackWidth / 2)), true, false);
        }

        /// <summary>
        /// Draws the value hand.
        /// </summary>
        /// <param name="canvas">The canvas.</param>
        /// <param name="radius">The radius.</param>
        /// <param name="center">The center.</param>
        internal void DrawValueHand(ICanvas canvas, int radius, PointF center)
        {
            var angleDegrees = (this.Value * 360) / this.MaxValue;
            var angle = (Math.PI / 180.0) * angleDegrees;

            float outerPointX = (float)(radius * Math.Sin(angle)) + center.X;
            float outerPointY = (float)(-radius * Math.Cos(angle)) + center.Y;

            PointF outerPoint = new(outerPointX, outerPointY);

            float innerPointX = (float)((radius - this.TrackWidth) * Math.Sin(angle)) + center.X;
            float innerPointY = (float)(-(radius - this.TrackWidth) * Math.Cos(angle)) + center.Y;

            PointF innerPoint = new(innerPointX, innerPointY);
            canvas.DrawLine(innerPoint, outerPoint);
        }

        #endregion Methods
    }
}