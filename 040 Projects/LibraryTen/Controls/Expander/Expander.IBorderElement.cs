// <copyright file="Expander.IBorderElement.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    using Microsoft.Maui.Controls.Shapes;

    /// <summary>
    /// The labeled content view.
    /// </summary>
    public partial class Expander : ContentView, IBorderElement
    {
        #region Fields

        /// <summary>
        /// Defines the StrokeProperty.
        /// </summary>
        public static readonly BindableProperty StrokeProperty =
            BindableProperty.Create(
                nameof(Stroke),
                typeof(Brush),
                typeof(Expander),
                defaultValue: default,
                propertyChanged: (bindable, oldValue, newValue) =>
                    ((IBorderElement)bindable).OnStrokePropertyChanged((Brush?)oldValue, (Brush?)newValue));

        /// <summary>
        /// Defines the StrokeShapeProperty.
        /// </summary>
        public static readonly BindableProperty StrokeShapeProperty =
            BindableProperty.Create(
                nameof(StrokeShape),
                typeof(IShape),
                typeof(Expander),
                defaultValue: default,
                propertyChanged: (bindable, oldValue, newValue) =>
                    ((IBorderElement)bindable).OnStrokeShapePropertyChanged((IShape?)oldValue, (IShape?)newValue));

        /// <summary>
        /// Defines the StrokeThicknessProperty.
        /// </summary>
        public static readonly BindableProperty StrokeThicknessProperty =
            BindableProperty.Create(
                nameof(StrokeThickness),
                typeof(double),
                typeof(Expander),
                defaultValue: 1.0d,
                propertyChanged: (bindable, oldValue, newValue) =>
                    ((IBorderElement)bindable).StrokeThicknessPropertyChanged(oldValue, newValue));

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the Stroke.
        /// </summary>
        public Brush? Stroke
        {
            get
            {
                return (Brush?)this.GetValue(StrokeProperty);
            }
            set
            {
                this.SetValue(StrokeProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the stroke shape.
        /// </summary>
        [System.ComponentModel.TypeConverter(typeof(StrokeShapeTypeConverter))]
        public IShape? StrokeShape
        {
            get
            {
                return (IShape?)this.GetValue(StrokeShapeProperty);
            }
            set
            {
                this.SetValue(StrokeShapeProperty, value);
            }
        }

        /// <summary>
        /// Gets or sets the stroke thickness.
        /// </summary>
        public double StrokeThickness
        {
            get
            {
                return (double)this.GetValue(StrokeThicknessProperty);
            }
            set
            {
                this.SetValue(StrokeThicknessProperty, value);
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// The OnStrokePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="Brush" />.</param>
        /// <param name="newValue">The newValue<see cref="Brush" />.</param>
        void IBorderElement.OnStrokePropertyChanged(Brush? oldValue, Brush? newValue)
        {
            this.ContentBorder.Stroke = newValue;
        }

        /// <summary>
        /// The OnStrokeShapePropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="IShape"/>.</param>
        /// <param name="newValue">The newValue<see cref="IShape"/>.</param>
        void IBorderElement.OnStrokeShapePropertyChanged(IShape? oldValue, IShape? newValue)
        {
            this.ContentBorder.StrokeShape = newValue;
        }

        /// <summary>
        /// The StrokeThicknessPropertyChanged.
        /// </summary>
        /// <param name="oldValue">The oldValue<see cref="object"/>.</param>
        /// <param name="newValue">The newValue<see cref="object"/>.</param>
        void IBorderElement.StrokeThicknessPropertyChanged(object oldValue, object newValue)
        {
            this.ContentBorder.StrokeThickness = newValue.ConvertTo<double>();
        }

        #endregion
    }
}
