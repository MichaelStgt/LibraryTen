// <copyright file="AnalogClockDrawable.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.

namespace LibraryTen.Controls
{
    using System.Runtime.Versioning;
    using Microsoft.Maui.Graphics;
    /// <summary>
    /// The clock drawable.
    /// </summary>
    [SupportedOSPlatform("ios13.0")]
    [SupportedOSPlatform("android21.0")]
    [SupportedOSPlatform("maccatalyst13.0")]
    [SupportedOSPlatform("windows10.0.17763.0")]
    public class AnalogClockDrawable : IDrawable
    {
        #region Fields

        /// <summary>
        /// Is running.
        /// </summary>
        public bool IsRunning = true;

        /// <summary>
        /// The clock center point.
        /// </summary>
        private PointF centerPoint;

        /// <summary>
        /// The current time.
        /// </summary>
        private DateTime currentTime;

        /// <summary>
        /// The internal canvas.
        /// </summary>
        private ICanvas internalCanvas;

        /// <summary>
        /// The circle radius F.
        /// </summary>
        internal float CircleRadiusF = 0.0f;

        ///// <summary>
        ///// The hour distance.
        ///// </summary>
        //// private float hourDistance = 48.0f;
        // private float hourDistance = 48.0f;

        /// <summary>
        /// Defines the hourPoints.
        /// </summary>
        private List<PointF> hourPoints = new List<PointF>();

        /// <summary>
        /// The minute points.
        /// </summary>
        private List<PointF> minutePoints = new List<PointF>();

        /// <summary>
        /// Defines the hourTextInitialized.
        /// </summary>
        private bool hourTextInitialized;

        /// <summary>
        /// Defines the indicesInitialized.
        /// </summary>
        private bool indicesInitialized;

        /// <summary>
        /// Defines the innerPoints.
        /// </summary>
        private List<PointF> innerPoints = new List<PointF>();

        /// <summary>
        /// Defines the outerPoints.
        /// </summary>
        private List<PointF> outerPoints = new List<PointF>();

        #endregion Fields

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="AnalogClockDrawable"/> class.
        /// </summary>
        public AnalogClockDrawable()
        {
        }

        #endregion Constructors

        #region Properties

        /// <summary>
        /// Gets or sets the stroke size.
        /// </summary>
        /// <value>A double</value>
        public float StrokeSize
        {
            get;
            set;
        }

        public Color? HourHandColor
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the minute hand color.
        /// </summary>
        /// <value>A Color</value>
        public Color? SecondHandColor
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the minute hand color.
        /// </summary>
        /// <value>A Color</value>
        public Color? MinuteHandColor
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the Color.
        /// </summary>
        public Color? Color
        {
            get;
            set;
        }

        #endregion Properties

        #region Methods

        /// <summary>
        /// Re-initialize the Hours and Indices.
        /// </summary>
        public void Redraw()
        {
            this.hourTextInitialized = false;
            this.indicesInitialized = false;
        }

        /// <summary>
        /// Gets or sets the FontSize.
        /// </summary>
        public float FontSize
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the IndexLength.
        /// </summary>
        public float IndexLength
        {
            get;
            set;
        }

        /// <summary>
        /// Draws the graphic.
        /// </summary>
        /// <param name="canvas">The canvas.</param>
        /// <param name="dirtyRect">The dirty rectangle.</param>
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            if (this.IsRunning)
            {
                if (this.internalCanvas == null)
                {
                    this.internalCanvas = canvas;
                }

                this.currentTime = DateTime.Now;

                /*PointF*/

                this.centerPoint = new PointF(dirtyRect.Width / 2, dirtyRect.Height / 2);

                this.CircleRadiusF = Math.Min(dirtyRect.Width / 2, dirtyRect.Height / 2) - 1;

                this.DrawOuterCircle(this.StrokeSize / 2);

                this.DrawIndices(this.StrokeSize / 2 /*canvas, this.CircleRadiusF, this.CenterPoint*/);
                this.DrawHourText(/*canvas, this.CircleRadiusF, this.CenterPoint*/);
                this.DrawHourHand(this.StrokeSize * 4 /*this.currentTime, this.CircleRadiusF, this.CenterPoint*/);

                this.DrawMinuteHand(this.StrokeSize /*this.currentTime, this.CircleRadiusF, this.CenterPoint*/);

                this.DrawSecondHand(this.StrokeSize / 2 /*this.currentTime, this.CircleRadiusF, 2 CenterPoint*/);
                // Draw a circle in the middle of the clock to hide the line ends of the hands
                this.DrawInnerCircle(this.StrokeSize * 4);
            }
        }

        /// <summary>
        /// Draws the inner circle.
        /// </summary>
        internal void DrawInnerCircle(float fillSize)
        {
            // Draw a circle in the middle of the clock to hide the line ends of the hands
            if (this.internalCanvas != null)
            {
                this.internalCanvas.StrokeColor = this.Color;
                this.internalCanvas.FillColor = this.Color;
                this.internalCanvas.FillCircle(this.centerPoint, fillSize);
            }

        }

        /// <summary>
        /// Draws the outer circle.
        /// </summary>
        internal void DrawOuterCircle(float strokeSize)
        {
            if (this.internalCanvas != null)
            {
                this.internalCanvas.StrokeSize = strokeSize;
                this.internalCanvas.StrokeColor = this.Color;

                // this must be the circle around the Clock
                this.internalCanvas.DrawCircle(this.centerPoint, this.CircleRadiusF);
            }
        }

        /// <summary>
        /// Draws the hour texts.
        /// </summary>
        internal void DrawHourText(/*ICanvas canvas,float circleRadius, PointF center */)
        {
            if (!this.hourTextInitialized)
            {
                this.hourPoints.Clear();

                for (int i = 0; i < 12; i++)
                {
                    int angleDegrees = i * 360 / 12;
                    double angle = Math.PI / 180.0 * angleDegrees;

                    // float outerPointX = (float)((circleRadius - this.hourDistance) * Math.Sin(angle)) + center.X;
                    // float outerPointY = (float)(-(circleRadius - this.hourDistance) * Math.Cos(angle)) + center.Y;

                    // float outerPointX = (float)((this.CircleRadiusF - this.hourDistance) * Math.Sin(angle)) + this.centerPoint.X;
                    // float outerPointY = (float)(-(this.CircleRadiusF - this.hourDistance) * Math.Cos(angle)) + this.centerPoint.Y;
                    // var hourDistance = this.IndexLength; // / 2 * 3;
                    //// hourDistance = this.IndexLength * 2;
                    //// hourDistance = hourDistance + (this.FontSize / 3 * 2);
                    //// hourDistance = hourDistance + (this.FontSize / 2);
                    // hourDistance = hourDistance + (this.FontSize / 2);

                    var hourDistance = this.IndexLength + (this.FontSize / 2 * 3);

                    float outerPointX = (float)((this.CircleRadiusF - hourDistance) * Math.Sin(angle)) + (this.centerPoint.X);
                    float outerPointY = (float)(-(this.CircleRadiusF - hourDistance) * Math.Cos(angle)) + (this.centerPoint.Y);
                    PointF outerPoint = new(outerPointX, outerPointY);

                    this.hourPoints.Add(outerPoint);
                }

                this.hourTextInitialized = true;
            }

            for (int i = 0; i < this.hourPoints.Count; i++)
            {
                if (this.internalCanvas != null)
                {
                    // this.internalCanvas.FontColor = this.Color;
                    this.internalCanvas.FontSize = (float)this.FontSize;

                    this.internalCanvas.FillColor = Colors.Yellow;
                    this.internalCanvas.Font = Microsoft.Maui.Graphics.Font.Default;
                    try
                    {
                        this.internalCanvas.FillColor = Colors.Blue;
                        this.internalCanvas.StrokeColor = Colors.Red;
                        this.internalCanvas.StrokeSize = 1.0f;

                        // this.internalCanvas.DrawCircle(this.hourPoints[i].X, this.hourPoints[i].Y, this.FontSize / 2);

                        // this.internalCanvas.FillCircle(this.hourPoints[i].X, this.hourPoints[i].Y, 12);
                        this.internalCanvas.FontColor = this.Color;
                        this.internalCanvas.DrawString(i.ToString(), this.hourPoints[i].X, this.hourPoints[i].Y, HorizontalAlignment.Center);

                        this.internalCanvas.SaveState();
                        this.internalCanvas.Rotate(6, this.centerPoint.X, this.centerPoint.Y);
                        this.internalCanvas.RestoreState();
                        // for (int angle = 0; angle < 360; angle += 6)
                        // {
                        //    this.internalCanvas.FillCircle(this.hourPoints[i].X, this.hourPoints[i].Y);
                        //    this.internalCanvas.Rotate(6);
                        // }

                        // this.internalCanvas.FontColor = Colors.Red;
                        // this.internalCanvas.DrawString(i.ToString(), this.hourPoints[i].X, this.hourPoints[i].Y, this.FontSize * i.ToString().Length, this.FontSize, HorizontalAlignment.Left, VerticalAlignment.Bottom);

                        // this.internalCanvas.DrawString(i.ToString(), this.hourPoints[i].X, this.hourPoints[i].Y, (float)this.FontSize * 2, (float)this.FontSize, HorizontalAlignment.Center, VerticalAlignment.Top);
                    }
                    catch (System.ArgumentException ae)
                    {
                        Debug.WriteLine(ae.Message);
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Draws the indices.
        /// </summary>
        internal void DrawIndices(float strokeSize/*ICanvas canvas, float radius, PointF center*/)
        {
            this.internalCanvas.StrokeSize = strokeSize;
            this.internalCanvas.StrokeColor = this.Color;

            if (!this.indicesInitialized)
            {
                this.outerPoints.Clear();
                this.innerPoints.Clear();

                // for (int i = 0; i < 12; i++)
                // {
                //    var angleDegrees = (i * 360) / 12;
                //    var angle = (Math.PI / 180.0) * angleDegrees;
                //    float outerPointX = (float)(radius * Math.Sin(angle)) + center.X;
                //    float outerPointY = (float)(-radius * Math.Cos(angle)) + center.Y;

                // PointF outerPoint = new(outerPointX, outerPointY);
                //    this.outerPoints.Add(outerPoint);

                // // float innerPointX = (float)((radius - 12) * Math.Sin(angle)) + center.X;
                //    // float innerPointY = (float)(-(radius - 12) * Math.Cos(angle)) + center.Y;

                // float innerPointX = (float)((radius - (this.hourDistance / 2)) * Math.Sin(angle)) + center.X;
                //    float innerPointY = (float)(-(radius - (this.hourDistance / 2)) * Math.Cos(angle)) + center.Y;

                // PointF innerPoint = new(innerPointX, innerPointY);
                //    this.innerPoints.Add(innerPoint);

                // // canvas.DrawLine(innerPoint, outerPoint);
                // }

                for (int i = 0; i < 60; i++)
                {
                    int angleDegrees = i * 360 / 60;
                    double angle = Math.PI / 180.0 * angleDegrees;
                    // float outerPointX = (float)(radius * Math.Sin(angle)) + center.X;
                    // float outerPointY = (float)(-radius * Math.Cos(angle)) + center.Y;

                    float outerPointX = (float)((this.CircleRadiusF - strokeSize) * Math.Sin(angle)) + this.centerPoint.X;
                    float outerPointY = (float)(-(this.CircleRadiusF - strokeSize) * Math.Cos(angle)) + this.centerPoint.Y;

                    PointF outerPoint = new(outerPointX, outerPointY);
                    this.outerPoints.Add(outerPoint);

                    // float innerPointX = (float)((radius - 12) * Math.Sin(angle)) + center.X;
                    // float innerPointY = (float)(-(radius - 12) * Math.Cos(angle)) + center.Y;

                    // float indicesLength = this.hourDistance / (strokeSize * 2);
                    float indicesLength = this.IndexLength / 2;

                    if (i % 5 == 0)
                    {
                        // indicesLength = this.hourDistance / (strokeSize * 1);
                        indicesLength = this.IndexLength;
                        this.internalCanvas.StrokeColor = this.Color;
                    }

                    // float innerPointX = (float)((radius - indicesLength) * Math.Sin(angle)) + center.X;
                    // float innerPointY = (float)(-(radius - indicesLength) * Math.Cos(angle)) + center.Y;

                    float innerPointX = (float)((this.CircleRadiusF - indicesLength) * Math.Sin(angle)) + this.centerPoint.X;
                    float innerPointY = (float)(-(this.CircleRadiusF - indicesLength) * Math.Cos(angle)) + this.centerPoint.Y;

                    PointF innerPoint = new(innerPointX, innerPointY);
                    this.innerPoints.Add(innerPoint);
                }

                this.indicesInitialized = true;
            }

            for (int i = 0; i < this.innerPoints.Count; i++)
            {
                if (i % 5 == 0)
                {
                    this.internalCanvas.StrokeColor = this.Color;
                    this.internalCanvas.StrokeSize = strokeSize * 2;
                }
                else
                {
                    this.internalCanvas.StrokeColor = this.Color?.WithTransparency(0.5);
                    this.internalCanvas.StrokeSize = strokeSize;
                }

                this.internalCanvas.DrawLine(this.innerPoints[i], this.outerPoints[i]);
            }
        }

        /// <summary>
        /// Draws the hour hand.
        /// </summary>
        /// <param name="strokeSize">The stroke size.</param>
        internal /*PointF */ void DrawHourHand(float strokeSize/*DateTime currentTime, float radius, PointF center*/)
        {
            if (this.internalCanvas != null)
            {

                this.internalCanvas.StrokeSize = strokeSize;
                this.internalCanvas.StrokeColor = this.HourHandColor;
                this.internalCanvas.StrokeLineCap = LineCap.Round;

                int currentHour = this.currentTime.Hour;

                if (currentHour > 12)
                {
                    currentHour -= 12;
                }

                int angleDegrees = currentHour * 360 / 12;
                double angle = Math.PI / 180.0 * angleDegrees;

                // double hourShorter = radius * .5;

                // float pointX = (float)(hourShorter * Math.Sin(angle)) + center.X;
                // float pointY = (float)(-hourShorter * Math.Cos(angle)) + center.Y;

                double hourShorter = this.CircleRadiusF * .5;

                float pointX = (float)(hourShorter * Math.Sin(angle)) + this.centerPoint.X;
                float pointY = (float)(-hourShorter * Math.Cos(angle)) + this.centerPoint.Y;

                PointF outerPoint = new(pointX, pointY);

                // PointF hourPoint = this.DrawHourHand(this.currentTime, this.CircleRadiusF, this.CenterPoint);
                this.internalCanvas.DrawLine(this.centerPoint, outerPoint);
            }
            // return outerPoint;
        }

        /// <summary>
        /// Draws the minute hand.
        /// </summary>
        internal /*PointF*/ void DrawMinuteHand(float strokeSize/*DateTime currentTime, float radius, PointF center*/)
        {
            this.internalCanvas.StrokeSize = strokeSize;
            this.internalCanvas.StrokeColor = this.MinuteHandColor;
            this.internalCanvas.StrokeLineCap = LineCap.Round;

            // PointF minutePoint = this.DrawMinuteHand(this.currentTime, this.CircleRadiusF, this.CenterPoint);

            int currentMin = this.currentTime.Minute;

            int angleDegrees = currentMin * 360 / 60;
            double angle = Math.PI / 180.0 * angleDegrees;

            // float pointX = (float)(radius * Math.Sin(angle)) + center.X;
            // float pointY = (float)(-radius * Math.Cos(angle)) + center.Y;

            // float pointX = (float)(radius * Math.Sin(angle)) + center.X;
            // float pointY = (float)(-radius * Math.Cos(angle)) + center.Y;

            float pointX = (float)(this.CircleRadiusF * Math.Sin(angle)) + this.centerPoint.X;
            float pointY = (float)(-this.CircleRadiusF * Math.Cos(angle)) + this.centerPoint.Y;

            pointX = (float)((this.CircleRadiusF - (strokeSize * 1)) * Math.Sin(angle)) + this.centerPoint.X;
            pointY = (float)(-(this.CircleRadiusF - (strokeSize * 1)) * Math.Cos(angle)) + this.centerPoint.Y;

            // float pointX = radius * Math.Sin(angle) + center.X;
            // float pointY = -radius * Math.Cos(angle) + center.Y;
            PointF outerPoint = new(pointX, pointY);
            this.internalCanvas.DrawLine(this.centerPoint, outerPoint);

            // return outerPoint;
        }

        /// <summary>
        /// Draws the second hand.
        /// </summary>
        /// <param name="strokeSize">The stroke size.</param>
        internal /*PointF*/ void DrawSecondHand(/*DateTime currentTime, float radius,*/ float strokeSize /*, PointF center*/)
        {
            // this.internalCanvas.StrokeSize = 2;
            // this.internalCanvas.StrokeColor = this.MinuteHandColor;

            // this.internalCanvas.StrokeSize = 2;

            this.internalCanvas.StrokeSize = strokeSize;
            this.internalCanvas.StrokeColor = this.SecondHandColor;
            this.internalCanvas.StrokeLineCap = LineCap.Square;

            // PointF secondPoint = this.DrawSecondHand(currentTime, this.CircleRadiusF, CenterPoint);
            // this.internalCanvas.DrawLine(CenterPoint, secondPoint);

            int currentSecond = this.currentTime.Second;

            int angleDegrees = currentSecond * 360 / 60;
            double angle = Math.PI / 180.0 * angleDegrees;

            // float pointX = (float)(radius * Math.Sin(angle)) + center.X;
            // float pointY = (float)(-radius * Math.Cos(angle)) + center.Y;

            // float pointX = (float)(radius * Math.Sin(angle)) + this.CenterPoint.X;
            // float pointY = (float)(-radius * Math.Cos(angle)) + this.CenterPoint.Y;

            float pointX = (float)((this.CircleRadiusF - (strokeSize / 2)) * Math.Sin(angle)) + this.centerPoint.X;
            float pointY = (float)(-(this.CircleRadiusF - (strokeSize / 2)) * Math.Cos(angle)) + this.centerPoint.Y;

            PointF outerPoint = new(pointX, pointY);

            this.internalCanvas.DrawLine(this.centerPoint, outerPoint);

            // return outerPoint;
        }

        #endregion Methods
    }
}
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.