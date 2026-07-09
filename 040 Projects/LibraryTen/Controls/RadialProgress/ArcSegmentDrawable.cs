// <copyright file="ArcSegmentDrawable.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    public class ArcSegement
    {
        public ArcSegement()
        {
        }

        public ArcSegement(float startAngle, float endAngle, Color color)
        {
            this.StartAngle = startAngle;
            this.EndAngle = endAngle;
            this.Color = color;
        }

        public float StartAngle
        {
            get;
            set;
        }

        public float EndAngle
        {
            get;
            set;
        }

        public Color? Color
        {
            get;
            set;
        }
    }

    /// <summary>
    /// The arc drawable.
    /// </summary>
    public class ArcSegmentDrawable : IDrawable
    {
        private ArcSegments ArcSegments
        {
            get;
            set;
        }

        public ArcSegmentDrawable(ArcSegments arcSegments)
        {
            this.ArcSegments = arcSegments;
        }

        // public IEnumerable<ArcSegement> Segments = new List<ArcSegement>();

        /// <summary>
        /// The width.
        /// </summary>
        private float width = 0;

        /// <summary>
        /// The height.
        /// </summary>
        private float height = 0;

        // public double StrokeSize = 1;

        /// <summary>
        /// Stroke width.
        /// </summary>
        private float strokeWidth = 2;

        // public List<float> checkBox = new System.Collections.Generic.List<float>();

        /// <summary>
        /// Start correction.
        /// </summary>
        private float startCorrection = -90;
        float radius = 0;

        /// <summary>
        /// The Draw.
        /// </summary>
        /// <param name="canvas">The canvas<see cref="ICanvas"/>.</param>
        /// <param name="dirtyRect">The dirtyRect<see cref="RectF"/>.</param>
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            // this.width = dirtyRect.Width - (2 * this.strokeWidth);
            // this.height = dirtyRect.Height - (2 * this.strokeWidth);
            var center = dirtyRect.Center;
            this.width = (float)(dirtyRect.Width - (2 * this.ArcSegments.StrokeSize));
            this.height = (float)(dirtyRect.Height - (2 * this.ArcSegments.StrokeSize));
            this.strokeWidth = (float)this.ArcSegments.StrokeSize;
            this.radius = (float)((dirtyRect.Width / 2) - this.ArcSegments.StrokeSize);

            // this.DrawProgress(canvas, this.StartAngle, this.EndAngle, false);
            // foreach (ArcSegement segment in this.Segments.OrderBy(ob => ob.StartAngle))
            foreach (ArcSegement segment in this.ArcSegments.Segments.OrderBy(ob => ob.StartAngle))
            {
                // If the Color is not Defined, create a random one
                if (segment.Color == default)
                {
                    Random r = new Random();
                    // segment.Color = Color.FromRgba(r.Next(0, 255), r.Next(0, 255), r.Next(0, 255), r.Next(0, 254));
                    segment.Color = Color.FromRgba(r.Next(0, 255), r.Next(0, 255), r.Next(0, 255), r.Next(0, 128));
                }

                // this.DrawProgress(canvas, segment.StartAngle, segment.EndAngle, segment.Color);
                // this.DrawArc(canvas, dirtyRect.Center, (dirtyRect.Width / 2) - this.StrokeSize, segment.StartAngle, segment.EndAngle, segment.Color);
                this.DrawArc(canvas, dirtyRect.Center, this.radius, segment.StartAngle, segment.EndAngle, segment.Color);
            }

            // this.DrawProgress(canvas, 0, 45, Colors.Red);
            // this.DrawProgress(canvas, 45, 90, Colors.Blue);
            // this.DrawProgress(canvas, 90, 180, Colors.Yellow);
            // this.DrawProgress(canvas, 180, 270, Colors.Green);
            // this.DrawProgress(canvas, 270, 360, Colors.LimeGreen);
        }

        private float previousEndAngle = 0;

        private void DrawArc(ICanvas canvas, PointF center, float radius, float start, float end, Color color)
        {
            if (start < this.previousEndAngle)
            {
                this.radius -= (float)this.ArcSegments.StrokeSize * 2;
            }

            canvas.StrokeColor = color;
            // canvas.StrokeSize = this.strokeWidth;
            canvas.StrokeSize = (float)this.ArcSegments.StrokeSize;

            // Angle 0 is the right
            // Degrees go counter clockwise, meaning 90 is top
            canvas.DrawArc(
                center.X - this.radius,
                center.Y - this.radius,
                2 * this.radius,
                2 * this.radius,
                startAngle: (start - 90) * -1,
                endAngle: (end - 90) * -1,
                clockwise: true,
                closed: false);

            this.previousEndAngle = end;
        }

        private void DrawProgress(ICanvas canvas, float startAngle, float endAngle, Color color)
        {
            // canvas.SaveState();
            canvas.StrokeColor = color;
            // canvas.StrokeSize = this.strokeWidth;
            canvas.StrokeSize = (float)this.ArcSegments.StrokeSize;
            // this.strokeWidth = this.StrokeSize;

            if (startAngle < this.previousEndAngle)
            {
                this.strokeWidth += (float)this.ArcSegments.StrokeSize;
                this.strokeWidth += (float)this.ArcSegments.StrokeSize;
                this.width -= 2 * (float)this.ArcSegments.StrokeSize;
                this.height -= 2 * (float)this.ArcSegments.StrokeSize;
            }

            // canvas.StrokeSize = 12;
            canvas.DrawArc(this.strokeWidth, this.strokeWidth, this.width, this.height, (startAngle + this.startCorrection) * -1, (endAngle + this.startCorrection) * -1, true, false);
            // canvas.DrawArc(this.StrokeSize, this.StrokeSize, this.width, this.height, (startAngle + this.startCorrection) * -1, (endAngle + this.startCorrection) * -1, true, false);

            this.previousEndAngle = endAngle;
            // canvas.RestoreState();
        }
    }
}
