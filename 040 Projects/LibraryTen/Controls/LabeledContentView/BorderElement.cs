// <copyright file="BorderElement.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Controls
{
    internal static class BorderElement
    {
        public static readonly BindableProperty StrokeThicknessProperty =
            BindableProperty.Create(nameof(IBorderElement.StrokeThickness), typeof(double), typeof(IBorderElement), 1.0d,
                             propertyChanged: StrokeThicknessPropertyChanged);

        private static void StrokeThicknessPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    => ((IBorderElement)bindable).StrokeThicknessPropertyChanged((object)oldValue, (object)newValue);

        public static readonly BindableProperty StrokeProperty =
            BindableProperty.Create(nameof(IBorderElement.Stroke), typeof(Brush), typeof(IBorderElement), default,
                                     propertyChanged: OnStrokePropertyChanged);
        private static void OnStrokePropertyChanged(BindableObject bindable, object oldValue, object newValue)
            => ((IBorderElement)bindable).OnStrokePropertyChanged((Brush)oldValue, (Brush)newValue);

        public static readonly BindableProperty StrokeShapeProperty =
        // BindableProperty.Create("StrokeShape", typeof(IShape), typeof(IBorderElement), default,
        BindableProperty.Create(nameof(IBorderElement.StrokeShape), typeof(IShape), typeof(IBorderElement), default,
                                 propertyChanged: OnStrokeShapePropertyChanged);

        private static void OnStrokeShapePropertyChanged(BindableObject bindable, object oldValue, object newValue)
            => ((IBorderElement)bindable).OnStrokeShapePropertyChanged((IShape?)oldValue, (IShape?)newValue);
    }
}
