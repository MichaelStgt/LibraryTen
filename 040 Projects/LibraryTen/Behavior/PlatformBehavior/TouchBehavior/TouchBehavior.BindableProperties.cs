// <copyright file="TouchBehavior.BindableProperties.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Behaviors;

using System;
using System.Windows.Input;
using LibraryTen.Core;

public partial class TouchBehavior : BasePlatformBehavior<VisualElement>
{

    #region HoveredTranslationYProperty

    /// <summary>
    /// Defines the HoveredTranslationYProperty.
    /// </summary>
    public static readonly BindableProperty HoveredTranslationYProperty =
        BindableProperty.Create(
        nameof(HoveredTranslationY),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: 0.0d);

    /// <summary>
    /// Gets or sets the HoveredTranslationY.
    /// </summary>
    public double HoveredTranslationY
    {
        get
        {
            return (double)this.GetValue(HoveredTranslationYProperty);
        }

        set
        {
            this.SetValue(HoveredTranslationYProperty, value);
        }
    }

    #endregion HoveredTranslationY

    #region PressedTranslationYProperty

    /// <summary>
    /// Defines the PressedTranslationYProperty.
    /// </summary>
    public static readonly BindableProperty PressedTranslationYProperty =
        BindableProperty.Create(
        nameof(PressedTranslationY),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedTranslationY);

    /// <summary>
    /// Gets or sets the PressedTranslationY.
    /// </summary>
    public double PressedTranslationY
    {
        get
        {
            return (double)this.GetValue(PressedTranslationYProperty);
        }

        set
        {
            this.SetValue(PressedTranslationYProperty, value);
        }
    }

    #endregion PressedTranslationY

    #region DefaultRotationProperty

    /// <summary>
    /// Defines the DefaultRotationProperty.
    /// </summary>
    public static readonly BindableProperty DefaultRotationProperty =
        BindableProperty.Create(
        nameof(DefaultRotation),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultRotation);

    /// <summary>
    /// Gets or sets the DefaultRotation.
    /// </summary>
    public double DefaultRotation
    {
        get
        {
            return (double)this.GetValue(DefaultRotationProperty);
        }

        set
        {
            this.SetValue(DefaultRotationProperty, value);
        }
    }

    #endregion DefaultRotation

    #region HoveredRotationProperty

    /// <summary>
    /// Defines the HoveredRotationProperty.
    /// </summary>
    public static readonly BindableProperty HoveredRotationProperty =
        BindableProperty.Create(
        nameof(HoveredRotation),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredRotation);

    /// <summary>
    /// Gets or sets the HoveredRotation.
    /// </summary>
    public double HoveredRotation
    {
        get
        {
            return (double)this.GetValue(HoveredRotationProperty);
        }

        set
        {
            this.SetValue(HoveredRotationProperty, value);
        }
    }

    #endregion HoveredRotation

    #region PressedRotationProperty

    /// <summary>
    /// Defines the PressedRotationProperty.
    /// </summary>
    public static readonly BindableProperty PressedRotationProperty =
        BindableProperty.Create(
        nameof(PressedRotation),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedRotation);

    /// <summary>
    /// Gets or sets the PressedRotation.
    /// </summary>
    public double PressedRotation
    {
        get
        {
            return (double)this.GetValue(PressedRotationProperty);
        }

        set
        {
            this.SetValue(PressedRotationProperty, value);
        }
    }

    #endregion PressedRotation

    #region DefaultRotationXProperty

    /// <summary>
    /// Defines the DefaultRotationXProperty.
    /// </summary>
    public static readonly BindableProperty DefaultRotationXProperty =
        BindableProperty.Create(
        nameof(DefaultRotationX),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultRotationX);

    /// <summary>
    /// Gets or sets the DefaultRotationX.
    /// </summary>
    public double DefaultRotationX
    {
        get
        {
            return (double)this.GetValue(DefaultRotationXProperty);
        }

        set
        {
            this.SetValue(DefaultRotationXProperty, value);
        }
    }

    #endregion DefaultRotationX

    #region HoveredRotationXProperty

    /// <summary>
    /// Defines the HoveredRotationXProperty.
    /// </summary>
    public static readonly BindableProperty HoveredRotationXProperty =
        BindableProperty.Create(
        nameof(HoveredRotationX),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredRotationX);

    /// <summary>
    /// Gets or sets the HoveredRotationX.
    /// </summary>
    public double HoveredRotationX
    {
        get
        {
            return (double)this.GetValue(HoveredRotationXProperty);
        }

        set
        {
            this.SetValue(HoveredRotationXProperty, value);
        }
    }

    #endregion HoveredRotationX

    #region PressedRotationXProperty

    /// <summary>
    /// Defines the PressedRotationXProperty.
    /// </summary>
    public static readonly BindableProperty PressedRotationXProperty =
        BindableProperty.Create(
        nameof(PressedRotationX),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedRotationX);

    /// <summary>
    /// Gets or sets the PressedRotationX.
    /// </summary>
    public double PressedRotationX
    {
        get
        {
            return (double)this.GetValue(PressedRotationXProperty);
        }

        set
        {
            this.SetValue(PressedRotationXProperty, value);
        }
    }

    #endregion PressedRotationX

    #region DefaultRotationYProperty

    /// <summary>
    /// Defines the DefaultRotationYProperty.
    /// </summary>
    public static readonly BindableProperty DefaultRotationYProperty =
        BindableProperty.Create(
        nameof(DefaultRotationY),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultRotationY);

    /// <summary>
    /// Gets or sets the DefaultRotationY.
    /// </summary>
    public double DefaultRotationY
    {
        get
        {
            return (double)this.GetValue(DefaultRotationYProperty);
        }

        set
        {
            this.SetValue(DefaultRotationYProperty, value);
        }
    }

    #endregion DefaultRotationY

    #region HoveredRotationYProperty

    /// <summary>
    /// Defines the HoveredRotationYProperty.
    /// </summary>
    public static readonly BindableProperty HoveredRotationYProperty =
        BindableProperty.Create(
        nameof(HoveredRotationY),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredRotationY);

    /// <summary>
    /// Gets or sets the HoveredRotationY.
    /// </summary>
    public double HoveredRotationY
    {
        get
        {
            return (double)this.GetValue(HoveredRotationYProperty);
        }

        set
        {
            this.SetValue(HoveredRotationYProperty, value);
        }
    }

    #endregion HoveredRotationY

    #region PressedRotationYProperty

    /// <summary>
    /// Defines the PressedRotationYProperty.
    /// </summary>
    public static readonly BindableProperty PressedRotationYProperty =
        BindableProperty.Create(
        nameof(PressedRotationY),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedRotationY);

    /// <summary>
    /// Gets or sets the PressedRotationY.
    /// </summary>
    public double PressedRotationY
    {
        get
        {
            return (double)this.GetValue(PressedRotationYProperty);
        }

        set
        {
            this.SetValue(PressedRotationYProperty, value);
        }
    }

    #endregion PressedRotationY

    #region PressedAnimationDurationProperty

    /// <summary>
    /// Defines the PressedAnimationDurationProperty.
    /// </summary>
    public static readonly BindableProperty PressedAnimationDurationProperty =
        BindableProperty.Create(
        nameof(PressedAnimationDuration),
        typeof(int),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedAnimationDuration);

    /// <summary>
    /// Gets or sets the PressedAnimationDuration.
    /// </summary>
    public int PressedAnimationDuration
    {
        get
        {
            return (int)this.GetValue(PressedAnimationDurationProperty);
        }

        set
        {
            this.SetValue(PressedAnimationDurationProperty, value);
        }
    }

    #endregion PressedAnimationDuration

    #region PressedAnimationEasingProperty

    /// <summary>
    /// Defines the PressedAnimationEasingProperty.
    /// </summary>
    public static readonly BindableProperty PressedAnimationEasingProperty =
        BindableProperty.Create(
        nameof(PressedAnimationEasing),
        typeof(Easing),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedAnimationEasing);

    /// <summary>
    /// Gets or sets the PressedAnimationEasing.
    /// </summary>
    public Easing? PressedAnimationEasing
    {
        get
        {
            return (Easing?)this.GetValue(PressedAnimationEasingProperty);
        }

        set
        {
            this.SetValue(PressedAnimationEasingProperty, value);
        }
    }

    #endregion PressedAnimationEasing

    #region DefaultAnimationDurationProperty

    /// <summary>
    /// Defines the DefaultAnimationDurationProperty.
    /// </summary>
    public static readonly BindableProperty DefaultAnimationDurationProperty =
        BindableProperty.Create(
        nameof(DefaultAnimationDuration),
        typeof(int),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultAnimationDuration);

    /// <summary>
    /// Gets or sets the DefaultAnimationDuration.
    /// </summary>
    public int DefaultAnimationDuration
    {
        get
        {
            return (int)this.GetValue(DefaultAnimationDurationProperty);
        }

        set
        {
            this.SetValue(DefaultAnimationDurationProperty, value);
        }
    }

    #endregion DefaultAnimationDuration

    #region DefaultAnimationEasingProperty

    /// <summary>
    /// Defines the DefaultAnimationEasingProperty.
    /// </summary>
    public static readonly BindableProperty DefaultAnimationEasingProperty =
        BindableProperty.Create(
        nameof(DefaultAnimationEasing),
        typeof(Easing),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultAnimationEasing);

    /// <summary>
    /// Gets or sets the DefaultAnimationEasing.
    /// </summary>
    public Easing? DefaultAnimationEasing
    {
        get
        {
            return (Easing?)this.GetValue(DefaultAnimationEasingProperty);
        }

        set
        {
            this.SetValue(DefaultAnimationEasingProperty, value);
        }
    }

    #endregion DefaultAnimationEasing

    #region HoveredAnimationDurationProperty

    /// <summary>
    /// Defines the HoveredAnimationDurationProperty.
    /// </summary>
    public static readonly BindableProperty HoveredAnimationDurationProperty =
        BindableProperty.Create(
        nameof(HoveredAnimationDuration),
        typeof(int),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredAnimationDuration);

    /// <summary>
    /// Gets or sets the HoveredAnimationDuration.
    /// </summary>
    public int HoveredAnimationDuration
    {
        get
        {
            return (int)this.GetValue(HoveredAnimationDurationProperty);
        }

        set
        {
            this.SetValue(HoveredAnimationDurationProperty, value);
        }
    }

    #endregion HoveredAnimationDuration

    #region HoveredAnimationEasingProperty

    /// <summary>
    /// Defines the HoveredAnimationEasingProperty.
    /// </summary>
    public static readonly BindableProperty HoveredAnimationEasingProperty =
        BindableProperty.Create(
        nameof(HoveredAnimationEasing),
        typeof(Easing),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredAnimationEasing);

    /// <summary>
    /// Gets or sets the HoveredAnimationEasing.
    /// </summary>
    public Easing HoveredAnimationEasing
    {
        get
        {
            return (Easing)this.GetValue(HoveredAnimationEasingProperty);
        }

        set
        {
            this.SetValue(HoveredAnimationEasingProperty, value);
        }
    }

    #endregion HoveredAnimationEasing

    #region DisallowTouchThresholdProperty

    /// <summary>
    /// Defines the DisallowTouchThresholdProperty.
    /// </summary>
    public static readonly BindableProperty DisallowTouchThresholdProperty =
        BindableProperty.Create(
        nameof(DisallowTouchThreshold),
        typeof(int),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DisallowTouchThreshold);

    /// <summary>
    /// Gets or sets the DisallowTouchThreshold.
    /// </summary>
    public int DisallowTouchThreshold
    {
        get
        {
            return (int)this.GetValue(DisallowTouchThresholdProperty);
        }

        set
        {
            this.SetValue(DisallowTouchThresholdProperty, value);
        }
    }

    #endregion DisallowTouchThreshold

    #region DefaultTranslationXProperty

    /// <summary>
    /// Defines the DefaultTranslationXProperty.
    /// </summary>
    public static readonly BindableProperty DefaultTranslationXProperty =
        BindableProperty.Create(
        nameof(DefaultTranslationX),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultTranslationX);

    /// <summary>
    /// Gets or sets the DefaultTranslationX.
    /// </summary>
    public double DefaultTranslationX
    {
        get
        {
            return (double)this.GetValue(DefaultTranslationXProperty);
        }

        set
        {
            this.SetValue(DefaultTranslationXProperty, value);
        }
    }

    #endregion DefaultTranslationX

    #region HoveredTranslationXProperty

    /// <summary>
    /// Defines the HoveredTranslationXProperty.
    /// </summary>
    public static readonly BindableProperty HoveredTranslationXProperty =
        BindableProperty.Create(
        nameof(HoveredTranslationX),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredTranslationX);

    /// <summary>
    /// Gets or sets the HoveredTranslationX.
    /// </summary>
    public double HoveredTranslationX
    {
        get
        {
            return (double)this.GetValue(HoveredTranslationXProperty);
        }

        set
        {
            this.SetValue(HoveredTranslationXProperty, value);
        }
    }

    #endregion HoveredTranslationX

    #region PressedTranslationXProperty

    /// <summary>
    /// Defines the PressedTranslationXProperty.
    /// </summary>
    public static readonly BindableProperty PressedTranslationXProperty =
        BindableProperty.Create(
        nameof(PressedTranslationX),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedTranslationX);

    /// <summary>
    /// Gets or sets the PressedTranslationX.
    /// </summary>
    public double PressedTranslationX
    {
        get
        {
            return (double)this.GetValue(PressedTranslationXProperty);
        }

        set
        {
            this.SetValue(PressedTranslationXProperty, value);
        }
    }

    #endregion PressedTranslationX

    #region DefaultTranslationYProperty

    /// <summary>
    /// Defines the DefaultTranslationYProperty.
    /// </summary>
    public static readonly BindableProperty DefaultTranslationYProperty =
        BindableProperty.Create(
        nameof(DefaultTranslationY),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultTranslationY);

    /// <summary>
    /// Gets or sets the DefaultTranslationY.
    /// </summary>
    public double DefaultTranslationY
    {
        get
        {
            return (double)this.GetValue(DefaultTranslationYProperty);
        }

        set
        {
            this.SetValue(DefaultTranslationYProperty, value);
        }
    }

    #endregion DefaultTranslationY

    #region DefaultOpacityProperty

    /// <summary>
    /// Defines the DefaultOpacityProperty.
    /// </summary>
    public static readonly BindableProperty DefaultOpacityProperty =
        BindableProperty.Create(
        nameof(DefaultOpacity),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultOpacity,
        propertyChanged: OnDefaultOpacityPropertyChanged);

    /// <summary>
    /// Gets or sets the DefaultOpacity.
    /// </summary>
    public double DefaultOpacity
    {
        get
        {
            return (double)this.GetValue(DefaultOpacityProperty);
        }

        set
        {
            this.SetValue(DefaultOpacityProperty, value);
        }
    }

    /// <summary>
    /// The OnDefaultOpacityPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnDefaultOpacityPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnDefaultOpacityPropertyChanged((double)oldValue, (double)newValue);
            }
        }
    }

    /// <summary>
    /// The OnDefaultOpacityPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="double" /></param>
    /// <param name="newValue">The newValue<see cref="double" /></param>
    private void OnDefaultOpacityPropertyChanged(double oldValue, double newValue)
    {
        var defaultOpacity = (double)newValue;
        switch (defaultOpacity)
        {
            case < 0:
                throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(this.DefaultOpacity)} must be greater than 0");
            case > 1:
                throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(this.DefaultOpacity)} must be less than 1");
        }

    }

    #endregion DefaultOpacity


    ///// <summary>
    ///// Gets or sets the opacity of the element when the <see cref="TouchState" /> is <see cref="TouchState.Default" />.
    ///// </summary>
    ///// <exception cref="ArgumentOutOfRangeException"></exception>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.DefaultOpacity, PropertyChangingMethodName = nameof(HandleDefaultOpacityChanging))]
    //public partial double DefaultOpacity
    //{
    //    get; set;
    //}


    #region HoveredOpacityProperty

    /// <summary>
    /// Defines the HoveredOpacityProperty.
    /// </summary>
    public static readonly BindableProperty HoveredOpacityProperty =
        BindableProperty.Create(
        nameof(HoveredOpacity),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredOpacity,
        propertyChanged: OnHoveredOpacityPropertyChanged);

    /// <summary>
    /// Gets or sets the HoveredOpacity.
    /// </summary>
    public double HoveredOpacity
    {
        get
        {
            return (double)this.GetValue(HoveredOpacityProperty);
        }

        set
        {
            this.SetValue(HoveredOpacityProperty, value);
        }
    }

    /// <summary>
    /// The OnHoveredOpacityPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnHoveredOpacityPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnHoveredOpacityPropertyChanged((double)oldValue, (double)newValue);
            }
        }
    }

    /// <summary>
    /// The OnHoveredOpacityPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="double" /></param>
    /// <param name="newValue">The newValue<see cref="double" /></param>
    private void OnHoveredOpacityPropertyChanged(double oldValue, double newValue)
    {
        var hoveredOpacity = (double)newValue;
        switch (hoveredOpacity)
        {
            case < 0:
                throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(this.HoveredOpacity)} must be greater than 0");
            case > 1:
                throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(this.HoveredOpacity)} must be less than 1");
        }
    }

    #endregion HoveredOpacity


    ///// <summary>
    ///// Gets or sets the opacity of the element when the <see cref="HoverState" /> is <see cref="HoverState.Hovered" />.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.HoveredOpacity, PropertyChangingMethodName = nameof(HandleHoveredOpacityChanging))]
    //public partial double HoveredOpacity
    //{
    //    get; set;
    //}


    #region PressedOpacityProperty

    /// <summary>
    /// Defines the PressedOpacityProperty.
    /// </summary>
    public static readonly BindableProperty PressedOpacityProperty =
        BindableProperty.Create(
        nameof(PressedOpacity),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedOpacity,
        propertyChanged: OnPressedOpacityPropertyChanged);

    /// <summary>
    /// Gets or sets the PressedOpacity.
    /// </summary>
    public double PressedOpacity
    {
        get
        {
            return (double)this.GetValue(PressedOpacityProperty);
        }

        set
        {
            this.SetValue(PressedOpacityProperty, value);
        }
    }

    /// <summary>
    /// The OnPressedOpacityPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnPressedOpacityPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnPressedOpacityPropertyChanged((double)oldValue, (double)newValue);
            }
        }
    }

    /// <summary>
    /// The OnPressedOpacityPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="double" /></param>
    /// <param name="newValue">The newValue<see cref="double" /></param>
    private void OnPressedOpacityPropertyChanged(double oldValue, double newValue)
    {
        var pressedOpacity = (double)newValue;
        switch (pressedOpacity)
        {
            case < 0:
                throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(this.PressedOpacity)} must be greater than 0");
            case > 1:
                throw new ArgumentOutOfRangeException(nameof(newValue), newValue, $"{nameof(this.PressedOpacity)} must be less than 1");
        }

    }

    #endregion PressedOpacity


    ///// <summary>
    ///// Gets or sets the opacity of the element when the <see cref="TouchState" /> is <see cref="TouchState.Pressed" />.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.PressedOpacity, PropertyChangingMethodName = nameof(HandlePressedOpacityChanging))]
    //public partial double PressedOpacity
    //{
    //    get; set;
    //}


    #region DefaultScaleProperty

    /// <summary>
    /// Defines the DefaultScaleProperty.
    /// </summary>
    public static readonly BindableProperty DefaultScaleProperty =
        BindableProperty.Create(
        nameof(DefaultScale),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultScale);

    /// <summary>
    /// Gets or sets the DefaultScale.
    /// </summary>
    public double DefaultScale
    {
        get
        {
            return (double)this.GetValue(DefaultScaleProperty);
        }

        set
        {
            this.SetValue(DefaultScaleProperty, value);
        }
    }

    #endregion DefaultScale


    ///// <summary>
    ///// Gets or sets the scale of the element when the <see cref="TouchState" /> is <see cref="TouchState.Default" />.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.DefaultScale)]
    //public partial double DefaultScale
    //{
    //    get; set;
    //}


    #region HoveredScaleProperty

    /// <summary>
    /// Defines the HoveredScaleProperty.
    /// </summary>
    public static readonly BindableProperty HoveredScaleProperty =
        BindableProperty.Create(
        nameof(HoveredScale),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredScale);

    /// <summary>
    /// Gets or sets the HoveredScale.
    /// </summary>
    public double HoveredScale
    {
        get
        {
            return (double)this.GetValue(HoveredScaleProperty);
        }

        set
        {
            this.SetValue(HoveredScaleProperty, value);
        }
    }

    #endregion HoveredScale


    ///// <summary>
    ///// Gets or sets the scale of the element when the <see cref="HoverState" /> is <see cref="HoverState.Hovered" />.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.HoveredScale)]
    //public partial double HoveredScale
    //{
    //    get; set;
    //}

    #region PressedScaleProperty

    /// <summary>
    /// Defines the PressedScaleProperty.
    /// </summary>
    public static readonly BindableProperty PressedScaleProperty =
        BindableProperty.Create(
        nameof(PressedScale),
        typeof(double),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedScale);

    /// <summary>
    /// Gets or sets the PressedScale.
    /// </summary>
    public double PressedScale
    {
        get
        {
            return (double)this.GetValue(PressedScaleProperty);
        }

        set
        {
            this.SetValue(PressedScaleProperty, value);
        }
    }

    #endregion PressedScale


    ///// <summary>
    ///// Gets or sets the scale of the element when the <see cref="TouchState"/> is <see cref="TouchState.Pressed"/>.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.PressedScale)]
    //public partial double PressedScale
    //{
    //    get; set;
    //}

    #region CurrentInteractionStatusProperty

    /// <summary>
    /// Defines the CurrentInteractionStatusProperty.
    /// </summary>
    public static readonly BindableProperty CurrentInteractionStatusProperty =
        BindableProperty.Create(
        nameof(CurrentInteractionStatus),
        typeof(TouchInteractionStatus),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.CurrentInteractionStatus,
        defaultBindingMode: BindingMode.OneWayToSource,
        propertyChanged: OnCurrentInteractionStatusPropertyChanged);

    /// <summary>
    /// Gets or sets the CurrentInteractionStatus.
    /// </summary>
    public TouchInteractionStatus CurrentInteractionStatus
    {
        get
        {
            return (TouchInteractionStatus)this.GetValue(CurrentInteractionStatusProperty);
        }

        set
        {
            this.SetValue(CurrentInteractionStatusProperty, value);
        }
    }

    /// <summary>
    /// The OnCurrentInteractionStatusPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnCurrentInteractionStatusPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnCurrentInteractionStatusPropertyChanged((TouchInteractionStatus)oldValue, (TouchInteractionStatus)newValue);
            }
        }
    }

    /// <summary>
    /// The OnCurrentInteractionStatusPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="TouchInteractionStatus" /></param>
    /// <param name="newValue">The newValue<see cref="TouchInteractionStatus" /></param>
    private void OnCurrentInteractionStatusPropertyChanged(TouchInteractionStatus oldValue, TouchInteractionStatus newValue)
    {
        // var touchBehavior = (TouchBehavior)bindable;
        // touchBehavior.weakEventManager.HandleEvent(touchBehavior, new TouchInteractionStatusChangedEventArgs(touchBehavior.CurrentInteractionStatus), nameof(InteractionStatusChanged));
        this.weakEventManager.HandleEvent(this, new TouchInteractionStatusChangedEventArgs(this.CurrentInteractionStatus), nameof(InteractionStatusChanged));
    }

    #endregion CurrentInteractionStatus


    ///// <summary>
    ///// Gets the current <see cref="TouchInteractionStatus"/> of the behavior.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.CurrentInteractionStatus, DefaultBindingMode = BindingMode.OneWayToSource, PropertyChangedMethodName = nameof(RaiseInteractionStatusChanged))]
    //public partial TouchInteractionStatus CurrentInteractionStatus
    //{
    //    get; set;
    //}


    #region CurrentHoverStatusProperty

    /// <summary>
    /// Defines the CurrentHoverStatusProperty.
    /// </summary>
    public static readonly BindableProperty CurrentHoverStatusProperty =
        BindableProperty.Create(
        nameof(CurrentHoverStatus),
        typeof(HoverStatus),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.CurrentHoverStatus,
        defaultBindingMode: BindingMode.OneWayToSource,
        propertyChanged: OnCurrentHoverStatusPropertyChanged);

    /// <summary>
    /// Gets or sets the CurrentHoverStatus.
    /// </summary>
    public HoverStatus CurrentHoverStatus
    {
        get
        {
            return (HoverStatus)this.GetValue(CurrentHoverStatusProperty);
        }

        set
        {
            this.SetValue(CurrentHoverStatusProperty, value);
        }
    }

    /// <summary>
    /// The OnCurrentHoverStatusPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnCurrentHoverStatusPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnCurrentHoverStatusPropertyChanged((HoverStatus)oldValue, (HoverStatus)newValue);
            }
        }
    }

    /// <summary>
    /// The OnCurrentHoverStatusPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="HoverStatus" /></param>
    /// <param name="newValue">The newValue<see cref="HoverStatus" /></param>
    private void OnCurrentHoverStatusPropertyChanged(HoverStatus oldValue, HoverStatus newValue)
    {
        //var touchBehavior = (TouchBehavior)bindable;
        //touchBehavior.weakEventManager.HandleEvent(touchBehavior, new HoverStatusChangedEventArgs(touchBehavior.CurrentHoverStatus), nameof(HoverStatusChanged));
        this.weakEventManager.HandleEvent(this, new HoverStatusChangedEventArgs(this.CurrentHoverStatus), nameof(HoverStatusChanged));
    }

    #endregion CurrentHoverStatus


    ///// <summary>
    ///// Gets the current <see cref="HoverStatus"/> of the behavior.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.CurrentHoverStatus, DefaultBindingMode = BindingMode.OneWayToSource, PropertyChangedMethodName = nameof(RaiseHoverStatusChanged))]
    //public partial HoverStatus CurrentHoverStatus
    //{
    //    get; set;
    //}

    #region CurrentHoverStateProperty

    /// <summary>
    /// Defines the CurrentHoverStateProperty.
    /// </summary>
    public static readonly BindableProperty CurrentHoverStateProperty =
        BindableProperty.Create(
        nameof(CurrentHoverState),
        typeof(HoverState),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.CurrentHoverState,
        defaultBindingMode: BindingMode.OneWayToSource,
        propertyChanged: OnCurrentHoverStatePropertyChanged);

    /// <summary>
    /// Gets or sets the CurrentHoverState.
    /// </summary>
    public HoverState CurrentHoverState
    {
        get
        {
            return (HoverState)this.GetValue(CurrentHoverStateProperty);
        }

        set
        {
            this.SetValue(CurrentHoverStateProperty, value);
        }
    }

    /// <summary>
    /// The OnCurrentHoverStatePropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnCurrentHoverStatePropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnCurrentHoverStatePropertyChanged((HoverState)oldValue, (HoverState)newValue);
            }
        }
    }

    /// <summary>
    /// The OnCurrentHoverStatePropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="HoverState" /></param>
    /// <param name="newValue">The newValue<see cref="HoverState" /></param>
    private async void OnCurrentHoverStatePropertyChanged(HoverState oldValue, HoverState newValue)
    {
        //var touchBehavior = (TouchBehavior)bindable;

        //await touchBehavior.ForceUpdateState(CancellationToken.None);
        //touchBehavior.weakEventManager.HandleEvent(touchBehavior, new HoverStateChangedEventArgs(touchBehavior.CurrentHoverState), nameof(HoverStateChanged));
        await this.ForceUpdateState(CancellationToken.None);
        this.weakEventManager.HandleEvent(this, new HoverStateChangedEventArgs(this.CurrentHoverState), nameof(HoverStateChanged));

    }

    #endregion CurrentHoverState


    ///// <summary>
    ///// Gets the current <see cref="HoverState"/> of the behavior.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.CurrentHoverState, DefaultBindingMode = BindingMode.OneWayToSource, PropertyChangedMethodName = nameof(RaiseHoverStateChanged))]
    //public partial HoverState CurrentHoverState
    //{
    //    get; set;
    //}

    #region DefaultBackgroundColorProperty

    /// <summary>
    /// Defines the DefaultBackgroundColorProperty.
    /// </summary>
    public static readonly BindableProperty DefaultBackgroundColorProperty =
        BindableProperty.Create(
        nameof(DefaultBackgroundColor),
        typeof(Color),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.DefaultBackgroundColor);

    /// <summary>
    /// Gets or sets the DefaultBackgroundColor.
    /// </summary>
    public Color? DefaultBackgroundColor
    {
        get
        {
            return (Color?)this.GetValue(DefaultBackgroundColorProperty);
        }

        set
        {
            this.SetValue(DefaultBackgroundColorProperty, value);
        }
    }

    #endregion DefaultBackgroundColor


    ///// <summary>
    ///// Gets or sets the background color of the element when the <see cref="TouchState" /> is <see cref="TouchState.Default" />.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.DefaultBackgroundColor)]
    //public partial Color? DefaultBackgroundColor
    //{
    //    get; set;
    //}


    #region HoveredBackgroundColorProperty

    /// <summary>
    /// Defines the HoveredBackgroundColorProperty.
    /// </summary>
    public static readonly BindableProperty HoveredBackgroundColorProperty =
        BindableProperty.Create(
        nameof(HoveredBackgroundColor),
        typeof(Color),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.HoveredBackgroundColor);

    /// <summary>
    /// Gets or sets the HoveredBackgroundColor.
    /// </summary>
    public Color? HoveredBackgroundColor
    {
        get
        {
            return (Color?)this.GetValue(HoveredBackgroundColorProperty);
        }

        set
        {
            this.SetValue(HoveredBackgroundColorProperty, value);
        }
    }

    #endregion HoveredBackgroundColor


    ///// <summary>
    ///// Gets or sets the background color of the element when the <see cref="HoverState" /> is <see cref="HoverState.Hovered" />.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.HoveredBackgroundColor)]
    //public partial Color? HoveredBackgroundColor
    //{
    //    get; set;
    //}


    #region PressedBackgroundColorProperty

    /// <summary>
    /// Defines the PressedBackgroundColorProperty.
    /// </summary>
    public static readonly BindableProperty PressedBackgroundColorProperty =
        BindableProperty.Create(
        nameof(PressedBackgroundColor),
        typeof(Color),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.PressedBackgroundColor);

    /// <summary>
    /// Gets or sets the PressedBackgroundColor.
    /// </summary>
    public Color? PressedBackgroundColor
    {
        get
        {
            return (Color?)this.GetValue(PressedBackgroundColorProperty);
        }

        set
        {
            this.SetValue(PressedBackgroundColorProperty, value);
        }
    }

    #endregion PressedBackgroundColor


    ///// <summary>
    ///// Gets or sets the background color of the element when the <see cref="TouchState" /> is <see cref="TouchState.Pressed" />.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.PressedBackgroundColor)]
    //public partial Color? PressedBackgroundColor
    //{
    //    get; set;
    //}


    #region CurrentTouchStatusProperty

    /// <summary>
    /// Defines the CurrentTouchStatusProperty.
    /// </summary>
    public static readonly BindableProperty CurrentTouchStatusProperty =
        BindableProperty.Create(
        nameof(CurrentTouchStatus),
        typeof(TouchStatus),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.CurrentTouchStatus,
        defaultBindingMode: BindingMode.OneWayToSource,
        propertyChanged: OnCurrentTouchStatusPropertyChanged);

    /// <summary>
    /// Gets or sets the CurrentTouchStatus.
    /// </summary>
    public TouchStatus CurrentTouchStatus
    {
        get
        {
            return (TouchStatus)this.GetValue(CurrentTouchStatusProperty);
        }

        set
        {
            this.SetValue(CurrentTouchStatusProperty, value);
        }
    }

    /// <summary>
    /// The OnCurrentTouchStatusPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnCurrentTouchStatusPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnCurrentTouchStatusPropertyChanged((TouchStatus)oldValue, (TouchStatus)newValue);
            }
        }
    }

    /// <summary>
    /// The OnCurrentTouchStatusPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="TouchStatus" /></param>
    /// <param name="newValue">The newValue<see cref="TouchStatus" /></param>
    private void OnCurrentTouchStatusPropertyChanged(TouchStatus oldValue, TouchStatus newValue)
    {
        //var touchBehavior = (TouchBehavior)bindable;
        //touchBehavior.weakEventManager.HandleEvent(touchBehavior, new TouchStatusChangedEventArgs(touchBehavior.CurrentTouchStatus), nameof(CurrentTouchStatusChanged));
        this.weakEventManager.HandleEvent(this, new TouchStatusChangedEventArgs(this.CurrentTouchStatus), nameof(CurrentTouchStatusChanged));

    }

    #endregion CurrentTouchStatus


    ///// <summary>
    ///// Gets the current <see cref="TouchStatus"/> of the behavior.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.CurrentTouchStatus, PropertyChangedMethodName = nameof(RaiseCurrentTouchStatusChanged), DefaultBindingMode = BindingMode.OneWayToSource)]
    //public partial TouchStatus CurrentTouchStatus
    //{
    //    get; set;
    //}


    #region CurrentTouchStateProperty

    /// <summary>
    /// Defines the CurrentTouchStateProperty.
    /// </summary>
    public static readonly BindableProperty CurrentTouchStateProperty =
        BindableProperty.Create(
        nameof(CurrentTouchState),
        typeof(TouchState),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.CurrentTouchState,
        defaultBindingMode: BindingMode.OneWayToSource,
        propertyChanged: OnCurrentTouchStatePropertyChanged);

    /// <summary>
    /// Gets or sets the CurrentTouchState.
    /// </summary>
    public TouchState CurrentTouchState
    {
        get
        {
            return (TouchState)this.GetValue(CurrentTouchStateProperty);
        }

        set
        {
            this.SetValue(CurrentTouchStateProperty, value);
        }
    }

    /// <summary>
    /// The OnCurrentTouchStatePropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnCurrentTouchStatePropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnCurrentTouchStatePropertyChanged((TouchState)oldValue, (TouchState)newValue);
            }
        }
    }

    /// <summary>
    /// The OnCurrentTouchStatePropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="TouchState" /></param>
    /// <param name="newValue">The newValue<see cref="TouchState" /></param>
    private async void OnCurrentTouchStatePropertyChanged(TouchState oldValue, TouchState newValue)
    {
        //var touchBehavior = (TouchBehavior)bindable;

        //await Task.WhenAll(touchBehavior.ForceUpdateState(CancellationToken.None), touchBehavior.HandleLongPress(CancellationToken.None));
        //touchBehavior.weakEventManager.HandleEvent(touchBehavior, new TouchStateChangedEventArgs(touchBehavior.CurrentTouchState), nameof(CurrentTouchStateChanged));
        await Task.WhenAll(this.ForceUpdateState(CancellationToken.None), this.HandleLongPress(CancellationToken.None));
        this.weakEventManager.HandleEvent(this, new TouchStateChangedEventArgs(this.CurrentTouchState), nameof(CurrentTouchStateChanged));
    }

    #endregion CurrentTouchState


    ///// <summary>
    ///// Gets the current <see cref="TouchState"/> of the behavior.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.CurrentTouchState, DefaultBindingMode = BindingMode.OneWayToSource, PropertyChangedMethodName = nameof(RaiseCurrentTouchStateChanged))]
    //public partial TouchState CurrentTouchState
    //{
    //    get; set;
    //}


    #region LongPressCommandParameterProperty

    /// <summary>
    /// Defines the LongPressCommandParameterProperty.
    /// </summary>
    public static readonly BindableProperty LongPressCommandParameterProperty =
        BindableProperty.Create(
        nameof(LongPressCommandParameter),
        typeof(object),
        typeof(TouchBehavior),
        defaultValue: default);

    /// <summary>
    /// Gets or sets the LongPressCommandParameter.
    /// </summary>
    public object? LongPressCommandParameter
    {
        get
        {
            return (object?)this.GetValue(LongPressCommandParameterProperty);
        }

        set
        {
            this.SetValue(LongPressCommandParameterProperty, value);
        }
    }

    #endregion LongPressCommandParameter


    ///// <summary>
    ///// Gets or sets the parameter to pass to the <see cref="LongPressCommand"/> property.
    ///// </summary>
    //[BindableProperty(DefaultValue = null)]
    //public partial object? LongPressCommandParameter
    //{
    //    get; set;
    //}


    #region LongPressDurationProperty

    /// <summary>
    /// Defines the LongPressDurationProperty.
    /// </summary>
    public static readonly BindableProperty LongPressDurationProperty =
        BindableProperty.Create(
        nameof(LongPressDuration),
        typeof(int),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.LongPressDuration);

    /// <summary>
    /// Gets or sets the LongPressDuration.
    /// </summary>
    public int LongPressDuration
    {
        get
        {
            return (int)this.GetValue(LongPressDurationProperty);
        }

        set
        {
            this.SetValue(LongPressDurationProperty, value);
        }
    }

    #endregion LongPressDuration


    ///// <summary>
    ///// Gets or sets the duration required to trigger the long press gesture.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.LongPressDuration)]
    //public partial int LongPressDuration
    //{
    //    get; set;
    //}

    #region LongPressCommandProperty

    /// <summary>
    /// Defines the LongPressCommandProperty.
    /// </summary>
    public static readonly BindableProperty LongPressCommandProperty =
        BindableProperty.Create(
        nameof(LongPressCommand),
        typeof(ICommand),
        typeof(TouchBehavior),
        defaultValue: default,
        propertyChanged: OnLongPressCommandPropertyChanged);

    /// <summary>
    /// Gets or sets the LongPressCommand.
    /// </summary>
    public ICommand? LongPressCommand
    {
        get
        {
            return (ICommand?)this.GetValue(LongPressCommandProperty);
        }

        set
        {
            this.SetValue(LongPressCommandProperty, value);
        }
    }

    /// <summary>
    /// The OnLongPressCommandPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnLongPressCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnLongPressCommandPropertyChanged((ICommand?)oldValue, (ICommand?)newValue);
            }
        }
    }

    /// <summary>
    /// The OnLongPressCommandPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="ICommand" /></param>
    /// <param name="newValue">The newValue<see cref="ICommand" /></param>
    private void OnLongPressCommandPropertyChanged(ICommand? oldValue, ICommand? newValue)
    {
    }

    #endregion LongPressCommand


    ///// <summary>
    ///// Gets or sets the <see cref="ICommand"/> to invoke when the user has completed a long press.
    ///// </summary>
    //[BindableProperty(DefaultValue = null)]
    //public partial ICommand? LongPressCommand
    //{
    //    get; set;
    //}

    #region CommandParameterProperty

    /// <summary>
    /// Defines the CommandParameterProperty.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(
        nameof(CommandParameter),
        typeof(object),
        typeof(TouchBehavior),
        defaultValue: default,
        propertyChanged: OnCommandParameterPropertyChanged);

    /// <summary>
    /// Gets or sets the CommandParameter.
    /// </summary>
    public object? CommandParameter
    {
        get
        {
            return (object?)this.GetValue(CommandParameterProperty);
        }

        set
        {
            this.SetValue(CommandParameterProperty, value);
        }
    }

    /// <summary>
    /// The OnCommandParameterPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnCommandParameterPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnCommandParameterPropertyChanged((object?)oldValue, (object?)newValue);
            }
        }
    }

    /// <summary>
    /// The OnCommandParameterPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="object?" /></param>
    /// <param name="newValue">The newValue<see cref="object?" /></param>
    private void OnCommandParameterPropertyChanged(object? oldValue, object? newValue)
    {
    }

    #endregion CommandParameter


    ///// <summary>
    ///// Gets or sets the parameter to pass to the <see cref="Command"/> property.
    ///// </summary>
    //[BindableProperty(DefaultValue = null)]
    //public partial object? CommandParameter
    //{
    //    get; set;
    //}

    #region CommandProperty

    /// <summary>
    /// Defines the CommandProperty.
    /// </summary>
    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(
        nameof(Command),
        typeof(ICommand),
        typeof(TouchBehavior),
        defaultValue: default,
        propertyChanged: OnCommandPropertyChanged);

    /// <summary>
    /// Gets or sets the Command.
    /// </summary>
    public ICommand Command
    {
        get
        {
            return (ICommand)this.GetValue(CommandProperty);
        }

        set
        {
            this.SetValue(CommandProperty, value);
        }
    }

    /// <summary>
    /// The OnCommandPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnCommandPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnCommandPropertyChanged((ICommand)oldValue, (ICommand)newValue);
            }
        }
    }

    /// <summary>
    /// The OnCommandPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="ICommand" /></param>
    /// <param name="newValue">The newValue<see cref="ICommand" /></param>
    private void OnCommandPropertyChanged(ICommand oldValue, ICommand newValue)
    {
    }

    #endregion Command


    ///// <summary>
    ///// Gets or sets the <see cref="ICommand"/> to invoke when the user has completed a touch gesture.
    ///// </summary>
    //[BindableProperty(DefaultValue = null)]
    //public partial ICommand? Command
    //{
    //    get; set;
    //}

    #region ShouldMakeChildrenInputTransparentProperty

    /// <summary>
    /// Defines the ShouldMakeChildrenInputTransparentProperty.
    /// </summary>
    public static readonly BindableProperty ShouldMakeChildrenInputTransparentProperty =
        BindableProperty.Create(
        nameof(ShouldMakeChildrenInputTransparent),
        typeof(bool),
        typeof(TouchBehavior),
        defaultValue: TouchBehaviorDefaults.ShouldMakeChildrenInputTransparent,
        propertyChanged: OnShouldMakeChildrenInputTransparentPropertyChanged);

    /// <summary>
    /// Gets or sets the ShouldMakeChildrenInputTransparent.
    /// </summary>
    public bool ShouldMakeChildrenInputTransparent
    {
        get
        {
            return (bool)this.GetValue(ShouldMakeChildrenInputTransparentProperty);
        }

        set
        {
            this.SetValue(ShouldMakeChildrenInputTransparentProperty, value);
        }
    }

    /// <summary>
    /// The OnShouldMakeChildrenInputTransparentPropertyChanged.
    /// </summary>
    /// <param name="bindable">The bindable<see cref="BindableObject" /></param>
    /// <param name="oldValue">The oldValue<see cref="object" /></param>
    /// <param name="newValue">The newValue<see cref="object" /></param>
    private static void OnShouldMakeChildrenInputTransparentPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        TouchBehavior declaringType = (TouchBehavior)bindable;

        if (declaringType != null)
        {
            if (newValue != oldValue)
            {
                declaringType.OnShouldMakeChildrenInputTransparentPropertyChanged((bool)oldValue, (bool)newValue);
            }
        }
    }

    /// <summary>
    /// The OnShouldMakeChildrenInputTransparentPropertyChanged.
    /// </summary>
    /// <param name="oldValue">The oldValue<see cref="bool" /></param>
    /// <param name="newValue">The newValue<see cref="bool" /></param>
    private void OnShouldMakeChildrenInputTransparentPropertyChanged(bool oldValue, bool newValue)
    {
    }

    #endregion ShouldMakeChildrenInputTransparent


    ///// <summary>
    ///// Gets or sets a value indicating whether the children of the element should be made input transparent.
    ///// </summary>
    //[BindableProperty(DefaultValue = TouchBehaviorDefaults.ShouldMakeChildrenInputTransparent)]
    //public partial bool ShouldMakeChildrenInputTransparent
    //{
    //    get; set;
    //}

}

