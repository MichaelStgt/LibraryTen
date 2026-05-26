// <copyright file="ImageTouchBehaviorDefaults.shared.cs" company="Behr, Michael">
// Copyright Behr, Michael.
// All rights reserved.
// Use of this code is subject to the terms of our license.
// See license.txt file in the project root for full license information.
// </copyright>

namespace LibraryTen.Core;
/// <summary>
/// Default Values for ImageTouchBehavior/>
/// </summary>
static class ImageTouchBehaviorDefaults
{
    /// <summary>
    /// Default Value for TouchBehavior <see cref="DefaultBackgroundImageSource"/>
    /// </summary>
    public const object? DefaultBackgroundImageSource = null;

    /// <summary>
    /// Default Value for TouchBehavior <see cref="HoveredBackgroundImageSource"/>
    /// </summary>
    public const object? HoveredBackgroundImageSource = null;

    /// <summary>
    /// Default Value for TouchBehavior <see cref="PressedBackgroundImageSource"/>
    /// </summary>
    public const object? PressedBackgroundImageSource = null;

    /// <summary>
    /// Default Value for TouchBehavior <see cref="DefaultBackgroundImageAspect"/>
    /// </summary>
    public const Aspect DefaultBackgroundImageAspect = Aspect.AspectFit;

    /// <summary>
    /// Default Value for TouchBehavior <see cref="HoveredBackgroundImageAspect"/>
    /// </summary>
    public const Aspect HoveredBackgroundImageAspect = Aspect.AspectFit;

    /// <summary>
    /// Default Value for TouchBehavior <see cref="PressedBackgroundImageAspect"/>
    /// </summary>
    public const Aspect PressedBackgroundImageAspect = Aspect.AspectFit;

    /// <summary>
    /// Default Value for TouchBehavior <see cref="ShouldSetImageOnAnimationEnd"/>
    /// </summary>
    public const bool ShouldSetImageOnAnimationEnd = false;
}