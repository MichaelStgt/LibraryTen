// <copyright file="ImageTouchBehavior.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Behaviors;

using LibraryTen.Core;

/// <summary>
/// <see cref="TouchBehavior"/> that can be attached to an <see cref="Image"/> for modifying <see cref="ImageSource"/> and <see cref="Aspect"/>
/// </summary>
public partial class ImageTouchBehavior : TouchBehavior
{

    #region DefaultImageSourceProperty

    /// <summary>
    /// Defines the DefaultImageSourceProperty.
    /// </summary>
    public static readonly BindableProperty DefaultImageSourceProperty =
        BindableProperty.Create(
        nameof(DefaultImageSource),
        typeof(ImageSource),
        typeof(ImageTouchBehavior),
        defaultValue: ImageTouchBehaviorDefaults.DefaultBackgroundImageSource);

    /// <summary>
    /// Gets or sets the DefaultImageSource.
    /// </summary>
    public ImageSource DefaultImageSource
    {
        get
        {
            return (ImageSource)this.GetValue(DefaultImageSourceProperty);
        }

        set
        {
            this.SetValue(DefaultImageSourceProperty, value);
        }
    }

    #endregion DefaultImageSource


    #region HoveredImageSourceProperty

    /// <summary>
    /// Defines the HoveredImageSourceProperty.
    /// </summary>
    public static readonly BindableProperty HoveredImageSourceProperty =
        BindableProperty.Create(
        nameof(HoveredImageSource),
        typeof(ImageSource),
        typeof(ImageTouchBehavior),
        defaultValue: ImageTouchBehaviorDefaults.HoveredBackgroundImageSource);

    /// <summary>
    /// Gets or sets the HoveredImageSource.
    /// </summary>
    public ImageSource? HoveredImageSource
    {
        get
        {
            return (ImageSource?)this.GetValue(HoveredImageSourceProperty);
        }

        set
        {
            this.SetValue(HoveredImageSourceProperty, value);
        }
    }

    #endregion HoveredImageSource



    //   /// <summary>
    //   /// Gets or sets the <see cref="ImageSource"/> when <see cref="TouchState"/> is <see cref="TouchState.Default"/>.
    //   /// </summary>
    //   [BindableProperty(DefaultValue = ImageTouchBehaviorDefaults.DefaultBackgroundImageSource)]
    //public partial ImageSource? DefaultImageSource { get; set; }

    //   /// <summary>
    //   /// Gets or sets the <see cref="ImageSource"/> when the <see cref="HoverState"/> is <see cref="HoverState.Hovered"/>
    //   /// </summary>
    //   [BindableProperty(DefaultValue = ImageTouchBehaviorDefaults.HoveredBackgroundImageSource)]
    //public partial ImageSource? HoveredImageSource { get; set; }


    #region PressedImageSourceProperty

    /// <summary>
    /// Defines the PressedImageSourceProperty.
    /// </summary>
    public static readonly BindableProperty PressedImageSourceProperty =
        BindableProperty.Create(
        nameof(PressedImageSource),
        typeof(ImageSource),
        typeof(ImageTouchBehavior),
        defaultValue: ImageTouchBehaviorDefaults.PressedBackgroundImageSource);

    /// <summary>
    /// Gets or sets the PressedImageSource.
    /// </summary>
    public ImageSource? PressedImageSource
    {
        get
        {
            return (ImageSource?)this.GetValue(PressedImageSourceProperty);
        }

        set
        {
            this.SetValue(PressedImageSourceProperty, value);
        }
    }

    #endregion PressedImageSource


    //   /// <summary>
    //   /// Gets or sets the <see cref="ImageSource"/> when the <see cref="TouchState"/> is <see cref="TouchState.Pressed"/>
    //   /// </summary>
    //   [BindableProperty(DefaultValue = ImageTouchBehaviorDefaults.PressedBackgroundImageSource)]
    //public partial ImageSource? PressedImageSource { get; set; }


    #region DefaultImageAspectProperty

    /// <summary>
    /// Defines the DefaultImageAspectProperty.
    /// </summary>
    public static readonly BindableProperty DefaultImageAspectProperty =
        BindableProperty.Create(
        nameof(DefaultImageAspect),
        typeof(Aspect),
        typeof(ImageTouchBehavior),
        defaultValue: ImageTouchBehaviorDefaults.DefaultBackgroundImageAspect);

    /// <summary>
    /// Gets or sets the DefaultImageAspect.
    /// </summary>
    public Aspect DefaultImageAspect
    {
        get
        {
            return (Aspect)this.GetValue(DefaultImageAspectProperty);
        }

        set
        {
            this.SetValue(DefaultImageAspectProperty, value);
        }
    }

    #endregion DefaultImageAspect


    //   /// <summary>
    //   /// Gets or sets the <see cref="ImageSource"/> <see cref="Aspect"/> when <see cref="TouchState"/> is <see cref="TouchState.Default"/>.
    //   /// </summary>
    //   [BindableProperty(DefaultValue = ImageTouchBehaviorDefaults.DefaultBackgroundImageAspect)]
    //public partial Aspect DefaultImageAspect { get; set; }


    #region HoveredImageAspectProperty

    /// <summary>
    /// Defines the HoveredImageAspectProperty.
    /// </summary>
    public static readonly BindableProperty HoveredImageAspectProperty =
        BindableProperty.Create(
        nameof(HoveredImageAspect),
        typeof(Aspect),
        typeof(ImageTouchBehavior),
        defaultValue: ImageTouchBehaviorDefaults.HoveredBackgroundImageAspect);

    /// <summary>
    /// Gets or sets the HoveredImageAspect.
    /// </summary>
    public Aspect HoveredImageAspect
    {
        get
        {
            return (Aspect)this.GetValue(HoveredImageAspectProperty);
        }

        set
        {
            this.SetValue(HoveredImageAspectProperty, value);
        }
    }

    #endregion HoveredImageAspect


    //   /// <summary>
    //   /// Gets or sets the <see cref="ImageSource"/> <see cref="Aspect"/> when <see cref="HoverState"/> is <see cref="HoverState.Hovered"/>.
    //   /// </summary>
    //   [BindableProperty(DefaultValue = ImageTouchBehaviorDefaults.HoveredBackgroundImageAspect)]
    //public partial Aspect HoveredImageAspect { get; set; }


    #region PressedImageAspectProperty

    /// <summary>
    /// Defines the PressedImageAspectProperty.
    /// </summary>
    public static readonly BindableProperty PressedImageAspectProperty =
        BindableProperty.Create(
        nameof(PressedImageAspect),
        typeof(Aspect),
        typeof(ImageTouchBehavior),
        defaultValue: ImageTouchBehaviorDefaults.PressedBackgroundImageAspect);

    /// <summary>
    /// Gets or sets the PressedImageAspect.
    /// </summary>
    public Aspect PressedImageAspect
    {
        get
        {
            return (Aspect)this.GetValue(PressedImageAspectProperty);
        }

        set
        {
            this.SetValue(PressedImageAspectProperty, value);
        }
    }

    #endregion PressedImageAspect


    //   /// <summary>
    //   /// Gets or sets the <see cref="ImageSource"/> <see cref="Aspect"/> when the <see cref="TouchState"/> is <see cref="TouchState.Pressed"/>
    //   /// </summary>
    //   [BindableProperty(DefaultValue = ImageTouchBehaviorDefaults.PressedBackgroundImageAspect)]
    //public partial Aspect PressedImageAspect { get; set; }


    #region ShouldSetImageOnAnimationEndProperty

    /// <summary>
    /// Defines the ShouldSetImageOnAnimationEndProperty.
    /// </summary>
    public static readonly BindableProperty ShouldSetImageOnAnimationEndProperty =
        BindableProperty.Create(
        nameof(ShouldSetImageOnAnimationEnd),
        typeof(bool),
        typeof(ImageTouchBehavior),
        defaultValue: ImageTouchBehaviorDefaults.ShouldSetImageOnAnimationEnd);

    /// <summary>
    /// Gets or sets the ShouldSetImageOnAnimationEnd.
    /// </summary>
    public bool ShouldSetImageOnAnimationEnd
    {
        get
        {
            return (bool)this.GetValue(ShouldSetImageOnAnimationEndProperty);
        }

        set
        {
            this.SetValue(ShouldSetImageOnAnimationEndProperty, value);
        }
    }

    #endregion ShouldSetImageOnAnimationEnd


    //   /// <summary>
    //   /// Gets or sets a value indicating whether the image should be set when the animation ends.
    //   /// </summary>
    //   [BindableProperty(DefaultValue = ImageTouchBehaviorDefaults.ShouldSetImageOnAnimationEnd)]
    //public partial bool ShouldSetImageOnAnimationEnd { get; set; }
}