// <copyright file="RadialProgressDrawable.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    /// <summary>
    /// Defines the <see cref="RadialProgressDrawable" />.
    /// </summary>
    public class RadialProgressDrawable : IDrawable
    {
        /// <summary>
        /// The Draw.
        /// </summary>
        /// <param name="canvas">The canvas<see cref="ICanvas"/>.</param>
        /// <param name="dirtyRect">The dirtyRect<see cref="RectF"/>.</param>
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            this.width = dirtyRect.Width - (2 * this.StrokeWidth);
            this.height = dirtyRect.Height - (2 * this.StrokeWidth);

            if (this.width > 0 && this.height > 0)
            {
                this.DrawTrack(canvas);

                if (this.Clockwise)
                {
                    this.DrawProgress(canvas, -360, -this.EndAngle, true);
                    // this.DrawProgress(canvas, (-360 + this.StartAngle), -this.EndAngle + this.StartAngle, true);
                }
                else
                {
                    // this.DrawProgress(canvas, 0, this.EndAngle, false);
                    this.DrawProgress(canvas, this.StartAngle, this.EndAngle, false);
                }

                if (this.IsTextVisible)
                {
                    this.DrawText(canvas, dirtyRect);
                }

            }
        }

        #region Fields

        ///// <summary>
        ///// Gets or sets the ProgressText..
        ///// </summary>
        // public string ProgressText = string.Empty;

        /// <summary>
        /// Defines the height.
        /// </summary>
        private float height;

        /// <summary>
        /// Defines the startCorrection.
        /// </summary>
        private float startCorrection = 90;

        /// <summary>
        /// Defines the width.
        /// </summary>
        private float width;

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="RadialProgressDrawable"/> class.
        /// </summary>
        public RadialProgressDrawable()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether Clockwise.
        /// </summary>
        public bool Clockwise
        {
            get;
            set;
        }

= true;

        /// <summary>
        /// Gets or sets the EndAngle.
        /// </summary>
        public float EndAngle
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the FontSize to Display..
        /// </summary>
        public double FontSize { get; set; } = 48d;

        /// <summary>
        /// Gets or sets a value indicating whether IsTextVisible.
        /// </summary>
        public bool IsTextVisible
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the ProgressColor.
        /// </summary>
        public Color? ProgressColor
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the StartAngle.
        /// </summary>
        public float StartAngle
        {
            get; set;
        }

= 0;

        /// <summary>
        /// Gets or sets the StrokeWidth.
        /// </summary>
        public float StrokeWidth
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the Text to Display..
        /// </summary>
        public string? Text
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the TextColor to Display..
        /// </summary>
        public Color TextColor { get; set; } = Colors.White;

        /// <summary>
        /// Gets or sets the TrackColor.
        /// </summary>
        public Color? TrackColor
        {
            get; set;
        }

        /// <summary>
        /// Gets or sets the TrackOpacity.
        /// </summary>
        public double TrackOpacity { get; set; } = 0.5d;

        #endregion

        #region Methods

        /// <summary>
        /// The DrawText.
        /// </summary>
        /// <param name="canvas">The canvas<see cref="ICanvas"/>.</param>
        /// <param name="dirtyRect">The dirtyRect<see cref="RectF"/>.</param>
        public virtual void DrawText(ICanvas canvas, RectF dirtyRect)
        {
            canvas.SaveState();

            canvas.FontColor = this.TextColor;

            if (this.FontSize != 0)
            {
                var fontSize = this.FontSize;

                if (fontSize == 0)
                {
                    fontSize = dirtyRect.Width / 4;
                }

                // canvas.FontSize = (float)this.FontSize;
                canvas.FontSize = (float)fontSize;

                var x = dirtyRect.Width / 2;
                var y = dirtyRect.Height / 2;
                y = (float)(y + (fontSize / 4));

                // Draw the progress value text
                canvas.DrawString(this.Text, x, y, HorizontalAlignment.Center);

                canvas.RestoreState();
            }
        }

        /// <summary>
        /// The DrawProgress.
        /// </summary>
        /// <param name="canvas">The canvas<see cref="ICanvas"/>.</param>
        /// <param name="startAngle">The startAngle<see cref="float"/>.</param>
        /// <param name="endAngle">The endAngle<see cref="float"/>.</param>
        /// <param name="clockwise">The clockwise<see cref="bool"/>.</param>
        private void DrawProgress(ICanvas canvas, float startAngle, float endAngle, bool clockwise)
        {
            try
            {
                canvas.StrokeColor = this.ProgressColor;
                canvas.StrokeSize = this.StrokeWidth;

                if (endAngle > -360 && endAngle < 360)
                {
                    canvas.DrawArc(this.StrokeWidth, this.StrokeWidth, this.width, this.height, startAngle + this.startCorrection, endAngle + this.startCorrection, clockwise, false);
                }
                else
                {
                    canvas.DrawEllipse(this.StrokeWidth, this.StrokeWidth, this.width, this.height);
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        /// <summary>
        /// The DrawProgress.
        /// </summary>
        /// <param name="canvas">The canvas<see cref="ICanvas"/>.</param>
        private void DrawTrack(ICanvas canvas)
        {
            try
            {
                canvas.StrokeColor = this.TrackColor?.WithAlpha((float)this.TrackOpacity) ?? Colors.Transparent;
                canvas.StrokeSize = this.StrokeWidth;
                canvas.DrawEllipse(this.StrokeWidth, this.StrokeWidth, this.width, this.height);
            }
            catch (Exception)
            {
                throw;
            }

        }

        #endregion
    }
}
